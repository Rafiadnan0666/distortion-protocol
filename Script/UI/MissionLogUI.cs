using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public class MissionLogUI : MonoBehaviour
    {
        public static MissionLogUI Instance { get; private set; }

        private Canvas canvas;
        private CanvasGroup canvasGroup;
        private Text titleText;
        private Text bodyText;
        private Text subtitleText;
        private RawLineRenderer lineRenderer;

        private class RawLineRenderer
        {
            private List<GameObject> lines = new List<GameObject>();

            public void DrawLine(Vector2 start, Vector2 end, Transform parent, Color color)
            {
                GameObject line = new GameObject("Line", typeof(Image));
                line.transform.SetParent(parent, false);
                Image img = line.GetComponent<Image>();
                img.color = color;

                RectTransform rt = line.GetComponent<RectTransform>();
                Vector2 dir = (end - start);
                float length = dir.magnitude;
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

                rt.sizeDelta = new Vector2(length, 2);
                rt.anchoredPosition = start + dir * 0.5f;
                rt.localRotation = Quaternion.Euler(0, 0, angle);
                lines.Add(line);
            }

            public void Clear()
            {
                foreach (var l in lines) Destroy(l);
                lines.Clear();
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildUI();
        }

        private void BuildUI()
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 150;
            gameObject.AddComponent<CanvasScaler>();
            gameObject.AddComponent<GraphicRaycaster>();

            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;

            GameObject bg = new GameObject("MissionBG", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(transform, false);
            RectTransform bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            Image bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.92f);

            lineRenderer = new RawLineRenderer();

            titleText = CreateText("TitleText", "", 32, new Color(0.3f, 1f, 0.8f),
                new Vector2(0.5f, 0.5f), new Vector2(0, 120), 800, FontStyle.Bold);
            bodyText = CreateText("BodyText", "", 18, new Color(0.7f, 0.8f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0, 40), 700, FontStyle.Normal);
            subtitleText = CreateText("SubtitleText", "", 14, new Color(0.5f, 0.6f, 0.8f),
                new Vector2(0.5f, 0.5f), new Vector2(0, -60), 600, FontStyle.Italic);
        }

        private Text CreateText(string name, string text, int size, Color color, Vector2 anchor, Vector2 pos, float width, FontStyle style)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Text));
            obj.transform.SetParent(transform, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.sizeDelta = new Vector2(width, 40);
            rt.anchoredPosition = pos;

            Text txt = obj.GetComponent<Text>();
            txt.text = text;
            txt.fontSize = size;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.fontStyle = style;

            Font font = UIFontHelper.GetFont();
            if (font != null) txt.font = font;
            return txt;
        }

        public void ShowLog(string title, string body, string subtitle, float duration = 5f)
        {
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(LogSequence(title, body, subtitle, duration));
        }

        private IEnumerator LogSequence(string title, string body, string subtitle, float duration)
        {
            titleText.text = title;
            bodyText.text = body;
            subtitleText.text = subtitle;

            lineRenderer.Clear();
            float w = Screen.width * 0.6f;
            float h = 180;
            Vector2 tl = new Vector2(-w * 0.5f, h * 0.5f);
            Vector2 tr = new Vector2(w * 0.5f, h * 0.5f);
            Vector2 bl = new Vector2(-w * 0.5f, -h * 0.5f);
            Vector2 br = new Vector2(w * 0.5f, -h * 0.5f);

            Color glow = new Color(0.3f, 1f, 0.8f, 0.5f);
            lineRenderer.DrawLine(tl, tr, transform, glow);
            lineRenderer.DrawLine(tr, br, transform, glow);
            lineRenderer.DrawLine(br, bl, transform, glow);
            lineRenderer.DrawLine(bl, tl, transform, glow);

            canvasGroup.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < 0.8f)
            {
                canvasGroup.alpha = Mathf.SmoothStep(0, 1, elapsed / 0.8f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            canvasGroup.alpha = 1f;

            yield return new WaitForSecondsRealtime(duration);
            yield return new WaitForSecondsRealtime(0.5f);

            elapsed = 0f;
            while (elapsed < 0.6f)
            {
                canvasGroup.alpha = 1f - Mathf.SmoothStep(0, 1, elapsed / 0.6f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            canvasGroup.alpha = 0f;
            lineRenderer.Clear();
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
