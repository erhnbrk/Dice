using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Data;
using TeamCrackin.Utils;
using Game.Scripts.Grid_System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.Gameplay
{
    public class EnemySpawner : Singleton<EnemySpawner>
    {
        [SerializeField] private List<GameObject> enemiesSpawned = new();
        private Vector2 spawnTimeRange;
        private Grid<int> grid;
        private WaveData currentWaveData;

        private float time;
        private float spawnTime;

        private bool allWaveEnemiesSpawned = false;

        private void Start()
        {
            spawnTime = 3;
            grid = GridTest.Instance.grid;
        }

        public GameObject SpawnEnemy(Entity enemyEntity)
        {
            var y = Random.Range(0, grid.Height - 1);
            var x = GridTest.Instance.grid.Width - 1;
            
            spawnTime = Random.Range(spawnTimeRange.x, spawnTimeRange.y);

            var worldPos = grid.GetWorldPositionCenter(x, y);
            //worldPos.x += 2;
            worldPos.y = 0;
            
            var enemySpawned = Instantiate(enemyEntity.prefab, worldPos, Quaternion.Euler(0,-90,0));

            StartCoroutine(ScaleEnemy(enemySpawned.transform, enemySpawned.transform.localScale));
            enemiesSpawned.Add(enemySpawned);

            return enemySpawned;
        }

        [SerializeField] private AnimationCurve scaleCurve;
        public IEnumerator ScaleEnemy(Transform enemyTransform, Vector3 targetScale)
        {
            var duration = .2f;
            var timeElapsed = 0f;
            var startScale = Vector3.zero;
            
            while (timeElapsed < duration)
            {
                var t = timeElapsed / duration;
                var curveVal = scaleCurve.Evaluate(t);
                enemyTransform.localScale = Vector3.Lerp(startScale, targetScale, curveVal);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
        }
    }
}