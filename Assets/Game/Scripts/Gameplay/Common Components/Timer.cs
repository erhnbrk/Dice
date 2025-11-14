using System;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.Gameplay.Common_Components
{
    public class Timer : MonoBehaviour
    {
        public float duration;
        public UnityEvent TimeUp;
        private bool timeIsUp;

        private void Update()
        {
            if (timeIsUp) return;
            
            if (duration > 0)
            {
                duration -= Time.deltaTime;
            }
            else if(duration <= 0)
            {
                TimeUp?.Invoke();
                Debug.Log("duration <= 0");
                timeIsUp = true;
            }
        }

        public void SetTimer(float newTime)
        {
            Debug.Log("Set Timer");
            duration = newTime;
            timeIsUp = false;
            
            Debug.Log($"timeIsUp {timeIsUp}");
            Debug.Log($"duration {duration}");
        }
    }
}