using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace DistortionProtocol
{
    public class FadeController : MonoBehaviour
    {
        public static FadeController Instance { get; private set; }

        private Image fadeImage;
        private Canvas canvas;
        private Color fadeColor = Color.black;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
            gameObject.AddComponent<CanvasScaler>();
            gameObject.AddComponent<GraphicRaycaster>();

            GameObject imgObj = new GameObject("FadeImage", typeof(RectTransform), typeof(Image));
            imgObj.transform.SetParent(transform, false);
            RectTransform rt = imgObj.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(Screen.width, Screen.height);
            rt.anchoredPosition = Vector2.zero;

            fadeImage = imgObj.GetComponent<Image>();
            fadeImage.color = new Color(0f, 0f, 0f, 0f);
            fadeImage.raycastTarget = false;
        }

        public void FadeOut(float duration, System.Action onComplete)
        {
            if (fadeImage == null) { onComplete?.Invoke(); return; }
            StopAllCoroutines();
            StartCoroutine(Fade(0f, 1f, duration, onComplete, fadeColor));
        }

        public void FadeIn(float duration, System.Action onComplete)
        {
            if (fadeImage == null) { onComplete?.Invoke(); return; }
            StopAllCoroutines();
            StartCoroutine(Fade(1f, 0f, duration, onComplete, fadeColor));
        }

        public void Flash(float duration, System.Action onComplete)
        {
            if (fadeImage == null) { onComplete?.Invoke(); return; }
            StopAllCoroutines();
            StartCoroutine(FlashRoutine(duration, onComplete));
        }

        public void FadeOutColor(float duration, Color color, System.Action onComplete)
        {
            fadeColor = color;
            if (fadeImage == null) { onComplete?.Invoke(); return; }
            StopAllCoroutines();
            StartCoroutine(Fade(0f, 1f, duration, onComplete, color));
        }

        public void SetFadeColor(Color color)
        {
            fadeColor = color;
        }

        public void FadeToBlackFlash(float duration, System.Action onComplete)
        {
            StopAllCoroutines();
            StartCoroutine(FlashBlackRoutine(duration, onComplete));
        }

        private IEnumerator Fade(float from, float to, float duration, System.Action onComplete, Color color)
        {
            fadeImage.raycastTarget = true;
            fadeImage.color = new Color(color.r, color.g, color.b, from);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float alpha = Mathf.Lerp(from, to, elapsed / duration);
                fadeImage.color = new Color(color.r, color.g, color.b, alpha);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            fadeImage.color = new Color(color.r, color.g, color.b, to);
            fadeImage.raycastTarget = to > 0.5f;
            onComplete?.Invoke();
        }

        private IEnumerator FlashRoutine(float duration, System.Action onComplete)
        {
            fadeImage.raycastTarget = true;
            float halfDuration = duration * 0.5f;
            float elapsed = 0f;

            while (elapsed < halfDuration)
            {
                fadeImage.color = new Color(1f, 1f, 1f, Mathf.Lerp(0f, 1f, elapsed / halfDuration));
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < halfDuration)
            {
                fadeImage.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0f, elapsed / halfDuration));
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            fadeImage.color = new Color(0f, 0f, 0f, 0f);
            fadeImage.raycastTarget = false;
            onComplete?.Invoke();
        }

        private IEnumerator FlashBlackRoutine(float duration, System.Action onComplete)
        {
            fadeImage.raycastTarget = true;
            float third = duration * 0.33f;
            float elapsed = 0f;

            while (elapsed < third)
            {
                fadeImage.color = new Color(0f, 0f, 0f, Mathf.Lerp(0f, 1f, elapsed / third));
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            onComplete?.Invoke();

            elapsed = 0f;
            while (elapsed < third)
            {
                fadeImage.color = new Color(0f, 0f, 0f, 1f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < third)
            {
                fadeImage.color = new Color(0f, 0f, 0f, Mathf.Lerp(1f, 0f, elapsed / third));
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            fadeImage.color = new Color(0f, 0f, 0f, 0f);
            fadeImage.raycastTarget = false;
        }
    }
}
