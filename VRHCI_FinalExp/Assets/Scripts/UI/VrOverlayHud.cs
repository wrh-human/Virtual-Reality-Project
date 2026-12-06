using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class VrOverlayHud : MonoBehaviour
    {
        private Image fadeImage;
        private Text toastText;
        private Text statusText;
        private Coroutine toastRoutine;

        public static VrOverlayHud Create(Transform parent, Camera worldCamera, Font font)
        {
            GameObject root = new GameObject("Vr Overlay Hud", typeof(RectTransform), typeof(Canvas), typeof(VrOverlayHud));
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 0f, 0.55f);
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one * 0.00072f;
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(1600f, 900f);
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = worldCamera;
            canvas.sortingOrder = 30;

            VrOverlayHud overlay = root.GetComponent<VrOverlayHud>();
            overlay.Build(font);
            return overlay;
        }

        private void Build(Font font)
        {
            fadeImage = CreatePanel(transform, "VR Fade", Color.black);
            Stretch(fadeImage.rectTransform);
            fadeImage.raycastTarget = false;

            statusText = CreateText(transform, "VR Status", string.Empty, font, 34, TextAnchor.MiddleCenter, new Color(0.95f, 0.93f, 0.85f, 0.95f));
            SetRect(statusText.rectTransform, new Vector2(0.15f, 0.86f), new Vector2(0.85f, 0.94f));

            toastText = CreateText(transform, "VR Toast", string.Empty, font, 40, TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.46f, 1f));
            SetRect(toastText.rectTransform, new Vector2(0.15f, 0.06f), new Vector2(0.85f, 0.16f));
        }

        public void SetFade(float alpha)
        {
            if (fadeImage == null)
            {
                return;
            }
            Color color = fadeImage.color;
            color.a = alpha;
            fadeImage.color = color;
        }

        public void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
        }

        public void ShowToast(string message, float seconds)
        {
            if (toastText == null)
            {
                return;
            }
            if (toastRoutine != null)
            {
                StopCoroutine(toastRoutine);
            }
            toastRoutine = StartCoroutine(ToastRoutine(message, seconds));
        }

        private IEnumerator ToastRoutine(string message, float seconds)
        {
            toastText.text = message;
            toastText.color = new Color(1f, 0.82f, 0.46f, 1f);
            yield return new WaitForSeconds(seconds);
            float elapsed = 0f;
            while (elapsed < 0.45f)
            {
                elapsed += Time.deltaTime;
                Color color = toastText.color;
                color.a = Mathf.Lerp(1f, 0f, elapsed / 0.45f);
                toastText.color = color;
                yield return null;
            }
            toastText.text = string.Empty;
            toastText.color = new Color(1f, 0.82f, 0.46f, 1f);
            toastRoutine = null;
        }

        private static Image CreatePanel(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text CreateText(Transform parent, string name, string content, Font font, int size, TextAnchor alignment, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.text = content;
            text.font = font;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
