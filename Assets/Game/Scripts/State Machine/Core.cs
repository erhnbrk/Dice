using System;
using System.Collections;
using Game.Scripts.Combat;
using Game.Scripts.NPC_Behaviors.Combat_Components;
using Game.Scripts.NPC_Behaviors.Common;
using UnityEngine;

namespace State_Machine
{
    public abstract class Core : MonoBehaviour
    {
        public Rigidbody body;
        public Animator animator;
        private StateMachine machine;
        protected BaseState state => machine.state;

        private int _facingDirection = 1;
        public int FacingDirection => _facingDirection;

        protected Health health;
        public AttackExecutor attackExecutor;
        protected Vision vision;

        protected virtual void Awake()
        {
            health = GetComponent<Health>();
            attackExecutor = GetComponent<AttackExecutor>();
            vision = GetComponent<Vision>();
        }

        protected void SetupInstances()
        {
            machine = new StateMachine();
            
            BaseState[] allChildStates = GetComponentsInChildren<BaseState>();

            foreach (var state in allChildStates)
            {
                state.SetCore(this);
            }
        }

        protected void Set(BaseState newState, bool forceReset = false)
        {
            if (machine == null)
            {
                Debug.LogError("StateMachine is not initialized. Call SetupInstances() first.");
                return;
            }

            machine.Set(newState, forceReset);
        }

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying || state == null) return;
            var states = machine.GetActiveStateBranch();
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2, string.Join(" > ", states));
#endif
        }
        
        public void FaceDirection(Vector3 direction)
        {
            
            switch (direction.x)
            {
                case < 0:
                {
                    if(_facingDirection == 1)
                    {
                        StopAllCoroutines();
                        _facingDirection = -1;
                        StartCoroutine(Rotate());
                    }
                    break;
                }
                case > 0:
                {
                    if(_facingDirection == -1)
                    {
                        StopAllCoroutines();
                        _facingDirection = 1;
                        StartCoroutine(Rotate());
                    }
                    break;
                }
            }
        }

        private IEnumerator Rotate()
        {
            var originalRotation = transform.rotation;
            var targetRotation = Quaternion.Euler(0, _facingDirection == -1 ? -90 : 90, 0);
            var duration = 0.25f;
            var elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                transform.rotation = Quaternion.Lerp(originalRotation, targetRotation, elapsedTime / duration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        public Health GetHealthComponent() => health;
    }
}