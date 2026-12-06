using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class SailHoistCeremony : MonoBehaviour
    {
        private Font font;
        private Camera viewCamera;
        private HudController hud;
        private VoyageAudio audioDirector;
        private Transform root;
        private Transform shipRoot;
        private readonly List<Transform> sails = new List<Transform>();
        private readonly List<float> sailHomeY = new List<float>();
        private readonly List<float> sailDropDistance = new List<float>();
        private float progress;
        private bool completed;
        private bool active;
        private Image progressFill;
        private Text instructionText;
        private Vector2 lastTouch;
        private bool touchInitialized;

        public event Action OnCompleted;

        public void Configure(Transform parent, Camera cameraForUi, Font chineseFont, HudController hudController, VoyageAudio audioSource, Transform ship)
        {
            font = chineseFont;
            viewCamera = cameraForUi;
            hud = hudController;
            audioDirector = audioSource;
            shipRoot = ship;

            root = new GameObject("Sail Hoist Root").transform;
            root.SetParent(parent, false);

            FindSails();
            BuildPanel();
            LowerSails();
            active = true;

            if (hud != null)
            {
                hud.SetStatus("启航仪式 · 升起主帆");
                hud.ShowToast(PicoInputBridge.IsHeadsetBuild
                    ? "按住扳机，同时向上挥动手柄升帆。"
                    : "按住空格，或按住鼠标左键向上拖动升帆。", 4f);
            }
        }

        public void Destroy()
        {
            active = false;
            RestoreSails();
            if (root != null)
            {
                Destroy(root.gameObject);
            }
        }

        private void FindSails()
        {
            if (shipRoot == null)
            {
                return;
            }
            Transform[] children = shipRoot.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                string n = children[i].name;
                if (n == "Sail" || n == "Object968" || n == "Object969")
                {
                    sails.Add(children[i]);
                    sailHomeY.Add(children[i].localPosition.y);
                    float scaleY = children[i].parent != null ? Mathf.Max(0.05f, Mathf.Abs(children[i].parent.lossyScale.y)) : 1f;
                    sailDropDistance.Add(1.5f / scaleY);
                }
            }
        }

        private void BuildPanel()
        {
            GameObject panel = ExpansionFactory.CreateWorldCanvas(root, viewCamera, "Hoist Panel", new Vector3(0f, 2.9f, -3.8f), new Vector2(720f, 220f), 0.0021f);
            Image backing = ExpansionFactory.CreateUiImage(panel.transform, "Backing", new Color(0.02f, 0.05f, 0.07f, 0.92f));
            ExpansionFactory.Stretch(backing.rectTransform, 0f);
            ExpansionFactory.AddBorder(panel.transform, new Color(0.72f, 0.52f, 0.2f, 0.95f), 4f);

            instructionText = ExpansionFactory.CreateUiText(panel.transform, "Instruction", "升 起 主 帆 · 向 上 用 力", font, 28, TextAnchor.MiddleCenter, new Color(0.97f, 0.79f, 0.43f));
            ExpansionFactory.SetUiRect(instructionText.rectTransform, new Vector2(0.06f, 0.55f), new Vector2(0.94f, 0.95f));

            Image track = ExpansionFactory.CreateUiImage(panel.transform, "Progress Track", new Color(0.08f, 0.12f, 0.14f, 0.9f));
            ExpansionFactory.SetUiRect(track.rectTransform, new Vector2(0.1f, 0.18f), new Vector2(0.9f, 0.42f));

            progressFill = ExpansionFactory.CreateUiImage(track.transform, "Progress Fill", new Color(0.98f, 0.66f, 0.21f, 0.95f));
            ExpansionFactory.Stretch(progressFill.rectTransform, 0f);
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillOrigin = 0;
            progressFill.fillAmount = 0f;
        }

        private void LowerSails()
        {
            for (int i = 0; i < sails.Count; i++)
            {
                Vector3 position = sails[i].localPosition;
                position.y = sailHomeY[i] - sailDropDistance[i];
                sails[i].localPosition = position;
            }
        }

        private void RestoreSails()
        {
            for (int i = 0; i < sails.Count; i++)
            {
                Vector3 position = sails[i].localPosition;
                position.y = sailHomeY[i];
                sails[i].localPosition = position;
            }
        }

        private void Update()
        {
            if (!active || completed)
            {
                return;
            }

            float gain = 0f;
            if (Input.GetKey(KeyCode.Space))
            {
                gain += 0.22f * Time.deltaTime;
            }
            if (Input.GetMouseButton(0))
            {
                float deltaY = Input.GetAxis("Mouse Y");
                if (deltaY > 0f)
                {
                    gain += deltaY * 0.05f;
                }
            }
            if (PicoInputBridge.ConfirmPressed)
            {
                gain += 0.1f * Time.deltaTime;
            }
            if (PicoInputBridge.GripPressed)
            {
                float touchY = ReadTouchY();
                if (touchInitialized && touchY - lastTouch.y > 0.012f)
                {
                    gain += (touchY - lastTouch.y) * 0.9f;
                }
                lastTouch = new Vector2(PicoInputBridge.SteeringAxis, touchY);
                touchInitialized = true;
            }
            else
            {
                touchInitialized = false;
            }

            if (gain > 0f)
            {
                progress = Mathf.Clamp01(progress + gain);
                ApplyProgress();
                PicoInputBridge.HapticPulse(0.12f, 25);
            }

            if (progress >= 1f)
            {
                completed = true;
                StartCoroutine(CompleteRoutine());
            }
        }

        private static float ReadTouchY()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                return Pvr_UnitySDKAPI.Controller.UPvr_GetTouchPadPosition(1).y;
            }
            catch
            {
                return 0f;
            }
#else
            return 0f;
#endif
        }

        private void ApplyProgress()
        {
            if (progressFill != null)
            {
                progressFill.fillAmount = progress;
            }
            for (int i = 0; i < sails.Count; i++)
            {
                Vector3 position = sails[i].localPosition;
                position.y = Mathf.Lerp(sailHomeY[i] - sailDropDistance[i], sailHomeY[i], Mathf.SmoothStep(0f, 1f, progress));
                sails[i].localPosition = position;
            }
            if (instructionText != null)
            {
                instructionText.text = "升 起 主 帆 · " + Mathf.RoundToInt(progress * 100f) + "%";
            }
        }

        private IEnumerator CompleteRoutine()
        {
            if (audioDirector != null)
            {
                audioDirector.PlayCustom(ExpansionAudio.Hoist, 0.85f);
                audioDirector.PlayBell();
                audioDirector.PlayCustom(ExpansionAudio.Crowd, 0.55f);
            }
            PicoInputBridge.HapticPulse(0.8f, 220);
            if (instructionText != null)
            {
                instructionText.text = "主 帆 已 升 · 起 航！";
            }
            if (hud != null)
            {
                hud.ShowToast("起——航——！宝船离港，夜航开始。", 3f);
            }
            yield return new WaitForSeconds(1.8f);
            if (OnCompleted != null)
            {
                OnCompleted();
            }
        }
    }
}
