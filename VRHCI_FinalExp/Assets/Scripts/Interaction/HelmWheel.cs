using UnityEngine;

namespace NightVoyage
{
    public sealed class HelmWheel : MonoBehaviour, IPointerTarget
    {
        private Renderer wheelRenderer;
        private Material idleMaterial;
        private Material hoverMaterial;
        private float visualHeading;
        private float lastHapticTime;

        public float Heading { get; private set; }
        public bool IsHeld { get; private set; }
        public bool ControlsEnabled { get; set; }

        public void Initialize(Renderer targetRenderer, Material idle, Material hover)
        {
            wheelRenderer = targetRenderer;
            idleMaterial = idle;
            hoverMaterial = hover;
            ControlsEnabled = false;
            if (wheelRenderer != null)
            {
                wheelRenderer.sharedMaterial = idleMaterial;
            }
        }

        public void Steer(float degrees)
        {
            if (!ControlsEnabled)
            {
                return;
            }

            Heading = Mathf.Clamp(Heading + degrees, -38f, 38f);
            visualHeading = Heading;
            transform.localRotation = Quaternion.Euler(0f, 0f, -visualHeading);
        }

        public void ResetHeading()
        {
            Heading = 0f;
            visualHeading = 0f;
            transform.localRotation = Quaternion.identity;
        }

        public void OnPointerEnter()
        {
            if (wheelRenderer != null && ControlsEnabled)
            {
                wheelRenderer.sharedMaterial = hoverMaterial;
            }
        }

        public void OnPointerStay(float deltaTime, bool pressed)
        {
            if (!ControlsEnabled)
            {
                return;
            }

            IsHeld = pressed;
            if (pressed)
            {
                float mouseSteer = Input.GetAxis("Mouse X") * 340f;
                float touchSteer = PicoInputBridge.SteeringAxis * 120f;
                float steer = (mouseSteer + touchSteer) * deltaTime;
                Steer(steer);
                if (Mathf.Abs(steer) > 0.12f && Time.time - lastHapticTime > 0.12f)
                {
                    PicoInputBridge.HapticPulse(0.22f, 30);
                    lastHapticTime = Time.time;
                }
            }
            else if (Mathf.Abs(Heading) > 0.2f)
            {
                Heading = Mathf.MoveTowards(Heading, 0f, 8f * deltaTime);
                visualHeading = Mathf.Lerp(visualHeading, Heading, deltaTime * 8f);
                transform.localRotation = Quaternion.Euler(0f, 0f, -visualHeading);
            }
        }

        public void OnPointerExit()
        {
            IsHeld = false;
            if (wheelRenderer != null)
            {
                wheelRenderer.sharedMaterial = idleMaterial;
            }
        }

        public void OnPointerClick()
        {
        }
    }
}
