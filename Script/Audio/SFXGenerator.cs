using UnityEngine;
using System.Collections.Generic;

namespace DistortionProtocol
{
    public static class SFXGenerator
    {
        private static Dictionary<AudioType, AudioClip> generatedClips;
        private static bool initialized;

        public static Dictionary<AudioType, AudioClip> GenerateAllClips()
        {
            var clips = new Dictionary<AudioType, AudioClip>();
            clips[AudioType.Attack] = GenerateClip("sfx_attack", 0.15f, 440f, true, 0.5f);
            clips[AudioType.Hit] = GenerateClip("sfx_hit", 0.1f, 880f, false, 0.5f);
            clips[AudioType.Explosion] = GenerateClip("sfx_explosion", 0.4f, 110f, true, 0.8f);
            clips[AudioType.Warning] = GenerateClip("sfx_warning", 0.3f, 220f, false, 0.6f);
            clips[AudioType.CoreDestroyed] = GenerateClip("sfx_core", 0.6f, 55f, true, 1f);
            clips[AudioType.BossSpawn] = GenerateClip("sfx_boss", 0.8f, 66f, true, 1f);
            clips[AudioType.Glitch] = GenerateGlitchClip("sfx_glitch", 0.2f);
            clips[AudioType.UIBeep] = GenerateClip("sfx_beep", 0.08f, 660f, false, 0.4f);
            clips[AudioType.MissileStrike] = GenerateClip("sfx_missile", 0.5f, 88f, true, 0.9f);
            clips[AudioType.Footstep] = GenerateClip("sfx_footstep", 0.05f, 200f, false, 0.3f);
            clips[AudioType.Heal] = GenerateHealClip("sfx_heal", 0.3f);
            clips[AudioType.ShieldUp] = GenerateClip("sfx_shieldup", 0.15f, 520f, false, 0.5f);
            clips[AudioType.ShieldBreak] = GenerateClip("sfx_shieldbreak", 0.3f, 180f, true, 0.7f);
            clips[AudioType.Stun] = GenerateClip("sfx_stun", 0.2f, 120f, true, 0.6f);
            clips[AudioType.Victory] = GenerateVictoryClip("sfx_victory", 0.8f);
            return clips;
        }

        private static AudioClip GenerateClip(string name, float duration, float frequency, bool noise, float amplitude)
        {
            int sampleRate = 44100;
            int samples = Mathf.FloorToInt(sampleRate * duration);
            float[] audioData = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * (1f / duration) * 4f);
                float wave;

                if (noise)
                {
                    wave = Mathf.Sin(t * frequency * Mathf.PI * 2f) * envelope;
                    wave += (Random.value - 0.5f) * 0.3f * envelope;
                }
                else
                {
                    wave = Mathf.Sin(t * frequency * Mathf.PI * 2f) * envelope;
                }

                audioData[i] = Mathf.Clamp(wave * amplitude, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(audioData, 0);
            return clip;
        }

        private static AudioClip GenerateGlitchClip(string name, float duration)
        {
            int sampleRate = 44100;
            int samples = Mathf.FloorToInt(sampleRate * duration);
            float[] audioData = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = 220f + Mathf.Sin(t * 100f) * 180f;
                float wave = Mathf.Sin(t * freq * Mathf.PI * 2f) * 0.4f;
                wave += (Mathf.Round(Random.value * 3f) - 1.5f) * 0.3f;
                wave *= Mathf.Exp(-t * 8f);
                audioData[i] = Mathf.Clamp(wave, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(audioData, 0);
            return clip;
        }

        private static AudioClip GenerateHealClip(string name, float duration)
        {
            int sampleRate = 44100;
            int samples = Mathf.FloorToInt(sampleRate * duration);
            float[] audioData = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = 440f + t * 220f;
                float wave = (Mathf.Sin(t * freq * Mathf.PI * 2f) + Mathf.Sin(t * freq * 0.5f * Mathf.PI * 2f)) * 0.25f;
                wave *= Mathf.Exp(-t * 3f);
                audioData[i] = Mathf.Clamp(wave, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(audioData, 0);
            return clip;
        }

        private static AudioClip GenerateVictoryClip(string name, float duration)
        {
            int sampleRate = 44100;
            int samples = Mathf.FloorToInt(sampleRate * duration);
            float[] audioData = new float[samples];
            float[] notes = { 523f, 659f, 784f, 1047f };

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                int noteIdx = Mathf.Min((int)(t / (duration / 4f)), 3);
                float freq = notes[noteIdx];
                float localT = (t - (noteIdx * duration / 4f)) / (duration / 4f);
                float envelope = Mathf.Exp(-localT * 3f);
                float wave = Mathf.Sin(t * freq * Mathf.PI * 2f) * 0.3f * envelope;
                audioData[i] = Mathf.Clamp(wave, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(audioData, 0);
            return clip;
        }
    }
}
