using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TeamCrackin.Utils;
using Game.Scripts.Data;
using Game.Scripts.Gameplay.Common_Components;
using Game.Scripts.Gameplay.Dice;
using Game.Scripts.Grid_System;
using Game.Scripts.NPC_Behaviors.Common;
using MoreMountains.Feedbacks;
using State_Machine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;
namespace Game.Scripts.Gameplay
{
    public partial class DiceController3D : MonoBehaviour
    {
        [Header("Dice Settings")]
        [SerializeField] private Entity[] diceFaces; // Array of 6 units for each face
        [SerializeField] private GameObject[] diceFaceQuads; // Array of 6 units for each face
        [SerializeField] private float stopThreshold = 0.1f;
        [SerializeField] private float stopAngularThreshold = 0.5f;
        [SerializeField] private float settleTime = 0.5f; // Time to wait after stopping before reading result
        [SerializeField] private Collider diceCollider;
        [SerializeField] private Collider hitCollider;
        
        [Header("Physics Settings")]
        [SerializeField] private float torqueMultiplier = 100f;
        [SerializeField] private float maxAngularVelocity = 25f;
        
        [Header("Scales")]
        [SerializeField] private float idleScale = 0.3f;
        [SerializeField] private float setScale = 0.6f;
        
        [Header("Sit Animation Settings")]
        public AnimationCurve upCurve;
        public AnimationCurve stumpCurve;
        public float upTime;
        public float stumpTime;
        
        [Header("Effects")]
        [SerializeField] private MMF_Player bounceFeedback;

        [Header("Idle Settings")]
        [SerializeField] private float moveSpeed;
        [SerializeField] private float rotateSpeed;
        
        public DiceState DiceState => _diceState;
        private DiceState _diceState;
        
        
        [Header("Events")]
        public Action<int> OnDiceResult;
        public Action OnDiceThrown;
        public Action OnDiceStopped;
        
        private Rigidbody body;
        private DicePickupInput3D pickupInput;
        
        private int currentValue = 1;
        private Coroutine rollCoroutine;
        private DiceUnit instantiatedDiceUnit;

        private Vector3 idlePosition;

        private float threwTime;
        
        // Face detection vectors (assuming standard dice layout)
        private readonly Vector3[] faceDirections = new Vector3[]
        {
            Vector3.forward,   // Face 1
            Vector3.back,      // Face 6
            Vector3.right,     // Face 3
            Vector3.left,      // Face 4
            Vector3.up,        // Face 2
            Vector3.down       // Face 5
        };
        
        private readonly int[] faceValues = new int[] { 1, 6, 3, 4, 2, 5 };
        
        // Public properties
        public int CurrentValue => currentValue;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            hitCollider = GetComponentInChildren<DamageOnTouch>().GetComponent<Collider>();
            // Set max angular velocity for better spinning
            body.maxAngularVelocity = maxAngularVelocity;

        }

        private void OnEnable()
        {
            EventBus.Subscribe<AllWavesCompletedEvent>(OnAllWavesCompleted);
        }
        
        private void OnDisable()
        {
            EventBus.Unsubscribe<AllWavesCompletedEvent>(OnAllWavesCompleted);
        }

        private void Start()
        {
            // Find the pickup input handler
            body.linearDamping = 2f;
            body.angularDamping = 2f;

            DiceManager.Instance.RegisterDice(this);
            idlePosition = DiceManager.Instance.GetDicePosition(this);

            SetDiceFaces();

            SetState(DiceState.Idle);
        }
        
        private void OnAllWavesCompleted(AllWavesCompletedEvent obj)
        {
            StopAllCoroutines();
            SetState(DiceState.Idle);
        }

