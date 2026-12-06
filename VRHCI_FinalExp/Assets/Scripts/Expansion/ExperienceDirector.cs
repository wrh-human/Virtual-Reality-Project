using System.Collections;
using UnityEngine;

namespace NightVoyage
{
    public sealed class ExperienceDirector : MonoBehaviour
    {
        private VoyageManager manager;
        private PlayerView playerView;
        private HudController hud;
        private VoyageAudio audioDirector;
        private SeaLane seaLane;
        private Camera viewCamera;
        private Font font;
        private Transform shipRoot;
        private GameObject titleRoot;
        private bool skipAll;

        private StarNavigationEvent starNav;
        private bool starNavActivated;
        private float[] routeProfile;

        public void Configure(
            VoyageManager voyageManager,
            PlayerView view,
            HudController hudController,
            VoyageAudio audioSource,
            WeatherDirector weatherDirector,
            SeaLane lane,
            Camera cameraForUi,
            Font chineseFont,
            Transform ship,
            GameObject menuRoot)
        {
            manager = voyageManager;
            playerView = view;
            hud = hudController;
            audioDirector = audioSource;
            seaLane = lane;
            viewCamera = cameraForUi;
            font = chineseFont;
            shipRoot = ship;
            titleRoot = menuRoot;
            skipAll = HasCommandLineArgument("-smoke-test");

            manager.OnStormBegin += HandleStormBegin;
            manager.OnArrival += HandleArrival;
            manager.OnComplete += HandleComplete;
        }

        private void Start()
        {
            if (skipAll)
            {
                return;
            }
            StartCoroutine(Run());
        }

        private void Update()
        {
            if (skipAll || starNavActivated || manager == null)
            {
                return;
            }
            if (manager.State == VoyageState.Sailing && manager.Progress >= 0.16f && manager.Progress < 0.36f)
            {
                starNavActivated = true;
                starNav = gameObject.AddComponent<StarNavigationEvent>();
                starNav.Configure(transform, viewCamera, font, hud, audioDirector);
                starNav.Activate();
            }
        }

        private IEnumerator Run()
        {
            if (manager != null)
            {
                manager.TitleShortcutEnabled = false;
            }
            if (titleRoot != null)
            {
                titleRoot.SetActive(false);
            }

            FleetIntroCinematic intro = gameObject.AddComponent<FleetIntroCinematic>();
            intro.Configure(transform, viewCamera, font, audioDirector, hud);
            yield return StartCoroutine(intro.Run());
            intro.Destroy();
            Object.Destroy(intro);

            ExhibitionHall exhibition = gameObject.AddComponent<ExhibitionHall>();
            exhibition.Configure(transform, viewCamera, font, hud, audioDirector, playerView, shipRoot);
            yield return new WaitUntil(delegate { return exhibition.Completed || Input.GetKeyDown(KeyCode.F4); });
            yield return FadeOutToBlack();
            exhibition.Destroy();
            Object.Destroy(exhibition);

            if (shipRoot != null)
            {
                shipRoot.gameObject.SetActive(false);
            }
            WorkshopExplodedView workshop = gameObject.AddComponent<WorkshopExplodedView>();
            workshop.Configure(transform, viewCamera, font, hud, audioDirector);
            yield return FadeInFromBlack();
            yield return new WaitUntil(delegate { return workshop.Completed || Input.GetKeyDown(KeyCode.F4); });
            yield return FadeOutToBlack();
            workshop.Destroy();
            Object.Destroy(workshop);
            if (shipRoot != null)
            {
                shipRoot.gameObject.SetActive(true);
            }

            RouteChart chart = gameObject.AddComponent<RouteChart>();
            chart.Configure(transform, viewCamera, font, hud, audioDirector);
            chart.OnRouteAccepted += delegate(float[] profile)
            {
                routeProfile = profile;
                if (seaLane != null)
                {
                    seaLane.SetRouteProfile(profile);
                }
            };
            yield return FadeInFromBlack();
            yield return new WaitUntil(delegate { return routeProfile != null || Input.GetKeyDown(KeyCode.F4); });
            yield return FadeOutToBlack();
            chart.Destroy();
            Object.Destroy(chart);

            SailHoistCeremony hoist = gameObject.AddComponent<SailHoistCeremony>();
            bool hoistDone = false;
            hoist.Configure(transform, viewCamera, font, hud, audioDirector, shipRoot);
            hoist.OnCompleted += delegate { hoistDone = true; };
            yield return FadeInFromBlack();
            yield return new WaitUntil(delegate { return hoistDone || Input.GetKeyDown(KeyCode.F4); });
            hoist.Destroy();
            Object.Destroy(hoist);

            if (hud != null)
            {
                hud.SetStatus("夜航古里 · 按你画的航线出发");
            }
            if (manager != null)
            {
                manager.TitleShortcutEnabled = true;
            }
            manager.StartVoyage(false);
        }

        private IEnumerator FadeOutToBlack()
        {
            if (hud != null)
            {
                yield return StartCoroutine(hud.FadeTo(1f, 0.35f));
                yield return new WaitForSeconds(0.12f);
            }
        }

        private IEnumerator FadeInFromBlack()
        {
            if (hud != null)
            {
                yield return StartCoroutine(hud.FadeTo(0f, 0.5f));
            }
        }

        private void HandleStormBegin()
        {
            if (starNav != null)
            {
                starNav.Cancel();
                starNav = null;
            }
        }

        private void HandleArrival()
        {
            HarborFireworks fireworks = gameObject.AddComponent<HarborFireworks>();
            fireworks.Configure(transform, hud, audioDirector);
            fireworks.PlayShow();
        }

        private void HandleComplete()
        {
            if (manager.RestartButton != null)
            {
                manager.RestartButton.SetInteractable(false);
            }
            VoyageLogStamp stamp = gameObject.AddComponent<VoyageLogStamp>();
            stamp.Configure(transform, viewCamera, font, hud, audioDirector);
            stamp.OnStamped += delegate
            {
                if (manager.RestartButton != null)
                {
                    manager.RestartButton.SetInteractable(true);
                }
            };
            stamp.Show();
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
    }
}
