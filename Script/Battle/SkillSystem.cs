using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class SkillSystem : MonoBehaviour
    {
        public static SkillSystem Instance { get; private set; }

        private static readonly string[] AttackVariants = { "Light Strike", "Quick Strike", "Heavy Strike", "Shadow Strike", "Arc Strike" };
        private static readonly string[] AttackMessages = {
            "LIGHT STRIKE!", "QUICK STRIKE!", "HEAVY BLOW!", "SHADOW SLASH!", "ARC SURGE!"
        };
        private int lastAttackIndex = -1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void ExecuteSkill(SkillData skill, BattleUnit user, BattleUnit target)
        {
            if (user == null || target == null) return;

            if (skill == null)
            {
                int idx;
                do { idx = Random.Range(0, AttackVariants.Length); } while (idx == lastAttackIndex);
                lastAttackIndex = idx;
                string variant = AttackVariants[idx];
                if (user.IsPlayer && idx < AttackMessages.Length)
                    EventBus.RaiseShowCombatMessage(AttackMessages[idx]);
                PerformAttackVariant(variant, user, target);
                EventBus.RaisePlaySFX(AudioType.Attack);
                return;
            }

            string skillLower = skill.skillName.ToLower();
            switch (skillLower)
            {
                case "slash":
                case "attack":
                    PerformAttackVariant("Quick Strike", user, target);
                    break;

                case "shield":
                case "defend":
                    PerformDefend(user);
                    break;

                case "glitch beam":
                    PerformGlitchBeam(user, target);
                    break;

                case "corruption pulse":
                    PerformCorruptionPulse(user, target);
                    break;

                case "reality collapse":
                    PerformRealityCollapse(user, target);
                    break;

                default:
                    PerformNamedSkill(skill, user, target);
                    break;
            }

            EventBus.RaisePlaySFX(AudioType.Attack);
        }

        private void PerformAttackVariant(string variant, BattleUnit user, BattleUnit target)
        {
            switch (variant)
            {
                case "Light Strike":
                    PerformLightStrike(user, target);
                    break;
                case "Quick Strike":
                    PerformQuickStrike(user, target);
                    break;
                case "Heavy Strike":
                    PerformHeavyStrike(user, target);
                    break;
                case "Shadow Strike":
                    PerformShadowStrike(user, target);
                    break;
                case "Arc Strike":
                    PerformArcStrike(user, target);
                    break;
                default:
                    PerformQuickStrike(user, target);
                    break;
            }
        }

        private void PerformLightStrike(BattleUnit user, BattleUnit target)
        {
            float damage = DamageCalculator.CalculateDamage(user.AttackStat * 0.8f, target.DefenseStat, 1f);
            target.TakeDamage(damage);

            Color color = GameColors.SkillAttack;
            FloatingDamageText.Spawn(target.transform.position, $"{(int)damage}", color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 6);
            CameraShake.Instance?.Shake(0.04f, 0.02f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
        }

        private void PerformQuickStrike(BattleUnit user, BattleUnit target)
        {
            bool crit = DamageCalculator.IsCritical();
            float modifier = crit ? DamageCalculator.GetCriticalMultiplier() : 1f;
            float damage = DamageCalculator.CalculateDamage(user.AttackStat, target.DefenseStat, modifier);

            target.TakeDamage(damage);

            string dmgText = crit ? $"CRITICAL!\n{(int)damage}" : $"{(int)damage}";
            Color color = crit ? GameColors.Gold : Color.white;
            FloatingDamageText.Spawn(target.transform.position, dmgText, color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, crit ? 16 : 10);

            if (crit)
            {
                CameraShake.Instance?.Shake(0.2f, 0.12f);
                EventBus.RaiseShowCombatMessage("CRITICAL STRIKE!");
                StartCoroutine(HitStop(0.05f));
            }
            else
            {
                CameraShake.Instance?.Shake(0.08f, 0.04f);
            }

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
        }

        private void PerformHeavyStrike(BattleUnit user, BattleUnit target)
        {
            float damage = DamageCalculator.CalculateDamage(user.AttackStat * 1.4f, target.DefenseStat, 1f);
            target.TakeDamage(damage);

            Color color = GameColors.Boss;
            FloatingDamageText.Spawn(target.transform.position, $"HEAVY!\n{(int)damage}", color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 28);
            CameraShake.Instance?.Shake(0.35f, 0.18f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);

            EffectsManager.SpawnShockwave(target.transform.position, color);
            EffectsManager.SpawnScreenFlash(color, 0.2f);
            StartCoroutine(HitStop(0.08f));
        }

        private void PerformShadowStrike(BattleUnit user, BattleUnit target)
        {
            float damage = DamageCalculator.CalculateDamage(user.AttackStat * 1.1f, target.DefenseStat, 0.9f);
            target.TakeDamage(damage);

            Color color = GameColors.SkillSpecial;
            FloatingDamageText.Spawn(target.transform.position, $"SHADOW!\n{(int)damage}", color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 14);
            EffectsManager.SpawnEnemyDeathEffect(target.transform.position);
            CameraShake.Instance?.Shake(0.15f, 0.08f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
        }

        private void PerformArcStrike(BattleUnit user, BattleUnit target)
        {
            float damage = DamageCalculator.CalculateDamage(user.AttackStat * 1.2f, target.DefenseStat, 1f);
            target.TakeDamage(damage);

            Color color = GameColors.Accent;
            FloatingDamageText.Spawn(target.transform.position, $"ARC!\n{(int)damage}", color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 18);
            EffectsManager.SpawnLightningEffect(target.transform.position - Vector3.right * 0.5f, target.transform.position + Vector3.right * 0.5f);
            CameraShake.Instance?.Shake(0.2f, 0.1f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
        }

        private void PerformDefend(BattleUnit user)
        {
            user.SetBlocking(true);
            EffectsManager.SpawnDefendEffect(user.transform.position);
            EffectsManager.SpawnShockwave(user.transform.position, GameColors.Accent);
            CameraShake.Instance?.Shake(0.05f, 0.02f);
            EventBus.RaiseShowCombatMessage("SHIELDS UP!");
        }

        private void PerformGlitchBeam(BattleUnit user, BattleUnit target)
        {
            float damage = DamageCalculator.CalculateSkillDamage(null, user.AttackStat * 1.5f, target.DefenseStat);
            bool defenseBreak = Random.value < 0.3f;

            target.TakeDamage(damage);

            if (defenseBreak)
            {
                target.ApplyDefenseBreak(3f, 3f);
                EventBus.RaiseShowCombatMessage("DEFENSE BREAK!");
            }

            Color color = GameColors.SkillSpecial;
            FloatingDamageText.Spawn(target.transform.position, $"GLITCH BEAM!\n{(int)damage}", color);
            EffectsManager.SpawnBeamEffect(user.transform.position, target.transform.position, color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 20);
            EffectsManager.SpawnLightningEffect(user.transform.position, target.transform.position);
            EffectsManager.SpawnScreenFlash(color, 0.2f);
            CameraShake.Instance?.Shake(0.3f, 0.15f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
            StartCoroutine(HitStop(0.08f));
            EventBus.RaiseShowCombatMessage("GLITCH BEAM!");
        }

        private void PerformCorruptionPulse(BattleUnit user, BattleUnit target)
        {
            float damage = DamageCalculator.CalculateSkillDamage(null, user.AttackStat * 1.2f, target.DefenseStat);
            target.TakeDamage(damage);

            Color color = GameColors.Debuff;
            FloatingDamageText.Spawn(target.transform.position, $"CORRUPTION!\n{(int)damage}", color);
            EffectsManager.SpawnCorruptionRing(target.transform.position, color, 3.5f);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 16);
            EffectsManager.SpawnShockwave(target.transform.position, color);
            CameraShake.Instance?.Shake(0.2f, 0.1f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
            EventBus.RaiseShowCombatMessage("CORRUPTION PULSE!");
        }

        private void PerformRealityCollapse(BattleUnit user, BattleUnit target)
        {
            float damage = DamageCalculator.CalculateSkillDamage(null, user.AttackStat * 2.5f, target.DefenseStat);
            target.TakeDamage(damage);
            target.ApplyDefenseBreak(5f, 4f);

            Color color = GameColors.SkillUltimate;
            FloatingDamageText.Spawn(target.transform.position, $"COLLAPSE!\n{(int)damage}", color);
            EffectsManager.SpawnShatterEffect(target.transform.position, color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 40);
            EffectsManager.SpawnShockwave(target.transform.position, color, 4f);
            EffectsManager.SpawnEnemyDeathEffect(target.transform.position);
            EffectsManager.SpawnScreenFlash(color, 0.5f);
            CameraShake.Instance?.Shake(0.6f, 0.3f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
            StartCoroutine(HitStop(0.15f));
            EventBus.RaiseShowCombatMessage("REALITY COLLAPSE!\nDEFENSE BREAK!");
        }

        private void PerformUltimate(BattleUnit user, BattleUnit target, SkillData skill)
        {
            float damage = DamageCalculator.CalculateSkillDamage(skill, user.AttackStat * 2f, target.DefenseStat);
            target.TakeDamage(damage);
            target.ApplyDefenseBreak(4f, 3f);

            Color color = skill.effectColor != Color.white ? skill.effectColor : GameColors.SkillUltimate;
            FloatingDamageText.Spawn(target.transform.position, $"ULTIMATE!\n{(int)damage}", color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 40);
            EffectsManager.SpawnShockwave(target.transform.position, color, 3f);
            EffectsManager.SpawnVictoryEffect(target.transform.position);
            EffectsManager.SpawnScreenFlash(color, 0.3f);
            CameraShake.Instance?.Shake(0.6f, 0.35f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
            StartCoroutine(HitStop(0.15f));
            EventBus.RaiseShowCombatMessage($"ULTIMATE: {skill.skillName.ToUpper()}!\nDEFENSE BREAK!");
        }

        private void PerformNamedSkill(SkillData skill, BattleUnit user, BattleUnit target)
        {
            string name = skill.skillName.ToLower();

            if (name.Contains("beam") || name.Contains("laser") || name.Contains("ray"))
            {
                float damage = DamageCalculator.CalculateSkillDamage(skill, user.AttackStat * 1.5f, target.DefenseStat);
                target.TakeDamage(damage);
                Color c = skill.effectColor != Color.white ? skill.effectColor : GameColors.SkillSpecial;
                FloatingDamageText.Spawn(target.transform.position, $"{skill.skillName.ToUpper()}!\n{(int)damage}", c);
                EffectsManager.SpawnBeamEffect(user.transform.position, target.transform.position, c);
                EffectsManager.SpawnHitParticles(target.transform.position, c, 16);
                CameraShake.Instance?.Shake(0.25f, 0.15f);
                HitFlash flash = target.GetComponent<HitFlash>();
                flash?.FlashColor(c);
                StartCoroutine(HitStop(0.06f));
                return;
            }

            if (name.Contains("slash") || name.Contains("cut") || name.Contains("blade"))
            {
                float damage = DamageCalculator.CalculateSkillDamage(skill, user.AttackStat * 1.2f, target.DefenseStat);
                target.TakeDamage(damage);
                Color c = skill.effectColor != Color.white ? skill.effectColor : GameColors.SkillAttack;
                FloatingDamageText.Spawn(target.transform.position, $"{skill.skillName.ToUpper()}!\n{(int)damage}", c);
                Vector3 dir = (target.transform.position - user.transform.position).normalized;
                EffectsManager.SpawnSlashArc(target.transform.position, dir, c);
                EffectsManager.SpawnHitParticles(target.transform.position, c, 12);
                CameraShake.Instance?.Shake(0.15f, 0.08f);
                HitFlash flash = target.GetComponent<HitFlash>();
                flash?.FlashColor(c);
                return;
            }

            if (name.Contains("pulse") || name.Contains("wave") || name.Contains("burst"))
            {
                float damage = DamageCalculator.CalculateSkillDamage(skill, user.AttackStat * 1.1f, target.DefenseStat);
                target.TakeDamage(damage);
                Color c = skill.effectColor != Color.white ? skill.effectColor : GameColors.Debuff;
                FloatingDamageText.Spawn(target.transform.position, $"{skill.skillName.ToUpper()}!\n{(int)damage}", c);
                EffectsManager.SpawnCorruptionRing(target.transform.position, c);
                EffectsManager.SpawnShockwave(target.transform.position, c);
                EffectsManager.SpawnHitParticles(target.transform.position, c, 14);
                CameraShake.Instance?.Shake(0.18f, 0.1f);
                HitFlash flash = target.GetComponent<HitFlash>();
                flash?.FlashColor(c);
                return;
            }

            if (name.Contains("ultimate") || name.Contains("collapse") || name.Contains("annihilat"))
            {
                PerformUltimate(user, target, skill);
                return;
            }

            if (name.Contains("corrupt") || name.Contains("poison") || name.Contains("decay"))
            {
                PerformDebuff(user, target, skill);
                return;
            }

            switch (skill.skillType)
            {
                case SkillType.Attack:
                    PerformAttackVariant(skill.damageTextVariant, user, target);
                    break;
                case SkillType.Ultimate:
                    PerformUltimate(user, target, skill);
                    break;
                case SkillType.Debuff:
                    PerformDebuff(user, target, skill);
                    break;
                default:
                    PerformAttackVariant("Quick Strike", user, target);
                    break;
            }
        }

        private void PerformDebuff(BattleUnit user, BattleUnit target, SkillData skill)
        {
            float damage = DamageCalculator.CalculateSkillDamage(skill, user.AttackStat * 0.6f, target.DefenseStat);
            target.TakeDamage(damage);
            target.ApplyDefenseBreak(2f, 3f);

            Color color = skill.effectColor != Color.white ? skill.effectColor : GameColors.Debuff;
            FloatingDamageText.Spawn(target.transform.position, $"DEBUFF!\n{(int)damage}", color);
            EffectsManager.SpawnHitParticles(target.transform.position, color, 12);
            EffectsManager.SpawnShockwave(target.transform.position, color);
            CameraShake.Instance?.Shake(0.1f, 0.05f);

            HitFlash flash = target.GetComponent<HitFlash>();
            flash?.FlashColor(color);
            EventBus.RaiseShowCombatMessage($"DEBUFF APPLIED!\nDEFENSE -2!");
        }

        private IEnumerator HitStop(float duration)
        {
            float prevScale = Time.timeScale;
            Time.timeScale = 0.1f;
            EventBus.RaiseSlowMotion(0.1f);
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = prevScale;
            EventBus.RaiseSlowMotion(prevScale);
        }
    }
}
