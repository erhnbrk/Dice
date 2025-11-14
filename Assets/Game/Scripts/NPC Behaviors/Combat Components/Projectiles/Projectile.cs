using Game.Scripts.Gameplay.Common_Components;
using UnityEngine;

namespace Game.Scripts.Combat
{
    public enum ProjectileMovementType
    {
        Straight,
        Arc
    }
    
    public class Projectile : MonoBehaviour
    {
        public float speed;
        public float arcHeight = 3f;
        public ProjectileMovementType movementType;
        public Vector3 targetPosition;
        
        public float waveFrequency = 1f;
        public float waveAmplitude = 1f;

        private Vector3 _startPosition;
        private float _journeyDistance;
        private float _startTime;
        private Vector3 _direction;

        void Start()
        {
            _startPosition = transform.position;
            _journeyDistance = Vector3.Distance(_startPosition, targetPosition);
            _startTime = Time.time;
            _direction = (targetPosition - _startPosition).normalized;
            
            // Merminin ana hedefe doğru bakmasını sağlayalım
            if (_direction != Vector3.zero)
            {
            }
        }

        void Update()
        {
            MoveProjectile();
        }

        private void MoveProjectile()
        {
            if (_journeyDistance <= 0) return;

            float distCovered = (Time.time - _startTime) * speed;
            float fractionOfJourney = distCovered / _journeyDistance;

            // Ana eksen boyunca pozisyonu hesapla (düz veya ark)
            Vector3 basePosition;
            switch (movementType)
            {
                case ProjectileMovementType.Arc:
                    basePosition = Vector3.Lerp(_startPosition, targetPosition, fractionOfJourney);
                    float arc = arcHeight * Mathf.Sin(fractionOfJourney * Mathf.PI);
                    basePosition.y += arc;
                    break;
                default: // Straight
                    basePosition = Vector3.Lerp(_startPosition, targetPosition, fractionOfJourney);
                    break;
            }
            
            Vector3 waveDirection = transform.right; 
            float waveOffset = 0f;

            float timeElapsed = Time.time - _startTime;

            waveOffset = waveAmplitude * Mathf.Sin(timeElapsed * waveFrequency * 2 * Mathf.PI);
            
            basePosition += waveDirection * waveOffset;

            transform.position = basePosition;
            transform.LookAt(basePosition);
            
            if(fractionOfJourney >= .99f) Destroy(gameObject);
        }

        public void Init(float projectileSpeed, ProjectileMovementType projectileMovementType, Vector3 pos, float damage, float arcHeight)
        {
            GetComponentInChildren<DamageOnTouch>().SetDamage(damage);
            targetPosition = pos;
            targetPosition.y = .5f;
            speed = projectileSpeed;
            movementType = projectileMovementType;
            
            if (movementType == ProjectileMovementType.Arc)
            {
                this.arcHeight = arcHeight;
            }
        }
    }
}