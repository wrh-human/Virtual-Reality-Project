using System;
using UnityEngine;

namespace NightVoyage
{
    public sealed class VoyageAudio : MonoBehaviour
    {
        private AudioSource musicSource;
        private AudioSource oceanSource;
        private AudioSource windSource;
        private AudioSource effectsSource;
        private AudioClip clickClip;
        private AudioClip bellClip;
        private AudioClip thunderClip;
        private AudioClip successClip;

        public void Initialize(AudioClip backgroundMusic)
        {
            musicSource = CreateSource("Music", true, 0.28f);
            oceanSource = CreateSource("Ocean Ambience", true, 0.2f);
            windSource = CreateSource("Storm Wind", true, 0f);
            effectsSource = CreateSource("Effects", false, 0.72f);

            if (backgroundMusic != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();
            }

            oceanSource.clip = CreateOceanClip();
            oceanSource.Play();
            windSource.clip = CreateWindClip();
            windSource.Play();

            clickClip = CreateToneClip("UI Click", 660f, 0.1f, 0.12f);
            bellClip = CreateBellClip();
            thunderClip = CreateThunderClip();
            successClip = CreateSuccessClip();
        }

        public void PlayClick()
        {
            Play(clickClip, 0.65f);
        }

        public void PlayBell()
        {
            Play(bellClip, 0.72f);
        }

        public void PlayThunder()
        {
            Play(thunderClip, 0.88f);
        }

        public void PlaySuccess()
        {
            Play(successClip, 0.78f);
        }

        public void SetStorm(bool storm)
        {
            if (windSource != null)
            {
                windSource.volume = storm ? 0.48f : 0f;
            }
            if (oceanSource != null)
            {
                oceanSource.volume = storm ? 0.34f : 0.2f;
            }
            if (musicSource != null)
            {
                musicSource.volume = storm ? 0.18f : 0.28f;
            }
        }

        public void PlayCustom(AudioClip clip, float volume)
        {
            Play(clip, volume);
        }

        private void Play(AudioClip clip, float volume)
        {
            if (clip != null && effectsSource != null)
            {
                effectsSource.PlayOneShot(clip, volume);
            }
        }

        private AudioSource CreateSource(string name, bool loop, float volume)
        {
            GameObject sourceObject = new GameObject(name);
            sourceObject.transform.SetParent(transform, false);
            AudioSource source = sourceObject.AddComponent<AudioSource>();
            source.loop = loop;
            source.volume = volume;
            source.spatialBlend = 0f;
            source.playOnAwake = false;
            return source;
        }

        private static AudioClip CreateOceanClip()
        {
            const int sampleRate = 44100;
            const int seconds = 6;
            float[] data = new float[sampleRate * seconds];
            System.Random random = new System.Random(2026);
            float filtered = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                filtered = Mathf.Lerp(filtered, noise, 0.012f);
                float swell = 0.55f + 0.45f * Mathf.Sin(t * Mathf.PI * 2f * 0.15f);
                data[i] = (filtered * 0.65f + Mathf.Sin(t * 90f) * 0.035f) * swell * 0.32f;
            }
            return MakeClip("Ocean Loop", data, sampleRate);
        }

        private static AudioClip CreateWindClip()
        {
            const int sampleRate = 32000;
            const int seconds = 5;
            float[] data = new float[sampleRate * seconds];
            System.Random random = new System.Random(1907);
            float low = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                low = Mathf.Lerp(low, noise, 0.018f);
                float gust = 0.5f + 0.5f * Mathf.Sin(t * 2.6f) + 0.25f * Mathf.Sin(t * 7.7f);
                data[i] = low * Mathf.Clamp01(gust) * 0.5f;
            }
            return MakeClip("Storm Wind Loop", data, sampleRate);
        }

        private static AudioClip CreateToneClip(string name, float frequency, float seconds, float volume)
        {
            const int sampleRate = 44100;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Exp(-t * 28f);
                data[i] = Mathf.Sin(t * Mathf.PI * 2f * frequency) * envelope * volume;
            }
            return MakeClip(name, data, sampleRate);
        }

        private static AudioClip CreateBellClip()
        {
            const int sampleRate = 44100;
            const float seconds = 2.2f;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Exp(-t * 2.1f);
                data[i] = (Mathf.Sin(t * Mathf.PI * 2f * 220f) * 0.25f
                    + Mathf.Sin(t * Mathf.PI * 2f * 440f) * 0.14f
                    + Mathf.Sin(t * Mathf.PI * 2f * 660f) * 0.08f) * envelope;
            }
            return MakeClip("Ship Bell", data, sampleRate);
        }

        private static AudioClip CreateThunderClip()
        {
            const int sampleRate = 32000;
            const float seconds = 3.2f;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            System.Random random = new System.Random(88);
            float low = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                low = Mathf.Lerp(low, noise, 0.007f);
                float envelope = Mathf.Clamp01(t / 0.07f) * Mathf.Exp(-t * 1.45f);
                data[i] = (low * 0.82f + Mathf.Sin(t * 42f) * 0.12f) * envelope;
            }
            return MakeClip("Thunder", data, sampleRate);
        }

        private static AudioClip CreateSuccessClip()
        {
            const int sampleRate = 44100;
            const float seconds = 2.5f;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            float[] notes = { 261.63f, 329.63f, 392f, 523.25f };
            for (int n = 0; n < notes.Length; n++)
            {
                float start = n * 0.22f;
                for (int i = Mathf.CeilToInt(start * sampleRate); i < data.Length; i++)
                {
                    float t = i / (float)sampleRate - start;
                    float envelope = Mathf.Clamp01(t / 0.05f) * Mathf.Exp(-t * 1.2f);
                    data[i] += Mathf.Sin(t * Mathf.PI * 2f * notes[n]) * envelope * 0.1f;
                }
            }
            return MakeClip("Arrival Chime", data, sampleRate);
        }

        private static AudioClip MakeClip(string name, float[] data, int sampleRate)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
