using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public class FloatingDamageText : MonoBehaviour
    {
        private static List<FloatingTextInstance> pool = new List<FloatingTextInstance>();
        private static int poolSize = 20;

        public static void Spawn(Vector3 worldPos, string text, Color color, float fontSize = 22f)
        {
            Vector3 screenPos = Camera.main != null ? Camera.main.WorldToScreenPoint(worldPos) : worldPos;

            FloatingTextInstance fti = pool.Find(f => !f.isActive);
            if (fti == null)
            {
                if (pool.Count >= poolSize) return;
                GameObject obj = new GameObject("FloatingText", typeof(RectTransform), typeof(Text), typeof(CanvasGroup));
                fti = new FloatingTextInstance { obj = obj, text = obj.GetComponent<Text>(), group = obj.GetComponent<CanvasGroup>() };
                pool.Add(fti);
            }

            fti.isActive = true;
            fti.obj.SetActive(true);
            fti.elapsed = 0f;
            fti.duration = text.Contains("\n") ? 1.5f : 1f;
            fti.riseSpeed = text.Contains("\n") ? 60f : 40f;

            RectTransform rt = fti.obj.GetComponent<RectTransform>();
            rt.SetParent(null);
            rt.sizeDelta = new Vector2(300, 60);
            rt.position = screenPos + new Vector3(Random.Range(-20f, 20f), 0, 0);

            fti.text.text = text;
            fti.text.fontSize = (int)fontSize;
            fti.text.color = color;
            fti.text.alignment = TextAnchor.MiddleCenter;
            fti.text.fontStyle = text.Contains("CRITICAL") || text.Contains("ULTIMATE") || text.Contains("COLLAPSE")
                ? FontStyle.Bold : FontStyle.Normal;
            Font font = UIFontHelper.GetFont();
            if (font != null) fti.text.font = font;

            fti.group.alpha = 1f;

            Canvas canvas = fti.obj.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = fti.obj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 200;
            }
        }

        private void Update()
        {
            for (int i = pool.Count - 1; i >= 0; i--)
            {
                var fti = pool[i];
                if (!fti.isActive) continue;

                fti.elapsed += Time.unscaledDeltaTime;
                float t = fti.elapsed / fti.duration;

                if (t >= 1f)
                {
                    fti.obj.SetActive(false);
                    fti.isActive = false;
                    continue;
                }

                fti.obj.transform.position += new Vector3(0, fti.riseSpeed * Time.unscaledDeltaTime, 0);
                fti.group.alpha = 1f - t;
            }
        }

        private class FloatingTextInstance
        {
            public GameObject obj;
            public Text text;
            public CanvasGroup group;
            public float elapsed;
            public float duration;
            public float riseSpeed;
            public bool isActive;
        }
    }
}
