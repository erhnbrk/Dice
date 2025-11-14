using System;
using UnityEngine;

namespace Game.Scripts.Gameplay.Dice
{
    public class DiceUnit : MonoBehaviour
    {
        public Action OnUnitRemoved;

        private void OnDestroy()
        {
            OnUnitRemoved?.Invoke();
        }
    }
}