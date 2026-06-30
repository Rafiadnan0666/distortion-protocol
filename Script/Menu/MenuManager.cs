using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

namespace DistortionProtocol
{
    public class MenuManager : MonoBehaviour
    {
        private Canvas menuCanvas;
        private bool isTransitioning;

        private void Awake()
        {
            menuCanvas = gameObject.AddComponent<Canvas>();
            menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            menuCanvas.sortingOrder = 100;
            gameObject.AddComponent<CanvasScaler>();
            gameObject.AddComponent<GraphicRaycaster>();
            BuildMenu();
        }

        private void BuildMenu()
        {
            GameObject bg = new GameObject("MenuBG", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(menuCanvas.transform, false);
            RectTransform bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            Image bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0.02f, 0.02f, 0.06f);

            GameObject gridOverlay = new GameObject("GridOverlay", typeof(RectTransform), typeof(Image));
            gridOverlay.transform.SetParent(menuCanvas.transform, false);
            RectTransform grRt = gridOverlay.GetComponent<RectTransform>();
            grRt.anchorMin = Vector2.zero;
            grRt.anchorMax = Vector2.one;
            grRt.sizeDelta = Vector2.zero;
            Image grImg = gridOverlay.GetComponent<Image>();
            grImg.color = new Color(0.1f, 0.1f, 0.15f, 0.3f);

            GameObject titleObj = new GameObject("Title", typeof(RectTransform), typeof(Text));
            titleObj.transform.SetParent(menuCanvas.transform, false);
            RectTransform tRt = titleObj.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0.5f, 0.5f);
            tRt.anchorMax = new Vector2(0.5f, 0.5f);
            tRt.sizeDelta = new Vector2(600, 120);
            tRt.anchoredPosition = new Vector2(0, 120);
            Text title = titleObj.GetComponent<Text>();
            title.text = "DISTORTION PROTOCOL";
            title.fontSize = 42;
            title.color = new Color(0.2f, 0.9f, 0.8f);
            title.alignment = TextAnchor.MiddleCenter;
            title.fontStyle = FontStyle.Bold;
            Font font = UIFontHelper.GetFont();
            if (font != null) title.font = font;

            GameObject subtitleObj = new GameObject("Subtitle", typeof(RectTransform), typeof(Text));
            subtitleObj.transform.SetParent(menuCanvas.transform, false);
            RectTransform sRt = subtitleObj.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.5f, 0.5f);
            sRt.anchorMax = new Vector2(0.5f, 0.5f);
            sRt.sizeDelta = new Vector2(400, 40);
            sRt.anchoredPosition = new Vector2(0, 80);
            Text subtitle = subtitleObj.GetComponent<Text>();
            subtitle.text = "A TURN-BASED TACTICAL RPG";
            subtitle.fontSize = 16;
            subtitle.color = new Color(0.5f, 0.6f, 0.8f);
            subtitle.alignment = TextAnchor.MiddleCenter;
            if (font != null) subtitle.font = font;

            CreateMenuButton("StartBtn", "START MISSION", new Vector2(0, -20), () => StartCoroutine(StartGame()));
            CreateMenuButton("ContinueBtn", "CONTINUE", new Vector2(0, -80), () => StartCoroutine(StartGame()));
            CreateMenuButton("QuitBtn", "QUIT", new Vector2(0, -140), () => QuitGame());
        }

        private IEnumerator StartGame()
        {
            if (isTransitioning) yield break;
            isTransitioning = true;

            Text[] texts = GetComponentsInChildren<Text>();
            foreach (var t in texts)
                t.text = "";

            GameObject fade = new GameObject("TransitionFade", typeof(RectTransform), typeof(Image));
            fade.transform.SetParent(menuCanvas.transform, false);
            RectTransform fRt = fade.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.sizeDelta = Vector2.zero;
            Image fImg = fade.GetComponent<Image>();
            fImg.color = new Color(0f, 0f, 0f, 0f);

            float elapsed = 0f;
            while (elapsed < 1f)
            {
                elapsed += Time.unscaledDeltaTime;
                fImg.color = new Color(0f, 0f, 0f, elapsed / 1f);
                yield return null;
            }

            SceneManager.LoadScene("main");
        }

        private void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private Button CreateMenuButton(string name, string label, Vector2 pos, UnityEngine.Events.UnityAction callback)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(menuCanvas.transform, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(280, 44);
            rt.anchoredPosition = pos;

            Image img = obj.GetComponent<Image>();
            img.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

            GameObject border = new GameObject("Border", typeof(RectTransform), typeof(Image));
            border.transform.SetParent(obj.transform, false);
            RectTransform bRt = border.GetComponent<RectTransform>();
            bRt.anchorMin = Vector2.zero;
            bRt.anchorMax = Vector2.one;
            bRt.sizeDelta = new Vector2(2, 2);
            Image bImg = border.GetComponent<Image>();
            bImg.color = new Color(0.2f, 0.9f, 0.8f, 0.3f);

            GameObject txtObj = new GameObject("Text", typeof(RectTransform), typeof(Text));
            txtObj.transform.SetParent(obj.transform, false);
            RectTransform txtRt = txtObj.GetComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.sizeDelta = Vector2.zero;
            Text txt = txtObj.GetComponent<Text>();
            txt.text = label;
            txt.fontSize = 20;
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

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                StartCoroutine(StartGame());
            if (Input.GetKeyDown(KeyCode.Escape))
                QuitGame();
        }
    }
}
