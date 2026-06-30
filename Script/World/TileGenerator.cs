using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public class TileGenerator : MonoBehaviour
    {
        [Header("Tilemap")]
        [SerializeField] private Tilemap groundTilemap;

        [Header("Tile Sets (assign Cainos tiles here)")]
        [SerializeField] private TileBase[] grassTiles;
        [SerializeField] private TileBase[] stoneTiles;
        [SerializeField] private TileBase[] corruptedTiles;
        [SerializeField] private TileBase[] edgeTiles;
        [SerializeField] private TileBase[] deepTiles;

        [Header("Noise")]
        [SerializeField] private float noiseScale = 0.08f;
        [SerializeField] private float corruptionThreshold = 0.55f;
        [SerializeField] private int octaves = 3;
        [SerializeField] private float lacunarity = 2f;
        [SerializeField] private float persistence = 0.5f;

        [Header("Biomes")]
        [SerializeField] private int biomeCount = 6;
        [SerializeField] private float biomeBlend = 0.15f;

        private TileBase[][] biomeSets;

        private void Awake()
        {
            EnsurePlaceholderTiles();
        }

        private void EnsurePlaceholderTiles()
        {
            if (grassTiles == null || grassTiles.Length == 0)
                grassTiles = new TileBase[] { CreateColoredTile(new Color(0.25f, 0.28f, 0.22f), "GrassTile") };
            if (stoneTiles == null || stoneTiles.Length == 0)
                stoneTiles = new TileBase[] { CreateColoredTile(new Color(0.3f, 0.3f, 0.32f), "StoneTile") };
            if (corruptedTiles == null || corruptedTiles.Length == 0)
                corruptedTiles = new TileBase[] { CreateColoredTile(new Color(0.45f, 0.25f, 0.35f), "CorruptedTile") };
            if (edgeTiles == null || edgeTiles.Length == 0)
                edgeTiles = new TileBase[] { CreateColoredTile(new Color(0.12f, 0.08f, 0.12f), "EdgeTile") };
            if (deepTiles == null || deepTiles.Length == 0)
                deepTiles = new TileBase[] { CreateColoredTile(new Color(0.06f, 0.04f, 0.08f), "DeepTile") };

            if (biomeSets == null)
            {
                biomeSets = new TileBase[biomeCount][];
                Color[][] biomeColors = {
                    new[] { new Color(0.2f, 0.35f, 0.25f), new Color(0.22f, 0.3f, 0.2f) },
                    new[] { new Color(0.4f, 0.28f, 0.2f), new Color(0.35f, 0.25f, 0.22f) },
                    new[] { new Color(0.28f, 0.22f, 0.38f), new Color(0.25f, 0.2f, 0.35f) },
                    new[] { new Color(0.35f, 0.32f, 0.15f), new Color(0.3f, 0.28f, 0.18f) },
                    new[] { new Color(0.15f, 0.28f, 0.32f), new Color(0.18f, 0.25f, 0.3f) },
                    new[] { new Color(0.35f, 0.18f, 0.28f), new Color(0.3f, 0.2f, 0.25f) }
                };
                for (int i = 0; i < biomeCount && i < biomeColors.Length; i++)
                {
                    biomeSets[i] = new TileBase[biomeColors[i].Length];
                    for (int j = 0; j < biomeColors[i].Length; j++)
                        biomeSets[i][j] = CreateColoredTile(biomeColors[i][j], $"Biome_{i}_{j}");
                }
            }
        }

        private static Tile CreateColoredTile(Color color, string name)
        {
            Tile tile = ScriptableObject.CreateInstance<Tile>();
            tile.name = name;
            int res = 4;
            Texture2D tex = new Texture2D(res, res, TextureFormat.ARGB32, false);
            for (int x = 0; x < res; x++)
                for (int y = 0; y < res; y++)
                {
                    float variation = Random.Range(-0.04f, 0.04f);
                    Color c = new Color(
                        Mathf.Clamp01(color.r + variation),
                        Mathf.Clamp01(color.g + variation),
                        Mathf.Clamp01(color.b + variation)
                    );
                    tex.SetPixel(x, y, c);
                }
            tex.Apply();
            tile.sprite = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);
            return tile;
        }

        private TileBase RandomTile(TileBase[] tiles)
        {
            if (tiles == null || tiles.Length == 0) return null;
            return tiles[Random.Range(0, tiles.Length)];
        }

        public void Initialize(Transform worldRoot)
        {
            if (groundTilemap == null)
                CreateTilemap(worldRoot);
            EnsurePlaceholderTiles();
        }

        private float FBMNoise(float x, float y, int seed)
        {
            float value = 0f;
            float amplitude = 1f;
            float frequency = 1f;
            float maxVal = 0f;

            for (int i = 0; i < octaves; i++)
            {
                float nx = (x + seed * 1.37f) * noiseScale * frequency;
                float ny = (y + seed * 7.91f) * noiseScale * frequency;
                value += amplitude * (Mathf.PerlinNoise(nx, ny) * 2f - 1f);
                maxVal += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }

            return value / maxVal * 0.5f + 0.5f;
        }

        public void GenerateTiles(Vector2Int chunkCoord, int chunkSize, int seed, float worldRadius = 80f)
        {
            if (groundTilemap == null) return;

            int offsetX = chunkCoord.x * chunkSize;
            int offsetY = chunkCoord.y * chunkSize;
            Random.InitState(seed + chunkCoord.x * 31 + chunkCoord.y * 59);

            float edgeZone = worldRadius * 0.8f;
            float deepZone = worldRadius * 0.95f;
            float innerZone = 15f;

            for (int x = 0; x < chunkSize; x++)
            {
                for (int y = 0; y < chunkSize; y++)
                {
                    int worldX = offsetX + x;
                    int worldY = offsetY + y;
                    Vector3Int tilePos = new Vector3Int(worldX, worldY, 0);

                    float noise = FBMNoise(worldX, worldY, seed);
                    float detailNoise = Mathf.PerlinNoise(
                        (worldX + seed * 3f) * noiseScale * 3f,
                        (worldY + seed * 3f) * noiseScale * 3f
                    );

                    float distFromCenter = new Vector2(worldX, worldY).magnitude;
                    float angle = Mathf.Atan2(worldY, worldX) / (Mathf.PI * 2f) + 0.5f;

                    int biomeIndex = Mathf.FloorToInt(angle * biomeCount + detailNoise * biomeBlend) % biomeCount;
                    if (biomeIndex < 0) biomeIndex += biomeCount;

                    TileBase tile;
                    if (distFromCenter < innerZone)
                    {
                        float centerNoise = Mathf.PerlinNoise(worldX * 0.15f + seed * 2f, worldY * 0.15f + seed * 3f);
                        tile = centerNoise > 0.4f ? RandomTile(stoneTiles) : RandomTile(grassTiles);
                    }
                    else if (distFromCenter > deepZone)
                    {
                        tile = RandomTile(deepTiles);
                    }
                    else if (distFromCenter > edgeZone)
                    {
                        float edgeBlend = (distFromCenter - edgeZone) / (deepZone - edgeZone);
                        float edgeNoise = Mathf.PerlinNoise(worldX * 0.2f + seed * 11f, worldY * 0.2f + seed * 13f);
                        tile = (edgeBlend + edgeNoise * 0.3f) > 0.6f ? RandomTile(deepTiles) : RandomTile(edgeTiles);
                    }
                    else
                    {
                        float corruptionNoise = noise * 0.7f + detailNoise * 0.3f;
                        float radialCorruption = Mathf.Clamp01((distFromCenter - 20f) / 80f) * 0.2f;
                        float totalCorruption = corruptionNoise + radialCorruption;

                        if (totalCorruption > corruptionThreshold + 0.15f)
                            tile = RandomTile(corruptedTiles);
                        else if (totalCorruption > corruptionThreshold - 0.1f)
                        {
                            float transition = Mathf.PerlinNoise(worldX * 0.3f + seed * 5f, worldY * 0.3f + seed * 7f);
                            tile = transition > 0.5f ? RandomTile(corruptedTiles) : RandomTile(biomeSets[biomeIndex]);
                        }
                        else
                        {
                            float biomePick = Mathf.PerlinNoise(
                                (worldX + seed) * noiseScale * 0.7f,
                                (worldY + seed) * noiseScale * 0.7f
                            );
                            tile = biomePick > 0.45f ? RandomTile(biomeSets[biomeIndex]) : RandomTile(grassTiles);
                        }
                    }

                    groundTilemap.SetTile(tilePos, tile);
                }
            }
        }

        public void ClearChunkTiles(Vector2Int chunkCoord, int chunkSize)
        {
            if (groundTilemap == null) return;
            int offsetX = chunkCoord.x * chunkSize;
            int offsetY = chunkCoord.y * chunkSize;
            for (int x = 0; x < chunkSize; x++)
                for (int y = 0; y < chunkSize; y++)
                    groundTilemap.SetTile(new Vector3Int(offsetX + x, offsetY + y, 0), null);
        }

        private void CreateTilemap(Transform parent)
        {
            GameObject gridObj = new GameObject("Grid");
            gridObj.transform.SetParent(parent);
            gridObj.transform.localPosition = Vector3.zero;
            gridObj.AddComponent<Grid>();

            GameObject tilemapObj = new GameObject("GroundTilemap");
            tilemapObj.transform.SetParent(gridObj.transform);
            tilemapObj.transform.localPosition = Vector3.zero;

            groundTilemap = tilemapObj.AddComponent<Tilemap>();
            TilemapRenderer renderer = tilemapObj.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = -1;
        }
    }
}
