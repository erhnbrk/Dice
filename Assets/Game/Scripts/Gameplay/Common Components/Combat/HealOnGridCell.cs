using System;
using Game.Scripts.Combat;
using Game.Scripts.NPC_Behaviors;
using Game.Scripts.NPC_Behaviors.Common;
using MoreMountains.Feedbacks;
using State_Machine;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Scripts.Gameplay.Common_Components
{
    public class HealOnGridCell : MonoBehaviour
    {
        [Header("Settings")] 
        [SerializeField] private bool healOnStart;
        [SerializeField] private float healAmount;
    
        [Header("Prefabs")]
        [SerializeField] private AttackPattern attackPattern;
        [SerializeField] private MMF_Player effects;

        
        public Action OnHealDone;

        public void HealUnitsOnGridCells()
        {
            var positions = attackPattern.GetWorldPositions(transform.position, 1);

            
            for (int i = 0; i < positions.Count; i++)
            {
                var pos = positions[i];
                effects?.PlayFeedbacks(pos);

                var colliders = Physics.OverlapBox(pos, Vector3.one * .5f);

                foreach (var col in colliders)
                {
                    var healthComponent = col.GetComponent<Health>();
                    var coreComponent = col.GetComponent<Core>();

                    if (coreComponent == null) continue;
                    if (coreComponent.GetType() == typeof(TorchEnemy)) continue;
                    if (healthComponent == null) continue;

                    healthComponent.AddHealth(healAmount);
                }
            }
            OnHealDone?.Invoke();
        }
    }
}