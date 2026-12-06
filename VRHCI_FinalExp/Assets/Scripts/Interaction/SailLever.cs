using System;
using System.Collections;
using UnityEngine;

namespace NightVoyage
{
    public sealed class SailLever : MonoBehaviour, IPointerTarget
    {
        private Transform handle;
        private Renderer handleRenderer;
        private Material idleMaterial;
        private Material readyMaterial;
        private Material activeMaterial;
        private Action onPulled;
        private bool available;
        private bool pulled;

        public bool IsPulled { get { return pulled; } }

        public void Initialize(Transform leverHandle, Renderer targetRenderer, Material idle, Material ready, Material active, Action callback)
        {
            handle = leverHandle;
            handleRenderer = targetRenderer;
            idleMaterial = idle;
            readyMaterial = ready;
            activeMaterial = active;
            onPulled = callback;
            SetAvailable(false);
        }

        public void SetAvailable(bool value)
        {
            available = value;
            if (!value)
            {
                pulled = false;
            }
            if (handleRenderer != null)
            {
                handleRenderer.sharedMaterial = value ? readyMaterial : idleMaterial;
            }
        }

        public void SetCallback(Action callback)
        {
            onPulled = callback;
        }

        public void OnPointerEnter()
        {
            if (available && handleRenderer != null)
            {
                handleRenderer.sharedMaterial = activeMaterial;
            }
        }

        public void OnPointerStay(float deltaTime, bool pressed)
        {
        }

        public void OnPointerExit()
        {
            if (handleRenderer != null)
            {
                handleRenderer.sharedMaterial = available ? readyMaterial : idleMaterial;
            }
        }

        public void OnPointerClick()
        {
            if (!available || pulled)
            {
                return;
            }
            StartCoroutine(PullRoutine());
        }

        private IEnumerator PullRoutine()
        {
            pulled = true;
            Vector3 start = handle.localEulerAngles;
            Vector3 target = new Vector3(48f, start.y, start.z);
            float elapsed = 0f;
            while (elapsed < 0.45f)
            {
                elapsed += Time.deltaTime;
                handle.localEulerAngles = Vector3.Lerp(start, target, elapsed / 0.45f);
                yield return null;
            }
            handle.localEulerAngles = target;
            if (onPulled != null)
            {
                onPulled();
            }
        }
    }
}
