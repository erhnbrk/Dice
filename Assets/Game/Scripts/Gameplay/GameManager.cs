using System;
using Game.Scripts.Gameplay.Minimap;
using TeamCrackin.Utils;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.Scripts.Gameplay
{
    public class GameManager : Singleton<GameManager>
    {
        [Header("Cameras")] 
        [SerializeField] private CinemachineCamera minimapCamera;
        [SerializeField] private CinemachineCamera combatCamera;
        [SerializeField] private CinemachineCamera shopCamera;
        [Header("Environments")]
        [SerializeField] private GameObject combat;
        [SerializeField] private GameObject shop;
        public CinemachineCamera MinimapCamera => minimapCamera;
        public CinemachineCamera CombatCamera => combatCamera;
        
        public static GameState GameState;

        private void Start()
        {
            SetGameState(GameState.Map);
        }

        public void SetGameState(GameState gameState)
        {
            GameState = gameState;
            SetCameraOrder();
            SetEnvironment();
            EventBus.Publish(new GameStateChangedEvent(gameState));
        }

        private void SetCameraOrder()
        {
            combatCamera.Priority = 0;
            minimapCamera.Priority = 0;
            shopCamera.Priority = 0;
            switch (GameState)
            {
                case GameState.Combat:
                    combatCamera.Priority = 1;
                    break;
                case GameState.Map:
                    minimapCamera.Priority = 1;
                    break;
                case GameState.Shop:
                    shopCamera.Priority = 1;
                    break;
            }
        }
        
        private void SetEnvironment()
        {
            switch (GameState)
            {
                case GameState.Combat:
                    combat.SetActive(true);
                    shop.SetActive(false);
                    break;
                case GameState.Map:
                    break;
                case GameState.Shop:
                    shop.SetActive(true);
                    combat.SetActive(false);
                    break;
            }
        }

        public void EnterNewLocation()
        {
            var currentLocation = MinimapManager.Instance.GetCurrentLocation();
            
            if(currentLocation.locationType == LocationType.Enemy)
                SetGameState(GameState.Combat);
            if(currentLocation.locationType == LocationType.Shop)
                SetGameState(GameState.Shop);
        }
    }
}

public enum GameState
{
    Combat,
    Map,
    Shop
}