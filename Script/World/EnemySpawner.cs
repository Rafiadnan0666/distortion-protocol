using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private float spawnDensity = 0.015f;
        [SerializeField] private int maxEnemiesPerChunk = 3;

        [Header("Avoidance")]
        [SerializeField] private float noSpawnRadius = 15f;
        [SerializeField] private float minPlayerSpawnDist = 12f;
        private Vector3 corePosition;
        private bool hasCorePosition;

        [Header("Data")]
        [SerializeField] private EnemyData[] enemyTypes;

        public void SetEnemyTypes(EnemyData[] types) { enemyTypes = types; }
        public void SetCorePosition(Vector3 pos) { corePosition = pos; hasCorePosition = true; }

        public void SpawnEnemiesForChunk(Vector2Int chunkCoord, int chunkSize, int seed, Transform parent)
        {
            if (enemyTypes == null || enemyTypes.Length == 0) return;

            Random.InitState(seed + chunkCoord.x * 1000 + chunkCoord.y);

            int offsetX = chunkCoord.x * chunkSize;
            int offsetY = chunkCoord.y * chunkSize;
            int count = Mathf.CeilToInt(chunkSize * chunkSize * spawnDensity);
            count = Mathf.Min(count, maxEnemiesPerChunk);

            for (int i = 0; i < count; i++)
            {
                float x = offsetX + Random.Range(0.5f, chunkSize - 0.5f);
                float y = offsetY + Random.Range(0.5f, chunkSize - 0.5f);
                Vector3 pos = new Vector3(x, y, 0f);

                if (pos.magnitude < minPlayerSpawnDist) continue;

                if (hasCorePosition && Vector3.Distance(pos, corePosition) < noSpawnRadius) continue;

                float distToCore = hasCorePosition ? Vector3.Distance(pos, corePosition) : 100f;
                float spawnChance = Mathf.Clamp01((distToCore - noSpawnRadius) / 85f);
                if (Random.value > spawnChance) continue;

                EnemyData data = enemyTypes[Random.Range(0, enemyTypes.Length)];
                GameObject enemy = ProceduralCreatureBuilder.BuildEnemy(data, pos, Quaternion.identity);
                enemy.transform.SetParent(parent);

                EnemyWorldController controller = enemy.GetComponent<EnemyWorldController>();
                if (controller == null) controller = enemy.AddComponent<EnemyWorldController>();

                if (data != null && data.isInvisible)
                {
                    InvisibleEnemyController invis = enemy.AddComponent<InvisibleEnemyController>();
                    controller.IsInvisible = true;

                    CircleCollider2D col = enemy.GetComponent<CircleCollider2D>();
                    if (col != null) col.radius = data.invisibleDetectRadius;
                }

                EventBus.RaisePlaySFX(AudioType.Glitch);
            }
        }
    }
}
