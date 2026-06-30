using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "Distortion Protocol/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        public string enemyType = "Crawler";
        public float hp = 50f;
        public float damage = 10f;
        public float defense = 3f;
        public Sprite sprite;
        public List<SkillData> skills;
        public int rewardScore = 50;
        public bool isInvisible;
        public float invisibleDetectRadius = 2.5f;
    }
}
