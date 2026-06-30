using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class BoundarySystem : MonoBehaviour
    {
        [Header("Boundary")]
        [SerializeField] private float warningRadius = 65f;
        [SerializeField] private float deathRadius = 75f;
        [SerializeField] private int countdownStart = 5;

        [Header("References")]
        [SerializeField] private Transform player;

        private bool isOutside;
        private bool isCountingDown;
        private Coroutine countdownCoroutine;
        private bool canAct = true;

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

        private void Start()
        {
            if (player == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) player = p.transform;
            }
        }

        private void Update()
        {
            if (!canAct) return;
            if (player == null) return;
            if (GameManager.Instance != null && GameManager.Instance.GetState() == GameState.GameOver) return;

            float dist = player.position.magnitude;

            if (dist > warningRadius && !isOutside)
            {
                isOutside = true;
                EventBus.RaisePlayerExitedBoundary();
                EventBus.RaisePlaySFX(AudioType.Warning);

                if (countdownCoroutine != null) StopCoroutine(countdownCoroutine);
                countdownCoroutine = StartCoroutine(DeathCountdown());
            }
            else if (dist <= warningRadius && isOutside)
            {
                isOutside = false;
                isCountingDown = false;
                if (countdownCoroutine != null)
                {
                    StopCoroutine(countdownCoroutine);
                    countdownCoroutine = null;
                }
                EventBus.RaisePlayerEnteredBoundary();
            }

            if (dist > deathRadius)
            {
                MissileStrike();
            }
        }

        private IEnumerator DeathCountdown()
        {
            isCountingDown = true;
            int count = countdownStart;

            while (count > 0 && isOutside)
            {
                EventBus.RaiseWarningCountdown(count);
                count--;
                yield return new WaitForSeconds(1f);
            }

            if (isOutside)
            {
                MissileStrike();
            }

            isCountingDown = false;
        }

        private void MissileStrike()
        {
            EventBus.RaiseMissileStrike(player.position);
            EventBus.RaisePlaySFX(AudioType.MissileStrike);

            GameManager.Instance.SetState(GameState.GameOver);
            EventBus.RaisePlayerDied();
            if (UIManager.Instance != null)
                UIManager.Instance.ShowGameOverUI();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(Vector3.zero, warningRadius);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(Vector3.zero, deathRadius);
        }
    }
}
