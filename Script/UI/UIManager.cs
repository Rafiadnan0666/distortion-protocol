using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

namespace DistortionProtocol
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        private GameObject hudCanvas;
        private GameObject battleCanvas;
        private GameObject gameOverCanvas;
        private GameObject warningCanvas;
        private GameObject notificationCanvas;
        private GameObject objectiveText;
        private GameObject scoreText;
        private GameObject combatMessageText;
        private GameObject skillPanel;
        private GameObject playerStatusPanel;
        private GameObject enemyStatusPanel;
        private GameObject battleResultCanvas;

        private HealthBar playerHealthBar;
        private HealthBar playerBattleBar;
        private HealthBar enemyHealthBar;
        private Text battleStatusText;
        private Text turnIndicator;
        private Text turnTimerText;
        private Text blockIndicatorText;
        private Text playerShieldText;
        private Text enemyShieldText;
        private GameObject pauseOverlay;
        private Text enemyNameText;
        private Text playerNameText;
        private Text timerText;
        private Button attackBtn;
        private Button defendBtn;
        private WarningUI warningUI;
        private Image battleBg;
        private List<Button> skillButtons = new List<Button>();
        private bool isInitialized;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            EventBus.OnGameStateChanged += HandleGameState;
            EventBus.OnShowCombatMessage += ShowCombatMessage;
            EventBus.OnShieldStateChanged += OnShieldStateChanged;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                EventBus.OnGameStateChanged -= HandleGameState;
                EventBus.OnShowCombatMessage -= ShowCombatMessage;
                EventBus.OnShieldStateChanged -= OnShieldStateChanged;
            }
        }

        private void OnShieldStateChanged(bool isPlayer, ShieldState state)
        {
            if (isPlayer && playerShieldText != null)
                UpdateShieldText(playerShieldText, state);
            else if (!isPlayer && enemyShieldText != null)
                UpdateShieldText(enemyShieldText, state);
        }

        private void UpdateShieldText(Text text, ShieldState state)
        {
            if (text == null) return;
            switch (state)
            {
                case ShieldState.Active:
                    text.text = "SHIELD: ACTIVE";
                    text.color = Color.cyan;
                    break;
                case ShieldState.Cracked:
                    text.text = "SHIELD: CRACKED!";
                    text.color = new Color(1f, 0.6f, 0f);
                    break;
                case ShieldState.TwiceBlocked:
                    text.text = "SHIELD: FRACTURED!!";
                    text.color = new Color(1f, 0.3f, 0f);
                    break;
                case ShieldState.Broken:
                    text.text = "SHIELD: BROKEN!";
                    text.color = Color.red;
                    break;
                default:
                    text.text = "";
                    break;
            }
        }

        public void SetShieldState(bool isPlayer, ShieldState state)
        {
            OnShieldStateChanged(isPlayer, state);
        }

        private void HandleGameState(GameState state)
        {
            if (state == GameState.Paused)
            {
                if (lastActiveState == GameState.Battle)
                    ShowPause();
                else
                    ShowExplorationPause();
            }
            else if (state == GameState.Battle)
            {
                lastActiveState = GameState.Battle;
                HidePause();
                HideExplorationPause();
            }
            else if (state == GameState.Exploration)
            {
                lastActiveState = GameState.Exploration;
                HidePause();
                HideExplorationPause();
            }
            else if (state == GameState.GameOver)
            {
                HidePause();
                HideExplorationPause();
                if (!gameOverCanvas.activeSelf)
                    ShowGameOverUI();
                return;
            }
            else if (state == GameState.Dialogue || state == GameState.Cutscene)
            {
                if (lastActiveState != GameState.Battle)
                    lastActiveState = GameState.Exploration;
                HidePause();
                HideExplorationPause();
            }
        }

        private void Start()
        {
            BuildHUD();
            BuildBattleUI();
            BuildNotificationCanvas();
            BuildGameOverUI();
            BuildBattleResultUI();
            BuildWarningUI();
            BuildCombatMessage();
            BuildExplorationPause();
            ShowObjective("OBJECTIVE: FIND AND DESTROY THE DISTORTION CORE");
            isInitialized = true;
        }

        private void BuildCombatMessage()
        {
            combatMessageText = new GameObject("CombatMessage", typeof(RectTransform), typeof(Text));
            combatMessageText.transform.SetParent(notificationCanvas.transform, false);
            RectTransform rt = combatMessageText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(500, 60);
            rt.anchoredPosition = new Vector2(0, -250);

            Text txt = combatMessageText.GetComponent<Text>();
            txt.text = "";
            txt.fontSize = 22;
            txt.color = new Color(1f, 0.8f, 0.2f);
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.fontStyle = FontStyle.Bold;
            Font font = UIFontHelper.GetFont();
            if (font != null) txt.font = font;

            combatMessageText.SetActive(false);
        }

        public void ShowCombatMessage(string msg)
        {
            if (combatMessageText == null) return;
            StopCoroutine("CombatMessageRoutine");
            StartCoroutine(CombatMessageRoutine(msg));
        }

        private IEnumerator CombatMessageRoutine(string msg)
        {
            Text txt = combatMessageText.GetComponent<Text>();
            txt.text = msg;
            combatMessageText.SetActive(true);

            CanvasGroup cg = combatMessageText.GetComponent<CanvasGroup>();
            if (cg == null) cg = combatMessageText.AddComponent<CanvasGroup>();

            cg.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                cg.alpha = elapsed / 0.3f;
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            cg.alpha = 1f;

            yield return new WaitForSecondsRealtime(1.2f);

            elapsed = 0f;
            while (elapsed < 0.5f)
            {
                cg.alpha = 1f - (elapsed / 0.5f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            cg.alpha = 0f;
            combatMessageText.SetActive(false);
        }

        private void BuildHUD()
        {
            hudCanvas = new GameObject("HUDCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            hudCanvas.transform.SetParent(transform);
            Canvas hudCanvasComponent = hudCanvas.GetComponent<Canvas>();
            hudCanvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
            hudCanvasComponent.sortingOrder = 10;

            GameObject healthBarObj = new GameObject("PlayerHealthBar", typeof(RectTransform));
            healthBarObj.transform.SetParent(hudCanvas.transform, false);
            playerHealthBar = healthBarObj.AddComponent<HealthBar>();
            playerHealthBar.Build(new Vector2(20, -20), new Vector2(300, 25), "HP", true);
            playerHealthBar.SetGlowColor(GameColors.Heal);
            RectTransform hbRt = healthBarObj.GetComponent<RectTransform>();
            hbRt.anchorMin = new Vector2(0, 1);
            hbRt.anchorMax = new Vector2(0, 1);
            hbRt.pivot = new Vector2(0, 1);
            hbRt.anchoredPosition = new Vector2(20, -20);

            objectiveText = CreateHUDText("ObjectiveText", "", 18, GameColors.Accent,
                new Vector2(0, -20), new Vector2(0.5f, 1f), 800);
            objectiveText.transform.SetParent(hudCanvas.transform, false);

            GameObject timerObj = CreateHUDText("TimerText", "", 22, GameColors.Accent,
                new Vector2(0, -50), new Vector2(0.5f, 1f), 200);
            timerObj.transform.SetParent(hudCanvas.transform, false);
            timerText = timerObj.GetComponent<Text>();
            if (timerText != null) timerText.fontStyle = FontStyle.Bold;

            scoreText = CreateHUDText("ScoreText", "SCORE: 0", 14, new Color(0.5f, 0.6f, 0.8f),
                new Vector2(-20, -20), new Vector2(1f, 0f), 200);
            scoreText.transform.SetParent(hudCanvas.transform, false);

            EventBus.OnPlayerHealthChanged += (pct) =>
            {
                playerHealthBar?.SetValue(pct);
                if (playerBattleBar != null) playerBattleBar.SetValue(pct);
            };
            EventBus.OnScoreChanged += (score, high) =>
            {
                if (scoreText != null)
                    scoreText.GetComponent<Text>().text = $"SCORE: {score}";
            };
        }

        private void BuildBattleUI()
        {
            battleCanvas = new GameObject("BattleCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            battleCanvas.transform.SetParent(transform);
            Canvas battleCanvasComponent = battleCanvas.GetComponent<Canvas>();
            battleCanvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
            battleCanvasComponent.sortingOrder = 20;
            CanvasScaler bScaler = battleCanvas.GetComponent<CanvasScaler>();
            bScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            bScaler.scaleFactor = 1f;
            battleCanvas.SetActive(false);

            GameObject bg = new GameObject("BattleBG", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(battleCanvas.transform, false);
            RectTransform bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            bgRt.anchoredPosition = Vector2.zero;
            battleBg = bg.GetComponent<Image>();
            battleBg.color = new Color(GameColors.ScreenDark.r, GameColors.ScreenDark.g, GameColors.ScreenDark.b, 0.95f);
            battleBg.raycastTarget = false;

            GameObject border = new GameObject("Border", typeof(RectTransform), typeof(Image));
            border.transform.SetParent(battleCanvas.transform, false);
            RectTransform borderRt = border.GetComponent<RectTransform>();
            borderRt.anchorMin = Vector2.zero;
            borderRt.anchorMax = Vector2.one;
            borderRt.sizeDelta = new Vector2(-20, -20);
            borderRt.anchoredPosition = Vector2.zero;
            Image borderImg = border.GetComponent<Image>();
            borderImg.color = new Color(GameColors.Accent.r, GameColors.Accent.g, GameColors.Accent.b, 0.15f);
            borderImg.type = Image.Type.Sliced;
            borderImg.raycastTarget = false;

            enemyHealthBar = CreateHealthBarOnCanvas(battleCanvas.transform, "EnemyHealthBar",
                new Vector2(0, -60), new Vector2(400, 20));
            enemyHealthBar.SetGlowColor(new Color(1f, 0.3f, 0.3f));
            RectTransform eRt = enemyHealthBar.GetComponent<RectTransform>();
            eRt.anchorMin = new Vector2(0.5f, 1f);
            eRt.anchorMax = new Vector2(0.5f, 1f);
            eRt.pivot = new Vector2(0.5f, 1f);
            eRt.anchoredPosition = new Vector2(0, -60);

            enemyShieldText = CreateBattleText("EnemyShield", "", 12, Color.cyan,
                new Vector2(0, -85), new Vector2(0.5f, 1f), battleCanvas.transform).GetComponent<Text>();
            enemyShieldText.fontStyle = FontStyle.Bold;

            GameObject enemyNameObj = new GameObject("EnemyName", typeof(RectTransform), typeof(Text));
            enemyNameObj.transform.SetParent(battleCanvas.transform, false);
            RectTransform enRt = enemyNameObj.GetComponent<RectTransform>();
            enRt.anchorMin = new Vector2(0.5f, 1f);
            enRt.anchorMax = new Vector2(0.5f, 1f);
            enRt.pivot = new Vector2(0.5f, 1f);
            enRt.anchoredPosition = new Vector2(0, -35);
            enemyNameText = enemyNameObj.GetComponent<Text>();
            enemyNameText.text = "ENEMY";
            enemyNameText.fontSize = 22;
            enemyNameText.color = GameColors.Danger;
            enemyNameText.alignment = TextAnchor.MiddleCenter;
            enemyNameText.fontStyle = FontStyle.Bold;
            enemyNameText.font = UIFontHelper.GetFont();

            GameObject playerNameObj = new GameObject("PlayerName", typeof(RectTransform), typeof(Text));
            playerNameObj.transform.SetParent(battleCanvas.transform, false);
            RectTransform pnRt = playerNameObj.GetComponent<RectTransform>();
            pnRt.anchorMin = new Vector2(0.5f, 0f);
            pnRt.anchorMax = new Vector2(0.5f, 0f);
            pnRt.pivot = new Vector2(0.5f, 0f);
            pnRt.anchoredPosition = new Vector2(0, 235);
            playerNameText = playerNameObj.GetComponent<Text>();
            playerNameText.text = "PLAYER";
            playerNameText.fontSize = 22;
            playerNameText.color = new Color(0.3f, 1f, 0.3f);
            playerNameText.alignment = TextAnchor.MiddleCenter;
            playerNameText.fontStyle = FontStyle.Bold;
            playerNameText.font = UIFontHelper.GetFont();

            playerShieldText = CreateBattleText("PlayerShield", "", 12, Color.cyan,
                new Vector2(0, 218), new Vector2(0.5f, 0f), battleCanvas.transform).GetComponent<Text>();
            playerShieldText.fontStyle = FontStyle.Bold;

            GameObject playerHealthObj = new GameObject("PlayerBattleHealthBar", typeof(RectTransform));
            playerHealthObj.transform.SetParent(battleCanvas.transform, false);
            playerBattleBar = playerHealthObj.AddComponent<HealthBar>();
            playerBattleBar.Build(new Vector2(0, 195), new Vector2(300, 20), "", true);
            playerBattleBar.SetGlowColor(new Color(0.2f, 1f, 0.6f));
            RectTransform phRt = playerHealthObj.GetComponent<RectTransform>();
            phRt.anchorMin = new Vector2(0.5f, 0f);
            phRt.anchorMax = new Vector2(0.5f, 0f);
            phRt.pivot = new Vector2(0.5f, 0f);
            phRt.anchoredPosition = new Vector2(0, 195);
            playerBattleBar.SetMaxValue(100);
            playerBattleBar.SetValue(1f);

            turnIndicator = CreateBattleText("TurnIndicator", "", 26, new Color(0.3f, 1f, 0.8f),
                new Vector2(0, 80), new Vector2(0.5f, 0.5f), battleCanvas.transform);
            turnIndicator.fontStyle = FontStyle.Bold;

            battleStatusText = CreateBattleText("BattleStatus", "", 16, new Color(0.5f, 0.5f, 0.7f),
                new Vector2(0, -200), new Vector2(0.5f, 0.5f), battleCanvas.transform);

            turnTimerText = CreateBattleText("TurnTimer", "", 24, Color.white,
                new Vector2(0, 30), new Vector2(0.5f, 0.5f), battleCanvas.transform);
            turnTimerText.fontStyle = FontStyle.Bold;

            blockIndicatorText = CreateBattleText("BlockIndicator", "", 16, Color.cyan,
                new Vector2(0, 175), new Vector2(0.5f, 0.5f), battleCanvas.transform);
            blockIndicatorText.fontStyle = FontStyle.Bold;

            pauseOverlay = new GameObject("PauseOverlay", typeof(RectTransform), typeof(Image));
            pauseOverlay.transform.SetParent(battleCanvas.transform, false);
            RectTransform pRt = pauseOverlay.GetComponent<RectTransform>();
            pRt.anchorMin = Vector2.zero;
            pRt.anchorMax = Vector2.one;
            pRt.sizeDelta = Vector2.zero;
            Image pImg = pauseOverlay.GetComponent<Image>();
            pImg.color = new Color(0f, 0f, 0f, 0.85f);
            pImg.raycastTarget = false;
            Text pauseText = CreateBattleText("PauseText", "PAUSED", 42, GameColors.Accent,
                new Vector2(0, 100), new Vector2(0.5f, 0.5f), pauseOverlay.transform);
            pauseText.fontStyle = FontStyle.Bold;

            Text pauseHint = CreateBattleText("PauseHint", "Press ESC to resume", 16, new Color(0.5f, 0.5f, 0.6f),
                new Vector2(0, 60), new Vector2(0.5f, 0.5f), pauseOverlay.transform);

            CreatePauseButton(pauseOverlay.transform, "ResumeBtn", "RESUME", new Vector2(0, 10),
                () => GameManager.Instance.SetState(GameState.Battle));
            CreatePauseButton(pauseOverlay.transform, "RetryBtn", "RETRY", new Vector2(0, -50),
                () => GameManager.Instance.RestartGame());
            CreatePauseButton(pauseOverlay.transform, "MainMenuBtn", "MAIN MENU", new Vector2(0, -110),
                () => { Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); });
            pauseOverlay.SetActive(false);

            attackBtn = CreateBattleButton("AttackBtn", "ATTACK", new Vector2(-150, 70),
                () => BattleManager.Instance?.ExecutePlayerAction("Attack"));
            defendBtn = CreateBattleButton("DefendBtn", "DEFEND", new Vector2(150, 70),
                () => BattleManager.Instance?.ExecutePlayerAction("Defend"));

            Text atkText = attackBtn.GetComponentInChildren<Text>();
            if (atkText != null) atkText.text = "ATTACK\n<size=12>RANDOM STRIKE</size>";

            Text defText = defendBtn.GetComponentInChildren<Text>();
            if (defText != null) defText.text = "DEFEND\n<size=12>BLOCK & BRACE</size>";

            skillPanel = new GameObject("SkillPanel", typeof(RectTransform));
            skillPanel.transform.SetParent(battleCanvas.transform, false);
            RectTransform spRt = skillPanel.GetComponent<RectTransform>();
            spRt.anchorMin = new Vector2(0.5f, 0f);
            spRt.anchorMax = new Vector2(0.5f, 0f);
            spRt.pivot = new Vector2(0.5f, 0f);
            spRt.anchoredPosition = new Vector2(0, 135);
            spRt.sizeDelta = new Vector2(520, 50);
        }

        private void BuildSkillButtons(BattleUnit player)
        {
            foreach (var btn in skillButtons)
                if (btn != null) Destroy(btn.gameObject);
            skillButtons.Clear();

            if (player == null || player.Skills == null || player.Skills.Count == 0) return;

            int count = Mathf.Min(player.Skills.Count, 4);
            float totalWidth = 480f;
            float spacing = totalWidth / (count + 1);
            float startX = -totalWidth * 0.5f;

            for (int i = 0; i < count; i++)
            {
                int idx = i;
                SkillData skill = player.Skills[i];
                float xPos = startX + spacing * (idx + 1);

                Color btnColor;
                Color textColor;
                string label;
                switch (skill.skillType)
                {
                    case SkillType.Attack:
                        btnColor = new Color(0.15f, 0.35f, 0.5f, 1f);
                        textColor = GameColors.SkillAttack;
                        label = $"{skill.skillName.ToUpper()}\n<size=9>DMG:{(int)skill.damage}</size>";
                        break;
                    case SkillType.Ultimate:
                        btnColor = new Color(0.5f, 0.15f, 0.1f, 1f);
                        textColor = GameColors.SkillUltimate;
                        label = $"<b>{skill.skillName.ToUpper()}</b>\n<size=9>ULT:{(int)skill.damage}</size>";
                        break;
                    case SkillType.Debuff:
                        btnColor = new Color(0.2f, 0.4f, 0.2f, 1f);
                        textColor = GameColors.Debuff;
                        label = $"{skill.skillName.ToUpper()}\n<size=9>DEBUFF:{(int)skill.damage}</size>";
                        break;
                    default:
                        btnColor = new Color(0.3f, 0.15f, 0.4f, 1f);
                        textColor = GameColors.SkillSpecial;
                        label = $"{skill.skillName.ToUpper()}\n<size=9>SKILL:{(int)skill.damage}</size>";
                        break;
                }

                Button btn = CreateBattleButton($"SkillBtn_{idx}", label, new Vector2(xPos, 135),
                    () => BattleManager.Instance?.ExecutePlayerAction("Skill", skill), 100, 44);
                skillButtons.Add(btn);

                Text txt = btn.GetComponentInChildren<Text>();
                if (txt != null)
                {
                    txt.fontSize = 11;
                    txt.color = textColor;
                    txt.lineSpacing = 0.9f;
                }

                Image img = btn.GetComponent<Image>();
                if (img != null)
                {
                    img.color = btnColor;
                    if (skill.skillType == SkillType.Ultimate)
                    {
                        GameObject glowBorder = new GameObject("UltimateGlow", typeof(RectTransform), typeof(Image));
                        glowBorder.transform.SetParent(btn.transform, false);
                        RectTransform gRt = glowBorder.GetComponent<RectTransform>();
                        gRt.anchorMin = Vector2.zero;
                        gRt.anchorMax = Vector2.one;
                        gRt.sizeDelta = new Vector2(4, 4);
                        Image gImg = glowBorder.GetComponent<Image>();
                        gImg.color = new Color(1f, 0.7f, 0.1f, 0.5f);
                        gImg.raycastTarget = false;
                    }
                }
            }
        }

        private void BuildBattleResultUI()
        {
            battleResultCanvas = new GameObject("BattleResultCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            battleResultCanvas.transform.SetParent(transform);
            Canvas brCanvas = battleResultCanvas.GetComponent<Canvas>();
            brCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            brCanvas.sortingOrder = 50;
            battleResultCanvas.SetActive(false);

            GameObject bg = new GameObject("ResultBG", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(battleResultCanvas.transform, false);
            RectTransform bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            Image bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.7f);
        }

        public void ShowBattleResultUI(bool won)
        {
            if (battleResultCanvas == null) return;
            battleResultCanvas.SetActive(true);

            foreach (Transform child in battleResultCanvas.transform)
                if (child.name != "ResultBG") Destroy(child.gameObject);

            string resultText = won ? "VICTORY" : "DEFEATED";
            Color resultColor = won ? GameColors.Victory : GameColors.Danger;

            Text resultTitle = CreateBattleText("ResultTitle", resultText, 48, resultColor,
                new Vector2(0, 30), new Vector2(0.5f, 0.5f), battleResultCanvas.transform);
            resultTitle.fontStyle = FontStyle.Bold;

            if (won)
            {
                CreateBattleText("ScoreReward", "+100 SCORE", 22, GameColors.Gold,
                    new Vector2(0, -20), new Vector2(0.5f, 0.5f), battleResultCanvas.transform);
            }

            StartCoroutine(ResultFadeRoutine());
        }

        private IEnumerator ResultFadeRoutine()
        {
            if (battleResultCanvas == null) yield break;
            CanvasGroup cg = battleResultCanvas.GetComponent<CanvasGroup>();
            if (cg == null) cg = battleResultCanvas.AddComponent<CanvasGroup>();
            cg.alpha = 0f;

            float elapsed = 0f;
            while (elapsed < 0.5f)
            {
                cg.alpha = elapsed / 0.5f;
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            cg.alpha = 1f;

            yield return new WaitForSecondsRealtime(2f);

            elapsed = 0f;
            while (elapsed < 0.5f)
            {
                cg.alpha = 1f - (elapsed / 0.5f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            cg.alpha = 0f;
        }

        public void HideBattleResultUI()
        {
            if (battleResultCanvas != null)
                battleResultCanvas.SetActive(false);
        }

        private void BuildGameOverUI()
        {
            gameOverCanvas = new GameObject("GameOverCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            gameOverCanvas.transform.SetParent(transform);
            Canvas goCanvasComponent = gameOverCanvas.GetComponent<Canvas>();
            goCanvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
            goCanvasComponent.sortingOrder = 100;
            gameOverCanvas.SetActive(false);

            GameObject bg = new GameObject("GameOverBG", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(gameOverCanvas.transform, false);
            RectTransform bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            Image bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.9f);

            Text titleText = CreateBattleText("GameOverTitle", "GAME OVER", 48, GameColors.Danger,
                new Vector2(0, 80), new Vector2(0.5f, 0.5f), gameOverCanvas.transform);
            titleText.fontStyle = FontStyle.Bold;

            Text scoreDisplay = CreateBattleText("FinalScore", "SCORE: 0", 22, GameColors.Gold,
                new Vector2(0, 25), new Vector2(0.5f, 0.5f), gameOverCanvas.transform);

            Text hintText = CreateBattleText("GameOverHint", "THE MISSION ENDS HERE...", 14, new Color(0.5f, 0.5f, 0.6f),
                new Vector2(0, -5), new Vector2(0.5f, 0.5f), gameOverCanvas.transform);

            CreateBattleButton("RetryBtn", "RETRY", new Vector2(-130, -70),
                () => GameManager.Instance?.RestartGame());
            CreateBattleButton("MainMenuBtn", "MAIN MENU", new Vector2(130, -70),
                () => { Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); });
            CreateBattleButton("QuitBtn", "QUIT", new Vector2(0, -130),
                () => GameManager.Instance?.QuitGame());
        }

        private void BuildWarningUI()
        {
            warningCanvas = new GameObject("WarningCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            warningCanvas.transform.SetParent(transform);
            Canvas wCanvas = warningCanvas.GetComponent<Canvas>();
            wCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            wCanvas.sortingOrder = 50;
            warningCanvas.SetActive(false);

            warningUI = warningCanvas.AddComponent<WarningUI>();
            warningUI.Build();
        }

        private void BuildNotificationCanvas()
        {
            notificationCanvas = new GameObject("NotificationCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            notificationCanvas.transform.SetParent(transform);
            Canvas nCanvas = notificationCanvas.GetComponent<Canvas>();
            nCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            nCanvas.sortingOrder = 25;
            CanvasScaler nScaler = notificationCanvas.GetComponent<CanvasScaler>();
            nScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            nScaler.scaleFactor = 1f;
        }

        public void ShowBattleUI(BattleUnit player, BattleUnit enemy)
        {
            battleCanvas.SetActive(true);
            hudCanvas.SetActive(false);

            if (enemyHealthBar != null)
            {
                enemyHealthBar.SetMaxValue(enemy.MaxHP);
                enemyHealthBar.SetValue(enemy.GetHpPercent());
            }

            Text enemyName = battleCanvas.transform.Find("EnemyName")?.GetComponent<Text>();
            if (enemyName != null) enemyName.text = enemy.UnitName.ToUpper();

            if (playerBattleBar != null)
            {
                playerBattleBar.SetMaxValue(player.MaxHP);
                playerBattleBar.SetValue(player.GetHpPercent());
            }

            Text playerName = battleCanvas.transform.Find("PlayerName")?.GetComponent<Text>();
            if (playerName != null) playerName.text = player.UnitName.ToUpper();

            BuildSkillButtons(player);

            SetBattleStatus("");
            SetTurnText("YOUR TURN");
            SetButtonsActive(true);
            SetBlockIndicator(false);
            SetShieldState(true, ShieldState.None);
            SetShieldState(false, ShieldState.None);
        }

        public void ShowBattleUIWithEffects(BattleUnit player, BattleUnit enemy)
        {
            ShowBattleUI(player, enemy);

            if (enemyNameText != null)
                StartCoroutine(EnemyNameReveal(enemy.UnitName.ToUpper()));

            CameraShake.Instance?.Shake(0.3f, 0.15f, CameraShake.ShakePattern.Explosive);
            EventBus.RaisePlaySFX(AudioType.Glitch);
            EffectsManager.SpawnScreenFlash(GameColors.Victory, 0.3f);
        }

        private IEnumerator EnemyNameReveal(string enemyName)
        {
            if (enemyNameText == null) yield break;

            Color originalColor = enemyNameText.color;
            int originalSize = enemyNameText.fontSize;

            enemyNameText.text = "???";
            enemyNameText.fontSize = 40;
            enemyNameText.color = Color.white;

            yield return new WaitForSeconds(0.5f);

            enemyNameText.text = enemyName;
            enemyNameText.fontSize = 40;
            enemyNameText.color = Color.red;

            CameraShake.Instance?.Shake(0.2f, 0.1f, CameraShake.ShakePattern.Explosive);

            float flashDuration = 0.5f;
            float elapsed = 0f;
            while (elapsed < flashDuration)
            {
                float t = elapsed / flashDuration;
                enemyNameText.fontSize = 40 + Mathf.RoundToInt(Mathf.Sin(t * Mathf.PI * 2) * 10f);
                enemyNameText.color = Color.Lerp(Color.red, new Color(1f, 0.8f, 0.2f), t);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            enemyNameText.fontSize = originalSize;
            enemyNameText.color = originalColor;
        }

        public void HideBattleUI()
        {
            if (battleCanvas != null) battleCanvas.SetActive(false);
            if (hudCanvas != null) hudCanvas.SetActive(true);
            foreach (var btn in skillButtons)
                if (btn != null) Destroy(btn.gameObject);
            skillButtons.Clear();
        }

        public void ShowGameOverUI()
        {
            if (gameOverCanvas == null) return;
            gameOverCanvas.SetActive(true);

            GameObject titleObj = gameOverCanvas.transform.Find("GameOverTitle")?.gameObject;
            if (titleObj != null)
            {
                Text title = titleObj.GetComponent<Text>();
                if (title != null) title.text = "GAME OVER";
            }

            GameObject scoreObj = gameOverCanvas.transform.Find("FinalScore")?.gameObject;
            if (scoreObj != null)
            {
                Text scoreDisplay = scoreObj.GetComponent<Text>();
                if (scoreDisplay != null && GameManager.Instance != null)
                    scoreDisplay.text = $"SCORE: {GameManager.Instance.GetScore()}";
            }

            GameObject hintObj = gameOverCanvas.transform.Find("GameOverHint")?.gameObject;
            if (hintObj != null)
            {
                Text hint = hintObj.GetComponent<Text>();
                if (hint != null) hint.text = "THE MISSION ENDS HERE...";
            }

            StopCoroutine(nameof(GameOverRoutine));
            StartCoroutine(GameOverRoutine());
        }

        public void ShowVictoryUI(int score)
        {
            if (gameOverCanvas == null) return;
            gameOverCanvas.SetActive(true);

            GameObject titleObj = gameOverCanvas.transform.Find("GameOverTitle")?.gameObject;
            if (titleObj != null)
            {
                Text title = titleObj.GetComponent<Text>();
                if (title != null)
                {
                    title.text = "VICTORY";
                    title.color = GameColors.Gold;
                }
            }

            GameObject scoreObj = gameOverCanvas.transform.Find("FinalScore")?.gameObject;
            if (scoreObj != null)
            {
                Text scoreDisplay = scoreObj.GetComponent<Text>();
                if (scoreDisplay != null)
                    scoreDisplay.text = $"FINAL SCORE: {score}";
            }

            GameObject hintObj = gameOverCanvas.transform.Find("GameOverHint")?.gameObject;
            if (hintObj != null)
            {
                Text hint = hintObj.GetComponent<Text>();
                if (hint != null) hint.text = "THE ZONE IS SAFE... FOR NOW";
            }

            StopCoroutine(nameof(GameOverRoutine));
            StartCoroutine(GameOverRoutine());
        }

        private IEnumerator GameOverRoutine()
        {
            if (gameOverCanvas == null) yield break;
            gameOverCanvas.SetActive(true);
            CanvasGroup cg = gameOverCanvas.GetComponent<CanvasGroup>();
            if (cg == null) cg = gameOverCanvas.AddComponent<CanvasGroup>();
            cg.alpha = 0f;

            float elapsed = 0f;
            while (elapsed < 1f)
            {
                cg.alpha = Mathf.SmoothStep(0, 1, elapsed / 1f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            cg.alpha = 1f;
        }

        public void HideGameOverUI()
        {
            gameOverCanvas.SetActive(false);
        }

        public void SetTurnText(string text)
        {
            if (turnIndicator != null)
            {
                turnIndicator.text = text;
                if (text == "YOUR TURN")
                {
                    turnIndicator.color = GameColors.Accent;
                    turnIndicator.fontSize = 26;
                }
                else if (text == "STUNNED!")
                {
                    turnIndicator.color = Color.red;
                    turnIndicator.fontSize = 30;
                }
                else if (text == "PAUSED")
                {
                    turnIndicator.color = Color.yellow;
                    turnIndicator.fontSize = 30;
                }
            }
        }

        public void SetTurnTimer(float timeLeft, float maxTime)
        {
            if (turnTimerText == null) return;
            int seconds = Mathf.CeilToInt(timeLeft);
            turnTimerText.text = seconds.ToString();
            turnTimerText.color = seconds <= 3 ? Color.red : Color.white;
            turnTimerText.fontSize = seconds <= 3 ? 32 : 24;

            if (seconds <= 3)
                turnTimerText.fontStyle = FontStyle.Bold;
        }

        public void SetBlockIndicator(bool active, string text = "BLOCK READY")
        {
            if (blockIndicatorText == null) return;
            blockIndicatorText.gameObject.SetActive(active);
            blockIndicatorText.text = text;
        }

        public void SetTurnHighlight(bool isPlayerTurn)
        {
            if (enemyNameText != null)
                enemyNameText.color = isPlayerTurn ? GameColors.Danger : GameColors.Gold;
            if (playerNameText != null)
                playerNameText.color = isPlayerTurn ? GameColors.Heal : new Color(0.5f, 0.5f, 0.5f);
        }

        private Button CreatePauseButton(Transform parent, string name, string label, Vector2 pos, UnityEngine.Events.UnityAction action)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(220, 40);
            rt.anchoredPosition = pos;

            Image img = obj.GetComponent<Image>();
            img.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);

            GameObject txtObj = new GameObject("Text", typeof(RectTransform), typeof(Text));
            txtObj.transform.SetParent(obj.transform, false);
            RectTransform txtRt = txtObj.GetComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.sizeDelta = Vector2.zero;
            Text txt = txtObj.GetComponent<Text>();
            txt.text = label;
            txt.fontSize = 18;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.fontStyle = FontStyle.Bold;
            Font font = UIFontHelper.GetFont();
            if (font != null) txt.font = font;

            Button btn = obj.GetComponent<Button>();
            btn.onClick.AddListener(action);
            btn.targetGraphic = img;
            return btn;
        }

        private GameObject explorationPauseOverlay;
        private GameState lastActiveState = GameState.Exploration;

        private void BuildExplorationPause()
        {
            if (hudCanvas == null) return;
            explorationPauseOverlay = new GameObject("ExplorationPause", typeof(RectTransform), typeof(Image));
            explorationPauseOverlay.transform.SetParent(hudCanvas.transform, false);
            RectTransform pRt = explorationPauseOverlay.GetComponent<RectTransform>();
            pRt.anchorMin = Vector2.zero;
            pRt.anchorMax = Vector2.one;
            pRt.sizeDelta = Vector2.zero;
            Image pImg = explorationPauseOverlay.GetComponent<Image>();
            pImg.color = new Color(0f, 0f, 0f, 0.85f);
            pImg.raycastTarget = false;

            GameObject pauseText = CreateHUDText("PauseText", "PAUSED", 42, GameColors.Accent,
                new Vector2(0, 100), new Vector2(0.5f, 0.5f), 400);
            pauseText.transform.SetParent(explorationPauseOverlay.transform, false);

            GameObject pauseHint = CreateHUDText("PauseHint", "Press ESC to resume | R to restart | M for menu", 16, new Color(0.5f, 0.5f, 0.6f),
                new Vector2(0, 60), new Vector2(0.5f, 0.5f), 600);
            pauseHint.transform.SetParent(explorationPauseOverlay.transform, false);

            explorationPauseOverlay.SetActive(false);
        }

        public void ShowExplorationPause()
        {
            if (explorationPauseOverlay == null) BuildExplorationPause();
            if (explorationPauseOverlay != null) explorationPauseOverlay.SetActive(true);
        }

        public void HideExplorationPause()
        {
            if (explorationPauseOverlay != null) explorationPauseOverlay.SetActive(false);
        }

        public void ShowPause()
        {
            if (pauseOverlay != null) pauseOverlay.SetActive(true);
            SetTurnText("PAUSED");
            SetButtonsActive(false);
        }

        public void HidePause()
        {
            if (pauseOverlay != null) pauseOverlay.SetActive(false);
            BattleManager.Instance?.ResumeFromPause();
        }

        public void SetBattleStatus(string text)
        {
            if (battleStatusText != null) battleStatusText.text = text;
        }

        public void SetButtonsActive(bool active)
        {
            if (attackBtn != null) attackBtn.gameObject.SetActive(active);
            if (defendBtn != null) defendBtn.gameObject.SetActive(active);
            foreach (var btn in skillButtons)
                if (btn != null) btn.gameObject.SetActive(active);
        }

        public void UpdateEnemyHealthBar(float percent)
        {
            if (enemyHealthBar != null)
            {
                enemyHealthBar.SetValue(percent);
                if (percent < 0.3f)
                    CameraShake.Instance?.Shake(0.1f, 0.05f, CameraShake.ShakePattern.Vibrate);
            }
        }

        private void Update()
        {
            if (MissionTimer.Instance != null && MissionTimer.Instance.IsRunning && timerText != null)
            {
                int seconds = Mathf.CeilToInt(MissionTimer.Instance.TimeRemaining);
                timerText.text = $"{seconds / 60}:{seconds % 60:D2}";
                if (seconds <= 15)
                {
                    timerText.color = seconds <= 5 ? GameColors.Danger : GameColors.Gold;
                    timerText.fontSize = seconds <= 5 ? 28 : 24;
                }
                else
                {
                    timerText.color = GameColors.Accent;
                    timerText.fontSize = 22;
                }
            }
            else if (timerText != null)
            {
                timerText.text = "";
            }

            HandleKeyboardInput();
        }

        private void HandleKeyboardInput()
        {
            GameState state = GameManager.Instance != null ? GameManager.Instance.GetState() : GameState.Exploration;

            if (state == GameState.GameOver)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                    GameManager.Instance?.RestartGame();
                else if (Input.GetKeyDown(KeyCode.Escape))
                {
                    Time.timeScale = 1f;
                    UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
                }
                else if (Input.GetKeyDown(KeyCode.Q))
                    GameManager.Instance?.QuitGame();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (state == GameState.Paused)
                {
                    GameState resumeState = lastActiveState == GameState.Battle ? GameState.Battle : GameState.Exploration;
                    GameManager.Instance?.SetState(resumeState);
                }
                else if (state == GameState.Exploration)
                    GameManager.Instance?.SetState(GameState.Paused);
            }

            if (state == GameState.Paused)
            {
                if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.F5))
                    GameManager.Instance?.RestartGame();
                if (Input.GetKeyDown(KeyCode.M))
                {
                    Time.timeScale = 1f;
                    UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
                }
            }
        }

        public void ShowObjective(string text)
        {
            if (objectiveText != null)
                objectiveText.GetComponent<Text>().text = text;
        }

        public void ShowWarning()
        {
            warningCanvas.SetActive(true);
        }

        public void HideWarning()
        {
            warningCanvas.SetActive(false);
        }

        public HealthBar GetPlayerHealthBar() => playerHealthBar;
        public HealthBar GetEnemyHealthBar() => enemyHealthBar;
        public WarningUI GetWarningUI() => warningUI;

        private Text CreateBattleText(string name, string text, int fontSize, Color color, Vector2 pos, Vector2 anchor, Transform parent = null)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Text));
            if (parent != null)
                obj.transform.SetParent(parent, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = new Vector2(600, 40);
            rt.anchoredPosition = pos;

            Text txt = obj.GetComponent<Text>();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            Font font = UIFontHelper.GetFont();
            if (font != null) txt.font = font;
            return txt;
        }

        private Button CreateBattleButton(string name, string label, Vector2 pos, UnityEngine.Events.UnityAction callback, float width = 160, float height = 50)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.SetParent(battleCanvas.transform, false);
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = pos;

            Image img = obj.GetComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.3f, 1f);

            GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textObj.transform.SetParent(obj.transform, false);
            RectTransform txtRt = textObj.GetComponent<RectTransform>();
            txtRt.anchorMin = new Vector2(0, 0);
            txtRt.anchorMax = new Vector2(1, 1);
            txtRt.sizeDelta = Vector2.zero;
            txtRt.anchoredPosition = Vector2.zero;
            Text txt = textObj.GetComponent<Text>();
            txt.text = label;
            txt.fontSize = 18;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.fontStyle = FontStyle.Bold;
            Font font = UIFontHelper.GetFont();
            if (font != null) txt.font = font;

            Button btn = obj.GetComponent<Button>();
            btn.onClick.AddListener(callback);
            btn.targetGraphic = img;
            return btn;
        }

        private HealthBar CreateHealthBarOnCanvas(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            HealthBar hb = obj.AddComponent<HealthBar>();
            hb.Build(pos, size, "", false);
            return hb;
        }

        private GameObject CreateHUDText(string name, string text, int fontSize, Color color,
            Vector2 pos, Vector2 anchor, float width)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Text));
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.SetParent(hudCanvas.transform, false);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = new Vector2(width, 30);
            rt.anchoredPosition = pos;

            Text txt = obj.GetComponent<Text>();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;

            Font font = UIFontHelper.GetFont();
            if (font != null) txt.font = font;

            return obj;
        }
    }
}
