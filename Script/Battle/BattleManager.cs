using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class BattleManager : MonoBehaviour
    {
        public static BattleManager Instance { get; private set; }

        private BattleState currentState = BattleState.Idle;
        private BattleUnit playerUnit;
        private BattleUnit enemyUnit;
        private float endBattleTime = -1f;
        private bool endBattleResult;
        private bool isBattleEnding;
        private bool hasFinishedEndBattle;

        [Header("Turn Timer")]
        [SerializeField] private float turnTimeLimit = 12f;
        private float turnTimer;
        private bool timerActive;

        public BattleState CurrentState => currentState;
        public BattleUnit PlayerUnit => playerUnit;
        public BattleUnit EnemyUnit => enemyUnit;
        public float TurnTimer => turnTimer;
        public float TurnTimeLimit => turnTimeLimit;
        public bool TimerActive => timerActive;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (playerUnit != null)
                playerUnit.UpdateStun();
            if (enemyUnit != null)
                enemyUnit.UpdateStun();

            if (endBattleTime > 0f && Time.unscaledTime - endBattleTime > 5f)
            {
                endBattleTime = -1f;
                if (!hasFinishedEndBattle)
                    FinishEndBattle(endBattleResult);
                return;
            }

            if (currentState == BattleState.PlayerTurn && timerActive)
            {
                turnTimer -= Time.deltaTime;
                UIManager.Instance?.SetTurnTimer(turnTimer, turnTimeLimit);

                if (turnTimer <= 0f)
                {
                    turnTimer = 0f;
                    timerActive = false;
                    ExecutePlayerAction("Attack");
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape) && GameManager.Instance != null)
            {
                GameState gs = GameManager.Instance.GetState();
                if (gs == GameState.GameOver || gs == GameState.Cutscene) return;
                if (currentState == BattleState.PlayerTurn || currentState == BattleState.EnemyTurn)
                {
                    if (GameManager.Instance.IsState(GameState.Paused))
                        GameManager.Instance.SetState(GameState.Battle);
                    else
                        GameManager.Instance.SetState(GameState.Paused);
                }
            }
        }

        public void StartBattle(BattleUnit player, BattleUnit enemy)
        {
            if (isBattleEnding) return;
            if (currentState == BattleState.PlayerTurn || currentState == BattleState.EnemyTurn) return;

            endBattleTime = -1f;
            isBattleEnding = false;
            hasFinishedEndBattle = false;

            playerUnit = player;
            enemyUnit = enemy;

            currentState = BattleState.Start;
            EventBus.RaiseBattleStarted();
            EventBus.RaisePlaySFX(AudioType.Attack);

            CameraShake.Instance?.Shake(0.4f, 0.2f, CameraShake.ShakePattern.Explosive);
            EffectsManager.SpawnScreenFlash(GameColors.Accent, 0.3f);

            BattleTransition.Instance.PlayGlitchTransition(() =>
            {
                TurnManager.Instance.Initialize(player, enemy);
                currentState = BattleState.PlayerTurn;
                UIManager.Instance.ShowBattleUIWithEffects(player, enemy);
                StartTurnTimer();
                EventBus.RaiseShowCombatMessage("BATTLE START!");
            });
        }

        public void SetPlayerTurn()
        {
            if (playerUnit != null && playerUnit.IsStunned)
            {
                currentState = BattleState.EnemyTurn;
                UIManager.Instance.SetTurnText("STUNNED!");
                UIManager.Instance.SetButtonsActive(false);
                FloatingDamageText.Spawn(playerUnit.transform.position, "STUNNED!", Color.red);
                StartCoroutine(SkipStunnedTurn());
                return;
            }

            currentState = BattleState.PlayerTurn;
            StartTurnTimer();
        }

        private IEnumerator SkipStunnedTurn()
        {
            EventBus.RaiseShowCombatMessage("PLAYER IS STUNNED! TURN SKIPPED!");
            yield return new WaitForSeconds(1.5f);
            TurnManager.Instance.EndPlayerTurn();
        }

        public void ResumeFromPause()
        {
            if (currentState == BattleState.PlayerTurn)
            {
                UIManager.Instance?.SetButtonsActive(true);
                UIManager.Instance?.SetTurnText("YOUR TURN");
                StartTurnTimer();
            }
            else if (currentState == BattleState.EnemyTurn)
            {
                UIManager.Instance?.SetButtonsActive(false);
                UIManager.Instance?.SetTurnText("ENEMY TURN...");
            }
        }

        private void StartTurnTimer()
        {
            turnTimer = turnTimeLimit;
            timerActive = true;
        }

        public void ExecutePlayerAction(string actionType, SkillData skill = null)
        {
            if (currentState != BattleState.PlayerTurn) return;
            if (playerUnit == null || enemyUnit == null) return;

            timerActive = false;
            currentState = BattleState.EnemyTurn;
            UIManager.Instance.SetButtonsActive(false);
            UIManager.Instance.SetTurnText("");

            switch (actionType)
            {
                case "Attack":
                    SkillSystem.Instance.ExecuteSkill(null, playerUnit, enemyUnit);
                    break;

                case "Skill":
                    SkillSystem.Instance.ExecuteSkill(skill, playerUnit, enemyUnit);
                    break;

                case "Defend":
                    playerUnit.SetBlocking(true);
                    EffectsManager.SpawnDefendEffect(playerUnit.transform.position);
                    EffectsManager.SpawnShockwave(playerUnit.transform.position, Color.cyan);
                    CameraShake.Instance?.Shake(0.08f, 0.03f, CameraShake.ShakePattern.Vibrate);
                    UIManager.Instance.SetShieldState(true, playerUnit.CurrentShieldState);
                    EventBus.RaiseShowCombatMessage("BRACE FOR IMPACT!");
                    break;
            }

            if (enemyUnit.IsDead)
            {
                StartCoroutine(DramaticDeathSequence(true));
                return;
            }

            UIManager.Instance.SetBattleStatus("ENEMY TURN...");
            TurnManager.Instance.EndPlayerTurn();
        }

        private IEnumerator DramaticDeathSequence(bool playerWon)
        {
            float prevScale = Time.timeScale;
            Time.timeScale = 0.15f;
            CameraShake.Instance?.Shake(0.3f, 0.2f, CameraShake.ShakePattern.Explosive);

            if (playerWon && enemyUnit != null)
            {
                EffectsManager.SpawnShockwave(enemyUnit.transform.position, Color.red, 3f);
                EffectsManager.SpawnEnemyDeathEffect(enemyUnit.transform.position);
                EffectsManager.SpawnHitParticles(enemyUnit.transform.position, Color.yellow, 30);
                EffectsManager.SpawnScreenFlash(Color.white, 0.4f);
                EventBus.RaisePlaySFX(AudioType.Explosion);
                EventBus.RaiseShowCombatMessage("ENEMY DEFEATED!");
            }

            yield return new WaitForSecondsRealtime(0.4f);
            Time.timeScale = prevScale;
            EventBus.RaiseSlowMotion(prevScale);

            EndBattle(playerWon);
        }

        public void EndBattle(bool playerWon)
        {
            if (isBattleEnding) return;
            isBattleEnding = true;

            timerActive = false;
            currentState = playerWon ? BattleState.Win : BattleState.Lose;
            endBattleTime = Time.unscaledTime;
            endBattleResult = playerWon;

            if (playerWon)
            {
                GameManager.Instance.AddScore(100);
                EventBus.RaisePlaySFX(AudioType.Explosion);
                UIManager.Instance.SetBattleStatus("VICTORY!");
                UIManager.Instance.ShowBattleResultUI(true);
                CameraShake.Instance?.Shake(0.4f, 0.2f, CameraShake.ShakePattern.Explosive);
                if (enemyUnit != null)
                    EffectsManager.SpawnEnemyDeathEffect(enemyUnit.transform.position);
                EffectsManager.SpawnVictoryEffect(playerUnit != null ? playerUnit.transform.position : Vector3.zero);
                EffectsManager.SpawnScreenFlash(GameColors.Victory, 0.5f);
                EventBus.RaiseShowCombatMessage("VICTORY! +100 SCORE");
            }
            else
            {
                UIManager.Instance.SetBattleStatus("DEFEATED...");
                UIManager.Instance.ShowBattleResultUI(false);
                if (playerUnit != null)
                    EffectsManager.SpawnEnemyDeathEffect(playerUnit.transform.position);
                EffectsManager.SpawnScreenFlash(Color.red, 0.6f);
                CameraShake.Instance?.Shake(0.6f, 0.3f, CameraShake.ShakePattern.Explosive);
                EventBus.RaiseShowCombatMessage("YOU WERE DEFEATED...");
            }

            EventBus.RaiseBattleResult(playerWon);

            try
            {
                if (BattleTransition.Instance != null)
                {
                    BattleTransition.Instance.PlayTransition(() =>
                    {
                        StopAllCoroutines();
                        FinishEndBattle(playerWon);
                    });
                }
                else
                {
                    FinishEndBattle(playerWon);
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[BattleManager] Transition failed: {ex.Message}");
                FinishEndBattle(playerWon);
            }
        }

        private void FinishEndBattle(bool playerWon)
        {
            if (hasFinishedEndBattle) return;
            hasFinishedEndBattle = true;

            endBattleTime = -1f;
            isBattleEnding = false;
            Time.timeScale = 1f;

            if (GameManager.Instance == null) return;

            EventBus.RaiseBattleEnded();
            if (UIManager.Instance != null)
            {
                UIManager.Instance.HideBattleUI();
                UIManager.Instance.HideBattleResultUI();
            }

            if (playerUnit != null)
                playerUnit.ClearStatusEffects();
            if (enemyUnit != null)
                enemyUnit.ClearStatusEffects();

            if (playerWon)
            {
                GameManager.Instance.SetState(GameState.Exploration);
                if (enemyUnit != null) Destroy(enemyUnit.gameObject);
                enemyUnit = null;
            }
            else
            {
                GameManager.Instance.SetState(GameState.GameOver);
                EventBus.RaisePlayerDied();
                if (UIManager.Instance != null)
                    UIManager.Instance.ShowGameOverUI();
            }

            currentState = BattleState.Idle;
        }
    }
}
