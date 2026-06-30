using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class WaypointSystem : MonoBehaviour
    {
        public static WaypointSystem Instance { get; private set; }

        [Header("Waypoint")]
        [SerializeField] private Transform target;
        [SerializeField] private float showDistance = 80f;
        [SerializeField] private float hideDistance = 5f;
        [SerializeField] private float pulseSpeed = 3f;

        private GameObject waypointArrow;
        private SpriteRenderer arrowRenderer;
        private Transform player;
        private bool isActive;
        private bool hasReached;

        public Transform Target
        {
            get => target;
            set { target = value; hasReached = false; if (value != null) Activate(); }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildArrow();
            Deactivate();
        }

        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

            EventBus.OnShowWaypoint += OnShowWaypointEvent;
            EventBus.OnUpdateWaypointTarget += OnUpdateWaypointEvent;
        }

        private void OnShowWaypointEvent(bool active) { if (active) Activate(); else Deactivate(); }

        private void OnUpdateWaypointEvent(Vector3 pos)
        {
            GameObject go = new GameObject("WaypointTarget");
            go.transform.position = pos;
            target = go.transform;
            hasReached = false;
            Activate();
        }

        private void BuildArrow()
        {
            waypointArrow = new GameObject("WaypointArrow");
            waypointArrow.transform.SetParent(transform);

            arrowRenderer = waypointArrow.AddComponent<SpriteRenderer>();
            arrowRenderer.sprite = CreateArrowSprite();
            arrowRenderer.sortingOrder = 15;
            arrowRenderer.color = new Color(GameColors.Accent.r, GameColors.Accent.g, GameColors.Accent.b, 0.9f);

            GameObject glow = new GameObject("Glow");
            glow.transform.SetParent(waypointArrow.transform);
            glow.transform.localPosition = Vector3.zero;
            SpriteRenderer glowSr = glow.AddComponent<SpriteRenderer>();
            glowSr.sprite = CreateArrowSprite();
            glowSr.sortingOrder = 14;
            glowSr.color = new Color(0.3f, 1f, 0.8f, 0.3f);
            glow.transform.localScale = Vector3.one * 1.5f;

            waypointArrow.SetActive(false);
        }

        private Sprite CreateArrowSprite()
        {
            int size = 24;
            Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                    tex.SetPixel(x, y, Color.clear);

            for (int y = 0; y < size - 4; y++)
            {
                int halfW = Mathf.Max(1, y / 3);
                for (int x = size / 2 - halfW; x <= size / 2 + halfW; x++)
                {
                    if (x >= 0 && x < size && y < size)
                        tex.SetPixel(x, size - 2 - y, Color.white);
                }
            }
            tex.SetPixel(size / 2, size - 2, Color.white);
            tex.Apply();
            Sprite s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            s.name = "WaypointArrow";
            return s;
        }

        private void Activate()
        {
            isActive = true;
            waypointArrow.SetActive(true);
        }

        private void Deactivate()
        {
            isActive = false;
            waypointArrow.SetActive(false);
        }

        private void Update()
        {
            if (!isActive || target == null || player == null)
            {
                if (waypointArrow != null && waypointArrow.activeSelf) waypointArrow.SetActive(false);
                return;
            }

            float dist = Vector3.Distance(player.position, target.position);

            if (dist < hideDistance && !hasReached)
            {
                hasReached = true;
                StartCoroutine(ReachedPulse());
                return;
            }

            if (hasReached)
            {
                if (waypointArrow != null) waypointArrow.SetActive(false);
                return;
            }

            if (dist > showDistance)
            {
                if (waypointArrow != null) waypointArrow.SetActive(false);
                return;
            }

            if (waypointArrow != null) waypointArrow.SetActive(true);

            Vector3 dir = (target.position - player.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

            Vector3 screenEdge = GetScreenEdgePosition(dir);
            Camera cam = Camera.main;
            if (cam != null)
                screenEdge = cam.ScreenToWorldPoint(new Vector3(screenEdge.x, screenEdge.y, -cam.transform.position.z));
            waypointArrow.transform.position = screenEdge;
            waypointArrow.transform.rotation = Quaternion.Euler(0, 0, angle);

            float pulse = 0.6f + Mathf.Sin(Time.time * pulseSpeed) * 0.4f;
            float distAlpha = Mathf.Clamp01(1f - (dist - hideDistance) / (showDistance - hideDistance));
            arrowRenderer.color = new Color(GameColors.Accent.r, GameColors.Accent.g, GameColors.Accent.b, pulse * (0.4f + distAlpha * 0.6f));
            waypointArrow.transform.localScale = Vector3.one * (0.7f + Mathf.Sin(Time.time * pulseSpeed * 1.5f) * 0.3f);
        }

        private Vector3 GetScreenEdgePosition(Vector3 direction)
        {
            Camera cam = Camera.main;
            if (cam == null) return Vector3.zero;

            Vector3 screenCenter = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0);
            Vector3 dir = direction.normalized;

            float angle = Mathf.Atan2(dir.y, dir.x);
            float halfW = Screen.width * 0.5f - 50;
            float halfH = Screen.height * 0.5f - 50;

            float t = Mathf.Min(
                Mathf.Abs(halfW / Mathf.Cos(angle)),
                Mathf.Abs(halfH / Mathf.Sin(angle))
            );

            return screenCenter + new Vector3(Mathf.Cos(angle) * t, Mathf.Sin(angle) * t, 0);
        }

        private IEnumerator ReachedPulse()
        {
            waypointArrow.SetActive(true);
            float elapsed = 0f;
            float duration = 0.6f;
            Vector3 startPos = waypointArrow.transform.position;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                waypointArrow.transform.position = startPos + Vector3.up * (t * 30f);
                float alpha = 1f - t;
                arrowRenderer.color = new Color(0.3f, 1f, 0.8f, alpha);
                waypointArrow.transform.localScale = Vector3.one * (1f + t * 2f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            waypointArrow.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            EventBus.OnShowWaypoint -= OnShowWaypointEvent;
            EventBus.OnUpdateWaypointTarget -= OnUpdateWaypointEvent;
        }
    }
}
