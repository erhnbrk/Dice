using System;
using UnityEngine;

namespace Game.Scripts.Gameplay.Common_Components
{
    public class AutoBounce : MonoBehaviour
    {
        [SerializeField] private float speed;
        [SerializeField] private float maxHeight;
    
        private Vector3 startPosition;
    
        private void Start()
        {
            startPosition = transform.localPosition;
        }
    
        private void Update()
        {
            var sin = Mathf.Sin(Time.time * speed);
            transform.localPosition = startPosition + Vector3.up * sin * maxHeight;
        }
    }
}