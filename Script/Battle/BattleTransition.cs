using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class BattleTransition : MonoBehaviour
    {
        public static BattleTransition Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void PlayTransition(System.Action onComplete)
        {
            FadeController.Instance.FadeOutColor(0.5f, Color.black, () =>
            {
                onComplete?.Invoke();
                FadeController.Instance.FadeIn(0.5f, null);
            });
        }

        public void PlayGlitchTransition(System.Action onComplete)
        {
            CameraShake.Instance.Shake(0.4f, 0.2f, CameraShake.ShakePattern.Explosive);
            EffectsManager.SpawnScreenFlash(GameColors.Victory, 0.3f);
            FadeController.Instance.FadeOutColor(0.3f, GameColors.ScreenDark, () =>
            {
                onComplete?.Invoke();
                FadeController.Instance.FadeIn(0.3f, null);
            });
        }

        public void PlayFlashTransition(System.Action onComplete)
        {
            FadeController.Instance.Flash(0.2f, () =>
            {
                onComplete?.Invoke();
            });
        }

        public void PlayDramaticTransition(System.Action onMidpoint, System.Action onComplete)
        {
            FadeController.Instance.SetFadeColor(Color.black);
            FadeController.Instance.FadeOut(0.4f, () =>
            {
                CameraShake.Instance.Shake(0.3f, 0.15f, CameraShake.ShakePattern.Explosive);
                onMidpoint?.Invoke();
                FadeController.Instance.FadeIn(0.4f, () =>
                {
                    onComplete?.Invoke();
                });
            });
        }
    }
}
