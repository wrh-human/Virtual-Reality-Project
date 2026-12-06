using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace NightVoyage
{
    public static class ExpansionFactory
    {
        public static Material MakeStandard(string name, Color color, float metallic, float smoothness, Color emission, float emissionIntensity)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.name = name;
            material.color = color;
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Glossiness", smoothness);
            if (emissionIntensity > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission * emissionIntensity);
            }
            return material;
        }

        public static GameObject CreatePrimitive(
            PrimitiveType type,
            string name,
            Vector3 position,
            Vector3 scale,
            Material material,
            Transform parent,
            bool withCollider)
        {
            GameObject primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent, false);
            primitive.transform.localPosition = position;
            primitive.transform.localScale = scale;
            Renderer renderer = primitive.GetComponent<Renderer>();
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
            }
            if (!withCollider)
            {
                Collider collider = primitive.GetComponent<Collider>();
                if (collider != null)
                {
                    Object.Destroy(collider);
                }
            }
            return primitive;
        }

        public static GameObject CreateCube(
            string name,
            Vector3 position,
            Vector3 scale,
            Material material,
            Transform parent,
            bool withCollider)
        {
            return CreatePrimitive(PrimitiveType.Cube, name, position, scale, material, parent, withCollider);
        }

        public static Light AddPointLight(string name, Vector3 position, Color color, float intensity, float range, Transform parent)
        {
            GameObject lightObject = new GameObject(name);
            lightObject.transform.SetParent(parent, false);
            lightObject.transform.localPosition = position;
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            return light;
        }

        public static void AddSign(Transform parent, Vector3 position, string content, float fontSize, Color color, Font font)
        {
            GameObject sign = new GameObject("Sign · " + content);
            sign.transform.SetParent(parent, false);
            sign.transform.localPosition = position;
            sign.transform.localRotation = Quaternion.identity;
            TextMesh mesh = sign.AddComponent<TextMesh>();
            mesh.text = content;
            mesh.font = font;
            mesh.fontSize = 72;
            mesh.characterSize = fontSize * 0.018f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color;
            mesh.richText = false;
            MeshRenderer renderer = sign.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = font.material;
        }

        public static GameObject CreateWorldCanvas(Transform parent, Camera worldCamera, string name, Vector3 position, Vector2 size, float scale)
        {
            GameObject root = new GameObject(name, typeof(RectTransform), typeof(Canvas));
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            root.transform.rotation = Quaternion.identity;
            root.transform.localScale = Vector3.one * scale;
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = worldCamera;
            canvas.sortingOrder = 6;
            return root;
        }

        public static Image CreateUiImage(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static Text CreateUiText(Transform parent, string name, string content, Font font, int fontSize, TextAnchor alignment, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.text = content;
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        public static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        public static void SetUiRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static void AddBorder(Transform parent, Color color, float thickness)
        {
            Image top = CreateUiImage(parent, "Border Top", color);
            top.rectTransform.anchorMin = new Vector2(0f, 1f);
            top.rectTransform.anchorMax = new Vector2(1f, 1f);
            top.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            top.rectTransform.sizeDelta = new Vector2(0f, thickness);
            top.rectTransform.anchoredPosition = new Vector2(0f, -thickness * 0.5f);

            Image bottom = CreateUiImage(parent, "Border Bottom", color);
            bottom.rectTransform.anchorMin = new Vector2(0f, 0f);
            bottom.rectTransform.anchorMax = new Vector2(1f, 0f);
            bottom.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            bottom.rectTransform.sizeDelta = new Vector2(0f, thickness);
            bottom.rectTransform.anchoredPosition = new Vector2(0f, thickness * 0.5f);

            Image left = CreateUiImage(parent, "Border Left", color);
            left.rectTransform.anchorMin = new Vector2(0f, 0f);
            left.rectTransform.anchorMax = new Vector2(0f, 1f);
            left.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            left.rectTransform.sizeDelta = new Vector2(thickness, 0f);
            left.rectTransform.anchoredPosition = new Vector2(thickness * 0.5f, 0f);

            Image right = CreateUiImage(parent, "Border Right", color);
            right.rectTransform.anchorMin = new Vector2(1f, 0f);
            right.rectTransform.anchorMax = new Vector2(1f, 1f);
            right.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            right.rectTransform.sizeDelta = new Vector2(thickness, 0f);
            right.rectTransform.anchoredPosition = new Vector2(-thickness * 0.5f, 0f);
        }

        public static WorldButton CreateWorldButton(
            Transform parent,
            Font font,
            string name,
            string text,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Color normal,
            Color hover,
            UnityEngine.Events.UnityAction callback)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(BoxCollider), typeof(WorldButton));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image background = buttonObject.GetComponent<Image>();
            background.color = normal;

            BoxCollider collider = buttonObject.GetComponent<BoxCollider>();
            collider.size = new Vector3(rect.rect.width, rect.rect.height, 5f);

            Text label = CreateUiText(buttonObject.transform, "Label", text, font, 30, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.68f));
            Stretch(label.rectTransform, 8f);

            Image progress = CreateUiImage(buttonObject.transform, "Dwell Progress", new Color(0.98f, 0.66f, 0.21f, 0.92f));
            progress.rectTransform.anchorMin = new Vector2(0f, 0f);
            progress.rectTransform.anchorMax = new Vector2(1f, 0f);
            progress.rectTransform.pivot = new Vector2(0.5f, 0f);
            progress.rectTransform.sizeDelta = new Vector2(0f, 5f);
            progress.rectTransform.anchoredPosition = Vector2.zero;
            progress.type = Image.Type.Filled;
            progress.fillMethod = Image.FillMethod.Horizontal;
            progress.fillOrigin = 0;
            progress.fillAmount = 0f;

            WorldButton worldButton = buttonObject.GetComponent<WorldButton>();
            worldButton.Initialize(background, progress, label, normal, hover, delegate { callback.Invoke(); });
            return worldButton;
        }

        public static LineRenderer CreateLine(Transform parent, string name, Color color, float startWidth, float endWidth, bool worldSpace)
        {
            GameObject lineObject = new GameObject(name);
            lineObject.transform.SetParent(parent, false);
            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.positionCount = 0;
            line.startWidth = startWidth;
            line.endWidth = endWidth;
            line.material = MakeStandard(name + " Material", color, 0f, 0.4f, color, 1.2f);
            line.useWorldSpace = worldSpace;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            return line;
        }
    }
}
