using UnityEngine;

namespace DistortionProtocol
{
    [CreateAssetMenu(fileName = "NewCharacterData", menuName = "Distortion Protocol/Character Data")]
    public class CharacterData : ScriptableObject
    {
        public string characterName = "Operative";
        public float hp = 100f;
        public float attack = 15f;
        public float defense = 8f;
        public Sprite sprite;
        public GameObject prefab;
    }
}
