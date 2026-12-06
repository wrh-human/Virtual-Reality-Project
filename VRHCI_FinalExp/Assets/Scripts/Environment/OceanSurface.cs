using UnityEngine;

namespace NightVoyage
{
    public sealed class OceanSurface : MonoBehaviour
    {
        private Material oceanMaterial;
        private float stormLevel;

        public void Initialize(Material material)
        {
            oceanMaterial = material;
            SetStormLevel(0f);
        }

        public void SetStormLevel(float value)
        {
            stormLevel = Mathf.Clamp01(value);
            if (oceanMaterial == null)
            {
                return;
            }
            oceanMaterial.SetFloat("_WaveHeight", Mathf.Lerp(0.32f, 1.25f, stormLevel));
            oceanMaterial.SetFloat("_WaveSpeed", Mathf.Lerp(0.32f, 0.85f, stormLevel));
            oceanMaterial.SetFloat("_Storm", stormLevel);
        }

        private void Update()
        {
            if (oceanMaterial != null)
            {
                oceanMaterial.SetFloat("_AmbientStorm", stormLevel);
            }
        }
    }
}
