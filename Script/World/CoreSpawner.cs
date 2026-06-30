using UnityEngine;

namespace DistortionProtocol
{
    public class CoreSpawner : MonoBehaviour
    {
        [Header("Core Settings")]
        [SerializeField] private float minDistanceFromCenter = 30f;
        [SerializeField] private float maxDistanceFromCenter = 50f;

        [Header("Data")]
        [SerializeField] private CoreData coreData;
        public PrefabLibrary prefabLibrary;
        public Sprite coreSprite;
        public Sprite corePropSprite;
        public Sprite bossSprite;
        public Sprite bossPropSprite;

        public void SetCoreData(CoreData data) { coreData = data; }

        public void SpawnCore(int seed, int worldRadius)
        {
            Random.InitState(seed + 9999);

            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float distance = Random.Range(minDistanceFromCenter, maxDistanceFromCenter);
            Vector3 corePos = new Vector3(Mathf.Cos(angle) * distance, Mathf.Sin(angle) * distance, 0f);

            GameObject coreObj;
            if (prefabLibrary != null)
                coreObj = prefabLibrary.CreateDistortionCore(coreSprite, coreData);
            else
            {
                coreObj = new GameObject("DistortionCore");
                coreObj.transform.localScale = Vector3.one * 2f;
                DistortionCore core = coreObj.AddComponent<DistortionCore>();
                if (coreData != null) core.Initialize(coreData.coreHealth);
            }
            coreObj.transform.position = corePos;

            SpriteRenderer sr = coreObj.GetComponent<SpriteRenderer>();
            if (sr == null) sr = coreObj.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 8;
            if (coreSprite != null)
                sr.sprite = coreSprite;

            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "CorePillar";
            pillar.transform.SetParent(coreObj.transform);
            pillar.transform.localPosition = new Vector3(0, -2f, 0);
            pillar.transform.localScale = new Vector3(0.3f, 2f, 0.3f);
            Renderer pRend = pillar.GetComponent<Renderer>();
            pRend.material = new Material(Shader.Find("Sprites/Default"));
            pRend.material.color = new Color(GameColors.Core.r, GameColors.Core.g, GameColors.Core.b, 0.5f);
            Object.Destroy(pillar.GetComponent<Collider>());

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            ring.name = "CoreRing";
            ring.transform.SetParent(coreObj.transform);
            ring.transform.localPosition = Vector3.zero;
            ring.transform.localScale = new Vector3(5f, 5f, 1f);
            Renderer ringRend = ring.GetComponent<Renderer>();
            ringRend.material = new Material(Shader.Find("Sprites/Default"));
            ringRend.material.color = new Color(GameColors.Core.r, GameColors.Core.g, GameColors.Core.b, 0.12f);
            Object.Destroy(ring.GetComponent<Collider>());

            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            beacon.name = "CoreBeacon";
            beacon.transform.SetParent(coreObj.transform);
            beacon.transform.localPosition = new Vector3(0f, 10f, 0f);
            beacon.transform.localScale = new Vector3(0.08f, 10f, 0.08f);
            Renderer bRend = beacon.GetComponent<Renderer>();
            bRend.material = new Material(Shader.Find("Sprites/Default"));
            bRend.material.color = new Color(GameColors.Core.r, GameColors.Core.g, GameColors.Core.b, 0.1f);
            Object.Destroy(beacon.GetComponent<Collider>());

            GameObject beaconTip = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            beaconTip.name = "CoreBeaconTip";
            beaconTip.transform.SetParent(beacon.transform);
            beaconTip.transform.localPosition = new Vector3(0f, 1f, 0f);
            beaconTip.transform.localScale = new Vector3(2f, 2f, 2f);
            Renderer btRend = beaconTip.GetComponent<Renderer>();
            btRend.material = new Material(Shader.Find("Sprites/Default"));
            btRend.material.color = new Color(GameColors.Core.r, GameColors.Core.g, GameColors.Core.b, 0.4f);
            Object.Destroy(beaconTip.GetComponent<Collider>());

            ProceduralCreatureBuilder.AddGlowEffect(coreObj, GameColors.CoreGlow);

            BossTrigger trigger = coreObj.AddComponent<BossTrigger>();
            if (coreData != null)
                trigger.SetCoreData(coreData);
            if (corePropSprite != null)
                trigger.corePropSprite = corePropSprite;
            if (bossSprite != null)
                trigger.bossSprite = bossSprite;
            if (bossPropSprite != null)
                trigger.bossPropSprite = bossPropSprite;
        }

        private static Sprite GenerateCircleSprite(Color color, int size = 32)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
            float radius = size / 2f;
            Vector2 center = new Vector2(radius, radius);
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    Color pixel = dist <= radius ? color : Color.clear;
                    tex.SetPixel(x, y, pixel);
                }
            }
            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
            sprite.name = "CoreCircle";
            return sprite;
        }
    }
}
