using System;
using Game.Scripts.Gameplay.Common_Components;
using UnityEngine;

namespace Game.Scripts.Gameplay.Props
{
    public class Healer : MonoBehaviour
    {
        [SerializeField] private GameObject model;
        private HealOnGridCell healOnGridCell;
        private Timer timer;

        private void Awake()
        {
            healOnGridCell = GetComponent<HealOnGridCell>();
            timer = GetComponent<Timer>();
            
            healOnGridCell.OnHealDone += OnHealDone;
        }
        
        private void Start()
        {
            timer.TimeUp.AddListener(healOnGridCell.HealUnitsOnGridCells);
        }
        
        private void OnHealDone()
        {
            Destroy(model);
            Destroy(gameObject, 2);
            timer.TimeUp.RemoveAllListeners();
        }
    }
}