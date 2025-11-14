using System;
using Game.Scripts.Combat;
using Game.Scripts.Grid_System;
using Game.Scripts.NPC_Behaviors.Combat_Components;
using State_Machine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.NPC_Behaviors.Common
{
    public class AttackExecutor : MonoBehaviour
    {
        private Core self;
        public LayerMask targetLayer;
        public float damage = 10f;

        [Header("Combat")]
        public AttackPattern attackPattern;
        public AttackStrategy attackStrategy;
        public Transform spawnPosition;

        void Awake()
        {
            self = GetComponent<Core>();
        }
    
        public void ExecuteAttack()
        {
            if (attackPattern == null) return;
        
            attackStrategy.Execute(this, self, attackPattern);
        }

        private void Update()
        {
            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                ExecuteAttack();
            }
        }
    }
}