using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public class WorldGenerator : MonoBehaviour
    {
        [Header("World Settings")]
        [SerializeField] private int worldRadius = 80;
        [SerializeField] private int chunkSize = 10;
        [SerializeField] private int viewRadius = 3;
        [SerializeField] private int seed = 0;
        [SerializeField] private bool useRandomSeed = true;

        [Header("References")]
        public TileGenerator tileGenerator;
        public EnemySpawner enemySpawner;
        public CoreSpawner coreSpawner;
        public PropsSpawner propsSpawner;
        public Transform player;

        private Dictionary<Vector2Int, Chunk> activeChunks = new Dictionary<Vector2Int, Chunk>();
        private Vector2Int lastPlayerChunk;
        private int usedSeed;

        public int WorldRadius => worldRadius;
        public int ChunkSize => chunkSize;
        public int Seed => usedSeed;

        private void Start()
        {
            GameManager.Instance.SetState(GameState.Cutscene);

            usedSeed = useRandomSeed ? Random.Range(int.MinValue, int.MaxValue) : seed;
            Random.InitState(usedSeed);

            if (player == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) player = p.transform;
            }

            tileGenerator.Initialize(transform);

            Vector2Int startChunk = GetChunkCoord(Vector2.zero);
            UpdateChunks(startChunk);
            lastPlayerChunk = startChunk;

            coreSpawner.SpawnCore(usedSeed, worldRadius);

            GameObject coreObj = GameObject.Find("DistortionCore");
            if (coreObj != null)
            {
                enemySpawner.SetCorePosition(coreObj.transform.position);
                if (propsSpawner != null)
                    propsSpawner.SetCorePosition(coreObj.transform.position);

                if (WaypointSystem.Instance != null)
                {
                    WaypointSystem.Instance.Target = coreObj.transform;
                    EventBus.RaiseShowWaypoint(true);
                    EventBus.RaiseUpdateWaypointTarget(coreObj.transform.position);
                }
            }

            EventBus.RaisePlaySFX(AudioType.Glitch);
        }

        private void Update()
        {
            if (player == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) player = p.transform;
                else return;
            }

            Vector2Int currentChunk = GetChunkCoord(player.position);
            if (currentChunk != lastPlayerChunk)
            {
                UpdateChunks(currentChunk);
                lastPlayerChunk = currentChunk;
            }
        }

        private void UpdateChunks(Vector2Int centerChunk)
        {
            HashSet<Vector2Int> needed = new HashSet<Vector2Int>();

            for (int x = -viewRadius; x <= viewRadius; x++)
            {
                for (int y = -viewRadius; y <= viewRadius; y++)
                {
                    Vector2Int coord = new Vector2Int(centerChunk.x + x, centerChunk.y + y);
                    needed.Add(coord);
                }
            }

            List<Vector2Int> toRemove = new List<Vector2Int>();
            foreach (var kvp in activeChunks)
            {
                if (!needed.Contains(kvp.Key))
                    toRemove.Add(kvp.Key);
            }

            foreach (Vector2Int coord in toRemove)
            {
                tileGenerator.ClearChunkTiles(coord, chunkSize);
                Destroy(activeChunks[coord].Root);
                activeChunks.Remove(coord);
            }

            foreach (Vector2Int coord in needed)
            {
                if (!activeChunks.ContainsKey(coord))
                {
                    GenerateChunk(coord);
                }
            }
        }

        private bool IsWithinWorld(Vector2Int chunkCoord)
        {
            Vector3 worldPos = new Vector3(
                chunkCoord.x * chunkSize + chunkSize * 0.5f,
                chunkCoord.y * chunkSize + chunkSize * 0.5f,
                0f
            );
            return worldPos.magnitude <= worldRadius + chunkSize;
        }

        private void GenerateChunk(Vector2Int coord)
        {
            GameObject chunkRoot = new GameObject($"Chunk_{coord.x}_{coord.y}");
            chunkRoot.transform.SetParent(transform);

            Chunk chunk = new Chunk { Root = chunkRoot, Coord = coord };

            try
            {
                tileGenerator.GenerateTiles(coord, chunkSize, usedSeed, worldRadius);
                enemySpawner.SpawnEnemiesForChunk(coord, chunkSize, usedSeed, chunkRoot.transform);
                if (propsSpawner != null)
                    propsSpawner.SpawnPropsForChunk(coord, chunkSize, usedSeed, chunkRoot.transform);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[WorldGenerator] Failed to generate chunk {coord}: {ex.Message}");
            }

            activeChunks[coord] = chunk;
        }

        private Vector2Int GetChunkCoord(Vector3 worldPos)
        {
            return new Vector2Int(
                Mathf.FloorToInt(worldPos.x / chunkSize),
                Mathf.FloorToInt(worldPos.y / chunkSize)
            );
        }

        public bool IsPositionWithinWorld(Vector3 position)
        {
            return position.magnitude <= worldRadius;
        }

        public void SetPlayerReference(Transform playerRef)
        {
            player = playerRef;
        }

        private class Chunk
        {
            public GameObject Root;
            public Vector2Int Coord;
        }
    }
}
