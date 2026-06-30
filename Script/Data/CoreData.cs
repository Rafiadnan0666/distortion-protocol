using UnityEngine;

namespace DistortionProtocol
{
    [CreateAssetMenu(fileName = "NewCoreData", menuName = "Distortion Protocol/Core Data")]
    public class CoreData : ScriptableObject
    {
        public float coreHealth = 200f;
        public int spawnCount = 5;
        public string bossType = "Distortion Guardian";
        public float bossDamage = 30f;
    }
}
