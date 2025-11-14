using System;
using Game.Scripts.Grid_System;
using Game.Scripts.NPC_Behaviors.Common;
using State_Machine;
using State_Machine.NPC.States;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Scripts.NPC_Behaviors
{
    public class TorchEnemy : Core
    {
        public Navigate navigateState;
        public CombatState combatState;
        public Death deathState;

        private Vector2 targetPos;

        private void Start()
        {
            SetupInstances();

            int y;
            var grid = GridTest.Instance.grid;
            
            grid.GetXZ(transform.position, out _, out y);
            
            targetPos = grid.GetWorldPosition(0, y);
            
            navigateState.SetDestination(targetPos);
            Set(navigateState);

            vision.EnemiesDetected += EnemyDetected;
            vision.EnemiesLost += EnemyLost;
            health.onDeath += OnDeath;
        }
        private void OnDeath(Health obj)
        {
            health.onDeath -= OnDeath;
            vision.EnemiesDetected -= EnemyDetected;
            vision.EnemiesLost -= EnemyLost;
            
            Set(deathState);
        }
        
        private void EnemyLost()
        {
            Set(navigateState);
        }

        private void EnemyDetected()
        {
            Set(combatState, true);
        }

        private void Update()
        {
            if (!state) return;
            if (state.isComplete)
            {
                
            }

            state?.DoBranch();
        }

        private void FixedUpdate()
        {
            state?.FixedDoBranch();
        }
    }
}