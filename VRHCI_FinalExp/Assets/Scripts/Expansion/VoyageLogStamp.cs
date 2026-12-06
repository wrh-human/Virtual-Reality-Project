using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class VoyageLogStamp : MonoBehaviour
    {
        private Font font;
        private Camera viewCamera;
        private HudController hud;
        private VoyageAudio audioDirector;
        private Transform root;
        private Transform sealTransform;
        private Vector3 sealHome;
        private bool stamped;
        private Text imprintText;
        private GameObject panelRoot;

        public bool Stamped { get { return stamped; } }
        public event System.Action OnStamped;

        public void Configure(Transform parent, Camera cameraForUi, Font chineseFont, HudController hudController, VoyageAudio audioSource)
        {
            font = chineseFont;
            viewCamera = cameraForUi;
            hud = hudController;
            audioDirector = audioSource;

            root = new GameObject("Voyage Log Stamp Root").transform;
            root.SetParent(parent, false);
            root.gameObject.SetActive(false);
        }

        public void Show()
        {
            root.gameObject.SetActive(true);
            BuildSeal();
            BuildPanel();
            if (hud != null)
            {
                hud.ShowToast("用印章为航海日志盖下最后一印。", 3.5f);
            }
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private void BuildSeal()
        {
            Material sealMaterial = ExpansionFactory.MakeStandard("Seal Red", new Color(0.62f, 0.05f, 0.03f), 0.1f, 0.45f, new Color(0.4f, 0.02f, 0.01f), 0.8f);
            Material sealHandleMaterial = ExpansionFactory.MakeStandard("Seal Handle", new Color(0.3f, 0.16f, 0.05f), 0.2f, 0.5f, new Color(0.3f, 0.14f, 0.02f), 0.4f);

            sealTransform = new GameObject("Imperial Seal", typeof(BoxCollider), typeof(SealTarget)).transform;
            sealTransform.SetParent(root, false);
            sealTransform.position = new Vector3(1.35f, 2.3f, 8.1f);
            sealHome = sealTransform.position;

            BoxCollider collider = sealTransform.GetComponent<BoxCollider>();
            collider.size = new Vector3(0.42f, 0.6f, 0.42f);

            ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Seal Body", Vector3.zero, new Vector3(0.3f, 0.14f, 0.3f), sealMaterial, sealTransform, false);
            ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Seal Handle", new Vector3(0f, 0.28f, 0f), new Vector3(0.12f, 0.15f, 0.12f), sealHandleMaterial, sealTransform, false);
            ExpansionFactory.CreatePrimitive(PrimitiveType.Sphere, "Seal Knob", new Vector3(0f, 0.44f, 0f), Vector3.one * 0.16f, sealHandleMaterial, sealTransform, false);

            SealTarget target = sealTransform.GetComponent<SealTarget>();
            target.Configure(this);
        }

        private void BuildPanel()
        {
            panelRoot = ExpansionFactory.CreateWorldCanvas(root, viewCamera, "Stamp Panel", new Vector3(0f, 1.35f, 8.4f), new Vector2(560f, 160f), 0.0019f);
            Image backing = ExpansionFactory.CreateUiImage(panelRoot.transform, "Backing", new Color(0.02f, 0.05f, 0.06f, 0.9f));
            ExpansionFactory.Stretch(backing.rectTransform, 0f);
            ExpansionFactory.AddBorder(panelRoot.transform, new Color(0.62f, 0.16f, 0.08f, 0.9f), 4f);

            imprintText = ExpansionFactory.CreateUiText(panelRoot.transform, "Imprint Hint", "停留选中印章 · 盖印完成航海日志", font, 21, TextAnchor.MiddleCenter, new Color(0.95f, 0.82f, 0.6f));
            ExpansionFactory.Stretch(imprintText.rectTransform, 8f);
        }

        public void NotifyStamp()
        {
            if (stamped)
            {
                return;
            }
            stamped = true;
            StartCoroutine(StampRoutine());
        }

        private IEnumerator StampRoutine()
        {
            if (imprintText != null)
            {
                imprintText.text = "盖印中……";
            }

            Vector3 down = sealHome + Vector3.down * 0.32f;
            float elapsed = 0f;
            while (elapsed < 0.28f)
            {
                elapsed += Time.deltaTime;
                sealTransform.position = Vector3.Lerp(sealHome, down, elapsed / 0.28f);
                yield return null;
            }
            sealTransform.position = down;

            if (audioDirector != null)
            {
                audioDirector.PlayCustom(ExpansionAudio.Stamp, 0.95f);
            }
            PicoInputBridge.HapticPulse(0.9f, 260);

            if (imprintText != null)
            {
                imprintText.text = "【 大 明 宝 船 · 印 】\n日志已封存 · 航程圆满";
                imprintText.color = new Color(0.85f, 0.12f, 0.06f);
            }

            yield return new WaitForSeconds(0.2f);
            elapsed = 0f;
            while (elapsed < 0.5f)
            {
                elapsed += Time.deltaTime;
                sealTransform.position = Vector3.Lerp(down, sealHome, elapsed / 0.5f);
                yield return null;
            }
            sealTransform.position = sealHome;

            if (hud != null)
            {
                hud.ShowToast("盖印完成！感谢重走海上丝绸之路。", 4f);
            }
            yield return new WaitForSeconds(1.2f);
            if (OnStamped != null)
            {
                OnStamped();
            }
        }

        private sealed class SealTarget : MonoBehaviour, IPointerTarget
        {
            private VoyageLogStamp owner;
            private float dwell;

            public void Configure(VoyageLogStamp stamp)
            {
                owner = stamp;
            }

            public void OnPointerEnter()
            {
                if (owner != null && owner.sealTransform != null)
                {
                    owner.sealTransform.localScale = Vector3.one * 1.15f;
                }
            }

            public void OnPointerStay(float deltaTime, bool pressed)
            {
                dwell += deltaTime;
                if (pressed || dwell > 1.1f)
                {
                    dwell = 0f;
                    if (owner != null)
                    {
                        owner.NotifyStamp();
                    }
                }
            }

            public void OnPointerExit()
            {
                dwell = 0f;
                if (owner != null && owner.sealTransform != null)
                {
                    owner.sealTransform.localScale = Vector3.one;
                }
            }

            public void OnPointerClick()
            {
                if (owner != null)
                {
                    owner.NotifyStamp();
                }
            }
        }
    }
}
