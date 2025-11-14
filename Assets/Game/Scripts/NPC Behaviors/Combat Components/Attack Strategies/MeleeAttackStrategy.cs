using Game.Scripts.Combat;
using Game.Scripts.Grid_System;
using Game.Scripts.NPC_Behaviors.Common;
using State_Machine;
using UnityEngine;

namespace Game.Scripts.NPC_Behaviors.Combat_Components
{
    [CreateAssetMenu(fileName = "Melee Attack Strategy", menuName= "Team Crackin'/Combat/Attack Strategies/Melee Attack")]
    public class MeleeAttackStrategy : AttackStrategy
    {
        public override void Execute(AttackExecutor executor, Core attacker, AttackPattern pattern)
        {
            var grid = GridTest.Instance.grid;
            var worldPositions = pattern.GetWorldPositions(attacker.transform.position, attacker.FacingDirection);

            foreach (var worldPosition in worldPositions)
            {
                grid.GetXZ(worldPosition, out int myX, out int myZ);
                Vector3 checkWorldPos = grid.GetWorldPositionCenter(myX, myZ);
            
                // Cell boyutuna göre OverlapBox at
                Vector3 halfSize = new Vector3(grid.CellSize / 2f, 1f, grid.CellSize / 2f);
                var colliders = Physics.OverlapBox(checkWorldPos, halfSize, Quaternion.identity, executor.targetLayer);

                foreach (var possibleTarget in colliders)
                {
                    var healthComponent = possibleTarget.GetComponent<Health>();

                    if (healthComponent == null) return;
                    
                    healthComponent.TakeDamage(executor.damage);
                }
            }
        }
    }
}