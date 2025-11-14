using UnityEngine;
using TeamCrackin.Utils;
using UnityEngine.Events;

namespace Game.Scripts.Gameplay
{
    public class DicePickupInput3D : Singleton<DicePickupInput3D>
    {
        [Header("Pickup Settings")]
        [SerializeField] private float pickupHeight = 3f; // Y eksende yükseklik
        [SerializeField] private float pickupSpeed = 10f;
        [SerializeField] private float followSpeed = 15f;
        [SerializeField] private LayerMask diceLayer;
        [SerializeField] private float raycastDistance = 100f;
        
        [Header("Drop Settings")]
        [SerializeField] private float velocityMultiplier = 5f;
        [SerializeField] private float torqueMultiplier = 10f;
        [SerializeField] private float minThrowVelocity = 3f;
        
        [Header("Visual Settings")]
        [SerializeField] private bool rotateWhileHeld = true;
        [SerializeField] private float heldRotationSpeed = 50f;
        
        [Header("Events")]
        public UnityEvent<GameObject> OnPickup;
        public UnityEvent<GameObject, Vector3, float, Vector3> OnDrop;
        
        private Camera mainCamera;
        [SerializeField] private GameObject currentDice;
        private Vector3 pickupOffset;
        private Vector3 lastMouseWorldPos;
        private Vector3 currentVelocity;
        private float currentHeight = 0f;
        [SerializeField] private bool isHolding = false;
        private float targetY; // Sabit Y pozisyonu
        
        // For smooth velocity calculation
        private Vector3[] velocityBuffer = new Vector3[5];
        private int velocityBufferIndex = 0;
        
        public bool IsHolding => isHolding;
        public float CurrentHeight => currentHeight;
        
        protected override void Awake()
        {
            base.Awake();
            mainCamera = Camera.main;
        }
        
        private void Update()
        {
            HandleInput();
            
            if (isHolding && currentDice != null)
            {
                UpdateDicePosition();
                UpdateVelocity();
                
                if (rotateWhileHeld)
                {
                    RotateDiceWhileHeld();
                }
            }
        }
        
        private void HandleInput()
        {
            if (Input.GetMouseButtonDown(0) && !isHolding)
            {
                TryPickup();
            }
            else if (Input.GetMouseButtonUp(0) && isHolding)
            {
                DropDice();
            }
        }
        
