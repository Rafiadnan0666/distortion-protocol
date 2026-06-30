using UnityEngine;

namespace DistortionProtocol
{
    public static class DamageCalculator
    {
        public static float CalculateDamage(float attackerAttack, float defenderDefense, float modifier = 1f)
        {
            float baseDamage = attackerAttack - defenderDefense * 0.5f;
            float damage = Mathf.Max(1f, baseDamage) * modifier;
            float variance = Random.Range(0.85f, 1.15f);
            return Mathf.Round(damage * variance);
        }

        public static bool IsCritical()
        {
            return Random.value < 0.12f;
        }

        public static float GetCriticalMultiplier()
        {
            return 2.2f;
        }

        public static float CalculateSkillDamage(SkillData skill, float attackerAttack, float defenderDefense)
        {
            float modifier = skill != null ? skill.damage / 8f : 1f;
            return CalculateDamage(attackerAttack, defenderDefense, modifier);
        }

        public static float CalculateDefenseBreak(float defense)
        {
            return Mathf.Max(0f, defense - Random.Range(1f, 3f));
        }

        public static bool IsShieldBreakHit(ShieldState state)
        {
            switch (state)
            {
                case ShieldState.Active: return Random.value < 0.1f;
                case ShieldState.Cracked: return Random.value < 0.3f;
                case ShieldState.TwiceBlocked: return Random.value < 0.6f;
                default: return false;
            }
        }
    }
}
