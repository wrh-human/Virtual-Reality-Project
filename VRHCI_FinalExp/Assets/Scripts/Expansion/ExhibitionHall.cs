using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class ExhibitionHall : MonoBehaviour
    {
        private const string TextBaochuan =
            "据《明史·郑和传》记载，郑和船队中最大的宝船长44丈4尺、宽18丈，折合现今151.18米、宽61.6米。"
            + "全船队约240艘，其中宝船63艘。船有4层，9桅可挂12张帆，锚重数千斤，需200人方能启航，"
            + "一艘可容纳1000余人，载重量800吨，体式巍然，巨无匹敌。";

        private const string TextZhenghe =
            "郑和（1371年—1433年），云南昆阳人，中国明朝航海家、外交家。早年从侍燕王朱棣，有智略、知兵习战，"
            + "是“靖难之役”的有功之臣。先后七下西洋，跨越半个地球，完成了人类历史上伟大的壮举，"
            + "对中外经济、文化交往起到了积极作用。";

        private const string TextLonggu =
            "中国古代船舶的龙骨结构是造船业中的一项重大发明。宋代尖底海船甲板平整，船舷下削如刃，横断面为V形，"
            + "尖底船下设置贯通首尾的龙骨，用以支撑船身，使船只更坚固，同时吃水深、抗御风浪能力十分强。"
            + "欧洲船只于十九世纪初才开始采用这种结构，比中国晚了数百年。";

        private Font font;
        private Camera viewCamera;
        private HudController hud;
        private VoyageAudio audioDirector;
        private PlayerView playerView;
        private Transform root;
        private GameObject courseBaoChuan;
        private Renderer shipHull;
        private GameObject keelObject;
        private Transform statueRoot;
        private Vector3 cameraHomePosition;
        private Quaternion cameraHomeRotation;

        private readonly Dictionary<string, bool> visited = new Dictionary<string, bool>();
        private readonly List<GameObject> exhibitPanels = new List<GameObject>();
        private GameObject departureRoot;
        private Coroutine restoreHullCoroutine;
        private bool completed;
        private bool touring;

        public bool Completed { get { return completed; } }
        public event Action OnCompleted;

        public void Configure(
            Transform parent,
            Camera cameraForUi,
            Font chineseFont,
            HudController hudController,
            VoyageAudio audioSource,
            PlayerView view,
            Transform shipRoot)
        {
            font = chineseFont;
            viewCamera = cameraForUi;
            hud = hudController;
            audioDirector = audioSource;
            playerView = view;

            root = new GameObject("Exhibition Root").transform;
            root.SetParent(parent, false);

            cameraHomePosition = new Vector3(0f, 3.05f, -8.5f);
            cameraHomeRotation = Quaternion.Euler(5f, 0f, 0f);

            if (shipRoot != null)
            {
                Transform courseTransform = shipRoot.Find("Course BaoChuan");
                if (courseTransform != null)
                {
                    courseBaoChuan = courseTransform.gameObject;
                }
                Transform hullTransform = shipRoot.Find("Hull Mesh");
                if (hullTransform != null)
                {
                    shipHull = hullTransform.GetComponent<Renderer>();
                }
                BuildKeel(shipRoot);
            }

            BuildStatue();
            BuildExhibitPanels();
            if (hud != null)
            {
                hud.SetStatus("第一幕 · 港口展览馆");
                hud.ShowToast("射线停留选择展项，集齐三枚观览印记", 3.2f);
            }
        }

        public void Destroy()
        {
            StopAllCoroutines();
            if (courseBaoChuan != null)
            {
                courseBaoChuan.SetActive(true);
            }
            if (shipHull != null)
            {
                shipHull.enabled = true;
            }
            if (keelObject != null)
            {
                Destroy(keelObject);
                keelObject = null;
            }
            if (root != null)
            {
                Destroy(root.gameObject);
            }
        }

        private void BuildKeel(Transform shipRoot)
        {
            if (courseBaoChuan != null)
            {
                keelObject = CourseAssetLoader.InstantiateCourseShip(
                    CourseAssetLoader.KeelPath,
                    "Course Keel Structure",
                    shipRoot,
                    CourseAssetLoader.MainShipLocalPosition,
                    CourseAssetLoader.MainShipLocalRotation,
                    CourseAssetLoader.MainShipScale,
                    true);
            }
            else
            {
                keelObject = CourseAssetLoader.InstantiateFittedByLength(
                    CourseAssetLoader.KeelPath,
                    "Course Keel Structure",
                    shipRoot,
                    new Vector3(0f, -0.35f, 1.0f),
                    Quaternion.identity,
                    14.2f,
                    false,
                    true);
            }
            if (keelObject != null)
            {
                CourseAssetLoader.ApplyEmissiveHighlight(keelObject, new Color(0.85f, 0.36f, 0.08f), 0.28f);
            }
            else
            {
                Material keelMaterial = ExpansionFactory.MakeStandard("Keel Glow Wood", new Color(0.5f, 0.2f, 0.08f), 0.1f, 0.4f, new Color(0.9f, 0.28f, 0.05f), 1.6f);
                keelObject = ExpansionFactory.CreateCube("Keel Beam", new Vector3(0f, -0.72f, 1.05f), new Vector3(0.22f, 0.5f, 13.2f), keelMaterial, shipRoot, false);
            }
            keelObject.SetActive(false);
        }

        private void BuildStatue()
        {
            statueRoot = new GameObject("Zheng He Statue").transform;
            statueRoot.SetParent(root, false);
            statueRoot.position = new Vector3(4.6f, 0f, -4.2f);
            statueRoot.rotation = Quaternion.Euler(0f, -32f, 0f);

            Material stoneMaterial = ExpansionFactory.MakeStandard("Statue Base", new Color(0.1f, 0.13f, 0.15f), 0.05f, 0.25f, Color.black, 0f);
            ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Statue Pedestal", new Vector3(0f, 0.25f, 0f), new Vector3(1.5f, 0.25f, 1.5f), stoneMaterial, statueRoot, false);

            GameObject zhengHeModel = CourseAssetLoader.InstantiateFittedByHeight(
                CourseAssetLoader.ZhengHePath,
                "ZhengHe 3D Model",
                statueRoot,
                new Vector3(0f, 0.5f, 0f),
                Quaternion.Euler(0f, 180f, 0f),
                2.05f,
                CourseAssetLoader.ZhengHeControllerPath);

            if (zhengHeModel != null)
            {
                CourseAssetLoader.InstantiateFittedByHeight(
                    CourseAssetLoader.Soldier01Path,
                    "Guard Left",
                    statueRoot,
                    new Vector3(-1.15f, 0.05f, -0.25f),
                    Quaternion.Euler(0f, 168f, 0f),
                    1.78f,
                    CourseAssetLoader.SoldierControllerPath);

                CourseAssetLoader.InstantiateFittedByHeight(
                    CourseAssetLoader.Soldier02Path,
                    "Guard Right",
                    statueRoot,
                    new Vector3(1.15f, 0.05f, -0.25f),
                    Quaternion.Euler(0f, 192f, 0f),
                    1.78f,
                    CourseAssetLoader.SoldierControllerPath);
            }
            else
            {
                Material robeMaterial = ExpansionFactory.MakeStandard("Statue Robe", new Color(0.42f, 0.05f, 0.05f), 0.05f, 0.42f, new Color(0.18f, 0.01f, 0.01f), 0.5f);
                Material skinMaterial = ExpansionFactory.MakeStandard("Statue Skin", new Color(0.72f, 0.55f, 0.42f), 0f, 0.35f, Color.black, 0f);
                Material goldMaterial = ExpansionFactory.MakeStandard("Statue Gold", new Color(0.64f, 0.42f, 0.13f), 0.7f, 0.7f, new Color(0.3f, 0.14f, 0.02f), 0.4f);

                ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Statue Robe", new Vector3(0f, 1.15f, 0f), new Vector3(0.52f, 0.7f, 0.52f), robeMaterial, statueRoot, false);
                ExpansionFactory.CreatePrimitive(PrimitiveType.Sphere, "Statue Shoulders", new Vector3(0f, 1.85f, 0f), new Vector3(0.72f, 0.4f, 0.5f), robeMaterial, statueRoot, false);
                ExpansionFactory.CreatePrimitive(PrimitiveType.Sphere, "Statue Head", new Vector3(0f, 2.25f, 0f), new Vector3(0.3f, 0.34f, 0.3f), skinMaterial, statueRoot, false);
                ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Statue Hat", new Vector3(0f, 2.48f, 0f), new Vector3(0.24f, 0.09f, 0.24f), goldMaterial, statueRoot, false);
                ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Statue Arm Left", new Vector3(-0.34f, 1.7f, 0.12f), new Vector3(0.12f, 0.34f, 0.12f), robeMaterial, statueRoot, false).transform.localRotation = Quaternion.Euler(38f, 0f, 12f);
                GameObject scroll = ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Statue Scroll", new Vector3(-0.3f, 1.62f, 0.4f), new Vector3(0.07f, 0.28f, 0.07f), goldMaterial, statueRoot, false);
                scroll.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }

            ExpansionFactory.AddPointLight("Statue Spot", new Vector3(0f, 3.4f, -1.6f), new Color(1f, 0.78f, 0.52f), 2.1f, 8f, statueRoot);
            ExpansionFactory.AddSign(statueRoot, new Vector3(0f, 0.62f, -0.95f), "航海家 · 郑和", 0.24f, new Color(0.96f, 0.79f, 0.45f), font);
        }

        private void BuildExhibitPanels()
        {
            CreateExhibitPanel("宝船", "宝船 · 巨舰之躯", TextBaochuan, new Vector3(-3.4f, 2.5f, -3.4f), 16f);
            CreateExhibitPanel("郑和", "郑和 · 七下西洋", TextZhenghe, new Vector3(0f, 2.7f, -3.0f), 0f);
            CreateExhibitPanel("龙骨", "龙骨 · 匠心之脊", TextLonggu, new Vector3(3.4f, 2.5f, -3.4f), -16f);
        }

        private void CreateExhibitPanel(string id, string title, string content, Vector3 position, float yaw)
        {
            GameObject panel = ExpansionFactory.CreateWorldCanvas(root, viewCamera, "Exhibit " + id, position, new Vector2(520f, 680f), 0.0021f);
            panel.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Image backing = ExpansionFactory.CreateUiImage(panel.transform, "Backing", new Color(0.02f, 0.05f, 0.07f, 0.92f));
            ExpansionFactory.Stretch(backing.rectTransform, 0f);
            ExpansionFactory.AddBorder(panel.transform, new Color(0.58f, 0.43f, 0.18f, 0.9f), 4f);

            string iconPath = id == "宝船"
                ? CourseAssetLoader.UiBaoChuanPath
                : (id == "郑和" ? CourseAssetLoader.UiZhengHePath : CourseAssetLoader.UiLongGuPath);
            Sprite frameSprite = CourseAssetLoader.LoadUiSprite(CourseAssetLoader.UiXuanFuTaiPath);
            Sprite iconSprite = CourseAssetLoader.LoadUiSprite(iconPath);
            if (frameSprite != null)
            {
                Image frameImg = ExpansionFactory.CreateUiImage(panel.transform, "Hex Frame", Color.white);
                frameImg.sprite = frameSprite;
                frameImg.preserveAspect = true;
                ExpansionFactory.SetUiRect(frameImg.rectTransform, new Vector2(0.32f, 0.73f), new Vector2(0.68f, 0.96f));
            }
            if (iconSprite != null)
            {
                Image iconImg = ExpansionFactory.CreateUiImage(panel.transform, "Exhibit Icon", Color.white);
                iconImg.sprite = iconSprite;
                iconImg.preserveAspect = true;
                ExpansionFactory.SetUiRect(iconImg.rectTransform, new Vector2(0.35f, 0.75f), new Vector2(0.65f, 0.94f));
            }

            Text heading = ExpansionFactory.CreateUiText(panel.transform, "Heading", title, font, 28, TextAnchor.MiddleCenter, new Color(0.97f, 0.79f, 0.43f));
            ExpansionFactory.SetUiRect(heading.rectTransform, new Vector2(0.06f, 0.64f), new Vector2(0.94f, 0.74f));

            Text body = ExpansionFactory.CreateUiText(panel.transform, "Body", string.Empty, font, 19, TextAnchor.UpperLeft, new Color(0.88f, 0.9f, 0.85f));
            ExpansionFactory.SetUiRect(body.rectTransform, new Vector2(0.08f, 0.21f), new Vector2(0.92f, 0.63f));
            body.lineSpacing = 1.18f;

            TypewriterText typewriter = panel.AddComponent<TypewriterText>();
            typewriter.Initialize(body);

            Text stamp = ExpansionFactory.CreateUiText(panel.transform, "Visited Stamp", "✔ 已观览", font, 22, TextAnchor.MiddleCenter, new Color(0.4f, 0.9f, 0.5f));
            ExpansionFactory.SetUiRect(stamp.rectTransform, new Vector2(0.62f, 0.04f), new Vector2(0.96f, 0.14f));
            stamp.gameObject.SetActive(false);

            string exhibitId = id;
            WorldButton exhibitButton = ExpansionFactory.CreateWorldButton(
                panel.transform,
                font,
                "Open " + id,
                "观 览 · " + id,
                new Vector2(0.18f, 0.05f),
                new Vector2(0.58f, 0.16f),
                new Color(0.09f, 0.31f, 0.34f, 0.98f),
                new Color(0.13f, 0.55f, 0.58f, 1f),
                delegate { OpenExhibit(exhibitId, content, typewriter, stamp); });
            exhibitButton.repeatable = true;

            exhibitPanels.Add(panel);
        }

        private void OpenExhibit(string id, string content, TypewriterText typewriter, Text stamp)
        {
            if (touring)
            {
                return;
            }
            if (audioDirector != null)
            {
                audioDirector.PlayClick();
            }
            typewriter.Play(content, 34f);
            visited[id] = true;
            if (stamp != null)
            {
                stamp.gameObject.SetActive(true);
            }
            PicoInputBridge.HapticPulse(0.3f, 60);

            if (id == "龙骨")
            {
                ShowKeel(true);
            }
            else if (id == "郑和")
            {
                StartCoroutine(StatueTourRoutine(content));
            }

            if (visited.Count >= 3 && departureRoot == null)
            {
                BuildDepartureButton();
            }
        }

        private void ShowKeel(bool visible)
        {
            if (courseBaoChuan != null)
            {
                courseBaoChuan.SetActive(!visible);
            }
            if (shipHull != null)
            {
                shipHull.enabled = !visible;
            }
            if (keelObject != null)
            {
                keelObject.SetActive(visible);
            }
            if (hud != null)
            {
                hud.ShowToast(visible ? "船身暂时隐藏，露出贯通首尾的龙骨。" : "船身已复原。", 2.6f);
            }
            if (restoreHullCoroutine != null)
            {
                StopCoroutine(restoreHullCoroutine);
                restoreHullCoroutine = null;
            }
            if (!visible)
            {
                return;
            }
            restoreHullCoroutine = StartCoroutine(RestoreHullRoutine());
        }

        private IEnumerator RestoreHullRoutine()
        {
            yield return new WaitForSeconds(9f);
            restoreHullCoroutine = null;
            ShowKeel(false);
        }

        private IEnumerator StatueTourRoutine(string content)
        {
            touring = true;
            SetPanelsVisible(false);
            if (hud != null)
            {
                yield return StartCoroutine(hud.FadeTo(1f, 0.4f));
            }
            yield return StartCoroutine(playerView.TransitionTo(
                new Vector3(4.6f, 2.1f, -6.4f),
                Quaternion.Euler(2f, 0f, 0f),
                0.9f));
            if (hud != null)
            {
                yield return StartCoroutine(hud.FadeTo(0f, 0.6f));
                hud.ShowToast("瞻仰航海家郑和像 · 点击或扳机可提前返回", 3.5f);
            }
            float waitElapsed = 0f;
            while (waitElapsed < 6.5f)
            {
                waitElapsed += Time.deltaTime;
                if (waitElapsed > 0.6f && (Input.GetMouseButtonDown(0) || PicoInputBridge.ConfirmDown || Input.GetKeyDown(KeyCode.F3)))
                {
                    break;
                }
                yield return null;
            }
            if (hud != null)
            {
                yield return StartCoroutine(hud.FadeTo(1f, 0.4f));
            }
            yield return StartCoroutine(playerView.TransitionTo(cameraHomePosition, cameraHomeRotation, 0.9f));
            if (hud != null)
            {
                yield return StartCoroutine(hud.FadeTo(0f, 0.6f));
            }
            SetPanelsVisible(true);
            touring = false;
        }

        private void SetPanelsVisible(bool visible)
        {
            for (int i = 0; i < exhibitPanels.Count; i++)
            {
                if (exhibitPanels[i] != null)
                {
                    exhibitPanels[i].SetActive(visible);
                }
            }
            if (departureRoot != null)
            {
                departureRoot.SetActive(visible);
            }
        }

        private void BuildDepartureButton()
        {
            departureRoot = ExpansionFactory.CreateWorldCanvas(root, viewCamera, "Departure Panel", new Vector3(0f, 1.15f, -3.6f), new Vector2(760f, 200f), 0.0021f);
            Image backing = ExpansionFactory.CreateUiImage(departureRoot.transform, "Backing", new Color(0.04f, 0.09f, 0.08f, 0.94f));
            ExpansionFactory.Stretch(backing.rectTransform, 0f);
            ExpansionFactory.AddBorder(departureRoot.transform, new Color(0.72f, 0.52f, 0.2f, 0.95f), 4f);

            ExpansionFactory.CreateWorldButton(
                departureRoot.transform,
                font,
                "To Workshop",
                "登船出海 · 进入结构工坊",
                new Vector2(0.14f, 0.22f),
                new Vector2(0.86f, 0.78f),
                new Color(0.15f, 0.3f, 0.24f, 0.98f),
                new Color(0.25f, 0.55f, 0.4f, 1f),
                delegate { Complete(); });

            if (touring)
            {
                departureRoot.SetActive(false);
            }

            if (audioDirector != null)
            {
                audioDirector.PlaySuccess();
            }
            if (hud != null)
            {
                hud.ShowToast("三枚观览印记集齐，可以登船了！", 3f);
            }
        }

        private void Complete()
        {
            if (completed)
            {
                return;
            }
            completed = true;
            if (audioDirector != null)
            {
                audioDirector.PlayClick();
            }
            if (OnCompleted != null)
            {
                OnCompleted();
            }
        }
    }
}
