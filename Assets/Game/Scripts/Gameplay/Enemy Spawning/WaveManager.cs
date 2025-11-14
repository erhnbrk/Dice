using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Data;
using Game.Scripts.NPC_Behaviors.Common;
using Game.Scripts.UI.In_Game;
using TeamCrackin.Utils;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Game.Scripts.Gameplay
{
    public class WaveManager : Singleton<WaveManager>
    {
        [SerializeField] private List<WaveData> waveData;
        [SerializeField] private bool isWaveActive;
        private WaveData currentWaveData;
        private int currentWave = 1;
        public int CurrentWave => currentWave;
        private int currentEnemyAmount;
        private int targetEnemyAmount;

        private EnemySpawner enemySpawner;

        private float spawnTime;
        private List<Entity> enemyUnitsToSpawnThisWave = new();
        private List<GameObject> instantiatedEnemyUnits = new();

        private void Start()
        {
            isWaveActive = false;
            enemySpawner = EnemySpawner.Instance;
        }
        
        private void OnEnable()
        {
            EventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
        }

        private void OnGameStateChanged(GameStateChangedEvent obj)
        {
            switch (obj.gameState)
            {
                case GameState.Combat:
                    spawnTime = 5 + Time.time;
                    StartWave(currentWave);
                    break;
                case GameState.Map:
                    isWaveActive = false;
                    currentEnemyAmount = 0;
                    enemyUnitsToSpawnThisWave.Clear();
                    instantiatedEnemyUnits.Clear();
                    break;
            }
        }

        private void Update()
        {
            if (!isWaveActive) return;
            if (enemyUnitsToSpawnThisWave.Count == 0) return;

            if (spawnTime < Time.time)
            {
                // Get next enemy
                var enemyUnit = enemyUnitsToSpawnThisWave[0];
                enemyUnitsToSpawnThisWave.RemoveAt(0);
                // Spawn Enemy
                var enemyObj = enemySpawner.SpawnEnemy(enemyUnit);
                instantiatedEnemyUnits.Add(enemyObj);
                enemyObj.GetComponent<Health>().onDeath += EnemyKilled;
                // Add random time to spawn time
                spawnTime = Time.time +
                            Random.Range(currentWaveData.enemySpawnRange.x, currentWaveData.enemySpawnRange.y);
                currentEnemyAmount++;
            }
            else if(spawnTime > Time.time)
            {
                spawnTime -= Time.deltaTime;
            }
            
        }
        
        private void StartNextWave()
        {
            if(currentWave + 1 > waveData.Count)
            {
                Debug.Log("All waves completed!");
                EventBus.Publish(new AllWavesCompletedEvent());
                StartCoroutine(AllWavesCompleted());
                return;
            }
            StartWave(currentWave + 1);
        }

        private IEnumerator AllWavesCompleted()
        {
            yield return new WaitForSeconds(2);
            
            GameManager.Instance.SetGameState(GameState.Map);
        }

        private void StartWave(int index)
        {
            if (index <= 0 || index > waveData.Count)
            {
                Debug.Log($"There is no wave as {index}th wave");
                return;
            }
            
            currentWave = index;
            currentWaveData = waveData[currentWave - 1];

            FillEnemies();
            isWaveActive = true;
            
            EventBus.Publish(new WaveStartedEvent(currentWave));

            UIManager.Instance.ShowPopup<WaveStartingPopup>("WaveStartingPopup");
        }

        private void FillEnemies()
        {
            foreach (var waveEnemyData in currentWaveData.waveEnemyData)
            {
                for (int i = 0; i < waveEnemyData.amount; i++)
                {
                    enemyUnitsToSpawnThisWave.Add(waveEnemyData.entity);
                }
            }                
        }
        
        private void EnemiesCleared()
        {
            isWaveActive = false;
            currentEnemyAmount = 0;
            enemyUnitsToSpawnThisWave.Clear();
            EventBus.Publish(new WaveCompletedEvent(currentWave));
            StartNextWave();
        }

        private void EnemyKilled(Health health)
        {
            instantiatedEnemyUnits.Remove(health.gameObject);
            health.onDeath -= EnemyKilled;
            
            if(instantiatedEnemyUnits.Count == 0) EnemiesCleared();
        }

        
        public WaveData GetCurrentWaveData() => currentWaveData;

    }
    
    [Serializable]
    public class WaveData
    {
        public List<WaveEnemyData> waveEnemyData;
        public Vector2 enemySpawnRange;
    }
    
    [Serializable]
    public class WaveEnemyData
    {
        [FormerlySerializedAs("unit")] public Entity entity;
        public int amount;
    }
}