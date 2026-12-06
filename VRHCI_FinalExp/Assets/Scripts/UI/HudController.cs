using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class HudController : MonoBehaviour
    {
        private Canvas canvas;
        private Text titleText;
        private Text statusText;
        private Text compassText;
        private Text hintText;
        private Text toastText;
        private Image warningPanel;
        private Image fadeImage;
        private GameObject worldRoot;
        private Text worldStatusText;
        private Text worldCompassText;
        private GameObject worldWarningRoot;
        private Text worldWarningText;
        private Coroutine toastRoutine;
        private Coroutine warningRoutine;
        private VrOverlayHud vrOverlay;

        public void AttachVrOverlay(VrOverlayHud overlay)
        {
            vrOverlay = overlay;
        }

        public void Initialize(Font font)
        {
            canvas = gameObject.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
            }
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600f, 900f);
            scaler.matchWidthOrHeight = 0.5f;

            Image topBand = CreatePanel(transform, "Top Band", new Color(0.015f, 0.04f, 0.06f, 0.78f));
            SetRect(topBand.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -74f), new Vector2(0f, 0f), Vector2.zero);

            titleText = CreateText(transform, "Title", "云帆万里 · 海上丝路夜航", font, 27, TextAnchor.MiddleLeft, new Color(0.95f, 0.82f, 0.55f, 1f));
            SetRect(titleText.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -74f), new Vector2(0f, 0f), new Vector2(38f, -9f));

            compassText = CreateText(transform, "Compass", "航向  000", font, 24, TextAnchor.MiddleRight, new Color(0.74f, 0.91f, 0.94f, 1f));
            SetRect(compassText.rectTransform, new Vector2(0.5f, 1f), new Vector2(1f, 1f), new Vector2(0f, -74f), new Vector2(0f, 0f), new Vector2(-38f, -9f));

            statusText = CreateText(transform, "Status", "等待启航", font, 21, TextAnchor.MiddleLeft, new Color(0.92f, 0.95f, 0.95f, 1f));
            SetRect(statusText.rectTransform, new Vector2(0f, 0.79f), new Vector2(0.6f, 0.89f), Vector2.zero, Vector2.zero, new Vector2(40f, 0f));

            hintText = CreateText(transform, "Hint", string.Empty, font, 18, TextAnchor.MiddleCenter, new Color(0.79f, 0.87f, 0.88f, 0.9f));
            SetRect(hintText.rectTransform, new Vector2(0.08f, 0f), new Vector2(0.92f, 0.1f), Vector2.zero, Vector2.zero, new Vector2(0f, 10f));

            toastText = CreateText(transform, "Toast", string.Empty, font, 24, TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.46f, 1f));
            SetRect(toastText.rectTransform, new Vector2(0.2f, 0.7f), new Vector2(0.8f, 0.82f), Vector2.zero, Vector2.zero, Vector2.zero);

            warningPanel = CreatePanel(transform, "Warning", new Color(0.55f, 0.05f, 0.035f, 0.88f));
            SetRect(warningPanel.rectTransform, new Vector2(0.24f, 0.77f), new Vector2(0.76f, 0.87f), Vector2.zero, Vector2.zero, Vector2.zero);
            Text warningText = CreateText(warningPanel.transform, "Warning Text", "风暴逼近 · 寻找收帆索", font, 26, TextAnchor.MiddleCenter, new Color(1f, 0.91f, 0.73f, 1f));
            Stretch(warningText.rectTransform);
            warningPanel.gameObject.SetActive(false);

            fadeImage = CreatePanel(transform, "Fader", Color.black);
            Stretch(fadeImage.rectTransform);
            fadeImage.raycastTarget = false;
            fadeImage.gameObject.SetActive(true);

            hintText.text = "左键点击 / 停留选中    右键拖动观察    按住舵轮拖动转向    A/D 掌舵    F 收帆    R 重新开始";
        }

        public void ConfigureWorldDisplay(
            GameObject root,
            Text status,
            Text compass,
            GameObject warningRoot,
            Text warningLabel)
        {
            worldRoot = root;
            worldStatusText = status;
            worldCompassText = compass;
            worldWarningRoot = warningRoot;
            worldWarningText = warningLabel;
            SetWorldHudVisible(false);
        }

        public void SetWorldHudVisible(bool visible)
        {
            if (worldRoot != null)
            {
                worldRoot.SetActive(visible);
            }
        }

        public void SetStatus(string value)
        {
            if (statusText != null)
            {
                statusText.text = value;
            }
            if (worldStatusText != null)
            {
                worldStatusText.text = value;
            }
            if (vrOverlay != null)
            {
                vrOverlay.SetStatus(value);
            }
        }

        public void SetCompass(float heading)
        {
            if (compassText == null)
            {
                return;
            }
            float degrees = Mathf.Repeat(90f + heading * 0.5f, 360f);
            compassText.text = string.Format("航向  {0:000}°", degrees);
            if (worldCompassText != null)
            {
                worldCompassText.text = string.Format("航向 {0:000}°", degrees);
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
            if (vrOverlay != null)
            {
                vrOverlay.ShowToast(message, seconds);
            }
        }

        public void ShowWarning(string message)
        {
            if (warningPanel == null)
            {
                return;
            }
            warningPanel.gameObject.SetActive(true);
            Text label = warningPanel.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = message;
            }
            if (worldWarningRoot != null)
            {
                worldWarningRoot.SetActive(true);
            }
            if (worldWarningText != null)
            {
                worldWarningText.text = message;
            }
            if (warningRoutine != null)
            {
                StopCoroutine(warningRoutine);
            }
            warningRoutine = StartCoroutine(WarningPulse());
        }

        public void HideWarning()
        {
            if (warningRoutine != null)
            {
                StopCoroutine(warningRoutine);
                warningRoutine = null;
            }
            if (warningPanel != null)
            {
                warningPanel.gameObject.SetActive(false);
            }
            if (worldWarningRoot != null)
            {
                worldWarningRoot.SetActive(false);
            }
        }

        public IEnumerator FadeTo(float alpha, float duration)
        {
            Color color = fadeImage.color;
            float start = color.a;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                color.a = Mathf.Lerp(start, alpha, elapsed / duration);
                fadeImage.color = color;
                if (vrOverlay != null)
                {
                    vrOverlay.SetFade(color.a);
                }
                yield return null;
            }
            color.a = alpha;
            fadeImage.color = color;
            if (vrOverlay != null)
            {
                vrOverlay.SetFade(alpha);
            }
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

        private IEnumerator WarningPulse()
        {
            while (warningPanel != null && warningPanel.gameObject.activeSelf)
            {
                float alpha = 0.56f + Mathf.Sin(Time.time * 4.5f) * 0.28f;
                warningPanel.color = new Color(0.58f, 0.055f, 0.03f, alpha);
                yield return null;
            }
        }

        private static Image CreatePanel(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = color;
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

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Vector2 position)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            rect.anchoredPosition = position;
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
