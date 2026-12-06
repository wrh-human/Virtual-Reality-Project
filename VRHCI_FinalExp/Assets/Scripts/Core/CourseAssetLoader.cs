using UnityEngine;

namespace NightVoyage
{
    public static class CourseAssetLoader
    {
        public const string ZhengHePath = "CourseAssets/Peoples/ZhengHe";
        public const string ZhengHeControllerPath = "CourseAssets/Animations/zhenghe";
        public const string Soldier01Path = "CourseAssets/Peoples/Soldier_01";
        public const string Soldier02Path = "CourseAssets/Peoples/Soldier_02";
        public const string SoldierControllerPath = "CourseAssets/Animations/solider";
        public const string KeelPath = "CourseAssets/Ships/ChuanLongGu";
        public const string BaoChuanPath = "CourseAssets/Ships/BaoChuan";
        public const string Flag02Path = "CourseAssets/Ships/Qi_02";
        public const string Flag03Path = "CourseAssets/Ships/Qi_03";
        public const string Flag04Path = "CourseAssets/Ships/Qi_04";
        public const string Flag02ControllerPath = "CourseAssets/Animations/Qi_02";
        public const string Flag03ControllerPath = "CourseAssets/Animations/Qi_03";
        public const string Flag04ControllerPath = "CourseAssets/Animations/Qi_04";

        public const string HullWoodTex = "CourseAssets/Ships/Textures/HullWood";
        public const string HullWoodNormalTex = "CourseAssets/Ships/Textures/HullWood_N";
        public const string DeckWoodTex = "CourseAssets/Ships/Textures/DeckWood";
        public const string DeckWoodNormalTex = "CourseAssets/Ships/Textures/DeckWood_N";
        public const string SailFabricTex = "CourseAssets/Ships/Textures/SailFabric";
        public const string GunwaleWoodTex = "CourseAssets/Ships/Textures/GunwaleWood";
        public const string RopeTex = "CourseAssets/Ships/Textures/RopeTex";

        public const string UiBaoChuanPath = "CourseAssets/UI/baochuan";
        public const string UiZhengHePath = "CourseAssets/UI/zhenghe";
        public const string UiLongGuPath = "CourseAssets/UI/longgu";
        public const string UiXuanFuTaiPath = "CourseAssets/UI/xuanfutai";

        public static readonly Vector3 MainShipLocalPosition = new Vector3(0f, -1.72f, 0f);
        public static readonly Quaternion MainShipLocalRotation = Quaternion.Euler(0f, -90f, 0f);
        public const float MainShipScale = 0.18f;

        public static GameObject InstantiateCourseShip(
            string resourcePath,
            string instanceName,
            Transform parent,
            Vector3 localPosition,
            Quaternion localRotation,
            float uniformScale,
            bool removeColliders = true)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            if (prefab == null)
            {
                return null;
            }

            GameObject instance = Object.Instantiate(prefab, parent, false);
            instance.name = instanceName;
            instance.transform.localPosition = localPosition;
            instance.transform.localRotation = localRotation;
            instance.transform.localScale = Vector3.one * uniformScale;

            if (removeColliders)
            {
                StripColliders(instance);
            }
            return instance;
        }

        public static GameObject InstantiateFittedByHeight(
            string resourcePath,
            string instanceName,
            Transform parent,
            Vector3 localPosition,
            Quaternion localRotation,
            float targetHeight,
            string animatorControllerPath = null,
            bool removeColliders = true)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            if (prefab == null)
            {
                return null;
            }

            GameObject pivot = new GameObject(instanceName);
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = localPosition;
            pivot.transform.localRotation = localRotation;

            GameObject instance = Object.Instantiate(prefab, pivot.transform, false);
            instance.name = prefab.name;
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;

            if (removeColliders)
            {
                StripColliders(instance);
            }

