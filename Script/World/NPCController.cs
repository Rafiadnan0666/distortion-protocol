using UnityEngine;

namespace DistortionProtocol
{
    public class NPCController : MonoBehaviour, IInteractable
    {
        [Header("NPC Data")]
        [SerializeField] private string npcName = "Stranger";
        [SerializeField] private DialogueData dialogue;
        [SerializeField] private Sprite portrait;

        [Header("Patrol")]
        [SerializeField] private float patrolRadius = 2f;
        [SerializeField] private float patrolSpeed = 1f;

        [Header("Interaction")]
        [SerializeField] private float interactRange = 2f;
        [SerializeField] private bool showProximityHint = true;

        private Vector3 startPos;
        private Vector3 patrolTarget;
        private float nextPatrolTime;
        private SpriteRenderer spriteRenderer;
        private bool canAct = true;
        private GameObject proximityHint;
        private bool playerNearby;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            startPos = transform.position;
            PickNewPatrolTarget();

            if (spriteRenderer == null)
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();

            spriteRenderer.sortingOrder = 5;

            if (showProximityHint)
                CreateProximityHint();
        }

        private void CreateProximityHint()
        {
            proximityHint = new GameObject("ProximityHint", typeof(RectTransform));
            proximityHint.transform.SetParent(transform);
            proximityHint.transform.localPosition = new Vector3(0, 1.8f, 0);

            var text = proximityHint.AddComponent<UnityEngine.UI.Text>();
            text.text = "[SPACE]";
            text.fontSize = 11;
            text.color = new Color(0.2f, 0.9f, 0.8f, 0f);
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

            CheckPlayerProximity();

            if (Vector3.Distance(transform.position, patrolTarget) < 0.3f)
            {
                if (Time.time > nextPatrolTime)
                {
                    PickNewPatrolTarget();
                    nextPatrolTime = Time.time + Random.Range(2f, 5f);
                }
                return;
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                patrolTarget,
                patrolSpeed * Time.deltaTime
            );
        }

        private void CheckPlayerProximity()
        {
            Transform player = GetPlayerTransform();
            if (player == null) return;

            float dist = Vector2.Distance(transform.position, player.position);
            playerNearby = dist < interactRange;

            if (proximityHint != null)
            {
                var text = proximityHint.GetComponent<UnityEngine.UI.Text>();
                if (text != null)
                {
                    float alpha = playerNearby ? Mathf.PingPong(Time.time * 2f, 0.8f) + 0.2f : 0f;
                    text.color = new Color(0.2f, 0.9f, 0.8f, alpha);
                }
            }

            if (playerNearby)
            {
                spriteRenderer.color = Color.Lerp(
                    spriteRenderer.color,
                    new Color(1f, 1f, 1f, 1f),
                    Time.deltaTime * 3f
                );
            }
            else
            {
                spriteRenderer.color = Color.Lerp(
                    spriteRenderer.color,
                    new Color(0.6f, 0.6f, 0.8f, 0.8f),
                    Time.deltaTime * 2f
                );
            }
        }

        private void PickNewPatrolTarget()
        {
            Vector2 offset = Random.insideUnitCircle * patrolRadius;
            patrolTarget = startPos + new Vector3(offset.x, offset.y, 0f);
        }

        public void Interact()
        {
            if (dialogue == null) return;
            if (GameManager.Instance.GetState() != GameState.Exploration) return;

            DialogueManager.Instance.ShowDialogue(dialogue);
            EventBus.RaisePlaySFX(AudioType.UIBeep);

            if (GetPlayerTransform() != null && Vector2.Distance(transform.position, GetPlayerTransform().position) < 3f)
                FacePlayer();
        }

        private void FacePlayer()
        {
            Vector3 playerPos = GetPlayerTransform().position;
            Vector3 dir = (playerPos - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void SetDialogue(DialogueData data) { dialogue = data; }
        public void SetNpcName(string name) { npcName = name; gameObject.name = name; }

        private Transform GetPlayerTransform()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            return p != null ? p.transform : null;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, patrolRadius);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactRange);
        }
    }
}
