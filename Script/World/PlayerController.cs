using UnityEngine;

namespace DistortionProtocol
{
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteAnimator))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 720f;

        private Rigidbody2D rb;
        private SpriteAnimator spriteAnimator;
        private Vector2 moveInput;
        private Vector2 lastMoveDir = Vector2.down;
        private bool canAct = true;
        private bool hasStartedTimer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteAnimator = GetComponent<SpriteAnimator>();
            EventBus.OnGameStateChanged += HandleStateChange;
        }

        private void OnDestroy()
        {
            EventBus.OnGameStateChanged -= HandleStateChange;
        }

        private void HandleStateChange(GameState state)
        {
            canAct = state == GameState.Exploration;
            if (!canAct)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                spriteAnimator.PlayIdle();
                moveInput = Vector2.zero;
            }
        }

        private void Start()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = 10;
        }

        private void Update()
        {
            if (!canAct) return;
            moveInput = InputHandler.Instance.GetMoveInput();

            bool isMoving = moveInput.sqrMagnitude > 0.01f;

            if (isMoving)
            {
                lastMoveDir = moveInput.normalized;
                spriteAnimator.PlayWalk();
                if (!hasStartedTimer)
                {
                    hasStartedTimer = true;
                    if (MissionTimer.Instance != null)
                        MissionTimer.Instance.StartTimer();
                }
            }
            else
            {
                spriteAnimator.PlayIdle();
            }

            if (isMoving)
            {
                float angle = Mathf.Atan2(lastMoveDir.y, lastMoveDir.x) * Mathf.Rad2Deg - 90f;
                Quaternion target = Quaternion.Euler(0f, 0f, angle);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, rotationSpeed * Time.deltaTime);
            }
        }

        private void FixedUpdate()
        {
            if (!canAct)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }
            rb.linearVelocity = moveInput.normalized * moveSpeed;
        }
    }
}
