using System.Collections;
using UnityEngine;

namespace NightVoyage
{
    public sealed class WeatherDirector : MonoBehaviour
    {
        private Light moonLight;
        private Light lightningLight;
        private ParticleSystem rain;
        private ParticleSystem rainSplash;
        private OceanSurface ocean;
        private VoyageAudio audioDirector;
        private bool storm;
        private float stormBlend;
        private float nextLightning;

        public float StormBlend { get { return stormBlend; } }

        public void Initialize(Light moon, Light lightning, ParticleSystem rainSystem, ParticleSystem splashSystem, OceanSurface oceanSurface, VoyageAudio voyageAudio)
        {
            moonLight = moon;
            lightningLight = lightning;
            rain = rainSystem;
            rainSplash = splashSystem;
            ocean = oceanSurface;
            audioDirector = voyageAudio;
            SetStorm(false, true);
        }

        public void SetStorm(bool active, bool immediate)
        {
            if (storm == active && !immediate)
            {
                return;
            }
            storm = active;
            if (immediate)
            {
                stormBlend = active ? 1f : 0f;
                ApplyBlend();
            }
            if (audioDirector != null)
            {
                audioDirector.SetStorm(active);
            }
            if (active)
            {
                nextLightning = Time.time + 2.6f;
            }
        }

        private void Update()
        {
            float target = storm ? 1f : 0f;
            stormBlend = Mathf.MoveTowards(stormBlend, target, Time.deltaTime * 0.22f);
            ApplyBlend();

            if (storm && stormBlend > 0.72f && Time.time >= nextLightning)
            {
                nextLightning = Time.time + Random.Range(3.6f, 7.8f);
                StartCoroutine(LightningFlash());
            }
        }

        private void ApplyBlend()
        {
            float eased = Mathf.SmoothStep(0f, 1f, stormBlend);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = Mathf.Lerp(0.0065f, 0.024f, eased);
            RenderSettings.fogColor = Color.Lerp(new Color(0.035f, 0.075f, 0.125f), new Color(0.055f, 0.065f, 0.075f), eased);
            RenderSettings.ambientLight = Color.Lerp(new Color(0.19f, 0.25f, 0.36f), new Color(0.09f, 0.105f, 0.12f), eased);

            if (moonLight != null)
            {
                moonLight.intensity = Mathf.Lerp(0.92f, 0.36f, eased);
                moonLight.color = Color.Lerp(new Color(0.64f, 0.78f, 1f), new Color(0.46f, 0.54f, 0.61f), eased);
            }
            if (ocean != null)
            {
                ocean.SetStormLevel(eased);
            }
            if (rain != null)
            {
                ParticleSystem.EmissionModule emission = rain.emission;
                emission.rateOverTime = Mathf.Lerp(0f, 1150f, eased);
            }
            if (rainSplash != null)
            {
                ParticleSystem.EmissionModule emission = rainSplash.emission;
                emission.rateOverTime = Mathf.Lerp(0f, 70f, eased);
            }
        }

        private IEnumerator LightningFlash()
        {
            if (lightningLight == null)
            {
                yield break;
            }
            if (audioDirector != null)
            {
                audioDirector.PlayThunder();
            }
            float duration = 0.36f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float pulse = Mathf.Max(0f, Mathf.Sin(elapsed * 58f));
                lightningLight.intensity = pulse * 7.5f;
                lightningLight.color = Color.Lerp(new Color(0.74f, 0.84f, 1f), Color.white, pulse);
                yield return null;
            }
            lightningLight.intensity = 0f;
        }
    }
}