        public void SetState(DiceState state)
        {
            if (_diceState == state) return;
            StopAllCoroutines();
            _diceState = state;

            switch (state)
            {
                case DiceState.Idle:
                {
                    if (instantiatedDiceUnit != null)
                    {
                        Destroy(instantiatedDiceUnit.gameObject);
                    }
                    
                    StartCoroutine(ScaleDie(Vector3.one * idleScale, .15f));
                    StartCoroutine(MoveToIdlePos());
                    hitCollider.enabled = false;
                    if (body.isKinematic) return;
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                    body.isKinematic = true;

                    GetComponent<Collider>().isTrigger = true;
                    diceCollider.isTrigger = true;
                    break;
                }
                case DiceState.Loaded:
                {
                    if (body.isKinematic) return;
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                    body.isKinematic = true;

                    GetComponent<Collider>().isTrigger = true;
                    diceCollider.isTrigger = true;
                    break;
                }
                case DiceState.Set:
                {
                    if (body.isKinematic) return;
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                    body.isKinematic = true;

                    GetComponent<Collider>().isTrigger = true;
                    diceCollider.transform.position = transform.position + Vector3.up * 1.1f;
                    diceCollider.isTrigger = false;
                    break;
                }
                case DiceState.Rolling:
                    hitCollider.enabled = true;
                    GetComponent<Collider>().isTrigger = false;
                    body.isKinematic = false;
                    diceCollider.isTrigger = true;
                    break;
            }
        }

        public void HoldingDice()
        {
            SetState(DiceState.Loaded);
        }
        
        private void Update()
        {
            if(_diceState == DiceState.Rolling)
            {
            }
            else if(_diceState == DiceState.Idle)
            {
                RotateAround();
            }
            else if(_diceState == DiceState.Set)
            {
                if(DiceManager.Instance.timedDices)
                {
                    threwTime -= Time.deltaTime;

                    if (threwTime < 0)
                    {
                        // If the dice was set for a while, reset it to idle
                        SetState(DiceState.Idle);
                    }
                }
            }
        }
        
        private void RotateAround()
        {
            transform.Rotate(
                rotateSpeed * Time.deltaTime * 0.5f,
                rotateSpeed * Time.deltaTime,
                rotateSpeed * Time.deltaTime * 0.3f
            );
        }
        
