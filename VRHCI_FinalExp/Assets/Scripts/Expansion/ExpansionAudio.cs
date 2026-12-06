using UnityEngine;

namespace NightVoyage
{
    public static class ExpansionAudio
    {
        private static AudioClip drumClip;
        private static AudioClip stampClip;
        private static AudioClip crowdClip;
        private static AudioClip fireworkClip;
        private static AudioClip hoistClip;

        public static AudioClip Drum
        {
            get
            {
                if (drumClip == null)
                {
                    drumClip = CreateDrumClip();
                }
                return drumClip;
            }
        }

        public static AudioClip Stamp
        {
            get
            {
                if (stampClip == null)
                {
                    stampClip = CreateStampClip();
                }
                return stampClip;
            }
        }

        public static AudioClip Crowd
        {
            get
            {
                if (crowdClip == null)
                {
                    crowdClip = CreateCrowdClip();
                }
                return crowdClip;
            }
        }

        public static AudioClip Firework
        {
            get
            {
                if (fireworkClip == null)
                {
                    fireworkClip = CreateFireworkClip();
                }
                return fireworkClip;
            }
        }

        public static AudioClip Hoist
        {
            get
            {
                if (hoistClip == null)
                {
                    hoistClip = CreateHoistClip();
                }
                return hoistClip;
            }
        }

        private static AudioClip CreateDrumClip()
        {
            const int sampleRate = 44100;
            const float seconds = 0.9f;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            System.Random random = new System.Random(7);
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Exp(-t * 6.5f);
                float body = Mathf.Sin(t * Mathf.PI * 2f * 82f) * 0.65f
                    + Mathf.Sin(t * Mathf.PI * 2f * 164f) * 0.25f;
                float noise = (float)(random.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 40f) * 0.2f;
                data[i] = (body + noise) * envelope * 0.7f;
            }
            return MakeClip("War Drum", data, sampleRate);
        }

        private static AudioClip CreateStampClip()
        {
            const int sampleRate = 44100;
            const float seconds = 0.55f;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            System.Random random = new System.Random(13);
            float low = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Clamp01(t / 0.012f) * Mathf.Exp(-t * 9f);
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                low = Mathf.Lerp(low, noise, 0.05f);
                data[i] = (low * 0.85f + Mathf.Sin(t * Mathf.PI * 2f * 95f) * 0.4f) * envelope * 0.8f;
            }
            return MakeClip("Seal Stamp", data, sampleRate);
        }

        private static AudioClip CreateCrowdClip()
        {
            const int sampleRate = 32000;
            const float seconds = 3f;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            System.Random random = new System.Random(29);
            float mid = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                mid = Mathf.Lerp(mid, noise, 0.06f);
                float swell = Mathf.Clamp01(t / 0.4f) * Mathf.Exp(-t * 0.9f);
                data[i] = mid * swell * 0.4f + Mathf.Sin(t * Mathf.PI * 2f * 240f) * swell * 0.05f;
            }
            return MakeClip("Harbor Crowd", data, sampleRate);
        }

        private static AudioClip CreateFireworkClip()
        {
            const int sampleRate = 32000;
            const float seconds = 1.6f;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            System.Random random = new System.Random(53);
            float low = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Clamp01(t / 0.02f) * Mathf.Exp(-t * 2.2f);
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                low = Mathf.Lerp(low, noise, 0.02f);
                float crackle = (random.NextDouble() > 0.985 ? 0.3f : 0f) * Mathf.Exp(-t * 1.5f);
                data[i] = (low * 0.8f + Mathf.Sin(t * Mathf.PI * 2f * 60f) * 0.35f + crackle) * envelope * 0.85f;
            }
            return MakeClip("Firework Burst", data, sampleRate);
        }

        private static AudioClip CreateHoistClip()
        {
            const int sampleRate = 44100;
            const float seconds = 1.4f;
            float[] data = new float[Mathf.CeilToInt(sampleRate * seconds)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Clamp01(t / 0.06f) * Mathf.Exp(-t * 1.6f);
                data[i] = (Mathf.Sin(t * Mathf.PI * 2f * 196f) * 0.3f
                    + Mathf.Sin(t * Mathf.PI * 2f * 294f) * 0.18f
                    + Mathf.Sin(t * Mathf.PI * 2f * 392f) * 0.1f) * envelope;
            }
            return MakeClip("Hoist Chord", data, sampleRate);
        }

        private static AudioClip MakeClip(string name, float[] data, int sampleRate)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
