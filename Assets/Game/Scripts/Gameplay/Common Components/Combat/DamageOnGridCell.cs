using System;
using Game.Scripts.Combat;
using Game.Scripts.NPC_Behaviors.Common;
using MoreMountains.Feedbacks;
using UnityEngine;

public class DamageOnGridCell : MonoBehaviour
{
    [Header("Settings")] 
    [SerializeField] private bool damageOnStart;
    [SerializeField] private float damage;
    
    [Header("Prefabs")]
    [SerializeField] private AttackPattern attackPattern;
    [SerializeField] private MMF_Player effects;

    public Action OnDamageDone;

    public void DamageGridCells()
    {
        var positions = attackPattern.GetWorldPositions(transform.position, 1);

        effects?.PlayFeedbacks();
        for (int i = 0; i < positions.Count; i++)
        {
            var pos = positions[i];

            var colliders = Physics.OverlapBox(pos, Vector3.one * .5f);

            foreach (var col in colliders)
            {
                var healthComponent = col.GetComponent<Health>();

                if (healthComponent == null) continue;

                healthComponent.TakeDamage(damage);
            }
        }
        
        OnDamageDone?.Invoke();
    }
}
