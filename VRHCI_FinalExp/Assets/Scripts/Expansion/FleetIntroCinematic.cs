using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class FleetIntroCinematic : MonoBehaviour
    {
        private readonly List<Transform> ships = new List<Transform>();
        private readonly List<float> shipSpeeds = new List<float>();

        private Font font;
        private Camera viewCamera;
        private VoyageAudio audioDirector;
        private HudController hud;
        private Transform root;
        private Material woodMaterial;
        private Material sailMaterial;
        private Material lanternMaterial;
        private Material flagMaterial;
        private GameObject titleRoot;
        private TypewriterText titleTypewriter;
        private Text titleText;
        private bool skipRequested;
        private bool finished;

        public bool Finished { get { return finished; } }

        public void Configure(Transform parent, Camera cameraForUi, Font chineseFont, VoyageAudio audioSource, HudController hudController)
        {
            font = chineseFont;
            viewCamera = cameraForUi;
            audioDirector = audioSource;
            hud = hudController;

            root = new GameObject("Fleet Intro Root").transform;
            root.SetParent(parent, false);

            woodMaterial = ExpansionFactory.MakeStandard("Fleet Wood", new Color(0.16f, 0.07f, 0.032f), 0.1f, 0.35f, Color.black, 0f);
            sailMaterial = ExpansionFactory.MakeStandard("Fleet Sail", new Color(0.62f, 0.5f, 0.33f), 0f, 0.25f, new Color(0.1f, 0.06f, 0.02f), 0.6f);
            lanternMaterial = ExpansionFactory.MakeStandard("Fleet Lantern", new Color(0.85f, 0.26f, 0.05f), 0f, 0.5f, new Color(1f, 0.24f, 0.04f), 3.2f);
            flagMaterial = ExpansionFactory.MakeStandard("Fleet Flag", new Color(0.56f, 0.05f, 0.025f), 0f, 0.3f, new Color(0.3f, 0.015f, 0.006f), 0.8f);
        }

        public IEnumerator Run()
        {
            BuildFleet();
            BuildTitle();
            StartCoroutine(DrumRoutine());

            if (hud != null)
            {
                hud.SetStatus("序章 · 万帆齐发");
                hud.ShowToast("点击 / 扳机键 可跳过序章", 3.5f);
            }

            const float duration = 11.5f;
            float elapsed = 0f;
            while (elapsed < duration && !skipRequested)
            {
                elapsed += Time.deltaTime;
                TickFleet(Time.deltaTime, elapsed);
                if (Input.GetMouseButtonDown(0) || PicoInputBridge.ConfirmDown || Input.GetKeyDown(KeyCode.F3))
                {
                    skipRequested = true;
                }
                yield return null;
            }

            yield return StartCoroutine(FadeOutFleet());
            finished = true;
        }

        public void Tick(float deltaTime)
        {
            if (!finished && !skipRequested)
            {
                TickFleet(deltaTime, Time.time);
            }
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private void BuildFleet()
        {
            bool hasCourseShip = Resources.Load<GameObject>(CourseAssetLoader.BaoChuanPath) != null;
            int count = hasCourseShip ? 18 : 34;
            for (int i = 0; i < count; i++)
            {
                float lane = (i % 2 == 0 ? -1f : 1f) * Random.Range(10f, 68f);
                float depth = Random.Range(26f, 120f);
                float scale = Mathf.Lerp(1.2f, 0.45f, Mathf.InverseLerp(10f, 68f, Mathf.Abs(lane)));
                Transform ship = BuildFleetShip(new Vector3(lane, -0.5f, depth), scale);
                ships.Add(ship);
                shipSpeeds.Add(Random.Range(2.4f, 4.6f) * scale);
            }
        }

        private Transform BuildFleetShip(Vector3 position, float scale)
        {
            Transform shipRoot = new GameObject("Fleet Ship").transform;
            shipRoot.SetParent(root, false);
            shipRoot.position = position;
            shipRoot.rotation = Quaternion.Euler(0f, Random.Range(-6f, 6f), 0f);
            shipRoot.localScale = Vector3.one * scale;

            GameObject courseShip = CourseAssetLoader.InstantiateCourseShip(
                CourseAssetLoader.BaoChuanPath,
                "Fleet BaoChuan",
                shipRoot,
                new Vector3(0f, -0.8f, 0f),
                Quaternion.Euler(0f, 90f, 0f),
                0.095f,
                true);

            if (courseShip != null)
            {
                ExpansionFactory.CreatePrimitive(PrimitiveType.Sphere, "Fleet Lantern Bow", new Vector3(0f, 1.4f, -4.1f), Vector3.one * 0.34f, lanternMaterial, shipRoot, false);
                ExpansionFactory.CreatePrimitive(PrimitiveType.Sphere, "Fleet Lantern Stern", new Vector3(0f, 1.9f, 3.6f), Vector3.one * 0.3f, lanternMaterial, shipRoot, false);
                return shipRoot;
            }

            ExpansionFactory.CreateCube("Fleet Hull", new Vector3(0f, 0.3f, 0f), new Vector3(2.4f, 0.7f, 7.4f), woodMaterial, shipRoot, false);
            ExpansionFactory.CreateCube("Fleet Bow", new Vector3(0f, 0.55f, 3.9f), new Vector3(1.6f, 0.9f, 0.9f), woodMaterial, shipRoot, false);
            ExpansionFactory.CreateCube("Fleet Deckhouse", new Vector3(0f, 1.0f, -2.2f), new Vector3(1.7f, 0.8f, 1.8f), woodMaterial, shipRoot, false);

            for (int m = 0; m < 2; m++)
            {
                float z = m == 0 ? 1.6f : -0.8f;
                float height = m == 0 ? 5.2f : 4.1f;
                ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Fleet Mast", new Vector3(0f, height * 0.5f + 0.6f, z), new Vector3(0.09f, height * 0.5f, 0.09f), woodMaterial, shipRoot, false);
                ExpansionFactory.CreatePrimitive(PrimitiveType.Cube, "Fleet Sail", new Vector3(0f, height * 0.62f, z - 0.1f), new Vector3(2.6f, 2.1f, 0.06f), sailMaterial, shipRoot, false);
            }

            ExpansionFactory.CreatePrimitive(PrimitiveType.Sphere, "Fleet Lantern Bow", new Vector3(0f, 1.35f, 3.9f), Vector3.one * 0.28f, lanternMaterial, shipRoot, false);
            ExpansionFactory.CreatePrimitive(PrimitiveType.Sphere, "Fleet Lantern Stern", new Vector3(0f, 1.7f, -2.2f), Vector3.one * 0.24f, lanternMaterial, shipRoot, false);

            GameObject flag = new GameObject("Fleet Pennant", typeof(MeshFilter), typeof(MeshRenderer), typeof(FlagWave));
            flag.transform.SetParent(shipRoot, false);
            flag.transform.localPosition = new Vector3(0f, 6.1f, 1.6f);
            Mesh mesh = new Mesh();
            mesh.vertices = new[]
            {
                new Vector3(0f, 0.3f, 0f),
                new Vector3(0f, -0.3f, 0f),
                new Vector3(0.85f, 0f, -0.08f)
            };
            mesh.triangles = new[] { 0, 1, 2 };
            mesh.RecalculateNormals();
            flag.GetComponent<MeshFilter>().sharedMesh = mesh;
            flag.GetComponent<MeshRenderer>().sharedMaterial = flagMaterial;
            flag.GetComponent<FlagWave>().SetWind(0.75f);

            return shipRoot;
        }

        private void BuildTitle()
        {
            titleRoot = ExpansionFactory.CreateWorldCanvas(root, viewCamera, "Fleet Intro Title", new Vector3(0f, 3.4f, 14f), new Vector2(1000f, 260f), 0.0032f);
            Image panel = ExpansionFactory.CreateUiImage(titleRoot.transform, "Title Panel", new Color(0.012f, 0.03f, 0.045f, 0.68f));
            ExpansionFactory.Stretch(panel.rectTransform, 0f);
            ExpansionFactory.AddBorder(titleRoot.transform, new Color(0.68f, 0.5f, 0.2f, 0.9f), 4f);

            titleText = ExpansionFactory.CreateUiText(titleRoot.transform, "Title Text", string.Empty, font, 46, TextAnchor.MiddleCenter, new Color(0.98f, 0.8f, 0.4f, 1f));
            ExpansionFactory.Stretch(titleText.rectTransform, 12f);

            titleTypewriter = titleRoot.AddComponent<TypewriterText>();
            titleTypewriter.Initialize(titleText);
            titleTypewriter.Play("云 帆 万 里 · 重 走 海 上 丝 绸 之 路", 6f);
        }

        private IEnumerator DrumRoutine()
        {
            yield return new WaitForSeconds(0.6f);
            float interval = 0.55f;
            float elapsed = 0f;
            while (!finished && !skipRequested && elapsed < 11f)
            {
                if (audioDirector != null)
                {
                    audioDirector.PlayCustom(ExpansionAudio.Drum, 0.5f + 0.2f * Mathf.PingPong(elapsed, 1.1f));
                }
                yield return new WaitForSeconds(interval);
                elapsed += interval;
                interval = Mathf.MoveTowards(interval, 0.34f, 0.02f);
            }
        }

        private void TickFleet(float deltaTime, float time)
        {
            for (int i = 0; i < ships.Count; i++)
            {
                Transform ship = ships[i];
                if (ship == null)
                {
                    continue;
                }
                Vector3 position = ship.position;
                position.z -= shipSpeeds[i] * deltaTime;
                position.y = -0.5f + Mathf.Sin(time * 0.9f + i) * 0.12f;
                ship.position = position;
                ship.rotation = Quaternion.Euler(0f, Mathf.Sin(time * 0.5f + i * 1.7f) * 4f, Mathf.Sin(time * 0.7f + i) * 2.4f);
                if (position.z < 6f)
                {
                    position.z = Random.Range(90f, 130f);
                    ship.position = position;
                }
            }
        }

        private IEnumerator FadeOutFleet()
        {
            if (hud != null)
            {
                yield return StartCoroutine(hud.FadeTo(1f, 0.4f));
            }
            for (int i = 0; i < ships.Count; i++)
            {
                if (ships[i] != null)
                {
                    Object.Destroy(ships[i].gameObject);
                }
            }
            ships.Clear();
            if (titleRoot != null)
            {
                Object.Destroy(titleRoot);
            }
            if (hud != null)
            {
                yield return StartCoroutine(hud.FadeTo(0f, 0.6f));
            }
        }
    }
}
