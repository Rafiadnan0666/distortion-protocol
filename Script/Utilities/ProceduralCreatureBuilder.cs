using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public static class ProceduralCreatureBuilder
    {
        public static GameObject BuildEnemy(EnemyData data, Vector3 position, Quaternion rotation)
        {
            GameObject obj = new GameObject(data ? data.enemyType : "Enemy");
            obj.transform.position = position;
            obj.transform.rotation = rotation;

            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 5;
            BattleUnit unit = obj.AddComponent<BattleUnit>();
            unit.IsPlayer = false;
            obj.AddComponent<EnemyWorldController>();
            obj.AddComponent<CircleCollider2D>().isTrigger = true;

            if (data != null)
            {
                unit.Initialize(data.enemyType, data.hp, data.damage, data.defense, data.skills);
                if (data.sprite != null)
                    sr.sprite = data.sprite;
            }

            if (sr.sprite == null)
            {
                Color enemyColor = new Color(
                    Random.Range(0.5f, 1f),
                    Random.Range(0.1f, 0.4f),
                    Random.Range(0.1f, 0.4f),
                    1f
                );
                sr.sprite = GenerateDiamondSprite(enemyColor, 16);
            }

            Color glowColor = new Color(
                Random.Range(0.3f, 1f),
                Random.Range(0.1f, 0.5f),
                Random.Range(0.5f, 1f),
                0.5f
            );
            AddGlowEffect(obj, glowColor);

            return obj;
        }

        public static GameObject BuildBoss(CoreData data, Vector3 position, Sprite bossSprite = null, Sprite bossPropSprite = null)
        {
            GameObject obj = new GameObject("DistortionGuardian");
            obj.transform.position = position;
            obj.tag = "Boss";

            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            if (bossSprite != null)
                sr.sprite = bossSprite;
            else
                sr.sprite = GenerateDiamondSprite(new Color(1f, 0.2f, 0.2f), 24);
            sr.sortingOrder = 2;

            BattleUnit unit = obj.AddComponent<BattleUnit>();
            obj.AddComponent<CircleCollider2D>().isTrigger = true;
            obj.AddComponent<EnemyWorldController>();

            float bossHp = data != null ? data.coreHealth * 2f : 500f;
            float bossAtk = data != null ? data.bossDamage : 30f;
            unit.Initialize("Distortion Guardian", bossHp, bossAtk, 15f, null);

            AddGlowEffect(obj, new Color(1f, 0.2f, 0.2f, 0.8f));

            if (bossPropSprite != null)
            {
                GameObject propChild = new GameObject("BossProp");
                propChild.transform.SetParent(obj.transform);
                propChild.transform.localPosition = new Vector3(0f, -1.5f, 0f);
                SpriteRenderer propSr = propChild.AddComponent<SpriteRenderer>();
                propSr.sprite = bossPropSprite;
                propSr.sortingOrder = 1;
                propSr.color = new Color(1f, 0.3f, 0.3f, 0.8f);
            }

            for (int i = 0; i < 4; i++)
            {
                GameObject fragment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                fragment.name = $"Fragment_{i}";
                fragment.transform.SetParent(obj.transform);
                fragment.transform.localPosition = new Vector3(
                    Random.Range(-1.5f, 1.5f),
                    Random.Range(-1.5f, 1.5f),
                    0f
                );
                fragment.transform.localScale = Vector3.one * Random.Range(0.2f, 0.5f);
                fragment.GetComponent<MeshRenderer>().material = CreateGlowMaterial(new Color(1f, 0.3f, 0.3f, 0.7f));
                Object.Destroy(fragment.GetComponent<Collider>());
            }

            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startColor = new Color(1f, 0.2f, 0.2f);
            main.startLifetime = 1.5f;
            main.startSpeed = 2f;
            main.maxParticles = 20;

            return obj;
        }

        public static void AddGlowEffect(GameObject obj, Color glowColor)
        {
            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = obj.AddComponent<SpriteRenderer>();
            }

            Material glowMat = new Material(Shader.Find("Sprites/Default"));
            if (glowMat != null)
            {
                sr.material = glowMat;
            }

            GameObject glowChild = new GameObject("Glow");
            glowChild.transform.SetParent(obj.transform);
            glowChild.transform.localPosition = Vector3.zero;

            SpriteRenderer glowSr = glowChild.AddComponent<SpriteRenderer>();
            glowSr.sprite = sr.sprite;
            glowSr.color = glowColor;
            glowSr.sortingOrder = sr.sortingOrder - 1;
        }

        public static Sprite GenerateDiamondSprite(Color color, int size = 16)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
            float half = size * 0.5f;
            Vector2 center = new Vector2(half, half);
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float dx = Mathf.Abs(x - half);
                    float dy = Mathf.Abs(y - half);
                    Color pixel = (dx + dy) <= half ? color : Color.clear;
                    tex.SetPixel(x, y, pixel);
                }
            }
            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            sprite.name = "ProcDiamond";
            return sprite;
        }

        public static Material CreateGlowMaterial(Color color)
        {
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = color;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2f);
            return mat;
        }
    }
}
