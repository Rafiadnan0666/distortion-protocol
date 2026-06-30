using UnityEngine;

namespace DistortionProtocol
{
    [CreateAssetMenu(fileName = "NewSoundLibrary", menuName = "Distortion Protocol/Sound Library")]
    public class SoundLibrary : ScriptableObject
    {
        public AudioClip attack;
        public AudioClip hit;
        public AudioClip explosion;
        public AudioClip warning;
        public AudioClip coreDestroyed;
        public AudioClip bossSpawn;
        public AudioClip glitch;
        public AudioClip uiBeep;
        public AudioClip missileStrike;
        public AudioClip footstep;
        public AudioClip heal;
        public AudioClip shieldUp;
        public AudioClip shieldBreak;
        public AudioClip stun;
        public AudioClip victory;
    }
}
