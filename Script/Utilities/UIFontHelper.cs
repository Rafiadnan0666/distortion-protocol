using UnityEngine;
using UnityEngine.UI;

namespace DistortionProtocol
{
    public static class UIFontHelper
    {
        private static Font cachedFont;

        public static Font GetFont()
        {
            if (cachedFont != null) return cachedFont;

            string[] fontNames = { "LegacyRuntime.ttf", "Arial.ttf", "Arial", "LiberationSans SDF", "Consola", "Courier New" };
            foreach (string name in fontNames)
            {
                Font font = Resources.GetBuiltinResource<Font>(name);
                if (font != null)
                {
                    cachedFont = font;
                    return cachedFont;
                }
            }

            Font[] allFonts = Resources.FindObjectsOfTypeAll<Font>();
            if (allFonts != null && allFonts.Length > 0)
            {
                cachedFont = allFonts[0];
                return cachedFont;
            }

            GameObject go = new GameObject("_TempFontLoader", typeof(TextMesh));
            TextMesh tm = go.GetComponent<TextMesh>();
            cachedFont = tm.font;
            Object.DestroyImmediate(go);
            return cachedFont;
        }

        public static void Assign(Text t)
        {
            if (t == null) return;
            t.font = GetFont();
        }
    }
}
