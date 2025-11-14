using System;
using System.Collections.Generic;
using Game.Scripts.Combat;
using Game.Scripts.Grid_System;
using Game.Scripts.NPC_Behaviors.Combat_Components;
using State_Machine;
using UnityEngine;

namespace Game.Scripts.NPC_Behaviors.Common
{
    public class Vision : MonoBehaviour
    {
        private Core self;
        public LayerMask targetLayer;
        
        public Action EnemiesDetected;
        public Action EnemiesLost;

        public List<Core> enemiesInRange = new();
        
        private bool hasEnemiesInRange = false;

        public AttackPattern visionPattern;

        private void Awake()
        {
            self = GetComponent<Core>();
        }

        void FixedUpdate()
        {
            if (visionPattern == null) return;
            
            var grid = GridTest.Instance.grid;
            grid.GetXZ(transform.position, out int myX, out int myZ);
            
            bool foundAnyEnemy = false;
            
            foreach (var cell in visionPattern.cells)
            {
                int offsetX = cell.x - visionPattern.CenterX;
                int offsetZ = cell.z - visionPattern.CenterZ;
                
                if (self.FacingDirection == -1)
                {
                    offsetX = -offsetX;
                }
                
                Vector3 checkWorldPos = grid.GetWorldPositionCenter(myX + offsetX, myZ + offsetZ);
                
                Vector3 halfSize = new Vector3(grid.CellSize / 2f, 1f, grid.CellSize / 2f);
                var colliders = Physics.OverlapBox(checkWorldPos, halfSize, Quaternion.identity, targetLayer);
                
                foreach (var col in colliders)
                {
                    var target = col.GetComponent<Core>();
                    if (target != null && target != self && !target.GetHealthComponent().IsDead)
                    {
                        foundAnyEnemy = true;
                        if(!enemiesInRange.Contains(target))
                            enemiesInRange.Add(target);
                    }
                }
            }
            
            if (foundAnyEnemy && !hasEnemiesInRange)
            {
                hasEnemiesInRange = true;
                EnemiesDetected?.Invoke();
            }
            else if (!foundAnyEnemy && hasEnemiesInRange)
            {
                hasEnemiesInRange = false;
                enemiesInRange.Clear();
                EnemiesLost?.Invoke();
            }
        }
        
        private void OnDrawGizmosSelected()
        {
            if (self == null || visionPattern == null) return;
    
            var grid = GridTest.Instance.grid;
            grid.GetXZ(transform.position, out int myX, out int myZ);
    
            foreach (var cell in visionPattern.cells)
            {
                int offsetX = cell.x - visionPattern.CenterX;
                int offsetZ = cell.z - visionPattern.CenterZ;
        
                if (self.FacingDirection == -1)
                {
                    offsetX = -offsetX;
                }
        
                Vector3 checkWorldPos = grid.GetWorldPositionCenter(myX + offsetX, myZ + offsetZ);
                Vector3 size = new Vector3(grid.CellSize, 2f, grid.CellSize);
        
                Gizmos.color = hasEnemiesInRange ? Color.red : Color.green;
                Gizmos.DrawWireCube(checkWorldPos, size);
            }
        }

        public Core GetClosestEnemy()
        {
            float minDistance = float.PositiveInfinity;
            Core closestEnemy = null;

            foreach (var possibleEnemy in enemiesInRange)
            {
                var distance = Vector3.Distance(possibleEnemy.transform.position, transform.position);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestEnemy = possibleEnemy;
                }
            }
            
            return closestEnemy;
        }
    }
}