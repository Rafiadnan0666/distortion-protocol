using UnityEngine;

namespace DistortionProtocol
{
    public class TurnManager : MonoBehaviour
    {
        public static TurnManager Instance { get; private set; }

        private BattleUnit playerUnit;
        private BattleUnit enemyUnit;
        private EnemyAI enemyAI;
        private bool isPlayerTurn;

        public bool IsPlayerTurn => isPlayerTurn;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Initialize(BattleUnit player, BattleUnit enemy)
        {
            playerUnit = player;
            enemyUnit = enemy;

            enemyAI = enemy.GetComponent<EnemyAI>();
            if (enemyAI == null) enemyAI = enemy.gameObject.AddComponent<EnemyAI>();
            enemyAI.Initialize(enemy, player);

            isPlayerTurn = true;
            UIManager.Instance.SetTurnText("YOUR TURN");
            UIManager.Instance.SetButtonsActive(true);
            UIManager.Instance.SetTurnHighlight(true);
            UIManager.Instance.ShowObjective($"{enemy.UnitName.ToUpper()} - {enemy.HP}/{enemy.MaxHP}");
            UIManager.Instance.SetShieldState(true, ShieldState.None);
            UIManager.Instance.SetShieldState(false, ShieldState.None);
        }

        public void StartPlayerTurn()
        {
            if (playerUnit == null || enemyUnit == null) return;

            isPlayerTurn = true;
            BattleManager.Instance.SetPlayerTurn();

            if (playerUnit.IsStunned) return;

            UIManager.Instance.SetTurnText("YOUR TURN");
            UIManager.Instance.SetButtonsActive(true);
            UIManager.Instance.SetBattleStatus("");
            UIManager.Instance.SetTurnHighlight(true);
            UIManager.Instance.SetBlockIndicator(false);
            EventBus.RaisePlaySFX(AudioType.UIBeep);
            EffectsManager.SpawnVictoryEffect(playerUnit.transform.position);
        }

        public void EndPlayerTurn()
        {
            isPlayerTurn = false;

            if (enemyUnit == null || enemyUnit.IsDead)
            {
                BattleManager.Instance.EndBattle(true);
                return;
            }

            UIManager.Instance.SetTurnHighlight(false);
            UIManager.Instance.SetTurnText("ENEMY TURN");
            UIManager.Instance.SetBattleStatus("ENEMY CHARGING...");
            EffectsManager.SpawnShockwave(enemyUnit.transform.position, Color.red, 1.5f);
            EventBus.RaisePlaySFX(AudioType.Warning);
            Invoke(nameof(ExecuteEnemyTurn), 0.8f);
        }

        private void ExecuteEnemyTurn()
        {
            if (enemyUnit == null || enemyUnit.IsDead)
            {
                BattleManager.Instance.EndBattle(true);
                return;
            }

            CameraShake.Instance?.Shake(0.1f, 0.05f, CameraShake.ShakePattern.Vibrate);

            if (enemyUnit.IsStunned)
            {
                FloatingDamageText.Spawn(enemyUnit.transform.position, "STUNNED!", Color.red);
                EventBus.RaiseShowCombatMessage("ENEMY IS STUNNED! SKIPPING TURN!");
                Invoke(nameof(StartPlayerTurn), 1f);
                return;
            }

            BattleAction action = enemyAI.DecideAction();
            enemyAI.ExecuteAction(action);

            if (playerUnit.IsDead)
            {
                BattleManager.Instance.EndBattle(false);
                return;
            }

            Invoke(nameof(StartPlayerTurn), 1.2f);
        }
    }
}
