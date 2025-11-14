using UnityEngine;
using System.Collections.Generic;
using Game.Scripts.Combat;
using Game.Scripts.NPC_Behaviors.Common;
using State_Machine;

namespace Game.Scripts.NPC_Behaviors.Combat_Components
{
    [CreateAssetMenu(fileName = "Ranged Attack Strategy", menuName = "Team Crackin'/Combat/Attack Strategies/Ranged Attack")]
    public class RangedAttackStrategy : AttackStrategy
    {
        [Header("Ranged Settings")]
        public GameObject projectilePrefab;
        
        [Header("Projectile Behavior")]
        public ProjectileMovementType movementType; // Düz mü, Ark mı?
        public float projectileSpeed = 20f;
        
        public float arcHeight = 3f;
        public override void Execute(AttackExecutor executor, Core attacker, AttackPattern pattern)
        {
            if (projectilePrefab == null || pattern == null)
            {
                Debug.LogError("Projectile Prefab or Attack Pattern is not set in " + name);
                return;
            }
            int facingDirection = 1; 
            
            List<Vector3> targetPositions = pattern.GetWorldPositions(attacker.transform.position, facingDirection);

            foreach (var pos in targetPositions)
            {
                Vector3 spawnPosition = executor.spawnPosition.position;

                // Mermi prefab'ını oluştur
                GameObject projectileGO = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
                Projectile projectile = projectileGO.GetComponent<Projectile>();

                if (projectile != null)
                {
                    projectile.Init(projectileSpeed, movementType, pos, damage, arcHeight);
                    projectile.speed = this.projectileSpeed;
                    projectile.movementType = this.movementType;
                    projectile.targetPosition = pos;
                }
            }
        }
    }
}