using UnityEngine;
using UnityEngine.UI;

namespace DistortionProtocol
{
    public class HealthBar : MonoBehaviour
    {
        private Image fillImage;
        private Image backgroundImage;
        private Image glowImage;
        private Image borderImage;
        private Text labelText;
        private Text valueText;
        private float maxValue = 100f;
        private float currentValue = 100f;
        private Color glowColor = new Color(0.2f, 1f, 0.2f);
        private bool showBorder;

        public void Build(Vector2 position, Vector2 size, string label, bool showBorderFrame = false)
        {
            showBorder = showBorderFrame;

            RectTransform rt = GetComponent<RectTransform>();
            if (rt == null) rt = gameObject.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(size.x + (showBorderFrame ? 12 : 8), size.y + (showBorderFrame ? 12 : 8));
            rt.anchoredPosition = position;

            backgroundImage = gameObject.AddComponent<Image>();
            backgroundImage.color = new Color(0.05f, 0.05f, 0.1f, 0.95f);

            if (showBorderFrame)
            {
                GameObject bgBorder = new GameObject("Border", typeof(RectTransform), typeof(Image));
                bgBorder.transform.SetParent(transform, false);
                RectTransform brRt = bgBorder.GetComponent<RectTransform>();
                brRt.sizeDelta = new Vector2(size.x + 8, size.y + 8);
                brRt.anchoredPosition = Vector2.zero;
                borderImage = bgBorder.GetComponent<Image>();
                borderImage.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);
                borderImage.type = Image.Type.Sliced;
            }

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            RectTransform fillRt = fill.GetComponent<RectTransform>();
            fillRt.SetParent(transform, false);
            fillRt.offsetMin = new Vector2(2, 2);
            fillRt.offsetMax = new Vector2(-2, -2);

            fillImage = fill.GetComponent<Image>();
            fillImage.color = new Color(0.2f, 1f, 0.2f, 1f);
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillAmount = 1f;

            GameObject glow = new GameObject("Glow", typeof(RectTransform), typeof(Image));
            glow.transform.SetParent(transform, false);
            RectTransform glowRt = glow.GetComponent<RectTransform>();
            glowRt.sizeDelta = size;
            glowRt.anchoredPosition = Vector2.zero;
            glowImage = glow.GetComponent<Image>();
            glowImage.color = new Color(0.2f, 1f, 0.2f, 0.15f);
            glowImage.raycastTarget = false;

            if (!string.IsNullOrEmpty(label))
            {
                GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
                RectTransform lblRt = lbl.GetComponent<RectTransform>();
                lblRt.SetParent(transform, false);
                lblRt.offsetMin = Vector2.zero;
                lblRt.offsetMax = Vector2.zero;

                labelText = lbl.GetComponent<Text>();
                labelText.text = label;
                labelText.fontSize = 12;
                labelText.color = new Color(0.5f, 0.6f, 0.8f);
                labelText.alignment = TextAnchor.UpperLeft;
                labelText.horizontalOverflow = HorizontalWrapMode.Overflow;
                Font font = UIFontHelper.GetFont();
                if (font != null) labelText.font = font;
            }

            GameObject valObj = new GameObject("Value", typeof(RectTransform), typeof(Text));
            RectTransform valRt = valObj.GetComponent<RectTransform>();
            valRt.SetParent(transform, false);
            valRt.offsetMin = Vector2.zero;
            valRt.offsetMax = Vector2.zero;
            valueText = valObj.GetComponent<Text>();
            valueText.text = "100";
            valueText.fontSize = 11;
            valueText.color = new Color(0.8f, 0.8f, 0.9f);
            valueText.alignment = TextAnchor.UpperRight;
            valueText.horizontalOverflow = HorizontalWrapMode.Overflow;
            Font font2 = UIFontHelper.GetFont();
            if (font2 != null) valueText.font = font2;
        }

        public void SetGlowColor(Color color)
        {
            glowColor = color;
            if (glowImage != null)
                glowImage.color = new Color(color.r, color.g, color.b, 0.15f);
        }

        public void SetMaxValue(float max)
        {
            maxValue = max;
            UpdateFill();
        }

        public void SetValue(float percent)
        {
            currentValue = percent * maxValue;
            UpdateFill();
        }

        public void SetValueDirect(float value)
        {
            currentValue = value;
            UpdateFill();
        }

        private void UpdateFill()
        {
            if (fillImage == null) return;
            float pct = maxValue > 0 ? currentValue / maxValue : 0f;
            fillImage.fillAmount = pct;

            if (pct > 0.5f)
                fillImage.color = new Color(0.2f, 1f, 0.2f, 1f);
            else if (pct > 0.25f)
                fillImage.color = new Color(1f, 0.8f, 0.2f, 1f);
            else
                fillImage.color = new Color(1f, 0.2f, 0.2f, 1f);

            if (glowImage != null)
                glowImage.color = new Color(fillImage.color.r, fillImage.color.g, fillImage.color.b, 0.15f);

            if (borderImage != null)
            {
                Color borderColor = pct > 0.5f ? new Color(0.2f, 0.2f, 0.3f, 0.8f) :
                    pct > 0.25f ? new Color(0.6f, 0.5f, 0.2f, 0.8f) :
                    new Color(0.6f, 0.2f, 0.2f, 0.8f);
                borderImage.color = borderColor;
            }

            if (valueText != null)
                valueText.text = $"{(int)currentValue}";
        }
    }
}
