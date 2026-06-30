using UnityEngine;

namespace DistortionProtocol
{
    public class EnemyWorldController : MonoBehaviour
    {
        [Header("Patrol")]
        [SerializeField] private float patrolRadius = 3f;
        [SerializeField] private float patrolSpeed = 1.5f;
        [SerializeField] private float detectRange = 5f;

        private Vector3 startPos;
        private Vector3 patrolTarget;
        private float nextPatrolTime;
        private bool isChasing;
        private bool canAct = true;
        private bool isInvisible;
        private InvisibleEnemyController invisibleController;

        public bool IsInvisible
        {
            get => isInvisible;
            set
            {
                isInvisible = value;
                if (value)
                {
                    invisibleController = GetComponent<InvisibleEnemyController>();
                    if (invisibleController == null)
                        invisibleController = gameObject.AddComponent<InvisibleEnemyController>();
                }
            }
        }

        private void Start()
        {
            startPos = transform.position;
            PickNewPatrolTarget();
            EventBus.RaisePlaySFX(AudioType.Glitch);

            invisibleController = GetComponent<InvisibleEnemyController>();
            if (invisibleController != null)
                isInvisible = true;

            if (GameManager.Instance != null)
                canAct = GameManager.Instance.GetState() == GameState.Exploration;
        }

        private void Awake()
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

        public void SetDetectRange(float range)
        {
            detectRange = range;
        }

        private void Update()
        {
            if (!canAct) return;

            Transform player = GetPlayerTransform();
            if (player == null) return;

            float distToPlayer = Vector2.Distance(transform.position, player.position);

            if (isInvisible && invisibleController != null)
            {
                if (distToPlayer < detectRange * 0.5f && !invisibleController.HasBeenDetected)
                    invisibleController.ForceReveal();
                Patrol();
                return;
            }

            isChasing = distToPlayer < detectRange;

            if (isChasing)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    player.position,
                    patrolSpeed * 2.5f * Time.deltaTime
                );
            }
            else
            {
                Patrol();
            }
        }

        private void Patrol()
        {
            if (Vector3.Distance(transform.position, patrolTarget) < 0.3f)
            {
                if (Time.time > nextPatrolTime)
                {
                    PickNewPatrolTarget();
                    nextPatrolTime = Time.time + Random.Range(1f, 3f);
                }
                return;
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                patrolTarget,
                patrolSpeed * Time.deltaTime
            );
        }

        private void PickNewPatrolTarget()
        {
            Vector2 offset = Random.insideUnitCircle * patrolRadius;
            patrolTarget = startPos + new Vector3(offset.x, offset.y, 0f);
        }

        private Transform GetPlayerTransform()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            return p?.transform;
        }

        private bool hasTriggeredBattle;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            if (GameManager.Instance.GetState() != GameState.Exploration) return;
            if (hasTriggeredBattle) return;
            hasTriggeredBattle = true;

            if (isInvisible && invisibleController != null)
                invisibleController.ForceReveal();

            BattleUnit playerUnit = other.GetComponent<BattleUnit>();
            BattleUnit enemyUnit = GetComponent<BattleUnit>();
            if (playerUnit == null || enemyUnit == null) return;

            GetComponent<Collider2D>().enabled = false;

            EventBus.RaisePlaySFX(AudioType.Glitch);
            CameraShake.Instance?.Shake(0.3f, 0.15f, CameraShake.ShakePattern.Explosive);

            CutsceneManager.Instance.PlayBattleStartCutscene(playerUnit, enemyUnit, () =>
            {
                GameManager.Instance.SetState(GameState.Battle);
                BattleManager.Instance.StartBattle(playerUnit, enemyUnit);
            });
        }
    }
}
