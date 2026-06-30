using UnityEngine;

namespace DistortionProtocol
{
    [CreateAssetMenu(menuName = "DistortionProtocol/PrefabLibrary", fileName = "PrefabLibrary")]
    public class PrefabLibrary : ScriptableObject
    {
        [Header("Player")]
        public float playerMoveSpeed = 5f;
        public float playerRotationSpeed = 720f;
        public float playerHP = 100f;
        public float playerAttack = 15f;
        public float playerDefense = 8f;
        public Color playerColor = new Color(0.3f, 0.6f, 1f);

        [Header("Physician")]
        public float physicianHealAmount = 30f;
        public float physicianProximityRange = 3f;
        public float physicianCooldown = 10f;
        public Color physicianColor = new Color(0.3f, 1f, 0.5f);

        [Header("NPC")]
        public float npcPatrolRadius = 2f;
        public float npcPatrolSpeed = 1f;
        public float npcInteractRange = 2f;
        public float npcColliderRadius = 0.6f;

        [Header("World")]
        public float coreScale = 2f;
        public float corePulseSpeed = 2f;
        public float corePulseAmount = 0.3f;
        public Color coreColor = new Color(0.8f, 0.2f, 0.9f);
        public Color coreGlowColor = new Color(0.9f, 0.4f, 1f, 0.4f);

        public GameObject CreatePlayer()
        {
            GameObject go = new GameObject("Player");
            go.tag = "Player";
            go.layer = LayerMask.NameToLayer("Default");

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(playerColor, 20);
            sr.sortingOrder = 10;

            PlayerController pc = go.AddComponent<PlayerController>();
            SpriteAnimator anim = go.AddComponent<SpriteAnimator>();
            BattleUnit unit = go.AddComponent<BattleUnit>();
            unit.IsPlayer = true;
            unit.Initialize("OPERATIVE", playerHP, playerAttack, playerDefense, null);
            go.AddComponent<InteractionSystem>();
            go.AddComponent<HitFlash>();

            return go;
        }

        public GameObject CreatePhysician()
        {
            GameObject go = new GameObject("Physician");
            PhysicianNPC physician = go.AddComponent<PhysicianNPC>();
            return go;
        }

        public GameObject CreateNPC(string name, int index)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralCreatureBuilder.GenerateDiamondSprite(
                new Color(Random.Range(0.3f, 0.8f), Random.Range(0.3f, 0.8f), Random.Range(0.3f, 0.8f)), 18
            );
            sr.sortingOrder = 5;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = npcColliderRadius;
            go.AddComponent<NPCController>();
            return go;
        }

        public GameObject CreateDistortionCore(Sprite coreSprite, CoreData data)
        {
            GameObject go = new GameObject("DistortionCore");
            go.transform.localScale = Vector3.one * coreScale;
            DistortionCore core = go.AddComponent<DistortionCore>();
            if (data != null) core.Initialize(data.coreHealth);
            return go;
        }
    }
}
