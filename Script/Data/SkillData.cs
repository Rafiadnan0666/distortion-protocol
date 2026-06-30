using UnityEngine;

namespace DistortionProtocol
{
    public enum SkillType
    {
        Attack,
        Skill,
        Ultimate,
        Defend,
        Debuff
    }

    [CreateAssetMenu(fileName = "NewSkillData", menuName = "Distortion Protocol/Skill Data")]
    public class SkillData : ScriptableObject
    {
        public string skillName = "Slash";
        public float damage = 20f;
        public float cost = 10f;
        public float cooldown = 2f;
        public SkillType skillType = SkillType.Skill;
        [TextArea] public string description;
        public Color effectColor = Color.white;
        public float cameraShakeDuration = 0.15f;
        public float cameraShakeIntensity = 0.1f;
        public string damageTextVariant = "HIT";
    }
}