            AssignAnimator(instance, animatorControllerPath);
            FitInstanceToHeight(pivot.transform, instance.transform, targetHeight, true);
            return pivot;
        }

        public static GameObject InstantiateFittedByLength(
            string resourcePath,
            string instanceName,
            Transform parent,
            Vector3 localPosition,
            Quaternion localRotation,
            float targetLength,
            bool alignBottom = false,
            bool removeColliders = true)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            if (prefab == null)
            {
                return null;
            }

            GameObject pivot = new GameObject(instanceName);
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = localPosition;
            pivot.transform.localRotation = localRotation;

            GameObject instance = Object.Instantiate(prefab, pivot.transform, false);
            instance.name = prefab.name;
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;

            if (removeColliders)
            {
                StripColliders(instance);
            }

            FitInstanceToMaxExtent(pivot.transform, instance.transform, targetLength, alignBottom);
            return pivot;
        }

        public static void ApplyTexture(Material material, string albedoPath, string normalPath, Vector2 tiling)
        {
            if (material == null)
            {
                return;
            }
            Texture2D albedo = Resources.Load<Texture2D>(albedoPath);
            if (albedo != null && material.HasProperty("_MainTex"))
            {
                material.SetTexture("_MainTex", albedo);
                material.SetTextureScale("_MainTex", tiling);
            }
            if (!string.IsNullOrEmpty(normalPath))
            {
                Texture2D normal = Resources.Load<Texture2D>(normalPath);
                if (normal != null && material.HasProperty("_BumpMap"))
                {
                    material.SetTexture("_BumpMap", normal);
                    material.SetTextureScale("_BumpMap", tiling);
                    material.EnableKeyword("_NORMALMAP");
                }
            }
        }

        public static Sprite LoadUiSprite(string resourcePath)
        {
            Sprite sprite = Resources.Load<Sprite>(resourcePath);
            if (sprite != null)
            {
                return sprite;
            }
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                return null;
            }
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));
        }

        public static void ApplyEmissiveHighlight(GameObject root, Color emissionColor, float intensity)
        {
            if (root == null)
            {
                return;
            }
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] mats = renderers[i].materials;
                for (int m = 0; m < mats.Length; m++)
                {
                    if (mats[m] != null && mats[m].HasProperty("_EmissionColor"))
                    {
                        mats[m].EnableKeyword("_EMISSION");
                        mats[m].SetColor("_EmissionColor", emissionColor * intensity);
                    }
                }
            }
        }

        private static void AssignAnimator(GameObject instance, string controllerPath)
        {
            if (string.IsNullOrEmpty(controllerPath))
            {
                return;
            }
            RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>(controllerPath);
            if (controller == null)
            {
                return;
            }
            Animator animator = instance.GetComponentInChildren<Animator>(true);
            if (animator == null)
            {
                animator = instance.AddComponent<Animator>();
            }
            animator.runtimeAnimatorController = controller;
        }

        private static void StripColliders(GameObject root)
        {
            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                Object.Destroy(colliders[i]);
            }
        }

        private static void FitInstanceToHeight(Transform pivot, Transform instance, float targetHeight, bool alignBottom)
        {
            Bounds bounds;
            if (!TryGetLocalBounds(pivot, instance, out bounds))
            {
                return;
            }
            float currentHeight = Mathf.Max(0.001f, bounds.size.y);
            float scale = targetHeight / currentHeight;
            instance.localScale = Vector3.one * scale;

            if (TryGetLocalBounds(pivot, instance, out bounds))
            {
                Vector3 offset = new Vector3(
                    -bounds.center.x,
                    alignBottom ? -bounds.min.y : -bounds.center.y,
                    -bounds.center.z);
                instance.localPosition += offset;
            }
        }

        private static void FitInstanceToMaxExtent(Transform pivot, Transform instance, float targetLength, bool alignBottom)
        {
            Bounds bounds;
            if (!TryGetLocalBounds(pivot, instance, out bounds))
            {
                return;
            }
            float maxExtent = Mathf.Max(0.001f, Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z)));
            float scale = targetLength / maxExtent;
            instance.localScale = Vector3.one * scale;

            // Orient longest horizontal axis along local +Z so ships/keels align with bow-stern axis.
            if (TryGetLocalBounds(pivot, instance, out bounds) && bounds.size.x > bounds.size.z * 1.15f)
            {
                instance.localRotation = Quaternion.Euler(0f, 90f, 0f);
            }

            if (TryGetLocalBounds(pivot, instance, out bounds))
            {
                Vector3 offset = new Vector3(
                    -bounds.center.x,
                    alignBottom ? -bounds.min.y : -bounds.center.y,
                    -bounds.center.z);
                instance.localPosition += offset;
            }
        }

        private static bool TryGetLocalBounds(Transform pivot, Transform instance, out Bounds result)
        {
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            bool hasBounds = false;
            result = new Bounds(Vector3.zero, Vector3.zero);
            for (int i = 0; i < renderers.Length; i++)
            {
                Bounds worldBounds = renderers[i].bounds;
                Vector3 min = worldBounds.min;
                Vector3 max = worldBounds.max;
                Vector3[] corners =
                {
                    new Vector3(min.x, min.y, min.z),
                    new Vector3(max.x, min.y, min.z),
                    new Vector3(min.x, max.y, min.z),
                    new Vector3(max.x, max.y, min.z),
                    new Vector3(min.x, min.y, max.z),
                    new Vector3(max.x, min.y, max.z),
                    new Vector3(min.x, max.y, max.z),
                    new Vector3(max.x, max.y, max.z)
                };
                for (int c = 0; c < corners.Length; c++)
                {
                    Vector3 localCorner = pivot.InverseTransformPoint(corners[c]);
                    if (!hasBounds)
                    {
                        result = new Bounds(localCorner, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                    {
                        result.Encapsulate(localCorner);
                    }
                }
            }
            return hasBounds;
        }
    }
}
