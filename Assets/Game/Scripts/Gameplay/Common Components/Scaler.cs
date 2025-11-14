using System.Collections;
using UnityEngine;

namespace Game.Scripts.Gameplay.Common_Components
{
    public class Scaler : MonoBehaviour
    {
        [SerializeField] private AnimationCurve scaleCurve;

        private IEnumerator ChangeScale(Vector2 targetScale)
        {
            var originalScale = transform.localScale;
            var duration = .25f;
            var elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                var t = elapsedTime / duration;
                var curveVal = scaleCurve.Evaluate(t);

                transform.localScale = Vector2.Lerp(originalScale, targetScale, curveVal);
                
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        public void Scale(Vector2 targetScale)
        {
            StartCoroutine(ChangeScale(targetScale));
        }
    }
}