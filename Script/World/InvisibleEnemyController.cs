using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class InvisibleEnemyController : MonoBehaviour
    {
        [Header("Invisibility")]
        [SerializeField] private float detectRadius = 2.5f;
        [SerializeField] private float fadeInSpeed = 3f;
        [SerializeField] private Color visibleColor = new Color(0.2f, 0.9f, 0.8f);
        [SerializeField] private Color invisibleColor = new Color(0.15f, 0.25f, 0.3f, 0.2f);

        private SpriteRenderer spriteRenderer;
        private SpriteRenderer glowRenderer;
        private bool isVisible;
        private bool hasBeenDetected;
        private float currentAlpha;
        private EnemyWorldController enemyController;
        private CircleCollider2D col;

        public bool HasBeenDetected => hasBeenDetected;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            enemyController = GetComponent<EnemyWorldController>();
            col = GetComponent<CircleCollider2D>();

            Transform glow = transform.Find("Glow");
            if (glow != null) glowRenderer = glow.GetComponent<SpriteRenderer>();

            if (spriteRenderer != null)
                spriteRenderer.color = invisibleColor;

            if (glowRenderer != null)
                glowRenderer.color = new Color(0.3f, 0.3f, 0.5f, 0.1f);

            currentAlpha = 0.3f;
        }

        private void Update()
        {
            if (hasBeenDetected && isVisible) return;

            Transform player = GetPlayerTransform();
            if (player == null) return;

            float dist = Vector3.Distance(transform.position, player.position);

            if (!hasBeenDetected && dist < detectRadius)
            {
                hasBeenDetected = true;
                StartCoroutine(FadeInRoutine());
                EventBus.RaiseInvisibleEnemyDetected();
                EventBus.RaisePlaySFX(AudioType.Glitch);
                CameraShake.Instance?.Shake(0.2f, 0.1f);

                if (col != null)
                    col.radius = 0.5f;

                if (enemyController != null)
                    enemyController.SetDetectRange(detectRadius * 3f);

                if (UIManager.Instance != null)
                    UIManager.Instance.ShowWarning();
                return;
            }

            if (!hasBeenDetected && dist < detectRadius * 2f)
            {
                float alpha = Mathf.Lerp(0.1f, 0.3f, 1f - (dist / (detectRadius * 2f)));
                if (spriteRenderer != null)
                {
                    Color c = spriteRenderer.color;
                    spriteRenderer.color = new Color(c.r, c.g, c.b, alpha);
                }
            }
        }

        public void ForceReveal()
        {
            if (!hasBeenDetected)
            {
                hasBeenDetected = true;
                StartCoroutine(FadeInRoutine());
                EventBus.RaiseInvisibleEnemyDetected();
                EventBus.RaisePlaySFX(AudioType.Glitch);
            }
        }

        private IEnumerator FadeInRoutine()
        {
            float elapsed = 0f;
            while (elapsed < 1f)
            {
                float t = elapsed / 1f;
                currentAlpha = Mathf.Lerp(0.3f, 1f, t);
                if (spriteRenderer != null)
                    spriteRenderer.color = Color.Lerp(invisibleColor, visibleColor, t);
                if (glowRenderer != null)
                    glowRenderer.color = new Color(1f, 0.3f, 0.3f, 0.5f * t);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            isVisible = true;
            if (spriteRenderer != null)
                spriteRenderer.color = visibleColor;
            if (glowRenderer != null)
                glowRenderer.color = new Color(1f, 0.3f, 0.3f, 0.5f);

            EffectsManager.SpawnVictoryEffect(transform.position);
            CameraShake.Instance?.Shake(0.3f, 0.15f);
        }

        private Transform GetPlayerTransform()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            return p?.transform;
        }
    }
}