        private IEnumerator MoveToIdlePos()
        {
            var duration = 1f;
            var timeElapsed = 0f;

            var startPos = transform.position;
            
            while (timeElapsed < duration)
            {
                var t = timeElapsed / duration;
                transform.position = Vector3.Lerp(startPos, idlePosition, t);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
        }
        
        public void ShootDice(Vector3 velocity, Vector3 torque)
        {
            if (_diceState != DiceState.Rolling)
            {
                StartRoll(velocity, torque);
            }
        }
        
        private void StartRoll(Vector3 throwVelocity, Vector3 torque)
        {
            SetState(DiceState.Rolling);
            
            body.linearVelocity = throwVelocity;
            body.angularVelocity = torque * 5;
            
            OnDiceThrown?.Invoke();
            
            // Start checking for stop
            if (rollCoroutine != null) StopCoroutine(rollCoroutine);
            rollCoroutine = StartCoroutine(RollSequence());
        }
        
        private IEnumerator RollSequence()
        {
            // Wait a bit for physics to settle
            yield return new WaitForSeconds(0.2f);
            
            // Wait for dice to stop moving (including Z bouncing)
            while (body.linearVelocity.magnitude > stopThreshold || 
                   body.angularVelocity.magnitude > stopAngularThreshold)
            {
                yield return new WaitForSeconds(0.1f);
            }
            
            // Wait for settle time
            yield return new WaitForSeconds(settleTime);
            
            // Force stop
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            
            // Determine which face is up
            currentValue = GetTopFaceValue();
            
            // Animate it to "sit" in the grid cell.
            yield return StartCoroutine(PutDiceInPlace());
            
            rollCoroutine = null;
            SetState(DiceState.Set);
            
            OnDiceStopped?.Invoke();
            OnDiceResult?.Invoke(currentValue);
        }

        private void SpawnUnit()
        {
            // Spawn unit at grid position
            var grid = GridTest.Instance.grid;
            int x, y;
            grid.GetXZ(transform.position, out x, out y);
            var worldPos = grid.GetWorldPositionCenter(x, y);
            
            if (currentValue > 0 && currentValue <= diceFaces.Length)
            {
                var unit = diceFaces[currentValue - 1];
                var unitObj = Instantiate(unit.prefab, worldPos, Quaternion.Euler(0, 90, 0));
                
                instantiatedDiceUnit = unitObj.GetComponent<DiceUnit>();
                if (instantiatedDiceUnit)
                {
                    instantiatedDiceUnit.GetComponent<DiceUnit>().OnUnitRemoved += OnUnitDeath;
                }
            }
        }

        private void OnUnitDeath()
        {
            instantiatedDiceUnit.GetComponent<DiceUnit>().OnUnitRemoved -= OnUnitDeath;
            instantiatedDiceUnit = null;
            SetState(DiceState.Idle);
            
            StartCoroutine(ScaleDie(Vector3.one * idleScale, stumpTime));
        }
        
        private IEnumerator PutDiceInPlace()
        {
            body.isKinematic = true;
            int x, y;
            var grid = GridTest.Instance.grid;
            grid.GetXZ(transform.position, out x, out y);
            
            var duration = upTime;
            var timeElapsed = 0f;
            
            var startPos = transform.position;
            var targetPos = grid.GetWorldPositionCenter(x, y);
            targetPos.y = 2f;

            // Get the current rotation and target rotation
            var startRot = transform.rotation;
            var targetRot = GetAlignedRotation();

            // Move to position while rotating to aligned orientation
            while (timeElapsed < duration)
            {
                var t = timeElapsed / duration;
                var curveVal = upCurve.Evaluate(t);
                transform.position = Vector3.Lerp(startPos, targetPos, curveVal);
                transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
            
            transform.position = targetPos;
            transform.rotation = targetRot;

            var targetScale = Vector3.one * setScale;
            startPos = transform.position;
            targetPos = grid.GetWorldPositionCenter(x, y);
            targetPos.y = -.53f;
            timeElapsed = 0;
            duration = stumpTime;

            StartCoroutine(ScaleDie(targetScale, duration));
            
            // Stump into the grid position center
            while (timeElapsed < duration)
            {
                var t = timeElapsed / duration;
                var curveVal = stumpCurve.Evaluate(t);
                transform.position = Vector3.Lerp(startPos, targetPos, curveVal);
                timeElapsed += Time.deltaTime;
                yield return null;
            }

            hitCollider.enabled = false;

            transform.position = targetPos;

            SpawnUnit();
            threwTime = DiceManager.Instance.diceTime;
        }

        private IEnumerator ScaleDie(Vector3 targetScale, float duration)
        {
            var timeElapsed = 0f;
            var startScale = transform.localScale;
            
            while (timeElapsed < duration)
            {
                var t = timeElapsed / duration;
                var curveVal = stumpCurve.Evaluate(t);
                transform.localScale = Vector3.Lerp(startScale, targetScale, curveVal);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
            
            transform.localScale = targetScale;
        }

        private Quaternion GetAlignedRotation()
        {
            // Get the current euler angles
            Vector3 currentEuler = transform.rotation.eulerAngles;
    
            // Round the Y rotation to the nearest 90 degrees
            float alignedY = Mathf.Round(currentEuler.y / 90f) * 90f;
    
            // Keep X and Z rotations the same, only modify Y
            return Quaternion.Euler(currentEuler.x, alignedY, currentEuler.z);
        }

        private int GetTopFaceValue()
        {
            var upDirection = -Vector3.up;
            var maxDot = -1f;
            var topFaceIndex = 0;
            
            for (var i = 0; i < faceDirections.Length; i++)
            {
                // Transform face direction to world space
                var worldFaceDir = transform.TransformDirection(faceDirections[i]);
                var dot = Vector3.Dot(worldFaceDir, upDirection);
                
                if (dot > maxDot)
                {
                    maxDot = dot;
                    topFaceIndex = i;
                }
            }

            return faceValues[topFaceIndex];
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            if (_diceState == DiceState.Rolling)
            {
                bounceFeedback?.PlayFeedbacks(collision.contacts[0].point);
            }
        }

        private void SetDiceFaces()
        {
            for (var i = 0; i < diceFaceQuads.Length; i++)
            {
                var face = diceFaceQuads[i];
                var orgMat = face.GetComponent<MeshRenderer>().material;

                orgMat.SetTexture("_BaseMap", diceFaces[i].sprite.texture);
            }
        }

        public void SetEntities(List<Entity> entities)
        {
            diceFaces = entities.ToArray();
            SetDiceFaces();
        }
    }
}

public enum DiceState
{
    Idle,
    Loaded,
    Rolling,
    Set
}