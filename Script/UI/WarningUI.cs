using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace DistortionProtocol
{
    public class WarningUI : MonoBehaviour
    {
        private Text warningText;
        private Text countdownText;
        private CanvasGroup canvasGroup;

        public void Build()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 50;
                gameObject.AddComponent<CanvasScaler>();
                gameObject.AddComponent<GraphicRaycaster>();
            }

            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;

            GameObject warnObj = new GameObject("WarningText", typeof(RectTransform), typeof(Text));
            warnObj.transform.SetParent(transform, false);
            RectTransform wr = warnObj.GetComponent<RectTransform>();
            wr.sizeDelta = new Vector2(600, 80);
            wr.anchoredPosition = new Vector2(0, 50);
            wr.anchorMin = new Vector2(0.5f, 0.5f);
            wr.anchorMax = new Vector2(0.5f, 0.5f);

            warningText = warnObj.GetComponent<Text>();
            warningText.text = "RETURN TO MISSION AREA";
            warningText.fontSize = 40;
            warningText.color = Color.red;
            warningText.alignment = TextAnchor.MiddleCenter;
            warningText.fontStyle = FontStyle.Bold;

            GameObject countObj = new GameObject("CountdownText", typeof(RectTransform), typeof(Text));
            countObj.transform.SetParent(transform, false);
            RectTransform cr = countObj.GetComponent<RectTransform>();
            cr.sizeDelta = new Vector2(200, 100);
            cr.anchoredPosition = new Vector2(0, -50);
            cr.anchorMin = new Vector2(0.5f, 0.5f);
            cr.anchorMax = new Vector2(0.5f, 0.5f);

            countdownText = countObj.GetComponent<Text>();
            countdownText.text = "";
            countdownText.fontSize = 72;
            countdownText.color = Color.red;
            countdownText.alignment = TextAnchor.MiddleCenter;
            countdownText.fontStyle = FontStyle.Bold;

            Font font = UIFontHelper.GetFont();
            if (font != null)
            {
                warningText.font = font;
                countdownText.font = font;
            }

            EventBus.OnPlayerExitedBoundary += ShowWarning;
            EventBus.OnPlayerEnteredBoundary += HideWarning;
            EventBus.OnWarningCountdown += UpdateCountdown;
        }

        private void ShowWarning()
        {
            gameObject.SetActive(true);
            StartCoroutine(FadeIn());
        }

        private void HideWarning()
        {
            StartCoroutine(FadeOut());
            countdownText.text = "";
        }

        private void UpdateCountdown(int seconds)
        {
            countdownText.text = seconds.ToString();
        }

        private IEnumerator FadeIn()
        {
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                canvasGroup.alpha = elapsed / 0.3f;
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            canvasGroup.alpha = 1f;
        }

        private IEnumerator FadeOut()
        {
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                canvasGroup.alpha = 1f - (elapsed / 0.3f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            EventBus.OnPlayerExitedBoundary -= ShowWarning;
            EventBus.OnPlayerEnteredBoundary -= HideWarning;
            EventBus.OnWarningCountdown -= UpdateCountdown;
        }
    }
}
