using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class BossTrigger : MonoBehaviour
    {
        [Header("Boss Settings")]
        [SerializeField] private CoreData coreData;
        public Sprite corePropSprite;
        public Sprite bossSprite;
        public Sprite bossPropSprite;

        [Header("Dialogue")]
        [SerializeField] private DialogueData preBossDialogue;

        private bool triggered;

        public void SetCoreData(CoreData data) { coreData = data; }
        public void SetPreBossDialogue(DialogueData dialogue) { preBossDialogue = dialogue; }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (triggered) return;
            if (!other.CompareTag("Player")) return;
            if (GameManager.Instance.GetState() != GameState.Exploration) return;

            triggered = true;
            StartCoroutine(BossCutscene(other));
        }

        private IEnumerator BossCutscene(Collider2D player)
        {
            GameManager.Instance.SetState(GameState.Cutscene);
            EventBus.RaiseCutsceneStarted();
            EventBus.RaisePlaySFX(AudioType.Warning);

            UIManager.Instance.ShowObjective("WARNING: DISTORTION ENERGY SPIKE DETECTED");
            CameraShake.Instance.Shake(0.8f, 0.4f);
            yield return new WaitForSeconds(0.5f);

            CameraShake.Instance.Shake(0.5f, 0.3f);
            EventBus.RaisePlaySFX(AudioType.Glitch);

            if (preBossDialogue != null)
            {
                yield return StartCoroutine(PlayDialogueBlock(preBossDialogue));
            }

            FadeController.Instance.FadeOut(0.3f, null);
            yield return new WaitForSeconds(0.4f);

            Vector3 bossPos = transform.position + new Vector3(0f, 5f, 0f);
            GameObject boss = ProceduralCreatureBuilder.BuildBoss(coreData, bossPos, bossSprite, bossPropSprite);
            boss.tag = "Boss";

            EffectsManager.SpawnShockwave(bossPos, GameColors.Boss, 4f);
            EffectsManager.SpawnVictoryEffect(bossPos);

            CameraShake.Instance.Shake(1f, 0.5f);
            EffectsManager.SpawnScreenFlash(GameColors.Boss, 0.4f);
            EventBus.RaisePlaySFX(AudioType.Explosion);

            FadeController.Instance.FadeIn(0.3f, null);
            yield return new WaitForSeconds(0.5f);

            EventBus.RaisePlaySFX(AudioType.UIBeep);

            UIManager.Instance.ShowObjective($"BOSS: {coreData?.bossType ?? "DISTORTION GUARDIAN"}");

            BattleUnit playerUnit = player.GetComponent<BattleUnit>();
            BattleUnit bossUnit = boss.GetComponent<BattleUnit>();
            if (playerUnit != null && bossUnit != null)
            {
                yield return new WaitForSeconds(0.8f);

                CutsceneManager.Instance.PlayBattleStartCutscene(playerUnit, bossUnit, () =>
                {
                    GameManager.Instance.SetState(GameState.Battle);
                    BattleManager.Instance.StartBattle(playerUnit, bossUnit);
                });
            }
            else
            {
                EventBus.RaiseCutsceneEnded();
            }
        }

        private IEnumerator PlayDialogueBlock(DialogueData dialogue)
        {
            bool dialogueFinished = false;
            GameManager.Instance.SetState(GameState.Dialogue);

            DialogueManager.Instance.ShowDialogue(dialogue);

            yield return new WaitUntil(() =>
            {
                if (GameManager.Instance.GetState() == GameState.Exploration)
                {
                    dialogueFinished = true;
                    return true;
                }
                return false;
            });

            GameManager.Instance.SetState(GameState.Cutscene);
            yield return new WaitForSeconds(0.3f);
        }
    }
}
