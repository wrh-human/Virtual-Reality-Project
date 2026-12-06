using UnityEngine;

namespace NightVoyage
{
    public sealed class FlagWave : MonoBehaviour
    {
        private Vector3 originalScale;
        private float phase;
        private float windStrength = 1f;

        private void Start()
        {
            originalScale = transform.localScale;
            phase = Random.Range(0f, 20f);
        }

        public void SetWind(float strength)
        {
            windStrength = Mathf.Clamp01(strength);
        }

        private void Update()
        {
            float wave = Mathf.Sin(Time.time * (2.3f + windStrength * 2.9f) + phase);
            transform.localScale = new Vector3(originalScale.x * (1f + wave * 0.045f), originalScale.y, originalScale.z);
            transform.localRotation = Quaternion.Euler(wave * 3.5f * windStrength, wave * 2f, 0f);
        }
    }
}
