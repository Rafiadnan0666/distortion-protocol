using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public SoundLibrary soundLibrary;
        [SerializeField] private float musicVolume = 0.5f;
        [SerializeField] private float sfxVolume = 0.7f;

        private AudioSource musicSource;
        private AudioSource sfxSource;
        private Dictionary<AudioType, AudioClip> clipCache;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.volume = musicVolume;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.volume = sfxVolume;

            EventBus.OnPlaySFX += PlaySFX;
            EventBus.OnPlayMusic += PlayMusic;
            CacheClips();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                EventBus.OnPlaySFX -= PlaySFX;
                EventBus.OnPlayMusic -= PlayMusic;
            }
        }

        private void CacheClips()
        {
            clipCache = new Dictionary<AudioType, AudioClip>();

            if (soundLibrary != null)
            {
                TryCache(AudioType.Attack, soundLibrary.attack);
                TryCache(AudioType.Hit, soundLibrary.hit);
                TryCache(AudioType.Explosion, soundLibrary.explosion);
                TryCache(AudioType.Warning, soundLibrary.warning);
                TryCache(AudioType.CoreDestroyed, soundLibrary.coreDestroyed);
                TryCache(AudioType.BossSpawn, soundLibrary.bossSpawn);
                TryCache(AudioType.Glitch, soundLibrary.glitch);
                TryCache(AudioType.UIBeep, soundLibrary.uiBeep);
                TryCache(AudioType.MissileStrike, soundLibrary.missileStrike);
                TryCache(AudioType.Footstep, soundLibrary.footstep);
                TryCache(AudioType.Heal, soundLibrary.heal);
                TryCache(AudioType.ShieldUp, soundLibrary.shieldUp);
                TryCache(AudioType.ShieldBreak, soundLibrary.shieldBreak);
                TryCache(AudioType.Stun, soundLibrary.stun);
                TryCache(AudioType.Victory, soundLibrary.victory);
            }

            var generated = SFXGenerator.GenerateAllClips();
            foreach (var kvp in generated)
            {
                if (!clipCache.ContainsKey(kvp.Key))
                    clipCache[kvp.Key] = kvp.Value;
            }
        }

        private void TryCache(AudioType type, AudioClip clip)
        {
            if (clip != null)
                clipCache[type] = clip;
        }

        public void PlaySFX(AudioType type)
        {
            if (!clipCache.TryGetValue(type, out AudioClip clip) || clip == null) return;
            sfxSource.PlayOneShot(clip, sfxVolume);
        }

        public void PlayMusic(string trackName)
        {
            if (soundLibrary == null) return;
            musicSource.Stop();
            musicSource.clip = null;
            musicSource.Play();
        }

        public void SetMusicVolume(float vol)
        {
            musicVolume = Mathf.Clamp01(vol);
            musicSource.volume = musicVolume;
        }

        public void SetSFXVolume(float vol)
        {
            sfxVolume = Mathf.Clamp01(vol);
        }
    }
}
