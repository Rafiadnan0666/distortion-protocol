using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace DistortionProtocol
{
    public class ObjectiveUI : MonoBehaviour
    {
        private Text objectiveText;
        private CanvasGroup canvasGroup;

        private void Awake()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30;
            gameObject.AddComponent<CanvasScaler>();
            gameObject.AddComponent<GraphicRaycaster>();

            canvasGroup = gameObject.AddComponent<CanvasGroup>();

            GameObject textObj = new GameObject("ObjectiveText", typeof(RectTransform), typeof(Text));
            textObj.transform.SetParent(transform, false);
            RectTransform rt = textObj.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(600, 100);
            rt.anchoredPosition = new Vector2(0, 100);
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);

            objectiveText = textObj.GetComponent<Text>();
            objectiveText.fontSize = 24;
            objectiveText.color = new Color(0.2f, 1f, 0.8f);
            objectiveText.alignment = TextAnchor.MiddleCenter;
            objectiveText.horizontalOverflow = HorizontalWrapMode.Wrap;
            Font font = UIFontHelper.GetFont();
            if (font != null) objectiveText.font = font;
        }

        public void ShowObjective(string text, float duration = 4f)
        {
            objectiveText.text = text;
            StartCoroutine(FadeInOut(duration));
        }

        private IEnumerator FadeInOut(float duration)
        {
            canvasGroup.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < 0.5f)
            {
                canvasGroup.alpha = elapsed / 0.5f;
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            canvasGroup.alpha = 1f;

            yield return new WaitForSecondsRealtime(duration);

            elapsed = 0f;
            while (elapsed < 0.5f)
            {
                canvasGroup.alpha = 1f - (elapsed / 0.5f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            canvasGroup.alpha = 0f;
        }
    }
}
