using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace DistortionProtocol
{
    public class PropsSpawner : MonoBehaviour
    {
        [Header("Prop Sprites")]
        public Sprite[] stoneSprites;
        public Sprite[] pillarSprites;
        public Sprite[] chestSprites;
        public Sprite[] lanternSprites;
        public Sprite[] graveSprites;
        public Sprite[] statueSprites;
        public Sprite[] crateSprites;
        public Sprite[] potSprites;
        public Sprite[] altarSprites;

        [Header("Spawn Settings")]
        [SerializeField] private float spawnDensity = 0.004f;
        [SerializeField] private int maxPropsPerChunk = 5;
        [SerializeField] private float noSpawnRadius = 20f;
        [SerializeField] private float coreExclusionRadius = 25f;

        private Vector3 corePosition;
        private bool hasCorePosition;
        private Sprite[][] allPropSets;

        private void Awake()
        {
            LoadDefaultSprites();
        }

        private void LoadDefaultSprites()
        {
            if (stoneSprites == null || stoneSprites.Length == 0)
                stoneSprites = new[] { CreateSimpleSprite(new Color(0.5f, 0.48f, 0.42f), 12, "Stone") };
            if (pillarSprites == null || pillarSprites.Length == 0)
                pillarSprites = new[] { CreateSimpleSprite(new Color(0.45f, 0.4f, 0.35f), 14, "Pillar") };
            if (chestSprites == null || chestSprites.Length == 0)
                chestSprites = new[] { CreateSimpleSprite(new Color(0.6f, 0.4f, 0.2f), 10, "Chest") };
            if (lanternSprites == null || lanternSprites.Length == 0)
                lanternSprites = new[] { CreateSimpleSprite(new Color(0.7f, 0.6f, 0.3f), 8, "Lantern") };
            if (graveSprites == null || graveSprites.Length == 0)
                graveSprites = new[] { CreateSimpleSprite(new Color(0.35f, 0.35f, 0.35f), 10, "Grave") };
            if (statueSprites == null || statueSprites.Length == 0)
                statueSprites = new[] { CreateSimpleSprite(new Color(0.4f, 0.5f, 0.4f), 16, "Statue") };
            if (crateSprites == null || crateSprites.Length == 0)
                crateSprites = new[] { CreateSimpleSprite(new Color(0.5f, 0.35f, 0.2f), 10, "Crate") };
            if (potSprites == null || potSprites.Length == 0)
                potSprites = new[] { CreateSimpleSprite(new Color(0.55f, 0.3f, 0.2f), 8, "Pot") };
            if (altarSprites == null || altarSprites.Length == 0)
                altarSprites = new[] { CreateSimpleSprite(new Color(0.3f, 0.4f, 0.5f), 16, "Altar") };

            allPropSets = new[] {
                stoneSprites, pillarSprites, chestSprites, lanternSprites,
                graveSprites, statueSprites, crateSprites, potSprites, altarSprites
            };
        }

        private static Sprite CreateSimpleSprite(Color color, int size, string name)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
            float half = size * 0.5f;
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                {
                    float dx = Mathf.Abs(x - half);
                    float dy = Mathf.Abs(y - half);
                    float noise = Mathf.PerlinNoise(x * 0.3f, y * 0.3f) * 0.1f;
                    Color c = new Color(
                        Mathf.Clamp01(color.r + noise),
                        Mathf.Clamp01(color.g + noise),
                        Mathf.Clamp01(color.b + noise),
                        (dx + dy) < half * 1.2f ? 1f : 0f
                    );
                    tex.SetPixel(x, y, c);
                }
            tex.Apply();
            Sprite s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            s.name = name;
            return s;
        }

        public void SetCorePosition(Vector3 pos) { corePosition = pos; hasCorePosition = true; }

        public void SpawnPropsForChunk(Vector2Int chunkCoord, int chunkSize, int seed, Transform parent)
        {
            if (allPropSets == null || allPropSets.Length == 0) return;

            Random.InitState(seed + chunkCoord.x * 777 + chunkCoord.y * 333);

            int offsetX = chunkCoord.x * chunkSize;
            int offsetY = chunkCoord.y * chunkSize;
            int count = Mathf.CeilToInt(chunkSize * chunkSize * spawnDensity);
            count = Mathf.Min(count, maxPropsPerChunk);

            for (int i = 0; i < count; i++)
            {
                float x = offsetX + Random.Range(1f, chunkSize - 1f);
                float y = offsetY + Random.Range(1f, chunkSize - 1f);
                Vector3 pos = new Vector3(x, y, 0f);

                if (hasCorePosition && Vector3.Distance(pos, corePosition) < coreExclusionRadius) continue;
                if (pos.magnitude < noSpawnRadius) continue;

                int setIndex = Random.Range(0, allPropSets.Length);
                Sprite[] set = allPropSets[setIndex];
                if (set == null || set.Length == 0) continue;

                Sprite sprite = set[Random.Range(0, set.Length)];

                GameObject prop = new GameObject($"Prop_{setIndex}_{chunkCoord.x}_{chunkCoord.y}_{i}");
                prop.transform.SetParent(parent);
                prop.transform.position = pos;

                SpriteRenderer sr = prop.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = 3;

                float scale = Random.Range(0.8f, 1.4f);
                prop.transform.localScale = Vector3.one * scale;
                prop.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            }
        }
    }
}
