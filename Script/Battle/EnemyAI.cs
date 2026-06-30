using UnityEngine;

namespace DistortionProtocol
{
    public class EnemyAI : MonoBehaviour
    {
        private BattleUnit self;
        private BattleUnit player;

        public void Initialize(BattleUnit selfUnit, BattleUnit playerUnit)
        {
            self = selfUnit;
            player = playerUnit;
        }

        public BattleAction DecideAction()
        {
            if (self == null || player == null)
                return new BattleAction { ActionType = "Attack" };

            float hpPercent = self.GetHpPercent();
            float playerHpPercent = player.GetHpPercent();
            bool playerBlocking = player.IsBlocking;
            ShieldState playerShield = player.CurrentShieldState;

            if (playerBlocking && playerShield == ShieldState.Active)
            {
                if (Random.value < 0.4f)
                    return new BattleAction { ActionType = "Defend" };
                if (Random.value < 0.5f && self.Skills != null && self.Skills.Count > 0)
                    return new BattleAction { ActionType = "Skill", Skill = self.Skills[Random.Range(0, self.Skills.Count)] };
            }

            if (playerBlocking && playerShield == ShieldState.Cracked)
            {
                if (Random.value < 0.7f && self.Skills != null && self.Skills.Count > 0)
                    return new BattleAction { ActionType = "Skill", Skill = self.Skills[Random.Range(0, self.Skills.Count)] };
                return new BattleAction { ActionType = "Attack" };
            }

            if (playerBlocking && playerShield == ShieldState.TwiceBlocked)
            {
                return new BattleAction { ActionType = "Attack" };
            }

            if (self.Skills != null && self.Skills.Count > 0)
            {
                if (hpPercent < 0.3f && Random.value < 0.6f)
                    return new BattleAction { ActionType = "Defend" };

                if (playerHpPercent < 0.3f || hpPercent < 0.4f)
                {
                    SkillData bestSkill = self.Skills[Random.Range(0, self.Skills.Count)];
                    return new BattleAction { ActionType = "Skill", Skill = bestSkill };
                }

                if (Random.value < 0.35f)
                {
                    SkillData randomSkill = self.Skills[Random.Range(0, self.Skills.Count)];
                    return new BattleAction { ActionType = "Skill", Skill = randomSkill };
                }
            }
            else if (hpPercent < 0.3f)
            {
                return new BattleAction { ActionType = "Defend" };
            }

            return new BattleAction { ActionType = "Attack" };
        }

        public void ExecuteAction(BattleAction action)
        {
            switch (action.ActionType)
            {
                case "Attack":
                    SkillSystem.Instance.ExecuteSkill(null, self, player);
                    EventBus.RaiseShowCombatMessage("ENEMY ATTACKS!");
                    break;

                case "Skill":
                    if (action.Skill != null)
                    {
                        SkillSystem.Instance.ExecuteSkill(action.Skill, self, player);
                        EventBus.RaiseShowCombatMessage($"ENEMY USES {action.Skill.skillName.ToUpper()}!");
                    }
                    else
                        SkillSystem.Instance.ExecuteSkill(null, self, player);
                    break;

                case "Defend":
                    FloatingDamageText.Spawn(self.transform.position, "ENEMY DEFENDS", Color.cyan);
                    EventBus.RaiseShowCombatMessage("ENEMY BRACES!");
                    self.SetBlocking(true);
                    break;
            }
        }
    }

    public struct BattleAction
    {
        public string ActionType;
        public SkillData Skill;
    }
}
