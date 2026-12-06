using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace NightVoyage
{
    public enum VoyageState
    {
        Title,
        Departing,
        Sailing,
        Storm,
        Arrival,
        Complete
    }

    public sealed class VoyageManager : MonoBehaviour
    {
        public VoyageState State { get; private set; }
        public float Progress { get; private set; }
        public WorldButton RestartButton { get { return restartButton; } }
        public bool TitleShortcutEnabled { get; set; }
        public System.Action OnStormBegin;
        public System.Action OnArrival;
        public System.Action OnComplete;

        private HelmWheel wheel;
        private SailLever sailLever;
        private PlayerView playerView;
        private SeaLane seaLane;
        private WeatherDirector weather;
        private VoyageAudio voyageAudio;
        private HudController hud;
        private GameObject titlePanel;
        private GameObject resultPanel;
        private TypewriterText resultText;
        private WorldButton startButton;
        private WorldButton stormDemoButton;
        private WorldButton restartButton;
        private float stormTimer;
        private bool stormTriggered;
        private bool stormResolved;
        private bool resolvingStorm;
        private bool finalRoutineStarted;

        public void Configure(
            HelmWheel helmWheel,
            SailLever lever,
            PlayerView view,
            SeaLane lane,
            WeatherDirector weatherDirector,
            VoyageAudio audioDirector,
            HudController hudController,
            GameObject titleRoot,
            GameObject resultRoot,
            TypewriterText typewriter,
            WorldButton start,
            WorldButton demo,
            WorldButton restart)
        {
            wheel = helmWheel;
            sailLever = lever;
            playerView = view;
            seaLane = lane;
            weather = weatherDirector;
            voyageAudio = audioDirector;
            hud = hudController;
            titlePanel = titleRoot;
            resultPanel = resultRoot;
            resultText = typewriter;
            startButton = start;
            stormDemoButton = demo;
            restartButton = restart;

            State = VoyageState.Title;
            Progress = 0f;
            TitleShortcutEnabled = true;
            resultPanel.SetActive(false);
            titlePanel.SetActive(true);
            hud.SetWorldHudVisible(false);
            wheel.gameObject.SetActive(false);
            sailLever.gameObject.SetActive(false);
            wheel.ControlsEnabled = false;
            sailLever.SetAvailable(false);
            hud.SetStatus("夜航准备 · 选择一条航线");
            hud.ShowToast("云帆万里，星火照归途", 2.5f);
            StartCoroutine(hud.FadeTo(0f, 1.1f));
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Restart();
                return;
            }

            if (State == VoyageState.Title)
            {
                if (TitleShortcutEnabled && Input.GetKeyDown(KeyCode.Return))
                {
                    StartVoyage(false);
                }
                return;
            }

            if (State == VoyageState.Sailing || State == VoyageState.Storm)
            {
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                {
                    wheel.Steer(-34f * Time.deltaTime);
                }
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                {
                    wheel.Steer(34f * Time.deltaTime);
                }
            }

            if (Input.GetKeyDown(KeyCode.F1) && !stormTriggered)
            {
                Progress = Mathf.Max(Progress, 0.42f);
                BeginStorm();
            }
            if (Input.GetKeyDown(KeyCode.F2))
            {
                Progress = 0.985f;
            }
            if (Input.GetKeyDown(KeyCode.F) && State == VoyageState.Storm)
            {
                ReactToSailLeverPull();
            }

            if (State == VoyageState.Sailing)
            {
                Progress = Mathf.Clamp01(Progress + Time.deltaTime * 0.0115f);
                seaLane.Tick(9.2f, wheel.Heading, Progress);
                UpdateHud();

                if (Progress >= 0.42f && !stormTriggered)
                {
                    BeginStorm();
                }
                if (Progress >= 0.995f)
                {
                    StartCoroutine(ArrivalRoutine());
                }
            }
            else if (State == VoyageState.Storm)
            {
                stormTimer += Time.deltaTime;
                Progress = Mathf.Clamp01(Progress + Time.deltaTime * 0.0035f);
                seaLane.Tick(11.4f, wheel.Heading, Progress);
                UpdateHud();

                if (!stormResolved && stormTimer > 23f)
                {
                    hud.ShowToast("船员替你先收下了主帆，继续稳住航向。", 2.4f);
                    ReactToSailLeverPull();
                }
                if (Progress >= 0.995f)
                {
                    StartCoroutine(ArrivalRoutine());
                }
            }
            else if (State == VoyageState.Arrival)
            {
                seaLane.Tick(4.2f, 0f, 1f);
            }
        }

        public void StartVoyage(bool demo)
        {
            if (State != VoyageState.Title)
            {
                return;
            }
            StartCoroutine(StartVoyageRoutine(demo));
        }

        public void Restart()
        {
            StartCoroutine(RestartRoutine());
        }

        private IEnumerator StartVoyageRoutine(bool demo)
        {
            State = VoyageState.Departing;
            startButton.SetInteractable(false);
            stormDemoButton.SetInteractable(false);
            voyageAudio.PlayClick();
            voyageAudio.PlayBell();
            hud.SetStatus("解缆启航 · 泉州港");
            hud.ShowToast("“起舵——向古里港进发！”", 2.2f);

            yield return StartCoroutine(hud.FadeTo(1f, 0.35f));
            titlePanel.SetActive(false);
            hud.SetWorldHudVisible(true);
            wheel.gameObject.SetActive(true);
            sailLever.gameObject.SetActive(true);
            wheel.ResetHeading();
            wheel.ControlsEnabled = true;
            yield return StartCoroutine(playerView.TransitionTo(
                new Vector3(0f, 1.86f, -3.65f),
                Quaternion.Euler(4f, 0f, 0f),
                0.05f));
            yield return StartCoroutine(hud.FadeTo(0f, 0.65f));

            State = VoyageState.Sailing;
            Progress = demo ? 0.38f : 0f;
            yield return new WaitForSeconds(demo ? 1.2f : 0.4f);
            hud.ShowToast(demo ? "演示模式：前方风暴正在形成。" : "抓住舵轮，穿过前方灯塔水道。", 2.8f);
        }

        private void BeginStorm()
        {
            if (stormTriggered || State == VoyageState.Arrival || State == VoyageState.Complete)
            {
                return;
            }
            stormTriggered = true;
            State = VoyageState.Storm;
            stormTimer = 0f;
            if (OnStormBegin != null)
            {
                OnStormBegin();
            }
            weather.SetStorm(true, false);
            voyageAudio.SetStorm(true);
            voyageAudio.PlayThunder();
            sailLever.SetAvailable(true);
            hud.SetStatus("风暴区 · 先收主帆，再稳舵向");
            hud.ShowWarning("风暴逼近 · 点击或停留选中收帆索");
            hud.ShowToast("看清红色帆索标记，立刻收帆！", 2.8f);
        }

        public void ReactToSailLeverPull()
        {
            if (stormResolved || resolvingStorm)
            {
                return;
            }
            stormResolved = true;
            StartCoroutine(ResolveStormRoutine());
        }

        private IEnumerator ResolveStormRoutine()
        {
            resolvingStorm = true;
            sailLever.SetAvailable(false);
            voyageAudio.PlayBell();
            hud.SetStatus("主帆已收 · 保持航向");
            hud.HideWarning();
            hud.ShowToast("收帆成功，宝船稳住了！", 2.2f);
            yield return new WaitForSeconds(2.8f);
            weather.SetStorm(false, false);
            voyageAudio.SetStorm(false);
            yield return new WaitForSeconds(2.4f);
            State = VoyageState.Sailing;
            resolvingStorm = false;
            hud.SetStatus("风暴稍歇 · 灯塔在望");
            hud.ShowToast("船首东北方出现灯塔。", 2.4f);
        }

        private IEnumerator ArrivalRoutine()
        {
            if (finalRoutineStarted || State == VoyageState.Arrival || State == VoyageState.Complete)
            {
                yield break;
            }
            finalRoutineStarted = true;
            State = VoyageState.Arrival;
            if (OnArrival != null)
            {
                OnArrival();
            }
            wheel.ControlsEnabled = false;
            sailLever.SetAvailable(false);
            weather.SetStorm(false, false);
            voyageAudio.SetStorm(false);
            hud.HideWarning();
            hud.SetStatus("古里港外海 · 引航灯已点亮");
            hud.ShowToast("穿过最后一道航标，准备入港。", 3f);
            yield return new WaitForSeconds(1.2f);
            yield return StartCoroutine(hud.FadeTo(1f, 0.55f));
            yield return StartCoroutine(playerView.TransitionTo(
                new Vector3(0f, 2.42f, 7.62f),
                Quaternion.Euler(1f, 0f, 0f),
                0.05f));
            yield return StartCoroutine(hud.FadeTo(0f, 0.9f));
            yield return new WaitForSeconds(2.2f);
            ShowCompletion();
        }

        private void ShowCompletion()
        {
            State = VoyageState.Complete;
            titlePanel.SetActive(false);
            resultPanel.SetActive(true);
            resultText.Play(
                "你以罗盘辨星，凭风帆借势。\n"
                + "宝船穿过风暴，终于抵达古里港。\n\n"
                + "航海日志：本轮完成收帆、掌舵与灯塔入港。",
                28f);
            restartButton.SetInteractable(true);
            voyageAudio.PlaySuccess();
            hud.SetStatus("航程完成 · 古里港");
            hud.ShowToast("万里风涛，平安入港。", 4f);
            if (OnComplete != null)
            {
                OnComplete();
            }
        }

        private IEnumerator RestartRoutine()
        {
            yield return StartCoroutine(hud.FadeTo(1f, 0.35f));
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void UpdateHud()
        {
            hud.SetCompass(wheel.Heading);
            if (State == VoyageState.Storm)
            {
                hud.SetStatus("风暴区 · 收帆索已亮起");
            }
            else if (Progress < 0.28f)
            {
                hud.SetStatus("夜航水道 · 跟随后方航标");
            }
            else if (Progress < 0.66f)
            {
                hud.SetStatus("风暴边缘 · 注意舵向");
            }
            else
            {
                hud.SetStatus("灯塔航道 · 古里港 3 海里");
            }
        }
    }
}
