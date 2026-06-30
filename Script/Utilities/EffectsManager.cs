using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public static class EffectsManager
    {
        public static void SpawnHitParticles(Vector3 position, Color color, int count = 12)
        {
            for (int i = 0; i < count; i++)
            {
                GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                dot.transform.position = position;
                dot.transform.localScale = Vector3.one * Random.Range(0.08f, 0.2f);
                Object.Destroy(dot.GetComponent<Collider>());

                Renderer r = dot.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = color;

                Vector2 dir = Random.insideUnitCircle.normalized;
                float speed = Random.Range(3f, 8f);
                float lifetime = Random.Range(0.3f, 0.7f);

                ParticleMovement movement = dot.AddComponent<ParticleMovement>();
                movement.Initialize(dir * speed, lifetime, color);
            }
        }

        public static void SpawnDefendEffect(Vector3 position)
        {
            for (int i = 0; i < 12; i++)
            {
                GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
                ring.transform.position = position + (Vector3)Random.insideUnitCircle * 0.3f;
                ring.transform.localScale = Vector3.one * 0.3f;
                Object.Destroy(ring.GetComponent<Collider>());

                Renderer r = ring.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = Color.cyan;

                Vector2 dir = Random.insideUnitCircle.normalized;
                ParticleMovement pm = ring.AddComponent<ParticleMovement>();
                pm.Initialize(dir * 2.5f, 0.6f, Color.cyan);
            }
            SpawnShockwave(position, Color.cyan);
        }

        public static void SpawnVictoryEffect(Vector3 position)
        {
            for (int i = 0; i < 30; i++)
            {
                GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                spark.transform.position = position + (Vector3)Random.insideUnitCircle * 0.5f;
                spark.transform.localScale = Vector3.one * Random.Range(0.05f, 0.15f);
                Object.Destroy(spark.GetComponent<Collider>());

                Renderer r = spark.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = Color.Lerp(Color.yellow, Color.white, Random.value);

                Vector2 dir = Random.insideUnitCircle.normalized;
                ParticleMovement pm = spark.AddComponent<ParticleMovement>();
                pm.Initialize(dir * Random.Range(2f, 8f), Random.Range(0.5f, 1.5f), Color.yellow);
            }
        }

        public static void SpawnEnemyDeathEffect(Vector3 position)
        {
            for (int i = 0; i < 20; i++)
            {
                GameObject bit = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bit.transform.position = position + (Vector3)Random.insideUnitCircle * 0.3f;
                bit.transform.localScale = Vector3.one * Random.Range(0.1f, 0.3f);
                Object.Destroy(bit.GetComponent<Collider>());

                Renderer r = bit.GetComponent<Renderer>();
                Color color = Color.Lerp(new Color(1f, 0.4f, 0.1f), Color.red, Random.value);
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = color;

                Vector2 dir = Random.insideUnitCircle.normalized;
                ParticleMovement pm = bit.AddComponent<ParticleMovement>();
                pm.Initialize(dir * Random.Range(3f, 8f), Random.Range(0.4f, 0.9f), r.material.color);
            }
        }

        public static void SpawnShockwave(Vector3 position, Color color, float maxRadius = 2f)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
                ring.transform.position = position;
                ring.transform.localScale = Vector3.one * 0.5f;
                Object.Destroy(ring.GetComponent<Collider>());

                Renderer r = ring.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = color;

                ShockwaveMovement sm = ring.AddComponent<ShockwaveMovement>();
                sm.Initialize(maxRadius, 0.4f, color);
            }
        }

        public static void SpawnBeamEffect(Vector3 start, Vector3 end, Color color)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
                beam.transform.position = (start + end) * 0.5f + (Vector3)Random.insideUnitCircle * 0.2f;
                Vector3 dir = end - start;
                float length = dir.magnitude;
                beam.transform.localScale = new Vector3(0.08f + i * 0.03f, 0.08f + i * 0.03f, length);
                beam.transform.rotation = Quaternion.LookRotation(Vector3.forward, dir);
                Object.Destroy(beam.GetComponent<Collider>());
                Renderer r = beam.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                Color c = color;
                c.a = 0.6f - i * 0.15f;
                r.material.color = c;
                Object.Destroy(beam, 0.25f);
            }

            for (int i = 0; i < 8; i++)
            {
                GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                spark.transform.position = Vector3.Lerp(start, end, Random.value) + (Vector3)Random.insideUnitCircle * 0.5f;
                spark.transform.localScale = Vector3.one * Random.Range(0.05f, 0.12f);
                Object.Destroy(spark.GetComponent<Collider>());
                Renderer r = spark.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = color;
                Vector2 vel = Random.insideUnitCircle.normalized * Random.Range(2f, 5f);
                ParticleMovement pm = spark.AddComponent<ParticleMovement>();
                pm.Initialize(vel, 0.3f, color);
            }
        }

        public static void SpawnSlashArc(Vector3 position, Vector3 direction, Color color)
        {
            int segments = 6;
            float arcAngle = 120f * Mathf.Deg2Rad;
            float baseAngle = Mathf.Atan2(direction.y, direction.x) - arcAngle * 0.5f;

            for (int i = 0; i < segments; i++)
            {
                float t = (float)i / (segments - 1);
                float angle = baseAngle + t * arcAngle;
                float radius = 1.2f + Mathf.Sin(t * Mathf.PI) * 0.5f;
                Vector3 pos = position + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);

                GameObject slice = GameObject.CreatePrimitive(PrimitiveType.Quad);
                slice.transform.position = pos;
                slice.transform.localScale = Vector3.one * (0.15f + Mathf.Sin(t * Mathf.PI) * 0.2f);
                slice.transform.rotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg + 90f);
                Object.Destroy(slice.GetComponent<Collider>());
                Renderer r = slice.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                Color c = color;
                c.a = 0.7f * (1f - t * 0.3f);
                r.material.color = c;
                Object.Destroy(slice, 0.2f);
            }
        }

        public static void SpawnCorruptionRing(Vector3 position, Color color, float maxRadius = 3f)
        {
            for (int ring = 0; ring < 5; ring++)
            {
                GameObject ringObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
                ringObj.transform.position = position;
                ringObj.transform.localScale = Vector3.one * 0.3f;
                Object.Destroy(ringObj.GetComponent<Collider>());
                Renderer r = ringObj.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = new Color(color.r, color.g, color.b, 0f);
                Object.Destroy(ringObj, 0.8f);
                ringObj.AddComponent<RingExpander>().Initialize(maxRadius * (0.6f + ring * 0.1f), 0.6f, color, ring * 0.08f);
            }
        }

        public static void SpawnShatterEffect(Vector3 position, Color color)
        {
            for (int i = 0; i < 15; i++)
            {
                GameObject shard = GameObject.CreatePrimitive(PrimitiveType.Cube);
                shard.transform.position = position + (Vector3)Random.insideUnitCircle * 0.3f;
                shard.transform.localScale = new Vector3(
                    Random.Range(0.05f, 0.15f),
                    Random.Range(0.05f, 0.15f),
                    Random.Range(0.02f, 0.05f)
                );
                Object.Destroy(shard.GetComponent<Collider>());
                Renderer r = shard.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = Color.Lerp(color, Color.white, Random.value * 0.3f);
                Vector2 vel = Random.insideUnitCircle.normalized * Random.Range(4f, 10f);
                ParticleMovement pm = shard.AddComponent<ParticleMovement>();
                pm.Initialize(vel, Random.Range(0.3f, 0.6f), r.material.color);
                shard.transform.rotation = Random.rotation;
            }
        }

        public static void SpawnLightningEffect(Vector3 start, Vector3 end)
        {
            int segments = 8;
            Vector3 prev = start;
            for (int i = 1; i <= segments; i++)
            {
                float t = (float)i / segments;
                Vector3 point = Vector3.Lerp(start, end, t);
                point += (Vector3)Random.insideUnitCircle * 0.3f;

                GameObject bolt = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bolt.transform.position = (prev + point) * 0.5f;
                Vector3 dir = point - prev;
                float length = dir.magnitude;
                bolt.transform.localScale = new Vector3(0.05f, 0.05f, length);
                bolt.transform.rotation = Quaternion.LookRotation(Vector3.forward, dir);
                Object.Destroy(bolt.GetComponent<Collider>());

                Renderer r = bolt.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Sprites/Default"));
                r.material.color = Color.Lerp(Color.magenta, Color.cyan, Random.value);

                Object.Destroy(bolt, 0.15f);
                prev = point;
            }
        }

        public static void SpawnScreenFlash(Color color, float duration = 0.3f)
        {
            GameObject flash = new GameObject("ScreenFlash");

            Canvas canvas = flash.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 800;

            UnityEngine.UI.Image img = flash.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(color.r, color.g, color.b, 0.6f);
            img.raycastTarget = false;

            RectTransform rt = flash.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            FlashFade ff = flash.AddComponent<FlashFade>();
            ff.Initialize(duration);
        }
    }

    public class FlashFade : MonoBehaviour
    {
        private float duration;
        private float elapsed;
        private UnityEngine.UI.Image img;

        public void Initialize(float dur)
        {
            duration = dur;
            img = GetComponent<UnityEngine.UI.Image>();
        }

        private void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            if (img != null)
            {
                Color c = img.color;
                c.a = 0.6f * (1f - t);
                img.color = c;
            }
        }
    }

    public class ShockwaveMovement : MonoBehaviour
    {
        private float maxRadius;
        private float lifetime;
        private Color color;
        private float elapsed;
        private Renderer rend;

        public void Initialize(float radius, float life, Color col)
        {
            maxRadius = radius;
            lifetime = life;
            color = col;
            rend = GetComponent<Renderer>();
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            float scale = Mathf.Lerp(0.5f, maxRadius, t);
            transform.localScale = Vector3.one * scale;
            if (rend != null)
            {
                Color c = color;
                c.a = 1f - t;
                rend.material.color = c;
            }
        }
    }

    public class RingExpander : MonoBehaviour
    {
        private float maxRadius;
        private float lifetime;
        private Color color;
        private float delay;
        private float elapsed;
        private Renderer rend;

        public void Initialize(float radius, float life, Color col, float startDelay = 0f)
        {
            maxRadius = radius;
            lifetime = life;
            color = col;
            delay = startDelay;
            rend = GetComponent<Renderer>();
            transform.localScale = Vector3.one * 0.3f;
        }

        private void Update()
        {
            if (delay > 0f)
            {
                delay -= Time.deltaTime;
                return;
            }

            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            float scale = Mathf.Lerp(0.3f, maxRadius, t * t);
            transform.localScale = Vector3.one * scale;
            if (rend != null)
            {
                Color c = color;
                c.a = (1f - t) * 0.4f;
                rend.material.color = c;
            }
        }
    }

    public class ParticleMovement : MonoBehaviour
    {
        private Vector3 velocity;
        private float lifetime;
        private Color color;
        private float elapsed;
        private Renderer rend;
        private Vector3 startScale;

        public void Initialize(Vector3 vel, float life, Color col)
        {
            velocity = vel;
            lifetime = life;
            color = col;
            rend = GetComponent<Renderer>();
            startScale = transform.localScale;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;

            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            transform.position += velocity * Time.deltaTime;
            velocity *= 0.95f;
            transform.localScale = startScale * (1f - t * 0.5f);

            if (rend != null)
            {
                Color c = rend.material.color;
                c.a = 1f - t;
                rend.material.color = c;
            }
        }
    }
}
