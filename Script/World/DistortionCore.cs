using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class DistortionCore : MonoBehaviour, IInteractable
    {
        [Header("Core Settings")]
        [SerializeField] private float coreHealth = 100f;
        [SerializeField] private float maxCoreHealth = 100f;
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float pulseAmount = 0.3f;

        private SpriteRenderer spriteRenderer;
        private SpriteRenderer glowSprite;
        private bool isDestroyed;
        private bool canInteract = true;
        private float baseScale;
        private ParticleSystem.EmissionModule emission;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(GameColors.Core, 24);
            }
            spriteRenderer.sortingOrder = 8;
            baseScale = transform.localScale.x > 0 ? transform.localScale.x : 1f;

            GameObject glow = new GameObject("CoreGlow");
            glow.transform.SetParent(transform);
            glow.transform.localPosition = Vector3.zero;
            glowSprite = glow.AddComponent<SpriteRenderer>();
            glowSprite.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(GameColors.CoreGlow, 30);
            glowSprite.sortingOrder = 7;
            glowSprite.color = GameColors.CoreGlow;

            CircleCollider2D col = GetComponent<CircleCollider2D>();
            if (col == null)
            {
                col = gameObject.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 1.5f;
            }
        }

        private void Update()
        {
            if (isDestroyed) return;

            float pulse = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount + 1f;
            transform.localScale = Vector3.one * baseScale * pulse;

            if (glowSprite != null)
            {
                Color c = GameColors.CoreGlow;
                c.a = 0.3f + Mathf.Sin(Time.time * pulseSpeed * 0.7f) * 0.2f;
                glowSprite.color = c;
                glowSprite.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * pulseSpeed * 0.5f) * 0.2f);
            }
        }

        public void Initialize(float health)
        {
            coreHealth = health;
            maxCoreHealth = health;
        }

        public void Interact()
        {
            if (!canInteract || isDestroyed) return;
            if (GameManager.Instance.GetState() != GameState.Exploration) return;

            float dist = Vector2.Distance(transform.position, GetPlayerPos());
            if (dist > 2f) return;

            DialogueData confirmData = ScriptableObject.CreateInstance<DialogueData>();
            confirmData.lines = new System.Collections.Generic.List<DialogueLine>
            {
                new DialogueLine { speaker = "SYSTEM", text = "DESTROY THE DISTORTION CORE?\nThis will destabilize the zone.", hasChoice = true }
            };

            DialogueManager.Instance.ShowConfirmation(
                "DESTROY THE DISTORTION CORE?",
                () => StartCoroutine(DestroySequence()),
                () => { }
            );
        }

        private IEnumerator DestroySequence()
        {
            isDestroyed = true;
            canInteract = false;

            CameraShake.Instance.Shake(0.5f, 0.3f, CameraShake.ShakePattern.Explosive);
            EventBus.RaisePlaySFX(AudioType.CoreDestroyed);
            EffectsManager.SpawnScreenFlash(Color.white, 0.4f);

            float elapsed = 0f;
            float duration = 2f;
            Vector3 startScale = transform.localScale;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                float scale = Mathf.Lerp(1f, 0f, t * t);
                transform.localScale = startScale * scale;
                if (glowSprite != null)
                {
                    Color c = glowSprite.color;
                    c.a = Mathf.Lerp(0.5f, 0f, t);
                    glowSprite.color = c;
                }
                if (Random.value < 0.3f)
                {
                    Vector3 sparkPos = transform.position + (Vector3)Random.insideUnitCircle * 0.8f;
                    EffectsManager.SpawnHitParticles(sparkPos, GameColors.Core, 3);
                }
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            EffectsManager.SpawnShockwave(transform.position, GameColors.Core, 6f);
            EffectsManager.SpawnVictoryEffect(transform.position);
            EffectsManager.SpawnScreenFlash(GameColors.Victory, 0.5f);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(1000);
                GameManager.Instance.SetState(GameState.Cutscene);
            }

            EventBus.RaiseCoreDestroyed();
            yield return new WaitForSeconds(1f);

            CutsceneManager.Instance.PlayOutroCutscene(() =>
            {
                Destroy(gameObject);
            });
        }

        private Vector3 GetPlayerPos()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            return p != null ? p.transform.position : Vector3.zero;
        }
    }
}
