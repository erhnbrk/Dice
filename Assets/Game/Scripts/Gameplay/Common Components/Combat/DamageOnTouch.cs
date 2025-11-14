using Game.Scripts.NPC_Behaviors.Common;
using UnityEngine;

namespace Game.Scripts.Gameplay.Common_Components
{
    public class DamageOnTouch : MonoBehaviour
    {
        [SerializeField] private float damageAmount = 10f;
        [SerializeField] private LayerMask damageableLayer;
        private void OnTriggerEnter(Collider other)
        {
            if (((1 << other.gameObject.layer) & damageableLayer) != 0)
            {
                var health = other.GetComponent<Health>();
                if (health != null)
                {
                    health.TakeDamage(damageAmount);
                }
            }
        }
        
        private void OnCollisionEnter(Collision other)
        {
            if (((1 << other.gameObject.layer) & damageableLayer) != 0)
            {
                var health = other.gameObject.GetComponent<Health>();
                if (health != null)
                {
                    health.TakeDamage(damageAmount);
                }
            }
        }

        public void SetDamage(float damage)
        {
            damageAmount = damage;
        }
    }
}