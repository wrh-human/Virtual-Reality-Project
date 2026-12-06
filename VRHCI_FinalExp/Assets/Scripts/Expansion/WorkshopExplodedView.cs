using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class WorkshopExplodedView : MonoBehaviour
    {
        private sealed class Part
        {
            public string Name;
            public string Description;
            public Transform Body;
            public Vector3 Home;
            public Vector3 Exploded;
            public ExplodedPart Behaviour;
            public Renderer BodyRenderer;
            public GameObject Plaque;
            public Coroutine MoveCoroutine;
            public bool Snapped;
        }

        private Font font;
        private Camera viewCamera;
        private HudController hud;
        private VoyageAudio audioDirector;
        private Transform root;
        private Transform shipRoot;
        private Material woodMaterial;
        private Material darkWoodMaterial;
        private Material sailMaterial;
        private Material keelMaterial;
        private Material hoverMaterial;
        private readonly List<Part> parts = new List<Part>();
        private GameObject controlPanel;
        private WorldButton explodeButton;
        private WorldButton assembleButton;
        private Text progressText;
        private bool exploded;
        private bool completing;
        private bool completed;

        public bool Completed { get { return completed; } }
        public event Action OnCompleted;

        public void Configure(Transform parent, Camera cameraForUi, Font chineseFont, HudController hudController, VoyageAudio audioSource)
        {
            font = chineseFont;
            viewCamera = cameraForUi;
            hud = hudController;
            audioDirector = audioSource;

            root = new GameObject("Workshop Root").transform;
            root.SetParent(parent, false);

            woodMaterial = ExpansionFactory.MakeStandard("Workshop Wood", new Color(0.62f, 0.45f, 0.32f), 0.14f, 0.4f, Color.black, 0f);
            darkWoodMaterial = ExpansionFactory.MakeStandard("Workshop Dark Wood", new Color(0.38f, 0.28f, 0.2f), 0.06f, 0.3f, Color.black, 0f);
            sailMaterial = ExpansionFactory.MakeStandard("Workshop Sail", new Color(0.85f, 0.76f, 0.6f), 0f, 0.25f, new Color(0.12f, 0.07f, 0.02f), 0.5f);
            keelMaterial = ExpansionFactory.MakeStandard("Workshop Keel", new Color(0.5f, 0.2f, 0.08f), 0.1f, 0.4f, new Color(0.9f, 0.28f, 0.05f), 1.4f);
            hoverMaterial = ExpansionFactory.MakeStandard("Workshop Hover", new Color(0.35f, 0.6f, 0.62f), 0.2f, 0.6f, new Color(0.1f, 0.4f, 0.42f), 1.8f);

            CourseAssetLoader.ApplyTexture(woodMaterial, CourseAssetLoader.HullWoodTex, CourseAssetLoader.HullWoodNormalTex, new Vector2(2f, 2f));
            CourseAssetLoader.ApplyTexture(darkWoodMaterial, CourseAssetLoader.DeckWoodTex, CourseAssetLoader.DeckWoodNormalTex, new Vector2(2f, 4f));
            CourseAssetLoader.ApplyTexture(sailMaterial, CourseAssetLoader.SailFabricTex, null, Vector2.one);

            BuildDisplayShip();
            BuildControlPanel();
            if (hud != null)
            {
                hud.SetStatus("第二幕 · 宝船结构工坊");
                hud.ShowToast("先拆解宝船，再逐件复原，认识四层结构。", 3.2f);
            }
        }

        public void Destroy()
        {
            if (root != null)
            {
                Destroy(root.gameObject);
            }
        }

        private void BuildDisplayShip()
        {
            shipRoot = new GameObject("Workshop Bao Chuan").transform;
            shipRoot.SetParent(root, false);
            shipRoot.position = new Vector3(0f, 0.7f, -4.4f);
            shipRoot.rotation = Quaternion.Euler(0f, 24f, 0f);

            ExpansionFactory.AddPointLight("Workshop Key Light", new Vector3(0f, 3.8f, 1.8f), new Color(1f, 0.72f, 0.38f), 2.1f, 12f, shipRoot);

            GameObject courseShip = CourseAssetLoader.InstantiateCourseShip(
                CourseAssetLoader.BaoChuanPath,
                "Workshop Real BaoChuan",
                shipRoot,
                Vector3.zero,
                Quaternion.Euler(0f, -90f, 0f),
                0.055f,
                true);

            if (courseShip != null && TryBuildCourseWorkshopParts(courseShip.transform))
            {
                return;
            }
            if (courseShip != null)
            {
                Destroy(courseShip);
            }

            shipRoot.position = new Vector3(0f, 1.1f, -4.4f);
            shipRoot.localScale = Vector3.one * 0.36f;

            Part hull = CreatePart("船体", "V形尖底船身，甲板平整，船舷下削如刃。", null, new Vector3(0f, 0f, 0f), new Vector3(-5.5f, 0f, 0f));
            hull.Body = ExpansionFactory.CreatePrimitive(PrimitiveType.Cube, "Part Hull", Vector3.zero, new Vector3(4.4f, 1.1f, 13.4f), woodMaterial, shipRoot, true).transform;
            Register(hull, woodMaterial);

            Part deck = CreatePart("甲板层", "四层楼台之上的主甲板，可容千余人。", null, new Vector3(0f, 0.75f, 0.6f), new Vector3(0f, 2.8f, 0f));
            deck.Body = ExpansionFactory.CreatePrimitive(PrimitiveType.Cube, "Part Deck", new Vector3(0f, 0.75f, 0.6f), new Vector3(4.0f, 0.3f, 12.4f), darkWoodMaterial, shipRoot, true).transform;
            Register(deck, darkWoodMaterial);

            Part keel = CreatePart("龙骨", "贯通首尾的中脊，支撑船身、加深吃水、抗御风浪。", null, new Vector3(0f, -0.75f, 0.6f), new Vector3(0f, -3.2f, 0f));
            GameObject keelModel = CourseAssetLoader.InstantiateFittedByLength(
                CourseAssetLoader.KeelPath,
                "Part Keel",
                shipRoot,
                new Vector3(0f, -0.75f, 0.6f),
                Quaternion.identity,
                12.6f,
                false,
                true);
            if (keelModel != null)
            {
                BoxCollider keelCollider = keelModel.AddComponent<BoxCollider>();
                keelCollider.size = new Vector3(2.8f, 2.2f, 12.6f);
                CourseAssetLoader.ApplyEmissiveHighlight(keelModel, new Color(0.85f, 0.34f, 0.06f), 0.25f);
                keel.Body = keelModel.transform;
                Register(keel, null);
            }
            else
            {
                keel.Body = ExpansionFactory.CreatePrimitive(PrimitiveType.Cube, "Part Keel", new Vector3(0f, -0.75f, 0.6f), new Vector3(0.32f, 0.6f, 12.6f), keelMaterial, shipRoot, true).transform;
                Register(keel, keelMaterial);
            }

            Part foreMast = CreatePart("前桅与帆", "九桅十二帆之一，硬帆可转，借八面来风。", null, new Vector3(0f, 3.3f, 4.4f), new Vector3(4.6f, 1.6f, 1.4f));
            foreMast.Body = BuildMastPart("Part Fore Mast", new Vector3(0f, 3.3f, 4.4f), 5.6f, 3.4f, 2.2f);
            Register(foreMast, darkWoodMaterial);

            Part aftMast = CreatePart("后桅与帆", "后桅略低，与前帆错开受风。", null, new Vector3(0f, 2.9f, 1.2f), new Vector3(4.6f, 0.4f, -2.2f));
            aftMast.Body = BuildMastPart("Part Aft Mast", new Vector3(0f, 2.9f, 1.2f), 4.6f, 2.8f, 1.8f);
            Register(aftMast, darkWoodMaterial);

            Part rudder = CreatePart("船舵", "尾舵定航向，牵之以舵轮。", null, new Vector3(0f, -0.1f, -6.4f), new Vector3(-4.2f, -1.4f, -1.8f));
            rudder.Body = ExpansionFactory.CreatePrimitive(PrimitiveType.Cube, "Part Rudder", new Vector3(0f, -0.1f, -6.4f), new Vector3(0.24f, 1.6f, 0.9f), darkWoodMaterial, shipRoot, true).transform;
            Register(rudder, darkWoodMaterial);
        }

        private bool TryBuildCourseWorkshopParts(Transform courseShip)
        {
            Transform hullObj = FindDescendant(courseShip, "Object974");
            Transform sailA = FindDescendant(courseShip, "Object968");
            Transform sailB = FindDescendant(courseShip, "Object969");
            Transform flagObj = FindDescendant(courseShip, "Qi");
            Transform deckFore = FindDescendant(courseShip, "Object964");
            Transform deckAft = FindDescendant(courseShip, "Object965");
            if (hullObj == null || sailA == null || flagObj == null)
            {
                return false;
            }

            RegisterCoursePart("船体与楼台", "四层楼台与V形尖底船身，雕龙画彩，可容千余人。", WrapCourseSubmesh("Workshop Hull", hullObj, new Vector3(2.2f, 1.8f, 4.8f)), new Vector3(-2.3f, 0.1f, 0f));

            Transform sailsGroup = new GameObject("Workshop Sails").transform;
            sailsGroup.SetParent(shipRoot, false);
            sailsGroup.localPosition = Vector3.zero;
            sailA.SetParent(sailsGroup, true);
            if (sailB != null)
            {
                sailB.SetParent(sailsGroup, true);
            }
            AddWorldBoxCollider(sailsGroup.gameObject, new Vector3(0f, 1.85f, 0.2f), new Vector3(1.5f, 2.0f, 4.4f));
            RegisterCoursePart("九桅硬帆", "九桅十二帆可随风转向，借八面来风远航西洋。", sailsGroup, new Vector3(2.2f, 0.85f, 0.35f));

            RegisterCoursePart("明代旌旗", "主桅与船楼旌旗标示旗舰号令，辨风向、壮船威。", WrapCourseSubmesh("Workshop Flags", flagObj, new Vector3(1.6f, 2.2f, 4.2f)), new Vector3(1.9f, 1.45f, -0.6f));

            if (deckFore != null)
            {
                RegisterCoursePart("前甲板舱盖", "水密隔舱顶盖，遇礁破损一舱而不沉全船。", WrapCourseSubmesh("Workshop Fore Deck", deckFore, new Vector3(1.0f, 0.55f, 1.1f)), new Vector3(-0.7f, 1.35f, 1.0f));
            }
            if (deckAft != null)
            {
                RegisterCoursePart("后甲板舱盖", "中后舱储粮储水，保障万人远洋数月补给。", WrapCourseSubmesh("Workshop Aft Deck", deckAft, new Vector3(1.0f, 0.55f, 1.1f)), new Vector3(0.7f, 1.35f, -1.0f));
            }

            Transform keelWrapper = new GameObject("Workshop Real Keel").transform;
            keelWrapper.SetParent(shipRoot, false);
            keelWrapper.localPosition = Vector3.zero;
            GameObject keelModel = CourseAssetLoader.InstantiateCourseShip(
                CourseAssetLoader.KeelPath,
                "Course Keel Mesh",
                keelWrapper,
                Vector3.zero,
                Quaternion.Euler(0f, -90f, 0f),
                0.055f,
                true);
            if (keelModel != null)
            {
                AddWorldBoxCollider(keelWrapper.gameObject, new Vector3(0f, 0.9f, 0f), new Vector3(1.8f, 1.5f, 4.6f));
                CourseAssetLoader.ApplyEmissiveHighlight(keelModel, new Color(0.85f, 0.34f, 0.06f), 0.25f);
                RegisterCoursePart("贯通龙骨", "贯通首尾的中脊与肋骨，支撑巨舰、抗御惊涛骇浪。", keelWrapper, new Vector3(0f, -1.15f, 0f));
            }
            else
            {
                Destroy(keelWrapper.gameObject);
            }

            Destroy(courseShip.gameObject);
            return parts.Count >= 4;
        }

        private Transform WrapCourseSubmesh(string wrapperName, Transform submesh, Vector3 colliderSize)
        {
            Transform wrapper = new GameObject(wrapperName).transform;
            wrapper.SetParent(shipRoot, false);
            wrapper.localPosition = Vector3.zero;
            submesh.SetParent(wrapper, true);
            Renderer r = wrapper.GetComponentInChildren<Renderer>(true);
            Vector3 center = r != null ? wrapper.InverseTransformPoint(r.bounds.center) : new Vector3(0f, 1.2f, 0f);
            AddWorldBoxCollider(wrapper.gameObject, center, colliderSize);
            return wrapper;
        }

        private static void AddWorldBoxCollider(GameObject target, Vector3 center, Vector3 size)
        {
            BoxCollider col = target.AddComponent<BoxCollider>();
            col.center = center;
            col.size = size;
        }

        private void RegisterCoursePart(string name, string description, Transform body, Vector3 explodedOffset)
        {
            Part part = CreatePart(name, description, body, body.localPosition, explodedOffset);
            part.Body = body;
            Register(part, null);
            if (part.Plaque != null)
            {
                Renderer r = body.GetComponentInChildren<Renderer>(true);
                Vector3 plaquePos = r != null ? body.InverseTransformPoint(r.bounds.center) + Vector3.up * 1.15f : new Vector3(0f, 2.2f, 0f);
                part.Plaque.transform.localPosition = plaquePos;
                TextMesh tm = part.Plaque.GetComponent<TextMesh>();
                if (tm != null)
                {
                    tm.characterSize = 0.055f;
                }
            }
        }

        private static Transform FindDescendant(Transform rootTransform, string targetName)
        {
            Transform[] children = rootTransform.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i].name == targetName)
                {
                    return children[i];
                }
            }
            return null;
        }

        private Transform BuildMastPart(string name, Vector3 position, float height, float sailWidth, float sailHeight)
        {
            Transform partRoot = new GameObject(name, typeof(BoxCollider), typeof(ExplodedPart)).transform;
            partRoot.SetParent(shipRoot, false);
            partRoot.localPosition = position;
            BoxCollider collider = partRoot.GetComponent<BoxCollider>();
            collider.center = new Vector3(0f, height * 0.2f, 0f);
            collider.size = new Vector3(Mathf.Max(0.7f, sailWidth), height * 0.9f, 0.9f);

            ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Mast Pole", new Vector3(0f, height * 0.2f, 0f), new Vector3(0.14f, height * 0.5f, 0.14f), darkWoodMaterial, partRoot, false);
            ExpansionFactory.CreatePrimitive(PrimitiveType.Cube, "Mast Sail", new Vector3(0f, height * 0.3f, -0.12f), new Vector3(sailWidth, sailHeight, 0.08f), sailMaterial, partRoot, false);
            ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Mast Yard", new Vector3(0f, height * 0.62f, 0f), new Vector3(0.08f, sailWidth * 0.55f, 0.08f), darkWoodMaterial, partRoot, false).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            return partRoot;
        }

        private Part CreatePart(string name, string description, Transform body, Vector3 home, Vector3 explodedOffset)
        {
            Part part = new Part();
            part.Name = name;
            part.Description = description;
            part.Home = home;
            part.Exploded = home + explodedOffset;
            part.Snapped = true;
            return part;
        }

        private void Register(Part part, Material idleMaterial)
        {
            parts.Add(part);
            if (part.Body == null)
            {
                return;
            }
            part.Home = part.Body.localPosition;
            ExplodedPart behaviour = part.Body.GetComponent<ExplodedPart>();
            if (behaviour == null)
            {
                behaviour = part.Body.gameObject.AddComponent<ExplodedPart>();
            }
            part.Behaviour = behaviour;
            Renderer renderer = part.Body.GetComponentInChildren<Renderer>();
            if (renderer == null)
            {
                renderer = part.Body.GetComponent<Renderer>();
            }
            part.BodyRenderer = renderer;
            Material resolvedIdle = idleMaterial != null ? idleMaterial : (renderer != null ? renderer.sharedMaterial : null);
            behaviour.Configure(part.Name, resolvedIdle, hoverMaterial, renderer, delegate { SnapBack(part); });

            GameObject plaque = new GameObject("Plaque " + part.Name);
            plaque.transform.SetParent(part.Body, false);
            plaque.transform.localPosition = new Vector3(0f, 2.6f, 0f);
            TextMesh plaqueText = plaque.AddComponent<TextMesh>();
            plaqueText.text = part.Name + "\n" + part.Description;
            plaqueText.font = font;
            plaqueText.fontSize = 40;
            plaqueText.characterSize = 0.32f;
            plaqueText.anchor = TextAnchor.MiddleCenter;
            plaqueText.alignment = TextAlignment.Center;
            plaqueText.color = new Color(0.95f, 0.85f, 0.55f);
            MeshRenderer plaqueRenderer = plaque.GetComponent<MeshRenderer>();
            plaqueRenderer.sharedMaterial = font.material;
            plaque.SetActive(false);
            part.Plaque = plaque;
        }

        private void BuildControlPanel()
        {
            controlPanel = ExpansionFactory.CreateWorldCanvas(root, viewCamera, "Workshop Controls", new Vector3(0f, 3.4f, -3.6f), new Vector2(880f, 190f), 0.0021f);
            Image backing = ExpansionFactory.CreateUiImage(controlPanel.transform, "Backing", new Color(0.02f, 0.05f, 0.07f, 0.9f));
            ExpansionFactory.Stretch(backing.rectTransform, 0f);
            ExpansionFactory.AddBorder(controlPanel.transform, new Color(0.58f, 0.43f, 0.18f, 0.9f), 4f);

            progressText = ExpansionFactory.CreateUiText(controlPanel.transform, "Progress", "等待拆解 · 0 / 6", font, 24, TextAnchor.MiddleCenter, new Color(0.93f, 0.9f, 0.78f));
            ExpansionFactory.SetUiRect(progressText.rectTransform, new Vector2(0.05f, 0.58f), new Vector2(0.95f, 0.95f));

            explodeButton = ExpansionFactory.CreateWorldButton(
                controlPanel.transform,
                font,
                "Explode",
                "拆 解 宝 船",
                new Vector2(0.1f, 0.08f),
                new Vector2(0.44f, 0.5f),
                new Color(0.2f, 0.14f, 0.08f, 0.98f),
                new Color(0.4f, 0.28f, 0.14f, 1f),
                delegate { Explode(); });

            assembleButton = ExpansionFactory.CreateWorldButton(
                controlPanel.transform,
                font,
                "Assemble All",
                "一 键 复 原",
                new Vector2(0.56f, 0.08f),
                new Vector2(0.9f, 0.5f),
                new Color(0.12f, 0.3f, 0.3f, 0.98f),
                new Color(0.22f, 0.56f, 0.49f, 1f),
                delegate { StartCoroutine(AssembleAllRoutine()); });
            assembleButton.SetInteractable(false);
        }

        private void Explode()
        {
            if (exploded || completing || completed)
            {
                return;
            }
            exploded = true;
            if (explodeButton != null)
            {
                explodeButton.SetInteractable(false);
            }
            if (assembleButton != null)
            {
                assembleButton.ResetTrigger();
                assembleButton.SetInteractable(true);
            }
            if (audioDirector != null)
            {
                audioDirector.PlayBell();
            }
            StartCoroutine(ExplodeRoutine());
            if (hud != null)
            {
                hud.ShowToast("结构已展开：停留或点击部件，让它吸附归位。", 3.2f);
            }
        }

        private IEnumerator ExplodeRoutine()
        {
            for (int i = 0; i < parts.Count; i++)
            {
                Part part = parts[i];
                part.Snapped = false;
                if (part.Behaviour != null)
                {
                    part.Behaviour.SetInteractive(true);
                }
                if (part.Plaque != null)
                {
                    part.Plaque.SetActive(true);
                }
                StartMovePart(part, part.Exploded, 0.7f);
                yield return new WaitForSeconds(0.12f);
            }
            UpdateProgress();
        }

        private IEnumerator AssembleAllRoutine()
        {
            if (!exploded || completing || completed)
            {
                yield break;
            }
            if (assembleButton != null)
            {
                assembleButton.SetInteractable(false);
            }
            for (int i = 0; i < parts.Count; i++)
            {
                Part part = parts[i];
                if (!part.Snapped)
                {
                    if (part.Behaviour != null)
                    {
                        part.Behaviour.SetInteractive(false);
                    }
                    StartCoroutine(SnapRoutine(part));
                    yield return new WaitForSeconds(0.09f);
                }
            }
        }

        private void SnapBack(Part part)
        {
            if (!exploded || part.Snapped || completing || completed)
            {
                return;
            }
            StartCoroutine(SnapRoutine(part));
        }

        private IEnumerator SnapRoutine(Part part)
        {
            part.Snapped = true;
            if (part.Behaviour != null)
            {
                part.Behaviour.SetInteractive(false);
            }
            if (part.Plaque != null)
            {
                part.Plaque.SetActive(false);
            }
            yield return StartMovePart(part, part.Home, 0.45f);
            if (audioDirector != null)
            {
                audioDirector.PlayCustom(ExpansionAudio.Stamp, 0.5f);
            }
            PicoInputBridge.HapticPulse(0.4f, 70);
            UpdateProgress();
            if (AllSnapped())
            {
                StartCoroutine(CompleteRoutine());
            }
        }

        private Coroutine StartMovePart(Part part, Vector3 target, float duration)
        {
            if (part.MoveCoroutine != null)
            {
                StopCoroutine(part.MoveCoroutine);
            }
            part.MoveCoroutine = StartCoroutine(MovePart(part, target, duration));
            return part.MoveCoroutine;
        }

        private IEnumerator MovePart(Part part, Vector3 target, float duration)
        {
            if (part.Body == null)
            {
                yield break;
            }
            Vector3 start = part.Body.localPosition;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                part.Body.localPosition = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, elapsed / duration));
                yield return null;
            }
            part.Body.localPosition = target;
            part.MoveCoroutine = null;
        }

        private bool AllSnapped()
        {
            for (int i = 0; i < parts.Count; i++)
            {
                if (!parts[i].Snapped)
                {
                    return false;
                }
            }
            return exploded;
        }

        private void UpdateProgress()
        {
            int snapped = 0;
            for (int i = 0; i < parts.Count; i++)
            {
                if (parts[i].Snapped)
                {
                    snapped++;
                }
            }
            if (progressText != null)
            {
                progressText.text = (exploded ? "复原进度 · " : "等待拆解 · ") + snapped + " / " + parts.Count;
            }
        }

        private IEnumerator CompleteRoutine()
        {
            if (completing || completed)
            {
                yield break;
            }
            completing = true;
            if (assembleButton != null)
            {
                assembleButton.SetInteractable(false);
            }
            if (audioDirector != null)
            {
                audioDirector.PlaySuccess();
            }
            if (hud != null)
            {
                hud.ShowToast("宝船复原完成！接下来亲手画一条航线。", 3f);
            }
            Light flash = ExpansionFactory.AddPointLight("Workshop Complete Flash", new Vector3(0f, 3f, -4.4f), new Color(1f, 0.8f, 0.4f), 4.5f, 12f, root);
            float elapsed = 0f;
            while (elapsed < 1.2f)
            {
                elapsed += Time.deltaTime;
                flash.intensity = Mathf.Lerp(4.5f, 0f, elapsed / 1.2f);
                yield return null;
            }
            Destroy(flash.gameObject);
            yield return new WaitForSeconds(0.6f);
            completed = true;
            if (OnCompleted != null)
            {
                OnCompleted();
            }
        }

        private sealed class ExplodedPart : MonoBehaviour, IPointerTarget
        {
            private Material idle;
            private Material hover;
            private Renderer targetRenderer;
            private Action snapCallback;
            private float dwell;
            private bool interactive;
            private bool busy;

            public void Configure(string name, Material idleMaterial, Material hoverMaterial, Renderer renderer, Action onSnap)
            {
                idle = idleMaterial;
                hover = hoverMaterial;
                targetRenderer = renderer;
                snapCallback = onSnap;
                interactive = false;
                busy = false;
            }

            public void SetInteractive(bool value)
            {
                interactive = value;
                busy = false;
                dwell = 0f;
                if (!value && targetRenderer != null && idle != null)
                {
                    targetRenderer.sharedMaterial = idle;
                }
            }

            public void OnPointerEnter()
            {
                if (interactive && !busy && targetRenderer != null)
                {
                    targetRenderer.sharedMaterial = hover;
                }
            }

            public void OnPointerStay(float deltaTime, bool pressed)
            {
                if (!interactive || busy)
                {
                    return;
                }
                dwell += deltaTime;
                if (pressed || dwell > 1.15f)
                {
                    busy = true;
                    if (targetRenderer != null)
                    {
                        targetRenderer.sharedMaterial = idle;
                    }
                    if (snapCallback != null)
                    {
                        snapCallback();
                    }
                }
            }

            public void OnPointerExit()
            {
                dwell = 0f;
                if (targetRenderer != null && idle != null)
                {
                    targetRenderer.sharedMaterial = idle;
                }
            }

            public void OnPointerClick()
            {
                if (!interactive || busy)
                {
                    return;
                }
                busy = true;
                if (targetRenderer != null && idle != null)
                {
                    targetRenderer.sharedMaterial = idle;
                }
                if (snapCallback != null)
                {
                    snapCallback();
                }
            }
        }
    }
}
