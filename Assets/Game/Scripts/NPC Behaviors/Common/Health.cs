using System;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace Game.Scripts.NPC_Behaviors.Common
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHealth;
        [SerializeField] private float currentHealth;

        public Action<Health, float, float> onHealthChanged;
        public Action<Health> onDeath;

        [SerializeField] private MMF_Player deathFeedback;
        [SerializeField] private MMF_Player hurtFeedback;
        public bool IsDead => currentHealth == 0;


        private void Start()
        {
            currentHealth = maxHealth;
        }

        public void AddHealth(float val)
        {
            currentHealth += val;
        }

        public void TakeDamage(float val)
        {
            currentHealth = Mathf.Clamp(currentHealth - val, 0, maxHealth);
            onHealthChanged?.Invoke(this, currentHealth, maxHealth);
            if (currentHealth == 0)
            {
                deathFeedback?.PlayFeedbacks();
                onDeath?.Invoke(this);
            }
            else
            {
                hurtFeedback?.PlayFeedbacks();
            }
        }
    }
}