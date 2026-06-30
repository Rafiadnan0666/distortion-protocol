using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class MissionTimer : MonoBehaviour
    {
        public static MissionTimer Instance { get; private set; }

        [SerializeField] private float totalTime = 120f;
        private float timeRemaining;
        private bool isRunning;
        private bool hasWarned;
        private bool hasCriticalWarned;
        private bool isExpired;

        public float TimeRemaining => timeRemaining;
        public bool IsRunning => isRunning;
        public float TotalTime => totalTime;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private bool hasStarted;

        public void StartTimer()
        {
            hasStarted = true;
            if (GameManager.Instance != null && GameManager.Instance.GetState() == GameState.Exploration)
                isRunning = true;
        }

        private void Start()
        {
            timeRemaining = totalTime;
            isRunning = false;
            hasStarted = false;

            EventBus.OnGameStateChanged += HandleStateChange;
            EventBus.OnCoreDestroyed += OnCoreDestroyed;
        }

        private void OnDestroy()
        {
            EventBus.OnGameStateChanged -= HandleStateChange;
            EventBus.OnCoreDestroyed -= OnCoreDestroyed;
        }

        private void HandleStateChange(GameState state)
        {
            if (!hasStarted) return;
            isRunning = state == GameState.Exploration;
        }

        private void OnCoreDestroyed()
        {
            isRunning = false;
        }

        private void Update()
        {
            if (!isRunning || isExpired) return;

            timeRemaining -= Time.unscaledDeltaTime;

            if (timeRemaining <= 15f && !hasWarned)
            {
                hasWarned = true;
                EventBus.RaisePlaySFX(AudioType.Warning);
                EventBus.RaiseShowCombatMessage("WARNING: TIME RUNNING LOW!");
            }

            if (timeRemaining <= 5f && !hasCriticalWarned)
            {
                hasCriticalWarned = true;
                CameraShake.Instance?.Shake(0.3f, 0.15f, CameraShake.ShakePattern.Vibrate);
                EventBus.RaiseShowCombatMessage("CRITICAL: MISSION TIME ALMOST EXPIRED!");
            }

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                isExpired = true;
                isRunning = false;
                ExpireMission();
            }
        }

        private void ExpireMission()
        {
            EventBus.RaiseShowMissionLog("TIME'S UP", 0);
            EventBus.RaisePlaySFX(AudioType.Explosion);
            CameraShake.Instance?.Shake(0.8f, 0.5f, CameraShake.ShakePattern.Explosive);

            MissionLogUI.Instance.ShowLog(
                "MISSION FAILED",
                "TIME EXPIRED.\nTHE DISTORTION HAS CONSUMED THE ZONE.",
                "ALL OPERATIVES LOST.",
                3f
            );

            StartCoroutine(DelayedGameOver());
        }

        private IEnumerator DelayedGameOver()
        {
            yield return new WaitForSeconds(3f);
            EventBus.RaisePlayerDied();
            GameManager.Instance.SetState(GameState.GameOver);
            if (UIManager.Instance != null)
                UIManager.Instance.ShowGameOverUI();
        }
    }
}
