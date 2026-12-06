using System;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class WorldButton : MonoBehaviour, IPointerTarget
    {
        private Image background;
        private Image dwellFill;
        private Text label;
        private Color normalColor;
        private Color hoverColor;
        private Action onClick;
        private float dwellTime;
        private bool triggered;
        private bool interactable = true;

        public float dwellDuration = 1.05f;
        public bool repeatable;

        public void Initialize(Image buttonBackground, Image progress, Text buttonLabel, Color normal, Color hover, Action callback)
        {
            background = buttonBackground;
            dwellFill = progress;
            label = buttonLabel;
            normalColor = normal;
            hoverColor = hover;
            onClick = callback;
            interactable = true;
            SetDwell(0f);
        }

        public void ResetTrigger()
        {
            triggered = false;
            dwellTime = 0f;
            SetDwell(0f);
            if (background != null && interactable)
            {
                background.color = normalColor;
            }
        }

        public void SetInteractable(bool value)
        {
            interactable = value;
            Collider collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = value;
            }
            if (background != null)
            {
                background.color = value ? normalColor : new Color(0.12f, 0.18f, 0.22f, 0.75f);
            }
            if (label != null)
            {
                label.color = value ? new Color(1f, 0.9f, 0.68f, 1f) : new Color(0.46f, 0.5f, 0.53f, 1f);
            }
            if (!value)
            {
                dwellTime = 0f;
                SetDwell(0f);
            }
        }

        public void OnPointerEnter()
        {
            if (!interactable || triggered)
            {
                return;
            }
            background.color = hoverColor;
        }

        public void OnPointerStay(float deltaTime, bool pressed)
        {
            if (!interactable || triggered)
            {
                return;
            }

            dwellTime += deltaTime;
            SetDwell(dwellTime / Mathf.Max(0.1f, dwellDuration));
            if (dwellTime >= dwellDuration)
            {
                Activate();
            }
        }

        public void OnPointerExit()
        {
            if (!interactable)
            {
                return;
            }
            if (triggered && !repeatable)
            {
                return;
            }
            dwellTime = 0f;
            SetDwell(0f);
            background.color = normalColor;
        }

        public void OnPointerClick()
        {
            if (!interactable)
            {
                return;
            }
            Activate();
        }

        private void Activate()
        {
            if (!interactable || (triggered && !repeatable))
            {
                return;
            }

            if (repeatable)
            {
                dwellTime = 0f;
                SetDwell(0f);
            }
            else
            {
                triggered = true;
                SetDwell(1f);
            }

            if (onClick != null)
            {
                onClick();
            }
        }

        private void SetDwell(float amount)
        {
            if (dwellFill != null)
            {
                dwellFill.fillAmount = Mathf.Clamp01(amount);
            }
        }
    }
}
