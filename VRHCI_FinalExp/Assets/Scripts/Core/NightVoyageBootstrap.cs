using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class NightVoyageBootstrap : MonoBehaviour
    {
        private Font chineseFont;
        private Material woodMaterial;
        private Material darkWoodMaterial;
        private Material deckMaterial;
        private Material goldMaterial;
        private Material redMaterial;
        private Material sailMaterial;
        private Material ropeMaterial;
        private Material cyanGlowMaterial;
        private Material orangeGlowMaterial;
        private Material lanternMaterial;
        private Material stoneMaterial;
        private Material distantMaterial;
        private Material oceanMaterial;
        private Material pointerMaterial;
        private Material particleMaterial;
        private Material buttonNormalMaterial;
        private Camera viewCamera;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Random.InitState(20261206);

            chineseFont = Resources.Load<Font>("Fonts/MicrosoftYaHeiGB");
            if (chineseFont == null)
            {
                chineseFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            CreateMaterials();
            ConfigureLighting();
        }

        private void Start()
        {
            VoyageAudio voyageAudio = new GameObject("Voyage Audio").AddComponent<VoyageAudio>();
            voyageAudio.transform.SetParent(transform, false);
            voyageAudio.Initialize(Resources.Load<AudioClip>("Audio/Background"));

            OceanSurface ocean = BuildOcean();
            BuildSky();
            ShipBuildResult ship = BuildShip();
            BuildReefLane();
            Transform port = BuildPort();
            CameraBuildResult cameraResult = BuildPlayerAndPointer();
            ParticleSystem rain = BuildRain(cameraResult.Camera.transform);
            Light lightning = BuildLightning();
            WeatherDirector weather = new GameObject("Weather Director").AddComponent<WeatherDirector>();
            weather.transform.SetParent(transform, false);
            weather.Initialize(cameraResult.MoonLight, lightning, rain, null, ocean, voyageAudio);

            HudController hud = new GameObject("Screen HUD").AddComponent<HudController>();
            hud.transform.SetParent(transform, false);
            hud.Initialize(chineseFont);
            WorldHudBuildResult worldHud = BuildWorldHud();
            hud.ConfigureWorldDisplay(
                worldHud.Root,
                worldHud.Status,
                worldHud.Compass,
                worldHud.WarningRoot,
                worldHud.WarningText);
            if (cameraResult.VrOverlay != null)
            {
                hud.AttachVrOverlay(cameraResult.VrOverlay);
            }

            VoyageManager manager = gameObject.AddComponent<VoyageManager>();
            MenuBuildResult menu = BuildMainMenu(manager);
            ResultBuildResult result = BuildResultPanel(manager);
            SeaLane seaLane = new GameObject("Sea Lane").AddComponent<SeaLane>();
            seaLane.transform.SetParent(transform, false);
            seaLane.Initialize(GameObject.Find("Drifting Sea Objects").transform, port, ship.DriftingObjects);

            ship.Wheel.Initialize(ship.WheelRenderer, woodMaterial, goldMaterial);
            ship.Lever.Initialize(ship.LeverHandle, ship.LeverRenderer, darkWoodMaterial, redMaterial, orangeGlowMaterial, manager.ReactToSailLeverPull);

            manager.Configure(
                ship.Wheel,
                ship.Lever,
                cameraResult.PlayerView,
                seaLane,
                weather,
                voyageAudio,
                hud,
                menu.Root,
                result.Root,
                result.Typewriter,
                menu.StartButton,
                menu.DemoButton,
                result.RestartButton);

            ExperienceDirector director = new GameObject("Experience Director").AddComponent<ExperienceDirector>();
            director.transform.SetParent(transform, false);
            director.Configure(
                manager,
                cameraResult.PlayerView,
                hud,
                voyageAudio,
                weather,
                seaLane,
                cameraResult.Camera,
                chineseFont,
                ship.Root,
                menu.Root);

            if (HasCommandLineArgument("-smoke-test"))
            {
                StartCoroutine(SmokeTestRoutine(manager));
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }

        private static bool HasCommandLineArgument(string argument)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], argument, System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static IEnumerator SmokeTestRoutine(VoyageManager manager)
        {
            yield return new WaitForSeconds(1f);
            manager.StartVoyage(true);
            yield return new WaitForSeconds(7f);
            Debug.Log("NIGHT_VOYAGE_SMOKE_OK state=" + manager.State + " progress=" + manager.Progress.ToString("0.00"));
            yield return new WaitForSeconds(0.25f);
            Application.Quit(0);
        }

        private void ConfigureLighting()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.19f, 0.25f, 0.36f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0065f;
            RenderSettings.fogColor = new Color(0.035f, 0.075f, 0.125f);
            RenderSettings.reflectionIntensity = 0.35f;
        }

        private void CreateMaterials()
        {
            woodMaterial = MakeStandard("Lacquered Wood", new Color(0.58f, 0.42f, 0.3f), 0.14f, 0.38f, Color.black, 0f);
            darkWoodMaterial = MakeStandard("Dark Wood", new Color(0.32f, 0.22f, 0.16f), 0.08f, 0.3f, Color.black, 0f);
            deckMaterial = MakeStandard("Deck", new Color(0.68f, 0.56f, 0.42f), 0.05f, 0.32f, Color.black, 0f);
            goldMaterial = MakeStandard("Aged Gold", new Color(0.64f, 0.42f, 0.13f), 0.72f, 0.7f, new Color(0.3f, 0.14f, 0.02f), 0.32f);
            redMaterial = MakeStandard("Silk Red", new Color(0.52f, 0.035f, 0.025f), 0.02f, 0.38f, new Color(0.16f, 0.008f, 0.004f), 0.5f);
            ropeMaterial = MakeStandard("Rope", new Color(0.52f, 0.42f, 0.3f), 0f, 0.18f, Color.black, 0f);

            CourseAssetLoader.ApplyTexture(woodMaterial, CourseAssetLoader.HullWoodTex, CourseAssetLoader.HullWoodNormalTex, new Vector2(3f, 2f));
            CourseAssetLoader.ApplyTexture(darkWoodMaterial, CourseAssetLoader.GunwaleWoodTex, null, new Vector2(4f, 1f));
            CourseAssetLoader.ApplyTexture(deckMaterial, CourseAssetLoader.DeckWoodTex, CourseAssetLoader.DeckWoodNormalTex, new Vector2(2f, 6f));
            CourseAssetLoader.ApplyTexture(ropeMaterial, CourseAssetLoader.RopeTex, null, new Vector2(1f, 6f));
            cyanGlowMaterial = MakeStandard("Moon Cyan", new Color(0.08f, 0.34f, 0.46f), 0.12f, 0.65f, new Color(0.08f, 0.76f, 0.9f), 2.8f);
            orangeGlowMaterial = MakeStandard("Lantern Orange", new Color(0.8f, 0.29f, 0.045f), 0.06f, 0.58f, new Color(1f, 0.31f, 0.055f), 4.2f);
            lanternMaterial = MakeStandard("Lantern Paper", new Color(0.88f, 0.25f, 0.055f), 0f, 0.5f, new Color(1f, 0.22f, 0.03f), 2.6f);
            stoneMaterial = MakeStandard("Wet Rock", new Color(0.045f, 0.065f, 0.075f), 0.06f, 0.24f, Color.black, 0f);
            distantMaterial = MakeStandard("Distant Island", new Color(0.025f, 0.045f, 0.06f), 0f, 0.16f, Color.black, 0f);
            pointerMaterial = MakeStandard("Pointer Glow", new Color(0.12f, 0.5f, 0.62f), 0f, 0.65f, new Color(0.08f, 0.65f, 0.8f), 3f);
            buttonNormalMaterial = MakeStandard("Button", new Color(0.055f, 0.11f, 0.14f), 0.2f, 0.5f, Color.black, 0f);

            Shader sailShader = Shader.Find("NightVoyage/Sail Cloth");
            sailMaterial = sailShader != null
                ? new Material(sailShader)
                : MakeStandard("Sail Fallback", new Color(0.78f, 0.67f, 0.46f), 0f, 0.2f, Color.black, 0f);
            sailMaterial.name = "Weathered Sail Cloth";
            if (sailMaterial.HasProperty("_Color"))
            {
                Texture2D sailTex = Resources.Load<Texture2D>(CourseAssetLoader.SailFabricTex);
                if (sailTex != null && sailMaterial.HasProperty("_MainTex"))
                {
                    sailMaterial.SetTexture("_MainTex", sailTex);
                    sailMaterial.SetColor("_Color", new Color(0.76f, 0.66f, 0.5f, 1f));
                }
                else
                {
                    sailMaterial.SetColor("_Color", new Color(0.3f, 0.215f, 0.115f, 1f));
                }
                sailMaterial.SetColor("_Emission", new Color(0.045f, 0.026f, 0.01f, 1f));
                sailMaterial.SetColor("_Rim", new Color(0.2f, 0.27f, 0.32f, 1f));
            }

            Shader oceanShader = Shader.Find("NightVoyage/Ocean");
            if (oceanShader != null)
            {
                oceanMaterial = new Material(oceanShader);
                oceanMaterial.name = "Animated Night Ocean";
                oceanMaterial.SetColor("_DeepColor", new Color(0.012f, 0.09f, 0.17f, 1f));
                oceanMaterial.SetColor("_ShallowColor", new Color(0.035f, 0.28f, 0.4f, 1f));
                oceanMaterial.SetColor("_FoamColor", new Color(0.5f, 0.78f, 0.88f, 1f));
            }
            else
            {
                oceanMaterial = MakeStandard("Ocean Fallback", new Color(0.025f, 0.1f, 0.16f), 0.15f, 0.82f, Color.black, 0f);
                oceanMaterial.name = "Animated Night Ocean Fallback";
            }

            Shader particleShader = Shader.Find("NightVoyage/Rain");
            if (particleShader == null)
            {
                particleShader = Shader.Find("Sprites/Default");
            }
            if (particleShader == null)
            {
                particleShader = Shader.Find("Unlit/Transparent");
            }
            if (particleShader != null)
            {
                particleMaterial = new Material(particleShader);
                particleMaterial.color = new Color(0.58f, 0.77f, 0.94f, 0.55f);
            }
        }

        private OceanSurface BuildOcean()
        {
            GameObject oceanObject = CreatePrimitive(
                PrimitiveType.Plane,
                "Night Ocean",
                new Vector3(0f, -0.66f, 32f),
                new Vector3(150f, 1f, 150f),
                oceanMaterial,
                null,
                false);
            OceanSurface surface = oceanObject.AddComponent<OceanSurface>();
            surface.Initialize(oceanMaterial);
            return surface;
        }

        private void BuildSky()
        {
            GameObject skyRoot = new GameObject("Night Sky");
            skyRoot.transform.SetParent(transform, false);

            GameObject moon = CreatePrimitive(
                PrimitiveType.Sphere,
                "Moon",
                new Vector3(88f, 52f, 155f),
                Vector3.one * 13f,
                MakeStandard("Moon Surface", new Color(0.9f, 0.87f, 0.68f), 0f, 0.35f, new Color(1f, 0.9f, 0.54f), 1.8f),
                skyRoot.transform,
                false);

            Material starMaterial = MakeStandard("Stars", new Color(0.75f, 0.88f, 1f), 0f, 0.8f, new Color(0.55f, 0.8f, 1f), 2.2f);
            for (int i = 0; i < 95; i++)
            {
                float x = Random.Range(-110f, 120f);
                float y = Random.Range(20f, 90f);
                float z = Random.Range(65f, 210f);
                float size = Random.Range(0.16f, 0.54f);
                CreatePrimitive(PrimitiveType.Sphere, "Star", new Vector3(x, y, z), Vector3.one * size, starMaterial, skyRoot.transform, false);
            }

            Vector3[] islandPositions =
            {
                new Vector3(-62f, 2.2f, 155f),
                new Vector3(74f, -0.4f, 132f),
                new Vector3(-38f, 1.2f, 98f),
                new Vector3(45f, 0.5f, 112f)
            };
            Vector3[] islandScales =
            {
                new Vector3(34f, 12f, 22f),
                new Vector3(26f, 9f, 17f),
                new Vector3(14f, 5f, 12f),
                new Vector3(18f, 7f, 14f)
            };
            for (int i = 0; i < islandPositions.Length; i++)
            {
                CreatePrimitive(PrimitiveType.Sphere, "Distant Island", islandPositions[i], islandScales[i], distantMaterial, skyRoot.transform, false);
            }

            AddPointLight("Moon Rim Fill", new Vector3(0f, 8f, -10f), new Color(0.3f, 0.54f, 0.8f), 0.45f, 28f, skyRoot.transform);
        }

        private ShipBuildResult BuildShip()
        {
            Transform shipRoot = new GameObject("Bao Chuan").transform;
            shipRoot.SetParent(transform, false);

            GameObject courseShip = CourseAssetLoader.InstantiateCourseShip(
                CourseAssetLoader.BaoChuanPath,
                "Course BaoChuan",
                shipRoot,
                CourseAssetLoader.MainShipLocalPosition,
                CourseAssetLoader.MainShipLocalRotation,
                CourseAssetLoader.MainShipScale,
                true);

            if (courseShip == null)
            {
                GameObject hull = new GameObject("Hull Mesh", typeof(MeshFilter), typeof(MeshRenderer));
                hull.transform.SetParent(shipRoot, false);
                hull.GetComponent<MeshFilter>().sharedMesh = BuildHullMesh();
                hull.GetComponent<MeshRenderer>().sharedMaterial = woodMaterial;

                CreateCube("Main Deck", new Vector3(0f, 0.39f, 0.9f), new Vector3(4.45f, 0.15f, 13.6f), deckMaterial, shipRoot);
                CreateCube("Port Gunwale", new Vector3(-2.18f, 0.83f, 0.8f), new Vector3(0.16f, 0.22f, 12.8f), darkWoodMaterial, shipRoot);
                CreateCube("Starboard Gunwale", new Vector3(2.18f, 0.83f, 0.8f), new Vector3(0.16f, 0.22f, 12.8f), darkWoodMaterial, shipRoot);
                CreateCube("Stern Rail", new Vector3(0f, 0.9f, -5.85f), new Vector3(4.45f, 0.18f, 0.16f), darkWoodMaterial, shipRoot);

                for (int i = -5; i <= 5; i++)
                {
                    float z = i * 1.15f;
                    CreateCube("Port Rail Post", new Vector3(-2.16f, 1.04f, z), new Vector3(0.12f, 0.5f, 0.12f), darkWoodMaterial, shipRoot);
                    CreateCube("Starboard Rail Post", new Vector3(2.16f, 1.04f, z), new Vector3(0.12f, 0.5f, 0.12f), darkWoodMaterial, shipRoot);
                }

                BuildMast(shipRoot, new Vector3(0f, 0.42f, 5.25f), 8.1f, 4.35f, 2.55f);
                BuildMast(shipRoot, new Vector3(0f, 0.42f, 2.35f), 6.6f, 3.55f, 2.1f);

                CreateRope(shipRoot, new Vector3(0f, 8.35f, 5.25f), new Vector3(0f, 1.15f, -5.6f), ropeMaterial, 0.026f);
                CreateRope(shipRoot, new Vector3(0f, 6.65f, 2.35f), new Vector3(-2.15f, 0.95f, -4.8f), ropeMaterial, 0.022f);
                CreateRope(shipRoot, new Vector3(0f, 6.65f, 2.35f), new Vector3(2.15f, 0.95f, -4.8f), ropeMaterial, 0.022f);
                CreateRope(shipRoot, new Vector3(0f, 8.35f, 5.25f), new Vector3(0f, 0.9f, 7.6f), ropeMaterial, 0.022f);
            }

            BuildLantern(shipRoot, new Vector3(-1.8f, 1.18f, -5.45f));
            BuildLantern(shipRoot, new Vector3(1.8f, 1.18f, -5.45f));
            BuildLantern(shipRoot, new Vector3(0f, 1.1f, 7.45f));

            GameObject heroLight = new GameObject("Lantern Pool");
            heroLight.transform.SetParent(shipRoot, false);
            heroLight.transform.localPosition = new Vector3(0f, 3.2f, -0.5f);
            Light point = heroLight.AddComponent<Light>();
            point.type = LightType.Point;
            point.color = new Color(1f, 0.58f, 0.24f);
            point.range = 16f;
            point.intensity = 1.65f;
            point.shadows = LightShadows.None;

            HelmWheel wheel = BuildWheel(shipRoot);
            SailLever lever = BuildSailLever(shipRoot);

            AddSign(shipRoot, new Vector3(0f, 2.22f, -4.0f), "掌舵", 0.34f, new Color(0.96f, 0.79f, 0.45f));
            AddSign(shipRoot, new Vector3(1.62f, 1.8f, -2.05f), "风暴时收帆", 0.18f, new Color(0.96f, 0.55f, 0.31f));

            BuildDeckCrew(shipRoot);

            Transform driftingRoot = new GameObject("Drifting Sea Objects").transform;
            driftingRoot.SetParent(transform, false);
            List<Transform> drifting = BuildReefLaneObjects(driftingRoot);

            return new ShipBuildResult
            {
                Root = shipRoot,
                Wheel = wheel,
                WheelRenderer = wheel.GetComponentInChildren<Renderer>(),
                Lever = lever,
                LeverHandle = lever.transform.Find("Handle Pivot"),
                LeverRenderer = lever.transform.Find("Handle Pivot/Handle").GetComponent<Renderer>(),
                DriftingObjects = drifting.ToArray()
            };
        }

        private HelmWheel BuildWheel(Transform shipRoot)
        {
            GameObject wheelRoot = new GameObject("Steering Wheel", typeof(BoxCollider), typeof(HelmWheel));
            wheelRoot.transform.SetParent(shipRoot, false);
            wheelRoot.transform.localPosition = new Vector3(-1.34f, 1.18f, -1.72f);
            wheelRoot.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

            BoxCollider collider = wheelRoot.GetComponent<BoxCollider>();
            collider.center = Vector3.zero;
            collider.size = new Vector3(1.32f, 1.32f, 0.25f);

            Material ringMaterial = woodMaterial;
            for (int i = 0; i < 20; i++)
            {
                float angle = i * Mathf.PI * 2f / 20f;
                Vector3 position = new Vector3(Mathf.Cos(angle) * 0.52f, Mathf.Sin(angle) * 0.52f, 0f);
                GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                segment.name = "Wheel Rim";
                segment.transform.SetParent(wheelRoot.transform, false);
                segment.transform.localPosition = position;
                segment.transform.localRotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg);
                segment.transform.localScale = new Vector3(0.045f, 0.085f, 0.045f);
                segment.GetComponent<Renderer>().sharedMaterial = ringMaterial;
                Object.Destroy(segment.GetComponent<Collider>());
            }

            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hub.name = "Wheel Hub";
            hub.transform.SetParent(wheelRoot.transform, false);
            hub.transform.localScale = new Vector3(0.19f, 0.19f, 0.16f);
            hub.GetComponent<Renderer>().sharedMaterial = goldMaterial;
            Object.Destroy(hub.GetComponent<Collider>());

            for (int i = 0; i < 6; i++)
            {
                float angle = i * 60f;
                Vector3 direction = Quaternion.Euler(0f, 0f, angle) * Vector3.up;
                GameObject spoke = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                spoke.name = "Wheel Spoke";
                spoke.transform.SetParent(wheelRoot.transform, false);
                spoke.transform.localPosition = direction * 0.25f;
                spoke.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                spoke.transform.localScale = new Vector3(0.035f, 0.26f, 0.035f);
                spoke.GetComponent<Renderer>().sharedMaterial = darkWoodMaterial;
                Object.Destroy(spoke.GetComponent<Collider>());
            }

            GameObject pedestal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pedestal.name = "Wheel Pedestal";
            pedestal.transform.SetParent(shipRoot, false);
            pedestal.transform.localPosition = new Vector3(-1.34f, 0.62f, -1.72f);
            pedestal.transform.localScale = new Vector3(0.22f, 0.58f, 0.22f);
            pedestal.GetComponent<Renderer>().sharedMaterial = darkWoodMaterial;
            Object.Destroy(pedestal.GetComponent<Collider>());

            return wheelRoot.GetComponent<HelmWheel>();
        }

        private SailLever BuildSailLever(Transform shipRoot)
        {
            GameObject root = new GameObject("Sail Lever", typeof(BoxCollider), typeof(SailLever));
            root.transform.SetParent(shipRoot, false);
            root.transform.localPosition = new Vector3(1.58f, 0.65f, -1.9f);
            BoxCollider collider = root.GetComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.38f, 0f);
            collider.size = new Vector3(0.56f, 1.0f, 0.45f);

            GameObject baseObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseObject.name = "Lever Base";
            baseObject.transform.SetParent(root.transform, false);
            baseObject.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            baseObject.transform.localScale = new Vector3(0.45f, 0.16f, 0.36f);
            baseObject.GetComponent<Renderer>().sharedMaterial = darkWoodMaterial;
            Object.Destroy(baseObject.GetComponent<Collider>());

            GameObject pivot = new GameObject("Handle Pivot");
            pivot.transform.SetParent(root.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 0.16f, 0f);

            GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            handle.name = "Handle";
            handle.transform.SetParent(pivot.transform, false);
            handle.transform.localPosition = new Vector3(0f, 0.42f, 0f);
            handle.transform.localScale = new Vector3(0.07f, 0.42f, 0.07f);
            handle.GetComponent<Renderer>().sharedMaterial = darkWoodMaterial;
            Object.Destroy(handle.GetComponent<Collider>());

            GameObject knob = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            knob.name = "Lever Knob";
            knob.transform.SetParent(pivot.transform, false);
            knob.transform.localPosition = new Vector3(0f, 0.84f, 0f);
            knob.transform.localScale = Vector3.one * 0.17f;
            knob.GetComponent<Renderer>().sharedMaterial = redMaterial;
            Object.Destroy(knob.GetComponent<Collider>());

            return root.GetComponent<SailLever>();
        }

        private void BuildMast(Transform parent, Vector3 basePosition, float height, float sailWidth, float sailHeight)
        {
            GameObject mast = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mast.name = "Mast";
            mast.transform.SetParent(parent, false);
            mast.transform.localPosition = basePosition + Vector3.up * (height * 0.5f);
            mast.transform.localScale = new Vector3(0.13f, height * 0.5f, 0.13f);
            mast.GetComponent<Renderer>().sharedMaterial = darkWoodMaterial;
            Object.Destroy(mast.GetComponent<Collider>());

            GameObject yard = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            yard.name = "Yard Arm";
            yard.transform.SetParent(parent, false);
            yard.transform.localPosition = basePosition + Vector3.up * (height * 0.77f);
            yard.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            yard.transform.localScale = new Vector3(0.075f, sailWidth * 0.52f, 0.075f);
            yard.GetComponent<Renderer>().sharedMaterial = darkWoodMaterial;
            Object.Destroy(yard.GetComponent<Collider>());

            GameObject sail = new GameObject("Sail", typeof(MeshFilter), typeof(MeshRenderer));
            sail.transform.SetParent(parent, false);
            sail.transform.localPosition = basePosition + new Vector3(0f, height * 0.58f, -0.17f);
            Mesh sailMesh = BuildSailMesh(sailWidth, sailHeight);
            sail.GetComponent<MeshFilter>().sharedMesh = sailMesh;
            sail.GetComponent<MeshRenderer>().sharedMaterial = sailMaterial;

            GameObject pennant = CourseAssetLoader.InstantiateFittedByHeight(
                height > 7f ? CourseAssetLoader.Flag02Path : CourseAssetLoader.Flag03Path,
                "Ming Banner",
                parent,
                basePosition + new Vector3(0f, height - 0.2f, -0.04f),
                Quaternion.Euler(0f, 90f, 0f),
                1.45f,
                height > 7f ? CourseAssetLoader.Flag02ControllerPath : CourseAssetLoader.Flag03ControllerPath);
            if (pennant == null)
            {
                pennant = CreateFlag(parent, basePosition + new Vector3(0f, height + 0.35f, -0.04f));
                pennant.GetComponent<FlagWave>().SetWind(0.6f);
            }
        }

        private void BuildDeckCrew(Transform shipRoot)
        {
            CourseAssetLoader.InstantiateFittedByHeight(
                CourseAssetLoader.ZhengHePath,
                "Captain Zheng He",
                shipRoot,
                new Vector3(0f, 0.47f, 6.1f),
                Quaternion.Euler(0f, 180f, 0f),
                1.82f,
                CourseAssetLoader.ZhengHeControllerPath);

            CourseAssetLoader.InstantiateFittedByHeight(
                CourseAssetLoader.Soldier01Path,
                "Crew Port Watch",
                shipRoot,
                new Vector3(-1.55f, 0.47f, 1.15f),
                Quaternion.Euler(0f, 35f, 0f),
                1.72f,
                CourseAssetLoader.SoldierControllerPath);

            CourseAssetLoader.InstantiateFittedByHeight(
                CourseAssetLoader.Soldier02Path,
                "Crew Starboard Watch",
                shipRoot,
                new Vector3(1.55f, 0.47f, 3.65f),
                Quaternion.Euler(0f, -35f, 0f),
                1.72f,
                CourseAssetLoader.SoldierControllerPath);
        }

        private static Mesh BuildHullMesh()
        {
            float[] zStations = { -6.4f, -5.4f, -4.1f, -2.2f, 0.6f, 3.0f, 5.2f, 7.1f, 8.5f };
            float[] halfWidths = { 0.16f, 0.92f, 1.58f, 2.12f, 2.42f, 2.28f, 1.78f, 0.88f, 0.08f };
            const float deckY = 0.42f;
            const float keelY = -1.12f;

            Vector3[] vertices = new Vector3[zStations.Length * 4];
            Vector2[] uvs = new Vector2[vertices.Length];
            for (int i = 0; i < zStations.Length; i++)
            {
                float width = halfWidths[i];
                float z = zStations[i];
                float vCoord = i / (float)(zStations.Length - 1);
                vertices[i * 4] = new Vector3(-width, deckY, z);
                vertices[i * 4 + 1] = new Vector3(width, deckY, z);
                vertices[i * 4 + 2] = new Vector3(-width * 0.64f, keelY, z);
                vertices[i * 4 + 3] = new Vector3(width * 0.64f, keelY, z);
                uvs[i * 4] = new Vector2(0f, vCoord);
                uvs[i * 4 + 1] = new Vector2(1f, vCoord);
                uvs[i * 4 + 2] = new Vector2(0.25f, vCoord);
                uvs[i * 4 + 3] = new Vector2(0.75f, vCoord);
            }

            List<int> triangles = new List<int>();
            for (int i = 0; i < zStations.Length - 1; i++)
            {
                int a = i * 4;
                int b = (i + 1) * 4;
                triangles.AddRange(new[] { a, a + 2, b + 2, a, b + 2, b });
                triangles.AddRange(new[] { a + 1, b + 1, b + 3, a + 1, b + 3, a + 3 });
                triangles.AddRange(new[] { a + 2, a + 3, b + 3, a + 2, b + 3, b + 2 });
            }

            int stern = 0;
            triangles.AddRange(new[] { stern, stern + 3, stern + 2, stern, stern + 1, stern + 3 });
            int bow = (zStations.Length - 1) * 4;
            triangles.AddRange(new[] { bow, bow + 2, bow + 3, bow, bow + 3, bow + 1 });

            Mesh mesh = new Mesh();
            mesh.name = "Procedural Bao Chuan Hull";
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildSailMesh(float width, float height)
        {
            const int columns = 10;
            const int rows = 8;
            Vector3[] vertices = new Vector3[(columns + 1) * (rows + 1)];
            Vector2[] uvs = new Vector2[vertices.Length];
            int[] triangles = new int[columns * rows * 6];

            for (int y = 0; y <= rows; y++)
            {
                for (int x = 0; x <= columns; x++)
                {
                    float u = x / (float)columns;
                    float v = y / (float)rows;
                    float px = (u - 0.5f) * width;
                    float py = (v - 0.5f) * height;
                    float waist = Mathf.Sin(u * Mathf.PI) * Mathf.Sin(v * Mathf.PI) * 0.34f;
                    vertices[y * (columns + 1) + x] = new Vector3(px, py, -waist);
                    uvs[y * (columns + 1) + x] = new Vector2(u, v);
                }
            }

            int t = 0;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    int i = y * (columns + 1) + x;
                    triangles[t++] = i;
                    triangles[t++] = i + columns + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + columns + 1;
                    triangles[t++] = i + columns + 2;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "Curved Sail";
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            return mesh;
        }

        private CameraBuildResult BuildPlayerAndPointer()
        {
            Transform playerRig = new GameObject("Player View Rig").transform;
            playerRig.SetParent(transform, false);

            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(PlayerView));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(playerRig, false);
            cameraObject.transform.localPosition = new Vector3(0f, 3.05f, -8.5f);
            cameraObject.transform.localRotation = Quaternion.Euler(5f, 0f, 0f);
            viewCamera = cameraObject.GetComponent<Camera>();
            viewCamera.fieldOfView = 66f;
            viewCamera.nearClipPlane = 0.06f;
            viewCamera.farClipPlane = 320f;
            viewCamera.clearFlags = CameraClearFlags.SolidColor;
            viewCamera.backgroundColor = new Color(0.012f, 0.028f, 0.065f);

            PlayerView playerView = cameraObject.GetComponent<PlayerView>();
            playerView.Initialize(viewCamera);

            Transform pointerOrigin = null;
            Camera activeCamera = viewCamera;
            VrOverlayHud vrOverlay = null;
            PicoRuntimeSession picoSession = new PicoRuntimeSession();
            if (picoSession.TryCreate(new Vector3(0f, 0f, -8.5f)))
            {
                Camera desktopCamera = viewCamera;
                desktopCamera.enabled = false;
                desktopCamera.tag = "Untagged";
                AudioListener desktopListener = cameraObject.GetComponent<AudioListener>();
                if (desktopListener != null)
                {
                    desktopListener.enabled = false;
                }
                playerView.EnablePicoMode(picoSession.SessionRoot);
                pointerOrigin = picoSession.Head;
                activeCamera = picoSession.EyeCamera;
                viewCamera = activeCamera;
                vrOverlay = VrOverlayHud.Create(picoSession.EyeCamera.transform, activeCamera, chineseFont);
                Debug.Log("NIGHT_VOYAGE_PICO_MODE_ACTIVE");
            }

            GameObject moonFill = new GameObject("Moon Key Light");
            moonFill.transform.SetParent(transform, false);
            moonFill.transform.rotation = Quaternion.Euler(43f, -34f, 0f);
            Light moonLight = moonFill.AddComponent<Light>();
            moonLight.type = LightType.Directional;
            moonLight.color = new Color(0.64f, 0.78f, 1f);
            moonLight.intensity = 0.92f;
            moonLight.shadows = LightShadows.Soft;
            moonLight.shadowStrength = 0.5f;

            WorldPointer pointer = gameObject.AddComponent<WorldPointer>();
            pointer.Initialize(activeCamera, pointerMaterial, pointerOrigin);

            return new CameraBuildResult
            {
                PlayerView = playerView,
                Camera = activeCamera,
                MoonLight = moonLight,
                VrOverlay = vrOverlay
            };
        }

        private ParticleSystem BuildRain(Transform cameraTransform)
        {
            GameObject rainObject = new GameObject("Rain Field");
            rainObject.transform.SetParent(cameraTransform, false);
            rainObject.transform.localPosition = new Vector3(0f, 8f, 12f);

            ParticleSystem system = rainObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.startLifetime = 1.8f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.034f);
            main.startColor = new Color(0.6f, 0.74f, 0.9f, 0.62f);
            main.maxParticles = 1800;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;

            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(34f, 2f, 42f);

            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.x = new ParticleSystem.MinMaxCurve(0f);
            velocity.y = new ParticleSystem.MinMaxCurve(-12f);
            velocity.z = new ParticleSystem.MinMaxCurve(-0.8f);

            ParticleSystemRenderer renderer = rainObject.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 11f;
            renderer.velocityScale = 0.09f;
            if (particleMaterial != null)
            {
                renderer.sharedMaterial = particleMaterial;
            }
            return system;
        }

        private static Light BuildLightning()
        {
            GameObject lightningObject = new GameObject("Lightning Flash");
            lightningObject.transform.rotation = Quaternion.Euler(58f, 21f, 0f);
            Light light = lightningObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.78f, 0.86f, 1f);
            light.intensity = 0f;
            light.shadows = LightShadows.None;
            return light;
        }

        private List<Transform> BuildReefLaneObjects(Transform driftRoot)
        {
            List<Transform> objects = new List<Transform>();
            for (int i = 0; i < 18; i++)
            {
                float side = (i % 2 == 0) ? -1f : 1f;
                float x = side * Random.Range(9f, 29f);
                float z = Random.Range(-6f, 105f);
                float y = -0.45f;
                Transform rock = new GameObject("Drifting Reef " + (i + 1)).transform;
                rock.SetParent(driftRoot, false);
                rock.position = new Vector3(x, y, z);
                float size = Random.Range(0.8f, 2.8f);
                GameObject body = CreatePrimitive(
                    PrimitiveType.Sphere,
                    "Rock",
                    Vector3.zero,
                    new Vector3(size * Random.Range(0.8f, 1.6f), size, size * Random.Range(0.8f, 1.5f)),
                    stoneMaterial,
                    rock,
                    false);
                body.transform.localRotation = Quaternion.Euler(Random.Range(-20f, 20f), Random.Range(0f, 360f), Random.Range(-12f, 12f));
                objects.Add(rock);
            }

            AddBuoy(driftRoot, new Vector3(-5.8f, -0.4f, 25f), orangeGlowMaterial, objects);
            AddBuoy(driftRoot, new Vector3(5.8f, -0.4f, 25f), orangeGlowMaterial, objects);
            AddBuoy(driftRoot, new Vector3(-4.7f, -0.4f, 62f), cyanGlowMaterial, objects);
            AddBuoy(driftRoot, new Vector3(4.7f, -0.4f, 62f), cyanGlowMaterial, objects);
            return objects;
        }

        private Transform BuildPort()
        {
            Transform portRoot = new GameObject("Guli Harbor").transform;
            portRoot.SetParent(transform, false);
            portRoot.position = new Vector3(0f, 0f, 145f);

            CreatePrimitive(PrimitiveType.Sphere, "Harbor Island", new Vector3(-18f, 0f, 5f), new Vector3(23f, 8f, 20f), distantMaterial, portRoot, false);
            CreatePrimitive(PrimitiveType.Sphere, "Harbor Island", new Vector3(18f, 0f, 8f), new Vector3(20f, 7f, 19f), distantMaterial, portRoot, false);

            for (int i = 0; i < 8; i++)
            {
                float x = (i - 3.5f) * 2.1f;
                CreateCube("Harbor Light", new Vector3(x, 2.0f + Random.Range(0f, 1.8f), 1.5f), new Vector3(0.42f, 0.32f, 0.42f), lanternMaterial, portRoot, false);
            }

            GameObject pier = CreateCube("Harbor Pier", new Vector3(0f, 0.1f, -2f), new Vector3(16f, 0.45f, 8f), darkWoodMaterial, portRoot);
            pier.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

            BuildLighthouse(portRoot, new Vector3(-11f, 1.8f, 4f));
            BuildLighthouse(portRoot, new Vector3(11f, 1.8f, 4f));

            GameObject warmLight = new GameObject("Harbor Warm Glow");
            warmLight.transform.SetParent(portRoot, false);
            warmLight.transform.localPosition = new Vector3(0f, 8f, 2f);
            Light light = warmLight.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.46f, 0.14f);
            light.range = 45f;
            light.intensity = 2.2f;
            light.shadows = LightShadows.None;

            AddSign(portRoot, new Vector3(0f, 7.2f, -1.8f), "古 里 港", 0.75f, new Color(0.99f, 0.66f, 0.28f));
            return portRoot;
        }

        private void BuildLighthouse(Transform parent, Vector3 localPosition)
        {
            GameObject tower = CreatePrimitive(PrimitiveType.Cylinder, "Lighthouse Tower", localPosition + Vector3.up * 3.4f, new Vector3(1.0f, 3.4f, 1.0f), darkWoodMaterial, parent, false);
            tower.transform.localRotation = Quaternion.identity;
            GameObject lamp = CreatePrimitive(PrimitiveType.Sphere, "Lighthouse Lamp", localPosition + Vector3.up * 7.2f, Vector3.one * 1.1f, lanternMaterial, parent, false);
            Light beacon = AddPointLight("Lighthouse Beam", localPosition + Vector3.up * 7.2f, new Color(1f, 0.56f, 0.16f), 2.8f, 30f, parent);
            beacon.transform.localPosition = localPosition + Vector3.up * 7.2f;
        }

        private MenuBuildResult BuildMainMenu(VoyageManager manager)
        {
            GameObject root = CreateWorldCanvas("Voyage Route Menu", new Vector3(0f, 2.55f, -4.62f), new Vector2(820f, 520f), 0.0028f, true);
            Image panel = CreateUiImage(root.transform, "Menu Panel", new Color(0.018f, 0.045f, 0.064f, 0.95f));
            Stretch(panel.rectTransform, 0f);
            AddBorder(root.transform, new Color(0.58f, 0.43f, 0.18f, 0.9f), 4f);

            Text brand = CreateUiText(root.transform, "Brand", "云 帆 万 里", chineseFont, 54, TextAnchor.MiddleCenter, new Color(0.96f, 0.78f, 0.39f));
            SetUiRect(brand.rectTransform, new Vector2(0.08f, 0.74f), new Vector2(0.92f, 0.94f), Vector2.zero, Vector2.zero);

            Text subtitle = CreateUiText(root.transform, "Subtitle", "海上丝路 · 夜航古里", chineseFont, 28, TextAnchor.MiddleCenter, new Color(0.72f, 0.85f, 0.88f));
            SetUiRect(subtitle.rectTransform, new Vector2(0.08f, 0.62f), new Vector2(0.92f, 0.76f), Vector2.zero, Vector2.zero);

            Text copy = CreateUiText(root.transform, "Copy", "起舵离港，借助星位与灯塔穿过风暴。\n射线停留或点击即可选择。", chineseFont, 22, TextAnchor.MiddleCenter, new Color(0.74f, 0.83f, 0.84f, 0.92f));
            SetUiRect(copy.rectTransform, new Vector2(0.09f, 0.43f), new Vector2(0.91f, 0.62f), Vector2.zero, Vector2.zero);

            WorldButton start = CreateWorldButton(
                root.transform,
                "Start Voyage",
                "启 航 · 夜航古里",
                new Vector2(0.08f, 0.21f),
                new Vector2(0.92f, 0.35f),
                new Color(0.09f, 0.31f, 0.34f, 0.98f),
                new Color(0.13f, 0.55f, 0.58f, 1f),
                delegate { manager.StartVoyage(false); });

            WorldButton demo = CreateWorldButton(
                root.transform,
                "Storm Demo",
                "风 暴 演 示 · 快速体验",
                new Vector2(0.08f, 0.045f),
                new Vector2(0.92f, 0.185f),
                new Color(0.15f, 0.19f, 0.21f, 0.98f),
                new Color(0.37f, 0.27f, 0.16f, 1f),
                delegate { manager.StartVoyage(true); });

            return new MenuBuildResult
            {
                Root = root,
                StartButton = start,
                DemoButton = demo
            };
        }

        private ResultBuildResult BuildResultPanel(VoyageManager manager)
        {
            GameObject root = CreateWorldCanvas("Arrival Journal", new Vector3(0f, 2.25f, 9.2f), new Vector2(760f, 470f), 0.0021f, true);
            Image panel = CreateUiImage(root.transform, "Journal Panel", new Color(0.025f, 0.045f, 0.046f, 0.94f));
            Stretch(panel.rectTransform, 0f);
            AddBorder(root.transform, new Color(0.72f, 0.52f, 0.2f, 0.95f), 5f);

            Text heading = CreateUiText(root.transform, "Heading", "航 海 日 志", chineseFont, 40, TextAnchor.MiddleCenter, new Color(0.97f, 0.79f, 0.43f));
            SetUiRect(heading.rectTransform, new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.94f), Vector2.zero, Vector2.zero);

            Text body = CreateUiText(root.transform, "Body", string.Empty, chineseFont, 23, TextAnchor.UpperLeft, new Color(0.87f, 0.9f, 0.84f));
            SetUiRect(body.rectTransform, new Vector2(0.09f, 0.25f), new Vector2(0.91f, 0.78f), Vector2.zero, Vector2.zero);
            body.lineSpacing = 1.25f;

            TypewriterText typewriter = root.AddComponent<TypewriterText>();
            typewriter.Initialize(body);

            WorldButton restart = CreateWorldButton(
                root.transform,
                "Restart",
                "重 新 启 航",
                new Vector2(0.27f, 0.06f),
                new Vector2(0.73f, 0.19f),
                new Color(0.12f, 0.3f, 0.3f, 0.98f),
                new Color(0.22f, 0.56f, 0.49f, 1f),
                delegate { manager.Restart(); });

            root.SetActive(false);
            return new ResultBuildResult
            {
                Root = root,
                Typewriter = typewriter,
                RestartButton = restart
            };
        }

        private WorldHudBuildResult BuildWorldHud()
        {
            GameObject root = CreateWorldCanvas(
                "World Voyage Status",
                new Vector3(1.52f, 2.42f, -0.45f),
                new Vector2(560f, 150f),
                0.00155f,
                false);

            Image backing = CreateUiImage(root.transform, "World HUD Backing", new Color(0.015f, 0.035f, 0.05f, 0.82f));
            Stretch(backing.rectTransform, 0f);
            AddBorder(root.transform, new Color(0.58f, 0.43f, 0.18f, 0.84f), 3f);

            Text status = CreateUiText(
                root.transform,
                "World Status",
                "夜航准备",
                chineseFont,
                22,
                TextAnchor.MiddleLeft,
                new Color(0.93f, 0.9f, 0.78f, 1f));
            SetUiRect(status.rectTransform, new Vector2(0.05f, 0.43f), new Vector2(0.7f, 0.95f), Vector2.zero, Vector2.zero);

            Text compass = CreateUiText(
                root.transform,
                "World Compass",
                "航向 090°",
                chineseFont,
                19,
                TextAnchor.MiddleRight,
                new Color(0.62f, 0.86f, 0.92f, 1f));
            SetUiRect(compass.rectTransform, new Vector2(0.67f, 0.43f), new Vector2(0.95f, 0.95f), Vector2.zero, Vector2.zero);

            Image warning = CreateUiImage(root.transform, "World Storm Warning", new Color(0.55f, 0.04f, 0.025f, 0.94f));
            SetUiRect(warning.rectTransform, new Vector2(0.03f, 0.08f), new Vector2(0.97f, 0.44f), Vector2.zero, Vector2.zero);
            Text warningText = CreateUiText(
                warning.transform,
                "World Warning Text",
                "风暴逼近 · 选中红色收帆索",
                chineseFont,
                20,
                TextAnchor.MiddleCenter,
                Color.white);
            Stretch(warningText.rectTransform, 4f);
            warning.gameObject.SetActive(false);

            root.SetActive(false);
            return new WorldHudBuildResult
            {
                Root = root,
                Status = status,
                Compass = compass,
                WarningRoot = warning.gameObject,
                WarningText = warningText
            };
        }

        private GameObject CreateWorldCanvas(string name, Vector3 position, Vector2 size, float scale, bool faceCamera)
        {
            GameObject root = new GameObject(name, typeof(RectTransform), typeof(Canvas));
            root.transform.SetParent(transform, false);
            root.transform.position = position;
            root.transform.rotation = Quaternion.identity;
            root.transform.localScale = Vector3.one * scale;
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = viewCamera;
            canvas.sortingOrder = 5;
            return root;
        }

        private WorldButton CreateWorldButton(
            Transform parent,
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

            Text label = CreateUiText(buttonObject.transform, "Label", text, chineseFont, 30, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.68f));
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

        private void BuildReefLane()
        {
            Transform gateRoot = new GameObject("Lighthouse Gate").transform;
            gateRoot.SetParent(transform, false);
            gateRoot.position = new Vector3(0f, 0f, 38f);

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject rock = CreatePrimitive(
                    PrimitiveType.Sphere,
                    side < 0 ? "Port Reef" : "Starboard Reef",
                    new Vector3(side * 8.5f, 0f, 0f),
                    new Vector3(3.2f, 4.8f, 3.5f),
                    stoneMaterial,
                    gateRoot,
                    false);
                GameObject beacon = CreatePrimitive(PrimitiveType.Sphere, "Channel Beacon", new Vector3(side * 5.1f, 2.2f, -0.8f), Vector3.one * 0.45f, cyanGlowMaterial, gateRoot, false);
                Light light = AddPointLight("Channel Light", new Vector3(side * 5.1f, 2.4f, -0.8f), new Color(0.27f, 0.82f, 0.93f), 1.35f, 10f, gateRoot);
                light.transform.localPosition = new Vector3(side * 5.1f, 2.4f, -0.8f);
            }
        }

        private void AddBuoy(Transform parent, Vector3 position, Material material, List<Transform> track)
        {
            GameObject buoy = CreatePrimitive(PrimitiveType.Cylinder, "Channel Buoy", position, new Vector3(0.42f, 0.55f, 0.42f), darkWoodMaterial, parent, false);
            GameObject light = CreatePrimitive(PrimitiveType.Sphere, "Buoy Light", Vector3.zero, Vector3.one * 0.28f, material, buoy.transform, false);
            light.transform.localPosition = new Vector3(0f, 1.25f, 0f);
            track.Add(buoy.transform);
        }

        private void BuildLantern(Transform parent, Vector3 position)
        {
            GameObject holder = CreatePrimitive(PrimitiveType.Cylinder, "Lantern Post", position + Vector3.up * 0.75f, new Vector3(0.06f, 0.75f, 0.06f), darkWoodMaterial, parent, false);
            GameObject paper = CreatePrimitive(PrimitiveType.Cylinder, "Lantern", position + Vector3.up * 1.6f, new Vector3(0.24f, 0.3f, 0.24f), lanternMaterial, parent, false);
            AddPointLight("Lantern Glow", position + Vector3.up * 1.6f, new Color(1f, 0.34f, 0.07f), 1.25f, 7f, parent);
        }

        private void AddSign(Transform parent, Vector3 position, string content, float fontSize, Color color)
        {
            GameObject sign = new GameObject("Sign · " + content);
            sign.transform.SetParent(parent, false);
            sign.transform.localPosition = position;
            sign.transform.rotation = Quaternion.identity;
            TextMesh mesh = sign.AddComponent<TextMesh>();
            mesh.text = content;
            mesh.font = chineseFont;
            mesh.fontSize = 72;
            mesh.characterSize = fontSize * 0.018f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color;
            mesh.richText = false;
            MeshRenderer renderer = sign.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = chineseFont.material;
        }

        private static void CreateRope(Transform parent, Vector3 start, Vector3 end, Material material, float width)
        {
            GameObject ropeObject = new GameObject("Rope");
            ropeObject.transform.SetParent(parent, false);
            LineRenderer line = ropeObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.useWorldSpace = false;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            line.startWidth = width;
            line.endWidth = width * 0.7f;
            line.material = material;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
        }

        private static GameObject CreateFlag(Transform parent, Vector3 position)
        {
            GameObject flag = new GameObject("Silk Pennant", typeof(MeshFilter), typeof(MeshRenderer), typeof(FlagWave));
            flag.transform.SetParent(parent, false);
            flag.transform.localPosition = position;

            Mesh mesh = new Mesh();
            mesh.vertices = new[]
            {
                new Vector3(0f, 0.48f, 0f),
                new Vector3(0f, -0.48f, 0f),
                new Vector3(1.15f, 0f, -0.12f)
            };
            mesh.triangles = new[] { 0, 1, 2 };
            mesh.RecalculateNormals();
            flag.GetComponent<MeshFilter>().sharedMesh = mesh;
            flag.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Standard"));
            flag.GetComponent<MeshRenderer>().sharedMaterial.color = new Color(0.56f, 0.05f, 0.025f);
            return flag;
        }

        private static Material MakeStandard(string name, Color color, float metallic, float smoothness, Color emission, float emissionIntensity)
        {
            Shader shader = Shader.Find("Standard");
            Material material = new Material(shader);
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

        private static Light AddPointLight(string name, Vector3 position, Color color, float intensity, float range, Transform parent)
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

        private static GameObject CreatePrimitive(
            PrimitiveType type,
            string name,
            Vector3 position,
            Vector3 scale,
            Material material,
            Transform parent,
            bool withCollider = true)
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

        private static GameObject CreateCube(
            string name,
            Vector3 position,
            Vector3 scale,
            Material material,
            Transform parent,
            bool withCollider = false)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            if (!withCollider)
            {
                Object.Destroy(cube.GetComponent<Collider>());
            }
            return cube;
        }

        private static Image CreateUiImage(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text CreateUiText(Transform parent, string name, string content, Font font, int fontSize, TextAnchor alignment, Color color)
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

        private static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        private static void SetUiRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static void AddBorder(Transform parent, Color color, float thickness)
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

        private struct CameraBuildResult
        {
            public PlayerView PlayerView;
            public Camera Camera;
            public Light MoonLight;
            public VrOverlayHud VrOverlay;
        }

        private struct ShipBuildResult
        {
            public Transform Root;
            public HelmWheel Wheel;
            public Renderer WheelRenderer;
            public SailLever Lever;
            public Transform LeverHandle;
            public Renderer LeverRenderer;
            public Transform[] DriftingObjects;
        }

        private struct MenuBuildResult
        {
            public GameObject Root;
            public WorldButton StartButton;
            public WorldButton DemoButton;
        }

        private struct ResultBuildResult
        {
            public GameObject Root;
            public TypewriterText Typewriter;
            public WorldButton RestartButton;
        }

        private struct WorldHudBuildResult
        {
            public GameObject Root;
            public Text Status;
            public Text Compass;
            public GameObject WarningRoot;
            public Text WarningText;
        }
    }
}
