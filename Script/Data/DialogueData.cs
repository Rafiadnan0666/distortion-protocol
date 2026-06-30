using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    [CreateAssetMenu(fileName = "NewDialogueData", menuName = "Distortion Protocol/Dialogue Data")]
    public class DialogueData : ScriptableObject
    {
        public List<DialogueLine> lines;
        public Sprite portrait;
    }

    [System.Serializable]
    public struct DialogueLine
    {
        public string speaker;
        [TextArea(2, 4)] public string text;
        public Sprite portraitOverride;
        public bool hasChoice;
        public string choiceYesText;
        public string choiceNoText;
    }
}
