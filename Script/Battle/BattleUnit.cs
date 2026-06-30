using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public enum ShieldState
    {
        None,
        Active,
        Cracked,
        Broken,
        TwiceBlocked
    }

    public class BattleUnit : MonoBehaviour
    {
        [SerializeField] private string unitName = "Unit";
        [SerializeField] private float hp = 100f;
        [SerializeField] private float maxHp = 100f;
        [SerializeField] private float attack = 10f;
        [SerializeField] private float defense = 5f;
        [SerializeField] private List<SkillData> skills = new List<SkillData>();
        public bool IsPlayer;
        private bool isBlocking;
        private ShieldState shieldState = ShieldState.None;
        private int blockCount;
        private bool isStunned;
        private float stunTimer;
        private float defenseBreak;
        private float defenseBreakTimer;

        public string UnitName => unitName;
        public float HP => hp;
        public float MaxHP => maxHp;
        public float AttackStat => attack;
        public float DefenseStat => defense - defenseBreak;
        public List<SkillData> Skills => skills;
        public bool IsDead => hp <= 0f;
        public bool IsBlocking => isBlocking;
        public ShieldState CurrentShieldState => shieldState;
        public int BlockCount => blockCount;
        public bool IsStunned => isStunned;

        public void Initialize(string name, float health, float atk, float def, List<SkillData> skillList)
        {
            unitName = name;
            hp = health;
            maxHp = health;
            attack = atk;
            defense = def;
            if (skillList != null) skills = skillList;
            ResetShieldState();
        }

        public void SetBlocking(bool value)
        {
            if (isBlocking == value) return;

            isBlocking = value;

            if (value)
            {
                blockCount++;
                if (blockCount == 1)
                {
                    shieldState = ShieldState.Active;
                    FloatingDamageText.Spawn(transform.position, "SHIELD UP!", Color.cyan);
                }
                else if (blockCount == 2)
                {
                    shieldState = ShieldState.Cracked;
                    FloatingDamageText.Spawn(transform.position, "SHIELD CRACKED!", new Color(1f, 0.6f, 0f));
                }
                else if (blockCount == 3)
                {
                    shieldState = ShieldState.TwiceBlocked;
                    FloatingDamageText.Spawn(transform.position, "SHIELD FRACTURED!", new Color(1f, 0.3f, 0f));
                }
                else
                {
                    shieldState = ShieldState.Broken;
                    isBlocking = false;
                    isStunned = true;
                    stunTimer = 1.5f;
                    FloatingDamageText.Spawn(transform.position, "SHIELD BREAK!\nSTUNNED!", Color.red);
                    EventBus.RaiseShowCombatMessage("SHIELD BREAK! UNIT STUNNED!");
                }

                if (IsPlayer && UIManager.Instance != null)
                    UIManager.Instance.SetBlockIndicator(value, GetShieldStatusText());
                if (UIManager.Instance != null)
                    UIManager.Instance.SetShieldState(IsPlayer, shieldState);

                EffectsManager.SpawnDefendEffect(transform.position);
                EffectsManager.SpawnShockwave(transform.position, GetShieldColor());
                EventBus.RaisePlaySFX(AudioType.UIBeep);
            }
            else
            {
                ResetShieldState();
                if (IsPlayer && UIManager.Instance != null)
                    UIManager.Instance.SetBlockIndicator(false);
            }
        }

        private string GetShieldStatusText()
        {
            switch (shieldState)
            {
                case ShieldState.Active: return "SHIELD: ACTIVE";
                case ShieldState.Cracked: return "SHIELD: CRACKED!";
                case ShieldState.TwiceBlocked: return "SHIELD: FRACTURED!!";
                case ShieldState.Broken: return "SHIELD: BROKEN!";
                default: return "BLOCK READY";
            }
        }

        private Color GetShieldColor()
        {
            switch (shieldState)
            {
                case ShieldState.Active: return Color.cyan;
                case ShieldState.Cracked: return new Color(1f, 0.6f, 0f);
                case ShieldState.TwiceBlocked: return new Color(1f, 0.3f, 0f);
                case ShieldState.Broken: return Color.red;
                default: return Color.cyan;
            }
        }

        public void TakeDamage(float damage)
        {
            float finalDamage = damage;

            if (defenseBreak > 0)
            {
                finalDamage *= 1.3f;
                FloatingDamageText.Spawn(transform.position, "DEFENSE BREAK!", Color.red);
            }

            if (isBlocking)
            {
                float reduction;
                string blockText;

                switch (shieldState)
                {
                    case ShieldState.Active:
                        reduction = 0.25f;
                        blockText = "BLOCKED! (-75%)";
                        break;
                    case ShieldState.Cracked:
                        reduction = 0.5f;
                        blockText = "CRACKED BLOCK! (-50%)";
                        break;
                    case ShieldState.TwiceBlocked:
                        reduction = 0.7f;
                        blockText = "FRACTURED BLOCK! (-30%)";
                        break;
                    default:
                        reduction = 0.3f;
                        blockText = "BLOCKED!";
                        break;
                }

                finalDamage *= reduction;
                FloatingDamageText.Spawn(transform.position, blockText, GetShieldColor());
                EffectsManager.SpawnDefendEffect(transform.position);
                EffectsManager.SpawnShockwave(transform.position, GetShieldColor());
                EventBus.RaisePlaySFX(AudioType.UIBeep);

                if (UIManager.Instance != null)
                    UIManager.Instance.SetBlockIndicator(false);
            }

            finalDamage = Mathf.Max(1f, finalDamage);
            hp = Mathf.Max(0f, hp - finalDamage);

            if (IsPlayer)
            {
                EventBus.RaisePlayerDamaged();
                EventBus.RaisePlayerHealthChanged(GetHpPercent());
                if (hp <= 0)
                    EventBus.RaiseShowCombatMessage("CRITICAL DAMAGE!");
            }
            else
            {
                EventBus.RaiseEnemyDamaged((int)hp);
                UIManager.Instance?.UpdateEnemyHealthBar(GetHpPercent());
                if (hp < maxHp * 0.3f && hp > 0)
                    EventBus.RaiseShowCombatMessage("ENEMY WEAKENED!");
            }

            if (defenseBreakTimer > 0 && defenseBreak <= 0)
            {
                defenseBreak = 0;
                defenseBreakTimer = 0;
            }
        }

        public void Heal(float amount)
        {
            hp = Mathf.Min(maxHp, hp + amount);
            FloatingDamageText.Spawn(transform.position, $"+{amount} HP", Color.green);
            EventBus.RaisePlaySFX(AudioType.UIBeep);
        }

        public void ApplyDefenseBreak(float amount, float duration)
        {
            defenseBreak = amount;
            defenseBreakTimer = duration;
            FloatingDamageText.Spawn(transform.position, $"DEFENSE -{amount}!", new Color(1f, 0.5f, 0f));
        }

        public void UpdateStun()
        {
            if (isStunned)
            {
                stunTimer -= Time.deltaTime;
                if (stunTimer <= 0)
                {
                    isStunned = false;
                    FloatingDamageText.Spawn(transform.position, "UNSTUNNED", Color.green);
                }
            }

            if (defenseBreakTimer > 0)
            {
                defenseBreakTimer -= Time.deltaTime;
                if (defenseBreakTimer <= 0)
                {
                    defenseBreak = 0;
                    FloatingDamageText.Spawn(transform.position, "DEFENSE RESTORED", Color.green);
                }
            }
        }

        private void ResetShieldState()
        {
            shieldState = ShieldState.None;
            blockCount = 0;
            isBlocking = false;
        }

        public float GetHpPercent() => hp / maxHp;

        public void AddSkill(SkillData skill)
        {
            if (skill != null && !skills.Contains(skill))
                skills.Add(skill);
        }

        public void ClearSkills() => skills.Clear();

        public void SetSkills(List<SkillData> newSkills) => skills = new List<SkillData>(newSkills);

        public void ClearStatusEffects()
        {
            ResetShieldState();
            isStunned = false;
            stunTimer = 0;
            defenseBreak = 0;
            defenseBreakTimer = 0;
        }
    }
}
