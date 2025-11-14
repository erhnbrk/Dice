using System;
using Game.Scripts.Gameplay.Common_Components;
using UnityEngine;

namespace Game.Scripts.Gameplay.Props
{
    public class Bomb : MonoBehaviour
    {
        [SerializeField] private GameObject model;
        private DamageOnGridCell damageOnGridCell;
        private Timer timer;

        private void Awake()
        {
            damageOnGridCell = GetComponent<DamageOnGridCell>();
            timer = GetComponent<Timer>();

            damageOnGridCell.OnDamageDone += OnDamageDone;
        }
        
        private void Start()
        {
            timer.TimeUp.AddListener(damageOnGridCell.DamageGridCells);
        }

        private void OnDamageDone()
        {
            Destroy(model);
            Destroy(gameObject, 2);
            timer.TimeUp.RemoveAllListeners();
        }
    }
}