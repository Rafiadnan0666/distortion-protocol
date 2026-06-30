using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class CutsceneManager : MonoBehaviour
    {
        public static CutsceneManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void PlayIntroCutscene()
        {
            StartCoroutine(IntroSequence());
        }

        private IEnumerator IntroSequence()
        {
            GameManager.Instance.SetState(GameState.Cutscene);
            EventBus.RaiseCutsceneStarted();

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Transform playerTransform = player != null ? player.transform : null;
            GameObject coreObj = GameObject.Find("DistortionCore");
            Transform coreTransform = coreObj != null ? coreObj.transform : null;

            GameObject highlightObj = null;
            if (playerTransform != null)
            {
                highlightObj = new GameObject("IntroHighlight");
                highlightObj.transform.position = playerTransform.position;
                SpriteRenderer hlSr = highlightObj.AddComponent<SpriteRenderer>();
                hlSr.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(new Color(GameColors.Accent.r, GameColors.Accent.g, GameColors.Accent.b, 0.4f), 32);
                hlSr.sortingOrder = 20;
                hlSr.color = new Color(0.3f, 1f, 0.8f, 0f);
            }

            CameraController camController = CameraController.Instance;
            Vector3 camStartPos = camController != null ? camController.transform.position : Vector3.zero;
            Vector3 playerPos = playerTransform != null ? playerTransform.position : Vector3.zero;

            Time.timeScale = 0f;
            EventBus.RaisePlaySFX(AudioType.Glitch);
            CameraShake.Instance.Shake(0.3f, 0.15f, CameraShake.ShakePattern.Explosive);
            yield return new WaitForSecondsRealtime(0.3f);

            float elapsed = 0f;
            float highlightDuration = 0.6f;
            while (elapsed < highlightDuration)
            {
                float t = elapsed / highlightDuration;
                if (highlightObj != null)
                {
                    SpriteRenderer hl = highlightObj.GetComponent<SpriteRenderer>();
                    hl.color = new Color(GameColors.Accent.r, GameColors.Accent.g, GameColors.Accent.b, Mathf.Sin(t * Mathf.PI * 2f) * 0.5f);
                    float s = 1f + Mathf.Sin(t * Mathf.PI * 4f) * 0.3f;
                    highlightObj.transform.localScale = Vector3.one * s;
                }
                if (camController != null && playerTransform != null)
                    camController.transform.position = Vector3.Lerp(camStartPos, playerPos + new Vector3(0, 0, -10f), t);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            if (highlightObj != null) Object.Destroy(highlightObj);
            Time.timeScale = 1f;

            FadeController.Instance.FadeOut(0.3f, null);
            yield return new WaitForSecondsRealtime(0.4f);
            FadeController.Instance.FadeIn(0.3f, null);
            MissionLogUI.Instance.ShowLog(
                "MISSION LOG // CLASSIFIED",
                "OPERATIVE ACTIVATED IN ZONE 17.\nA DISTORTION CORE HAS BEEN DETECTED.\n\nOBJECTIVE: LOCATE AND DESTROY THE CORE.\nWARNING: HOSTILE ENTITIES PATROL THE AREA.",
                "Press SPACE to interact. Navigate with WASD. | ESC to pause.",
                4f
            );
            yield return new WaitForSecondsRealtime(4f);

            if (coreTransform != null)
            {
                EffectsManager.SpawnScreenFlash(GameColors.Core, 0.3f);
                Vector3 coreCamTarget = coreTransform.position + new Vector3(0, 0, -10f);
                elapsed = 0f;
                float slideDuration = 1.5f;
                Vector3 slideStart = camController != null ? camController.transform.position : Vector3.zero;
                while (elapsed < slideDuration)
                {
                    float t = elapsed / slideDuration;
                    float smoothT = t * t * (3f - 2f * t);
                    if (camController != null)
                        camController.transform.position = Vector3.Lerp(slideStart, coreCamTarget, smoothT);
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
                if (camController != null)
                    camController.transform.position = coreCamTarget;

                EffectsManager.SpawnShockwave(coreTransform.position, GameColors.Core, 5f);
                EffectsManager.SpawnVictoryEffect(coreTransform.position);
                EventBus.RaisePlaySFX(AudioType.Glitch);
                CameraShake.Instance.Shake(0.6f, 0.3f, CameraShake.ShakePattern.Explosive);
                yield return new WaitForSecondsRealtime(0.8f);

                MissionLogUI.Instance.ShowLog(
                    "CORE SIGNAL LOCKED",
                    "DISTORTION CORE LOCATED.\nDESTROY IT TO STABILIZE THE ZONE.\nWAYPOINT NAVIGATION ENGAGED.",
                    "",
                    3f
                );
                yield return new WaitForSecondsRealtime(3f);
            }

            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            int npcCount = 0;
            foreach (GameObject go in allObjects)
            {
                if (go.GetComponent<NPCController>() != null || go.GetComponent<PhysicianNPC>() != null)
                {
                    GameObject marker = new GameObject("NpcMarker");
                    marker.transform.position = go.transform.position + new Vector3(0, 2.5f, 0);
                    SpriteRenderer mSr = marker.AddComponent<SpriteRenderer>();
                    mSr.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(Color.green, 12);
                    mSr.sortingOrder = 15;
                    mSr.color = new Color(0.3f, 1f, 0.3f, 0.6f);
                    Object.Destroy(marker, 4f);
                    npcCount++;
                    EffectsManager.SpawnDefendEffect(go.transform.position);
                    if (npcCount >= 5) break;
                }
            }

            if (npcCount > 0)
            {
                MissionLogUI.Instance.ShowLog(
                    "ALLIES DETECTED",
                    $"{npcCount} ALL{(npcCount > 1 ? "IES" : "Y")} LOCATED.\nSEEK THEM FOR INFORMATION, HEALING, AND AID.",
                    "Physician can heal you when you're near.",
                    2.5f
                );
                yield return new WaitForSecondsRealtime(2.5f);
            }

            CameraShake.Instance.Shake(0.5f, 0.2f, CameraShake.ShakePattern.Explosive);
            EventBus.RaisePlaySFX(AudioType.Glitch);

            MissionLogUI.Instance.ShowLog(
                "SYSTEM ONLINE",
                "COMBAT PROTOCOLS ACTIVE\nWAYPOINT SYSTEM ENGAGED\nFOLLOW THE SIGNAL TO THE CORE",
                "The distortion grows stronger...",
                3f
            );
            yield return new WaitForSecondsRealtime(3f);

            if (playerTransform != null && camController != null)
            {
                elapsed = 0f;
                float returnDuration = 0.8f;
                Vector3 returnStart = camController.transform.position;
                Vector3 returnTarget = playerTransform.position + new Vector3(0, 0, -10f);
                while (elapsed < returnDuration)
                {
                    float t = elapsed / returnDuration;
                    camController.transform.position = Vector3.Lerp(returnStart, returnTarget, t);
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }

            EventBus.RaiseShowMissionLog("", 0);
            EventBus.RaiseCutsceneEnded();
            GameManager.Instance.SetState(GameState.Exploration);
            EventBus.RaiseSetObjective("OBJECTIVE: FIND AND DESTROY THE DISTORTION CORE");
            UIManager.Instance.ShowObjective("OBJECTIVE: FIND AND DESTROY THE DISTORTION CORE");
        }

        public void PlayBattleStartCutscene(BattleUnit player, BattleUnit enemy, System.Action onComplete)
        {
            StartCoroutine(BattleStartSequence(player, enemy, onComplete));
        }

        private IEnumerator BattleStartSequence(BattleUnit player, BattleUnit enemy, System.Action onComplete)
        {
            GameManager.Instance.SetState(GameState.Cutscene);
            EventBus.RaiseCutsceneStarted();
            EventBus.RaisePlaySFX(AudioType.Glitch);

            CameraShake.Instance.Shake(0.5f, 0.25f, CameraShake.ShakePattern.Explosive);
            yield return new WaitForSeconds(0.3f);

            FadeController.Instance.FadeOut(0.3f, null);
            yield return new WaitForSeconds(0.4f);

            Vector3 flashPos = (player.transform.position + enemy.transform.position) * 0.5f;
            EffectsManager.SpawnVictoryEffect(flashPos);
            EffectsManager.SpawnShockwave(flashPos, Color.magenta, 3f);
            EffectsManager.SpawnScreenFlash(new Color(0.3f, 1f, 0.8f), 0.3f);

            FadeController.Instance.FadeIn(0.2f, null);
            yield return new WaitForSeconds(0.3f);

            CameraShake.Instance.Shake(0.4f, 0.2f, CameraShake.ShakePattern.Explosive);
            EffectsManager.SpawnHitParticles(flashPos, Color.magenta, 20);
            EventBus.RaisePlaySFX(AudioType.Attack);

            yield return new WaitForSeconds(0.5f);

            EventBus.RaiseCutsceneEnded();
            onComplete?.Invoke();
        }

        public void PlayOutroCutscene(System.Action onComplete = null)
        {
            StartCoroutine(OutroSequence(onComplete));
        }

        private IEnumerator OutroSequence(System.Action onComplete)
        {
            GameManager.Instance.SetState(GameState.Cutscene);
            EventBus.RaiseCutsceneStarted();
            EventBus.RaisePlaySFX(AudioType.CoreDestroyed);

            FadeController.Instance.SetFadeColor(Color.black);
            FadeController.Instance.FadeOut(1.5f, null);
            yield return new WaitForSecondsRealtime(1.8f);

            FadeController.Instance.FadeIn(0.5f, null);
            yield return new WaitForSecondsRealtime(0.6f);

            int finalScore = GameManager.Instance != null ? GameManager.Instance.GetScore() : 0;
            MissionLogUI.Instance.ShowLog(
                "MISSION COMPLETE",
                "DISTORTION CORE DESTROYED.\nTHE ZONE IS STABILIZING.\nREALITY ANCHOR RESTORED.",
                $"FINAL SCORE: {finalScore}",
                4f
            );
            yield return new WaitForSecondsRealtime(4.5f);

            FadeController.Instance.FadeOut(1f, null);
            yield return new WaitForSecondsRealtime(1.2f);

            EventBus.RaiseShowMissionLog("", 0);
            EventBus.RaiseCutsceneEnded();

            onComplete?.Invoke();

            GameManager.Instance.SetState(GameState.GameOver);
            UIManager.Instance.ShowVictoryUI(finalScore);
        }

        public void PlayBossCutscene(Transform bossPosition, System.Action onComplete)
        {
            StartCoroutine(BossSequence(bossPosition, onComplete));
        }

        private IEnumerator BossSequence(Transform bossPos, System.Action onComplete)
        {
            GameManager.Instance.SetState(GameState.Cutscene);
            EventBus.RaiseCutsceneStarted();
            EventBus.RaisePlaySFX(AudioType.BossSpawn);

            CameraController cameraController = FindObjectOfType<CameraController>();
            if (cameraController != null)
                cameraController.LookAt(bossPos.position, 1.5f);

            yield return new WaitForSeconds(2f);

            onComplete?.Invoke();
            EventBus.RaiseCutsceneEnded();
        }

        public void PlayBossAppearCutscene(Vector3 bossPos, string bossName, System.Action onBossSpawned)
        {
            StartCoroutine(BossAppearSequence(bossPos, bossName, onBossSpawned));
        }

        private IEnumerator BossAppearSequence(Vector3 bossPos, string bossName, System.Action onBossSpawned)
        {
            GameManager.Instance.SetState(GameState.Cutscene);
            EventBus.RaiseCutsceneStarted();

            EventBus.RaisePlaySFX(AudioType.Warning);
            UIManager.Instance.ShowObjective($"WARNING: {bossName.ToUpper()} DETECTED");

            CameraShake.Instance.Shake(0.8f, 0.5f, CameraShake.ShakePattern.Explosive);
            yield return new WaitForSeconds(1f);

            CameraController cameraController = FindObjectOfType<CameraController>();
            if (cameraController != null)
                cameraController.LookAt(bossPos, 2f);

            FadeController.Instance.FadeOutColor(0.5f, new Color(0.2f, 0f, 0f), null);
            yield return new WaitForSeconds(0.6f);

            onBossSpawned?.Invoke();

            EffectsManager.SpawnVictoryEffect(bossPos);
            EffectsManager.SpawnEnemyDeathEffect(bossPos);
            EffectsManager.SpawnShockwave(bossPos, Color.red, 4f);

            FadeController.Instance.FadeIn(0.3f, null);
            yield return new WaitForSeconds(0.5f);

            CameraShake.Instance.Shake(1f, 0.5f, CameraShake.ShakePattern.Explosive);
            EventBus.RaisePlaySFX(AudioType.Explosion);
            EffectsManager.SpawnHitParticles(bossPos, Color.red, 30);
            EffectsManager.SpawnScreenFlash(Color.red, 0.5f);

            yield return new WaitForSeconds(1f);

            EventBus.RaiseCutsceneEnded();
        }

        public void PlayDialogueCutscene(DialogueData dialogue, System.Action onComplete)
        {
            StartCoroutine(DialogueSequence(dialogue, onComplete));
        }

        private IEnumerator DialogueSequence(DialogueData dialogue, System.Action onComplete)
        {
            if (dialogue == null)
            {
                onComplete?.Invoke();
                yield break;
            }

            GameManager.Instance.SetState(GameState.Cutscene);
            EventBus.RaiseCutsceneStarted();

            DialogueManager.Instance.ShowDialogue(dialogue);

            yield return new WaitUntil(() => GameManager.Instance.GetState() == GameState.Exploration);

            EventBus.RaiseCutsceneEnded();
            onComplete?.Invoke();
        }
    }
}