        private void TryPickup()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, raycastDistance, diceLayer))
            {
                currentDice = hit.collider.gameObject;
                var diceController = currentDice.GetComponent<DiceController3D>();
                if (!diceController)
                {
                    Debug.Log("No Dice Controller Found");
                    return;
                }
                if (diceController.DiceState != DiceState.Idle)
                {
                    Debug.Log("Dice Controller is not Active");
                    return;
                }
                
                isHolding = true;
                currentHeight = 0f;
                
                // Hedef Y yüksekliğini belirle
                targetY = 2;
                
                // Mouse pozisyonunu X-Z düzlemine project et
                Vector3 mouseWorldPos = GetMousePositionOnXZPlane(targetY);
                pickupOffset = currentDice.transform.position - mouseWorldPos;
                pickupOffset.y = 0; // Y offset'i sıfırla
                lastMouseWorldPos = mouseWorldPos;

                diceController.HoldingDice();
                
                // Reset velocity buffer
                for (int i = 0; i < velocityBuffer.Length; i++)
                {
                    velocityBuffer[i] = Vector3.zero;
                }
                velocityBufferIndex = 0;
                
                OnPickup?.Invoke(currentDice);
            }
        }
        
        private Vector3 GetMousePositionOnXZPlane(float yPosition)
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            
            // Y düzleminde bir plane oluştur
            Plane horizontalPlane = new Plane(Vector3.up, new Vector3(0, yPosition, 0));
            
            float distance;
            if (horizontalPlane.Raycast(ray, out distance))
            {
                return ray.GetPoint(distance);
            }
            
            // Fallback: eğer plane ile kesişmezse
            Vector3 screenPos = Input.mousePosition;
            screenPos.z = 10f; // Kameradan uzaklık
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenPos);
            worldPos.y = yPosition;
            return worldPos;
        }
        
        private void UpdateDicePosition()
        {
            // Mouse pozisyonunu X-Z düzleminde al
            Vector3 mouseWorldPos = GetMousePositionOnXZPlane(targetY);
            Vector3 targetPos = mouseWorldPos + pickupOffset;
            
            // Y pozisyonunu koru
            targetPos.y = targetY;
            
            // Smoothly move dice to follow mouse
            Vector3 currentPos = currentDice.transform.position;
            Vector3 newPos = Vector3.Lerp(currentPos, targetPos, Time.deltaTime * followSpeed);
            
            // Y yüksekliğini smooth olarak ayarla
            if (currentHeight < pickupHeight)
            {
                currentHeight = Mathf.Lerp(currentHeight, pickupHeight, Time.deltaTime * pickupSpeed);
                newPos.y = currentDice.transform.position.y + (currentHeight - (currentDice.transform.position.y - targetY + pickupHeight));
            }
            
            currentDice.transform.position = newPos;
        }
        
        private void UpdateVelocity()
        {
            Vector3 mouseWorldPos = GetMousePositionOnXZPlane(targetY);
            Vector3 frameVelocity = (mouseWorldPos - lastMouseWorldPos) / Time.deltaTime;
            frameVelocity.y = 0; // Y velocity'yi sıfırla
            
            // Store in circular buffer for smoothing
            velocityBuffer[velocityBufferIndex] = frameVelocity;
            velocityBufferIndex = (velocityBufferIndex + 1) % velocityBuffer.Length;
            
            // Calculate average velocity
            currentVelocity = Vector3.zero;
            foreach (Vector3 vel in velocityBuffer)
            {
                currentVelocity += vel;
            }
            currentVelocity /= velocityBuffer.Length;
            
            lastMouseWorldPos = mouseWorldPos;
        }
        
        private void RotateDiceWhileHeld()
        {
            // Gentle rotation while held
            currentDice.transform.Rotate(
                heldRotationSpeed * Time.deltaTime * 0.5f,
                heldRotationSpeed * Time.deltaTime,
                heldRotationSpeed * Time.deltaTime * 0.3f
            );
        }
        
        private void DropDice()
        {
            if (!isHolding || currentDice == null) return;
            
            // Calculate throw velocity (X-Z düzleminde)
            Vector3 throwVelocity = currentVelocity * velocityMultiplier;
            
            // Y ekseninde küçük bir düşme hızı ekle
            throwVelocity.y = -2f;
            
            // Ensure minimum velocity
            if (throwVelocity.magnitude < minThrowVelocity)
            {
                throwVelocity = new Vector3(
                    Random.Range(-1f, 1f),
                    0f,
                    Random.Range(-1f, 1f)
                ).normalized * minThrowVelocity;
                throwVelocity.y = -2f;
            }
            
            // Calculate torque based on movement
            Vector3 torque = Vector3.Cross(throwVelocity.normalized, Vector3.up) * torqueMultiplier;
            
            // Add random torque for more chaotic rolling
            torque += new Vector3(
                Random.Range(-5f, 5f),
                Random.Range(-5f, 5f),
                Random.Range(-5f, 5f)
            );
            
            // Re-enable physics
            var body = currentDice.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.isKinematic = false;
            }
            
            // Invoke drop event
            OnDrop?.Invoke(currentDice, throwVelocity, currentHeight, torque);
            currentDice.GetComponent<DiceController3D>().ShootDice(throwVelocity, torque);
            
            // Cleanup
            isHolding = false;
            currentDice = null;
            currentHeight = 0f;
            currentVelocity = Vector3.zero;
        }
        
        private void OnDrawGizmosSelected()
        {
            if (isHolding && currentDice != null)
            {
                // Draw velocity vector
                Gizmos.color = Color.yellow;
                Gizmos.DrawRay(currentDice.transform.position, currentVelocity);
                
                // Draw height indicator
                Gizmos.color = Color.green;
                Vector3 groundPos = currentDice.transform.position;
                groundPos.y -= currentHeight;
                Gizmos.DrawLine(currentDice.transform.position, groundPos);
                
                // Draw movement plane (X-Z)
                Gizmos.color = new Color(0, 1, 0, 0.2f);
                Vector3 planeCenter = currentDice.transform.position;
                Gizmos.DrawCube(planeCenter, new Vector3(10, 0.1f, 10));
            }
        }
    }
}