using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public class GameBootstrapper : MonoBehaviour
    {
        [Header("Assign these in Inspector")]
        public PrefabLibrary prefabLibrary;
        public SoundLibrary soundLibrary;
        public EnemyData[] enemyTypes;
        public CoreData coreData;
        public Sprite playerSprite;
        public Sprite coreSprite;
        public Sprite corePropSprite;
        public Sprite bossSprite;
        public Sprite bossPropSprite;
        public SkillData[] playerSkills;

        [Header("NPC Settings")]
        public DialogueData[] npcDialogues;
        public int npcCount = 4;

        private void Awake()
        {
            string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (currentScene == "MainMenu")
            {
                SetupMainMenu();
                return;
            }

            SetupEventSystem();
            CreateManager("GameManager", typeof(GameManager));
            CreateManager("InputHandler", typeof(InputHandler));
            CreateManager("UIManager", typeof(UIManager));
            CreateManager("AudioManager", typeof(AudioManager), soundLibrary);
            CreateManager("FadeController", typeof(FadeController));
            CreateManager("DialogueManager", typeof(DialogueManager));
            CreateManager("CutsceneManager", typeof(CutsceneManager));

            CreateManager("BattleManager", typeof(BattleManager));
            CreateManager("SkillSystem", typeof(SkillSystem));
            CreateManager("TurnManager", typeof(TurnManager));
            CreateManager("BattleTransition", typeof(BattleTransition));

            CreateManager("BoundarySystem", typeof(BoundarySystem));
            CreateManager("MissionTimer", typeof(MissionTimer));

            SetupPlayer();
            SetupCamera();
            SetupWorldGenerator();
            SpawnNPCs();
            SpawnPhysicianNPC();
        }

        private void SetupMainMenu()
        {
            SetupEventSystem();
            GameObject menuObj = new GameObject("MenuManager");
            menuObj.AddComponent<MenuManager>();
        }

        private void Start()
        {
            string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (currentScene == "MainMenu") return;

            GameObject missionLog = new GameObject("MissionLogUI");
            missionLog.AddComponent<MissionLogUI>();

            GameObject waypoint = new GameObject("WaypointSystem");
            waypoint.AddComponent<WaypointSystem>();

            StartCoroutine(DelayedIntro());
        }

        private System.Collections.IEnumerator DelayedIntro()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            if (CutsceneManager.Instance != null)
                CutsceneManager.Instance.PlayIntroCutscene();
        }

        private void SetupEventSystem()
        {
            if (GameObject.FindObjectOfType<EventSystem>() != null) return;
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        private GameObject CreateManager(string name, System.Type componentType)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null) return existing;

            GameObject go = new GameObject(name);
            go.AddComponent(componentType);
            return go;
        }

        private GameObject CreateManager(string name, System.Type componentType, SoundLibrary library)
        {
            GameObject go = CreateManager(name, componentType);
            if (library != null)
            {
                var audio = go.GetComponent<AudioManager>();
                if (audio != null && audio.soundLibrary == null)
                    audio.soundLibrary = library;
            }
            return go;
        }

        private void SetupPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) return;

            if (prefabLibrary != null)
                player = prefabLibrary.CreatePlayer();
            else
            {
                player = new GameObject("Player");
                player.tag = "Player";
                player.AddComponent<Rigidbody2D>();
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                rb.freezeRotation = true;
                CircleCollider2D col = player.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.5f;
                SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
                if (playerSprite != null) sr.sprite = playerSprite;
                else sr.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(new Color(0.3f, 0.6f, 1f), 20);
                player.AddComponent<PlayerController>();
                player.AddComponent<SpriteAnimator>();
                BattleUnit pUnit = player.AddComponent<BattleUnit>();
                pUnit.IsPlayer = true;
                pUnit.Initialize("OPERATIVE", 100f, 15f, 8f, null);
                player.AddComponent<InteractionSystem>();
                player.AddComponent<HitFlash>();
            }

            BattleUnit battleUnit = player.GetComponent<BattleUnit>();
            if (battleUnit != null)
            {
                if (playerSkills != null && playerSkills.Length > 0)
                    battleUnit.SetSkills(new List<SkillData>(playerSkills));
                else
                {
                    List<SkillData> defaults = new List<SkillData>();
                    SkillData slash = ScriptableObject.CreateInstance<SkillData>();
                    slash.skillName = "Slash"; slash.damage = 25f; slash.skillType = SkillType.Attack;
                    slash.damageTextVariant = "Quick Strike"; slash.effectColor = new Color(0.3f, 0.8f, 1f);
                    defaults.Add(slash);
                    SkillData glitch = ScriptableObject.CreateInstance<SkillData>();
                    glitch.skillName = "Glitch Beam"; glitch.damage = 35f; glitch.skillType = SkillType.Skill;
                    glitch.damageTextVariant = "Glitch Beam"; glitch.effectColor = Color.magenta;
                    defaults.Add(glitch);
                    SkillData ultimate = ScriptableObject.CreateInstance<SkillData>();
                    ultimate.skillName = "Reality Collapse"; ultimate.damage = 60f; ultimate.skillType = SkillType.Ultimate;
                    ultimate.damageTextVariant = "Reality Collapse"; ultimate.effectColor = Color.red;
                    defaults.Add(ultimate);
                    battleUnit.SetSkills(defaults);
                }
            }

            if (playerSprite != null)
            {
                SpriteRenderer psr = player.GetComponent<SpriteRenderer>();
                if (psr != null) psr.sprite = playerSprite;
            }
        }

        private void SetupCamera()
        {
            if (Camera.main != null)
            {
                Camera mainCam = Camera.main;
                if (mainCam.GetComponent<CameraController>() == null)
                    mainCam.gameObject.AddComponent<CameraController>();
                if (mainCam.GetComponent<CameraShake>() == null)
                    mainCam.gameObject.AddComponent<CameraShake>();
                return;
            }

            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            Camera camera = cam.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 10f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.AddComponent<AudioListener>();
            cam.AddComponent<CameraController>();
            cam.AddComponent<CameraShake>();
        }

        private void SetupWorldGenerator()
        {
            GameObject existing = GameObject.Find("WorldGenerator");
            if (existing != null) return;

            GameObject wg = new GameObject("WorldGenerator");
            WorldGenerator generator = wg.AddComponent<WorldGenerator>();

            GameObject tileGenObj = new GameObject("TileGenerator");
            tileGenObj.transform.SetParent(wg.transform);
            generator.tileGenerator = tileGenObj.AddComponent<TileGenerator>();

            GameObject spawnerObj = new GameObject("EnemySpawner");
            spawnerObj.transform.SetParent(wg.transform);
            generator.enemySpawner = spawnerObj.AddComponent<EnemySpawner>();
            if (enemyTypes != null && enemyTypes.Length > 0)
                generator.enemySpawner.SetEnemyTypes(enemyTypes);

            GameObject coreSpawnerObj = new GameObject("CoreSpawner");
            coreSpawnerObj.transform.SetParent(wg.transform);
            generator.coreSpawner = coreSpawnerObj.AddComponent<CoreSpawner>();
            if (prefabLibrary != null)
                generator.coreSpawner.prefabLibrary = prefabLibrary;
            if (coreData != null)
                generator.coreSpawner.SetCoreData(coreData);
            if (coreSprite != null)
                generator.coreSpawner.coreSprite = coreSprite;
            if (corePropSprite != null)
                generator.coreSpawner.corePropSprite = corePropSprite;
            if (bossSprite != null)
                generator.coreSpawner.bossSprite = bossSprite;
            if (bossPropSprite != null)
                generator.coreSpawner.bossPropSprite = bossPropSprite;

            GameObject propsObj = new GameObject("PropsSpawner");
            propsObj.transform.SetParent(wg.transform);
            generator.propsSpawner = propsObj.AddComponent<PropsSpawner>();

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                generator.player = player.transform;
        }

        private void SpawnNPCs()
        {
            if (npcDialogues == null || npcDialogues.Length == 0) return;

            for (int i = 0; i < npcCount; i++)
            {
                float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                float distance = Random.Range(15f, 40f);
                Vector3 npcPos = new Vector3(Mathf.Cos(angle) * distance, Mathf.Sin(angle) * distance, 0f);

                GameObject npcObj = new GameObject($"NPC_{i}");
                npcObj.transform.position = npcPos;

                SpriteRenderer sr = npcObj.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(
                    new Color(Random.Range(0.3f, 0.8f), Random.Range(0.3f, 0.8f), Random.Range(0.3f, 0.8f)), 18
                );
                sr.sortingOrder = 5;

                CircleCollider2D col = npcObj.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.6f;

                NPCController npc = npcObj.AddComponent<NPCController>();
                DialogueData randomDialogue = npcDialogues[Random.Range(0, npcDialogues.Length)];
                npc.SetDialogue(randomDialogue);
                npc.SetNpcName(randomDialogue != null && randomDialogue.lines.Count > 0
                    ? randomDialogue.lines[0].speaker
                    : $"Survivor {i + 1}");
            }
        }

        private void SpawnPhysicianNPC()
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float distance = Random.Range(12f, 25f);
            Vector3 npcPos = new Vector3(Mathf.Cos(angle) * distance, Mathf.Sin(angle) * distance, 0f);

            GameObject physicianObj;
            if (prefabLibrary != null)
                physicianObj = prefabLibrary.CreatePhysician();
            else
                physicianObj = new GameObject("Physician");
            physicianObj.transform.position = npcPos;

        }
    }
}
