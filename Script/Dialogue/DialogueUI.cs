using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public class DialogueUI : MonoBehaviour
    {
        private GameObject panel;
        private Text speakerText;
        private Text dialogueText;
        private Image portraitImage;
        private GameObject choicePanel;
        private Button yesButton;
        private Button noButton;
        private GameObject emotionIndicator;

        private DialogueData currentData;
        private int currentLineIndex;
        private bool isTyping;
        private System.Action onComplete;
        private Coroutine typewriterCoroutine;

        public void BuildUI()
        {
            name = "DialogueUI";

            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            gameObject.AddComponent<CanvasScaler>();
            gameObject.AddComponent<GraphicRaycaster>();

            panel = CreatePanel("DialoguePanel", new Color(0f, 0f, 0f, 0.85f),
                new Vector2(800, 250), new Vector2(0.5f, 0.15f));

            GameObject panelBorder = new GameObject("PanelBorder", typeof(RectTransform), typeof(Image));
            panelBorder.transform.SetParent(panel.transform, false);
            RectTransform pbRt = panelBorder.GetComponent<RectTransform>();
            pbRt.anchorMin = Vector2.zero;
            pbRt.anchorMax = Vector2.one;
            pbRt.sizeDelta = new Vector2(4, 4);
            Image pbImg = panelBorder.GetComponent<Image>();
            pbImg.color = new Color(0.2f, 0.9f, 0.8f, 0.3f);
            pbImg.raycastTarget = false;

            portraitImage = CreateImage("Portrait", new Color(1f, 1f, 1f, 1f),
                new Vector2(100, 100), new Vector2(-300, 0));
            portraitImage.transform.SetParent(panel.transform, false);

            GameObject portraitBorder = new GameObject("PortraitBorder", typeof(RectTransform), typeof(Image));
            portraitBorder.transform.SetParent(portraitImage.transform, false);
            RectTransform pBorderRt = portraitBorder.GetComponent<RectTransform>();
            pBorderRt.anchorMin = Vector2.zero;
            pBorderRt.anchorMax = Vector2.one;
            pBorderRt.sizeDelta = new Vector2(4, 4);
            Image pBorderImg = portraitBorder.GetComponent<Image>();
            pBorderImg.color = new Color(0.2f, 0.9f, 0.8f, 0.2f);
            pBorderImg.raycastTarget = false;

            speakerText = CreateText("SpeakerText", "???", 18, Color.gray,
                new Vector2(0, 60), new Vector2(0.5f, 0.5f));
            speakerText.transform.SetParent(panel.transform, false);

            emotionIndicator = new GameObject("EmotionIndicator", typeof(RectTransform), typeof(Text));
            emotionIndicator.transform.SetParent(panel.transform, false);
            RectTransform eiRt = emotionIndicator.GetComponent<RectTransform>();
            eiRt.anchoredPosition = new Vector2(250, 60);
            eiRt.sizeDelta = new Vector2(100, 20);
            Text eiText = emotionIndicator.GetComponent<Text>();
            eiText.fontSize = 11;
            eiText.color = new Color(0.5f, 0.6f, 0.8f);
            eiText.alignment = TextAnchor.MiddleRight;
            Font font = UIFontHelper.GetFont();
            if (font != null) eiText.font = font;

            dialogueText = CreateText("DialogueText", "", 22, Color.white,
                new Vector2(50, 0), new Vector2(0.5f, 0.5f));
            dialogueText.transform.SetParent(panel.transform, false);

            choicePanel = CreatePanel("ChoicePanel", new Color(0f, 0f, 0f, 0.9f),
                new Vector2(400, 120), new Vector2(0.5f, 0.35f));
            choicePanel.SetActive(false);

            yesButton = CreateButton("YesButton", "YES", new Vector2(-100, 0));
            yesButton.transform.SetParent(choicePanel.transform, false);
            noButton = CreateButton("NoButton", "NO", new Vector2(100, 0));
            noButton.transform.SetParent(choicePanel.transform, false);
        }

        public void StartDialogue(DialogueData data, System.Action callback)
        {
            currentData = data;
            currentLineIndex = 0;
            onComplete = callback;
            choicePanel.SetActive(false);
            ShowLine();
        }

        private void ShowLine()
        {
            if (currentData == null || currentLineIndex >= currentData.lines.Count)
            {
                onComplete?.Invoke();
                return;
            }

            DialogueLine line = currentData.lines[currentLineIndex];
            speakerText.text = line.speaker;

            Color speakerColor = Color.gray;
            if (line.speaker.Contains("Physician") || line.speaker.Contains("Doc"))
                speakerColor = new Color(0.3f, 1f, 0.5f);
            else if (line.speaker.Contains("System") || line.speaker.Contains("OPERATIVE"))
                speakerColor = new Color(0.2f, 0.9f, 0.8f);
            else if (line.speaker.Contains("???") || line.speaker.Contains("Enemy"))
                speakerColor = Color.red;
            speakerText.color = speakerColor;

            Text eiText = emotionIndicator.GetComponent<Text>();
            if (line.text.Contains("!"))
                eiText.text = "[EXCITED]";
            else if (line.text.Contains("?"))
                eiText.text = "[CURIOUS]";
            else if (line.text.Contains("..."))
                eiText.text = "[PENSIVE]";
            else if (line.text.Contains("careful") || line.text.Contains("danger"))
                eiText.text = "[WARNING]";
            else
                eiText.text = "[NEUTRAL]";

            if (line.portraitOverride != null)
                portraitImage.sprite = line.portraitOverride;
            else if (currentData.portrait != null)
                portraitImage.sprite = currentData.portrait;

            if (typewriterCoroutine != null)
                StopCoroutine(typewriterCoroutine);
            typewriterCoroutine = StartCoroutine(Typewriter(line.text));
        }

        private IEnumerator Typewriter(string text)
        {
            isTyping = true;
            dialogueText.text = "";
            foreach (char c in text)
            {
                dialogueText.text += c;
                yield return new WaitForSeconds(0.025f);
            }
            isTyping = false;
        }

        public void ShowConfirmation(string message, System.Action onYes, System.Action onNo)
        {
            dialogueText.text = message;
            speakerText.text = "SYSTEM";
            speakerText.color = new Color(0.2f, 0.9f, 0.8f);
            choicePanel.SetActive(true);

            Text eiText = emotionIndicator.GetComponent<Text>();
            eiText.text = "[CONFIRM]";

            yesButton.onClick.RemoveAllListeners();
            yesButton.onClick.AddListener(() => onYes?.Invoke());

            noButton.onClick.RemoveAllListeners();
            noButton.onClick.AddListener(() => onNo?.Invoke());
        }

        private void Update()
        {
            if (!gameObject.activeSelf) return;
            if (choicePanel.activeSelf) return;

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                if (isTyping)
                {
                    StopAllCoroutines();
                    isTyping = false;
                    if (currentData != null && currentLineIndex < currentData.lines.Count)
                        dialogueText.text = currentData.lines[currentLineIndex].text;
                }
                else
                {
                    currentLineIndex++;
                    if (currentData != null && currentLineIndex >= currentData.lines.Count)
                        onComplete?.Invoke();
                    else
                        ShowLine();
                }
            }
        }

        private GameObject CreatePanel(string name, Color color, Vector2 size, Vector2 anchorPos)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchorPos;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            obj.GetComponent<Image>().color = color;
            return obj;
        }

        private Text CreateText(string name, string text, int fontSize, Color color, Vector2 pos, Vector2 pivot)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Text));
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.sizeDelta = new Vector2(600, 40);
            rt.anchoredPosition = pos;
            rt.pivot = pivot;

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

        private Image CreateImage(string name, Color color, Vector2 size, Vector2 pos)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;

            Image img = obj.GetComponent<Image>();
            img.color = color;
            return img;
        }

        private Button CreateButton(string name, string text, Vector2 pos)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.sizeDelta = new Vector2(120, 40);
            rt.anchoredPosition = pos;

            obj.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f, 1f);

            GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textObj.transform.SetParent(obj.transform, false);
            Text txt = textObj.GetComponent<Text>();
            txt.text = text;
            txt.fontSize = 20;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            RectTransform txtRt = textObj.GetComponent<RectTransform>();
            txtRt.sizeDelta = new Vector2(120, 40);
            txtRt.anchoredPosition = Vector2.zero;

            Font font = UIFontHelper.GetFont();
            if (font != null) txt.font = font;

            return obj.GetComponent<Button>();
        }
    }
}
