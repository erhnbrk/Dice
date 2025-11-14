using System;
using Game.Scripts.Gameplay;
using TMPro;
using UnityEngine;

namespace Game.Scripts.UI.In_Game
{
    public class WaveStartingPopup : Popup
    {
        [SerializeField] private TextMeshProUGUI waveText;

        public override void Show(float fadeDuration = 0.3f)
        {
            var currentWave = WaveManager.Instance.CurrentWave;
            waveText.text = $"Wave - {currentWave}";
            base.Show(fadeDuration);
        }
    }
}