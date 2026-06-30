using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class PhysicianNPC : MonoBehaviour, IInteractable
    {
        [Header("Physician Settings")]
        [SerializeField] private string npcName = "Doc";
        [SerializeField] private float healAmount = 30f;
        [SerializeField] private float proximityRange = 3f;
        [SerializeField] private float cooldownTime = 10f;

        private bool canInteract = true;
        private bool canAct = true;
        private SpriteRenderer spriteRenderer;
        private SpriteRenderer rangeIndicator;
        private bool playerInRange;
        private Transform playerTransform;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();

            spriteRenderer.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(new Color(0.3f, 1f, 0.5f), 20);
            spriteRenderer.sortingOrder = 5;
            spriteRenderer.color = new Color(0.3f, 1f, 0.5f);

            CircleCollider2D col = GetComponent<CircleCollider2D>();
            if (col == null) col = gameObject.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = proximityRange;

            CreateMedicalCross();
            CreateRangeIndicator();
            CreateNameLabel();
        }

        private void CreateMedicalCross()
        {
            GameObject crossParent = new GameObject("MedCross");
            crossParent.transform.SetParent(transform);
            crossParent.transform.localPosition = new Vector3(0, 0.5f, 0);
            crossParent.transform.localScale = Vector3.one * 0.06f;

            GameObject vertBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vertBar.name = "VertBar";
            vertBar.transform.SetParent(crossParent.transform);
            vertBar.transform.localPosition = Vector3.zero;
            vertBar.transform.localScale = new Vector3(1f, 4f, 0.2f);
            Renderer vRend = vertBar.GetComponent<Renderer>();
            vRend.material = new Material(Shader.Find("Sprites/Default"));
            vRend.material.color = Color.white;
            Object.Destroy(vertBar.GetComponent<Collider>());

            GameObject horzBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            horzBar.name = "HorzBar";
            horzBar.transform.SetParent(crossParent.transform);
            horzBar.transform.localPosition = Vector3.zero;
            horzBar.transform.localScale = new Vector3(4f, 1f, 0.2f);
            Renderer hRend = horzBar.GetComponent<Renderer>();
            hRend.material = new Material(Shader.Find("Sprites/Default"));
            hRend.material.color = Color.white;
            Object.Destroy(horzBar.GetComponent<Collider>());
        }

        private void CreateRangeIndicator()
        {
            GameObject indicator = new GameObject("HealRange");
            indicator.transform.SetParent(transform);
            indicator.transform.localPosition = Vector3.zero;
            rangeIndicator = indicator.AddComponent<SpriteRenderer>();
            rangeIndicator.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(new Color(0.3f, 1f, 0.5f, 0.05f), 40);
            rangeIndicator.color = new Color(0.3f, 1f, 0.5f, 0f);
            rangeIndicator.sortingOrder = 0;
        }

        private void CreateNameLabel()
        {
            GameObject nameObj = new GameObject("PhysicianLabel", typeof(RectTransform));
            nameObj.transform.SetParent(transform);
            nameObj.transform.localPosition = new Vector3(0, 1.8f, 0);

            var text = nameObj.AddComponent<UnityEngine.UI.Text>();
            text.text = "Physician";
            text.fontSize = 14;
            text.color = new Color(0.3f, 1f, 0.5f);
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            Font font = UIFontHelper.GetFont();
            if (font != null) text.font = font;
        }

        private void Start()
        {
            EventBus.OnGameStateChanged += HandleStateChange;
        }

        private void OnDestroy()
        {
            EventBus.OnGameStateChanged -= HandleStateChange;
        }

        private void HandleStateChange(GameState state)
        {
            canAct = state == GameState.Exploration;
        }

        private void Update()
        {
            if (!canAct) return;

            if (playerTransform != null && playerInRange)
            {
                float dist = Vector2.Distance(transform.position, playerTransform.position);
                float proximity = 1f - Mathf.Clamp01(dist / proximityRange);
                rangeIndicator.color = new Color(0.3f, 1f, 0.5f, proximity * 0.15f);
                rangeIndicator.transform.localScale = Vector3.one * (0.5f + proximity * 0.5f);

                if (!canInteract)
                {
                    spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                }
                else if (dist < 1.5f)
                {
                    spriteRenderer.color = Color.Lerp(new Color(0.3f, 1f, 0.5f), Color.white, Mathf.Sin(Time.time * 4f) * 0.3f + 0.3f);
                    if (Input.GetKeyDown(KeyCode.Space))
                        Interact();
                }
                else
                {
                    spriteRenderer.color = new Color(0.3f, 1f, 0.5f);
                }
            }
            else
            {
                rangeIndicator.color = new Color(0.3f, 1f, 0.5f, 0f);
                spriteRenderer.color = canInteract ? new Color(0.3f, 1f, 0.5f) : new Color(0.5f, 0.5f, 0.5f, 0.5f);
            }
        }

        public void Interact()
        {
            if (!canInteract || !canAct) return;

            PlayerController player = FindObjectOfType<PlayerController>();
            if (player == null) return;

            BattleUnit playerUnit = player.GetComponent<BattleUnit>();
            if (playerUnit == null) return;

            float dist = Vector2.Distance(transform.position, player.transform.position);
            if (dist > 2f) return;

            canInteract = false;
            StartCoroutine(HealSequence(playerUnit));
        }

        private IEnumerator HealSequence(BattleUnit playerUnit)
        {
            canAct = false;

            float healPct = healAmount / playerUnit.MaxHP;
            playerUnit.Heal(healAmount);

            for (int i = 0; i < 8; i++)
            {
                Vector3 offset = Random.insideUnitCircle * 0.5f;
                GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                spark.transform.position = playerUnit.transform.position + (Vector3)offset;
                spark.transform.localScale = Vector3.one * 0.12f;
                Object.Destroy(spark.GetComponent<Collider>());
                Renderer r = spark.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = new Color(0.3f, 1f, 0.5f);
                Object.Destroy(spark, 0.5f);
                yield return new WaitForSeconds(0.05f);
            }

            FloatingDamageText.Spawn(playerUnit.transform.position, $"+{healAmount} HP", Color.green);
            EventBus.RaisePlayerHealthChanged(playerUnit.GetHpPercent());

            var dialogData = ScriptableObject.CreateInstance<DialogueData>();
            dialogData.lines = new System.Collections.Generic.List<DialogueLine>
            {
                new DialogueLine { speaker = "Physician", text = "You're patched up. Stay safe out there." }
            };
            DialogueManager.Instance.ShowDialogue(dialogData);

            canAct = true;
            yield return new WaitForSeconds(cooldownTime);
            canInteract = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = true;
                playerTransform = other.transform;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;
                playerTransform = null;
            }
        }
    }

}
