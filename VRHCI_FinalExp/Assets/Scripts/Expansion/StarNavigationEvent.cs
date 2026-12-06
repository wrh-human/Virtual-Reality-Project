using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class StarNavigationEvent : MonoBehaviour
    {
        private const float TargetAltitude = 28f;

        private Font font;
        private Camera viewCamera;
        private HudController hud;
        private VoyageAudio audioDirector;
        private Transform root;
        private Transform star;
        private Material starMaterial;
        private GameObject panelRoot;
        private Text readoutText;
        private float measured;
        private float gazeHold;
        private bool active;
        private bool succeeded;
        private bool cancelled;

        public bool Succeeded { get { return succeeded; } }

        public void Configure(Transform parent, Camera cameraForUi, Font chineseFont, HudController hudController, VoyageAudio audioSource)
        {
            font = chineseFont;
            viewCamera = cameraForUi;
            hud = hudController;
            audioDirector = audioSource;

            root = new GameObject("Star Navigation Root").transform;
            root.SetParent(parent, false);
            root.gameObject.SetActive(false);
        }

        public void Activate()
        {
            if (active || succeeded || cancelled)
            {
                return;
            }
            active = true;
            root.gameObject.SetActive(true);
            BuildStar();
            BuildPanel();
            if (hud != null)
            {
                hud.SetStatus("夜航 · 过洋牵星");
                hud.ShowToast("抬头找到最亮的北辰星，凝视测量纬度。", 3.5f);
            }
        }

        public void Cancel()
        {
            cancelled = true;
            active = false;
            Destroy();
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private void BuildStar()
        {
            starMaterial = ExpansionFactory.MakeStandard("North Star", new Color(0.9f, 0.95f, 1f), 0f, 0.7f, new Color(0.8f, 0.9f, 1f), 4.5f);
            star = ExpansionFactory.CreatePrimitive(PrimitiveType.Sphere, "North Star Beacon", new Vector3(0f, 5.6f, 4.6f), Vector3.one * 0.42f, starMaterial, root, true).transform;
            SphereCollider starCollider = star.GetComponent<SphereCollider>();
            if (starCollider != null)
            {
                starCollider.radius = 1.45f;
            }
            star.gameObject.AddComponent<NorthStarTarget>().Configure(this);
            ExpansionFactory.AddPointLight("North Star Glow", new Vector3(0f, 5.6f, 4.6f), new Color(0.7f, 0.85f, 1f), 2.2f, 10f, root);
            ExpansionFactory.AddSign(root, new Vector3(0f, 4.85f, 4.6f), "北 辰 星", 0.28f, new Color(0.85f, 0.92f, 1f), font);
        }

        private void BuildPanel()
        {
            panelRoot = ExpansionFactory.CreateWorldCanvas(root, viewCamera, "Star Readout", new Vector3(2.4f, 2.6f, 1.5f), new Vector2(420f, 200f), 0.0018f);
            Image backing = ExpansionFactory.CreateUiImage(panelRoot.transform, "Backing", new Color(0.02f, 0.05f, 0.08f, 0.85f));
            ExpansionFactory.Stretch(backing.rectTransform, 0f);
            ExpansionFactory.AddBorder(panelRoot.transform, new Color(0.4f, 0.55f, 0.75f, 0.85f), 3f);

            readoutText = ExpansionFactory.CreateUiText(panelRoot.transform, "Readout", "牵星板就绪\n指角 --°", font, 20, TextAnchor.MiddleCenter, new Color(0.8f, 0.9f, 1f));
            ExpansionFactory.Stretch(readoutText.rectTransform, 8f);
        }

        public void NotifyStarGaze(float deltaTime, bool held)
        {
            if (!active || succeeded)
            {
                return;
            }
            if (held)
            {
                gazeHold += deltaTime;
            }
            gazeHold = Mathf.Min(gazeHold + (held ? 0f : deltaTime * 0.6f), 3.2f);
        }

        private void Update()
        {
            if (!active || succeeded)
            {
                return;
            }

            if (star != null)
            {
                float pulse = 0.85f + Mathf.Sin(Time.time * 3.2f) * 0.25f;
                star.localScale = Vector3.one * (0.42f * pulse);
                if (starMaterial != null)
                {
                    starMaterial.SetColor("_EmissionColor", new Color(0.8f, 0.9f, 1f) * (3.2f + pulse));
                }
            }

            measured = Mathf.Lerp(0f, TargetAltitude, Mathf.Clamp01(gazeHold / 3.2f));
            if (readoutText != null)
            {
                readoutText.text = "牵星板测量中\n指角 " + measured.ToString("0.0") + "° / 目标 28°";
            }

            if (measured >= TargetAltitude - 0.5f)
            {
                StartCoroutine(SuccessRoutine());
            }
        }

        private IEnumerator SuccessRoutine()
        {
            if (succeeded)
            {
                yield break;
            }
            succeeded = true;
            active = false;
            if (readoutText != null)
            {
                readoutText.text = "纬度校准成功 · 北辰 28°\n航线修正完成";
            }
            if (audioDirector != null)
            {
                audioDirector.PlaySuccess();
            }
            PicoInputBridge.HapticPulse(0.6f, 160);
            if (hud != null)
            {
                hud.SetStatus("牵星校准完成 · 继续夜航");
                hud.ShowToast("牵星术测纬成功！宝船航向已校准。", 3f);
            }
            yield return new WaitForSeconds(3.5f);
            Destroy();
        }

        private sealed class NorthStarTarget : MonoBehaviour, IPointerTarget
        {
            private StarNavigationEvent owner;

            public void Configure(StarNavigationEvent starEvent)
            {
                owner = starEvent;
            }

            public void OnPointerEnter()
            {
            }

            public void OnPointerStay(float deltaTime, bool pressed)
            {
                if (owner != null)
                {
                    owner.NotifyStarGaze(deltaTime, pressed || deltaTime > 0f);
                }
            }

            public void OnPointerExit()
            {
            }

            public void OnPointerClick()
            {
            }
        }
    }
}
