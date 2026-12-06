using System.Collections;
using UnityEngine;

namespace NightVoyage
{
    public sealed class HarborFireworks : MonoBehaviour
    {
        private HudController hud;
        private VoyageAudio audioDirector;
        private Transform root;
        private Material particleMaterial;

        public void Configure(Transform parent, HudController hudController, VoyageAudio audioSource)
        {
            hud = hudController;
            audioDirector = audioSource;
            root = new GameObject("Harbor Fireworks Root").transform;
            root.SetParent(parent, false);

            Shader shader = Shader.Find("NightVoyage/Rain");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Transparent");
            }
            if (shader != null)
            {
                particleMaterial = new Material(shader);
                particleMaterial.name = "Firework Particle";
                if (particleMaterial.HasProperty("_Color"))
                {
                    particleMaterial.SetColor("_Color", Color.white);
                }
            }
        }

        public void PlayShow()
        {
            StartCoroutine(ShowRoutine());
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private IEnumerator ShowRoutine()
        {
            Color[] palette =
            {
                new Color(1f, 0.55f, 0.15f),
                new Color(0.35f, 0.85f, 1f),
                new Color(1f, 0.3f, 0.4f),
                new Color(0.55f, 1f, 0.5f),
                new Color(0.9f, 0.75f, 0.3f)
            };

            if (hud != null)
            {
                hud.ShowToast("古里港放起烟花，迎接宝船入港。", 3.5f);
            }

            for (int burst = 0; burst < 9; burst++)
            {
                Vector3 position = new Vector3(Random.Range(-14f, 14f), Random.Range(9f, 18f), Random.Range(14f, 24f));
                Color color = palette[burst % palette.Length];
                SpawnBurst(position, color);
                if (audioDirector != null)
                {
                    audioDirector.PlayCustom(ExpansionAudio.Firework, 0.7f);
                }
                yield return new WaitForSeconds(Random.Range(0.7f, 1.4f));
            }

            yield return new WaitForSeconds(5f);
            Destroy();
            Object.Destroy(this);
        }

        private void SpawnBurst(Vector3 position, Color color)
        {
            GameObject burstObject = new GameObject("Firework Burst");
            burstObject.transform.SetParent(root, false);
            burstObject.transform.localPosition = position;

            ParticleSystem system = burstObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.loop = false;
            main.duration = 0.2f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(5.5f, 9f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
            main.startColor = color;
            main.maxParticles = 220;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 180) });

            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.4f;

            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.y = new ParticleSystem.MinMaxCurve(-3.2f);

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = system.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = gradient;

            ParticleSystemRenderer renderer = burstObject.GetComponent<ParticleSystemRenderer>();
            if (particleMaterial != null)
            {
                renderer.sharedMaterial = particleMaterial;
            }

            Light glow = ExpansionFactory.AddPointLight("Firework Glow", position, color, 3.4f, 18f, root);
            StartCoroutine(FadeGlow(glow, 0.8f));

            Object.Destroy(burstObject, 4.5f);
        }

        private IEnumerator FadeGlow(Light glow, float duration)
        {
            float start = glow.intensity;
            float elapsed = 0f;
            while (elapsed < duration && glow != null)
            {
                elapsed += Time.deltaTime;
                glow.intensity = Mathf.Lerp(start, 0f, elapsed / duration);
                yield return null;
            }
            if (glow != null)
            {
                Object.Destroy(glow.gameObject);
            }
        }
    }
}
