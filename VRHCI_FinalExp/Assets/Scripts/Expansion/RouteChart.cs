using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class RouteChart : MonoBehaviour
    {
        private const int ProfileSamples = 24;

        private Font font;
        private Camera viewCamera;
        private HudController hud;
        private VoyageAudio audioDirector;
        private Transform root;
        private BoxCollider chartCollider;
        private LineRenderer inkLine;
        private readonly List<Vector3> strokePoints = new List<Vector3>();
        private readonly List<Vector3> reefCenters = new List<Vector3>();
        private readonly List<float> reefRadii = new List<float>();
        private float[] acceptedProfile;
        private bool drawing;
        private bool accepted;
        private Text instructionText;

        public event Action<float[]> OnRouteAccepted;

        public void Configure(Transform parent, Camera cameraForUi, Font chineseFont, HudController hudController, VoyageAudio audioSource)
        {
            font = chineseFont;
            viewCamera = cameraForUi;
            hud = hudController;
            audioDirector = audioSource;

            root = new GameObject("Route Chart Root").transform;
            root.SetParent(parent, false);

            Material parchment = ExpansionFactory.MakeStandard("Chart Parchment", new Color(0.76f, 0.66f, 0.42f), 0f, 0.35f, new Color(0.16f, 0.1f, 0.03f), 0.35f);
            Material woodMaterial = ExpansionFactory.MakeStandard("Chart Table Wood", new Color(0.2f, 0.09f, 0.04f), 0.1f, 0.35f, Color.black, 0f);
            Material reefMaterial = ExpansionFactory.MakeStandard("Chart Reef", new Color(0.5f, 0.08f, 0.04f), 0f, 0.3f, new Color(0.7f, 0.1f, 0.02f), 1.2f);

            Transform table = ExpansionFactory.CreateCube("Chart Table", new Vector3(0f, 0.85f, -4.6f), new Vector3(3.4f, 0.18f, 2.2f), woodMaterial, root, false).transform;
            ExpansionFactory.CreateCube("Chart Leg Left", new Vector3(-1.4f, 0.4f, -4.6f), new Vector3(0.16f, 0.8f, 0.16f), woodMaterial, root, false);
            ExpansionFactory.CreateCube("Chart Leg Right", new Vector3(1.4f, 0.4f, -4.6f), new Vector3(0.16f, 0.8f, 0.16f), woodMaterial, root, false);

            GameObject chart = ExpansionFactory.CreateCube("Chart Surface", new Vector3(0f, 0.97f, -4.6f), new Vector3(3.0f, 0.04f, 1.7f), parchment, root, true);
            chart.transform.localRotation = Quaternion.Euler(38f, 0f, 0f);
            chartCollider = chart.GetComponent<BoxCollider>();

            inkLine = ExpansionFactory.CreateLine(root, "Route Ink Line", new Color(0.1f, 0.55f, 0.7f, 1f), 0.025f, 0.02f, true);

            AddChartMarker("起 · 泉州", new Vector3(-1.25f, 0f, -0.6f), chart.transform);
            AddChartMarker("终 · 古里", new Vector3(1.25f, 0f, 0.6f), chart.transform);
            AddReef(new Vector3(-0.35f, 0f, 0.28f), 0.28f, chart.transform, reefMaterial);
            AddReef(new Vector3(0.5f, 0f, -0.2f), 0.22f, chart.transform, reefMaterial);
            AddReef(new Vector3(0.1f, 0f, 0.5f), 0.18f, chart.transform, reefMaterial);

            ExpansionFactory.AddSign(root, new Vector3(0f, 2.1f, -4.35f), "海 图 台 · 亲 绘 航 线", 0.32f, new Color(0.97f, 0.79f, 0.43f), font);
            ExpansionFactory.AddPointLight("Chart Lamp", new Vector3(0f, 1.9f, -4.2f), new Color(1f, 0.5f, 0.18f), 1.3f, 5f, root);

            GameObject instructionRoot = ExpansionFactory.CreateWorldCanvas(root, viewCamera, "Chart Instructions", new Vector3(0f, 2.62f, -4.5f), new Vector2(820f, 130f), 0.0021f);
            Image backing = ExpansionFactory.CreateUiImage(instructionRoot.transform, "Backing", new Color(0.02f, 0.05f, 0.07f, 0.88f));
            ExpansionFactory.Stretch(backing.rectTransform, 0f);
            instructionText = ExpansionFactory.CreateUiText(instructionRoot.transform, "Text", "按住扳机 / 鼠标左键，在图上从泉州画一条到古里的航线，绕开红色礁区。", font, 22, TextAnchor.MiddleCenter, new Color(0.93f, 0.9f, 0.78f));
            ExpansionFactory.Stretch(instructionText.rectTransform, 8f);

            if (hud != null)
            {
                hud.SetStatus("第三幕 · 海图台手绘航线");
            }
        }

        public void Destroy()
        {
            if (root != null)
            {
                Destroy(root.gameObject);
            }
        }

        private void AddChartMarker(string label, Vector3 localPosition, Transform chart)
        {
            Material markerMaterial = ExpansionFactory.MakeStandard("Marker " + label, new Color(0.14f, 0.2f, 0.16f), 0f, 0.3f, new Color(0.05f, 0.3f, 0.2f), 1.4f);
            Transform marker = ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Marker " + label, localPosition, new Vector3(0.09f, 0.012f, 0.09f), markerMaterial, chart, false).transform;
            ExpansionFactory.AddSign(marker, new Vector3(0f, 0.1f, 0f), label, 0.14f, new Color(0.2f, 0.12f, 0.05f), font);
        }

        private void AddReef(Vector3 localPosition, float radius, Transform chart, Material material)
        {
            ExpansionFactory.CreatePrimitive(PrimitiveType.Cylinder, "Chart Reef Zone", localPosition, new Vector3(radius * 2f, 0.012f, radius * 2f), material, chart, false);
            Vector3 world = chart.TransformPoint(localPosition);
            reefCenters.Add(world);
            reefRadii.Add(radius * chart.lossyScale.x);
        }

        private void Update()
        {
            if (accepted || chartCollider == null || viewCamera == null)
            {
                return;
            }

            bool held = Input.GetMouseButton(0) || PicoInputBridge.ConfirmPressed;
            Transform origin = viewCamera.transform;
            Ray ray = new Ray(origin.position, origin.forward);

            if (held)
            {
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 12f) && hit.collider == chartCollider)
                {
                    if (!drawing)
                    {
                        drawing = true;
                        strokePoints.Clear();
                        inkLine.positionCount = 0;
                        if (audioDirector != null)
                        {
                            audioDirector.PlayClick();
                        }
                    }
                    Vector3 point = hit.point + Vector3.up * 0.02f;
                    if (strokePoints.Count == 0 || Vector3.Distance(strokePoints[strokePoints.Count - 1], point) > 0.05f)
                    {
                        strokePoints.Add(point);
                        inkLine.positionCount = strokePoints.Count;
                        inkLine.SetPositions(strokePoints.ToArray());
                    }
                }
            }
            else if (drawing)
            {
                drawing = false;
                EvaluateStroke();
            }
        }

        private void EvaluateStroke()
        {
            if (strokePoints.Count < 8)
            {
                Reject("墨迹太短：画一条完整航线。");
                return;
            }

            for (int i = 0; i < strokePoints.Count; i++)
            {
                for (int r = 0; r < reefCenters.Count; r++)
                {
                    Vector3 a = strokePoints[i];
                    Vector3 b = reefCenters[r];
                    a.y = 0f;
                    b.y = 0f;
                    if (Vector3.Distance(a, b) < reefRadii[r] * 0.92f)
                    {
                        Reject("航线触礁！绕开红色礁区重新绘制。");
                        return;
                    }
                }
            }

            acceptedProfile = BuildProfile();
            accepted = true;
            inkLine.material.SetColor("_EmissionColor", new Color(0.2f, 0.85f, 0.5f));
            if (instructionText != null)
            {
                instructionText.text = "航线已定！船员将按你亲手画的路线夜航古里。";
            }
            if (audioDirector != null)
            {
                audioDirector.PlaySuccess();
            }
            PicoInputBridge.HapticPulse(0.5f, 120);
            if (hud != null)
            {
                hud.ShowToast("航线被采纳，已录入航海图。", 2.8f);
            }
            StartCoroutine(AcceptRoutine());
        }

        private void Reject(string message)
        {
            strokePoints.Clear();
            inkLine.positionCount = 0;
            if (audioDirector != null)
            {
                audioDirector.PlayClick();
            }
            PicoInputBridge.HapticPulse(0.7f, 160);
            if (hud != null)
            {
                hud.ShowToast(message, 2.8f);
            }
        }

        private IEnumerator AcceptRoutine()
        {
            yield return new WaitForSeconds(1.6f);
            if (OnRouteAccepted != null)
            {
                OnRouteAccepted(acceptedProfile);
            }
        }

        private float[] BuildProfile()
        {
            float[] profile = new float[ProfileSamples];
            float minZ = float.MaxValue;
            float maxZ = float.MinValue;
            for (int i = 0; i < strokePoints.Count; i++)
            {
                minZ = Mathf.Min(minZ, strokePoints[i].z);
                maxZ = Mathf.Max(maxZ, strokePoints[i].z);
            }
            for (int s = 0; s < ProfileSamples; s++)
            {
                float zTarget = Mathf.Lerp(minZ, maxZ, s / (float)(ProfileSamples - 1));
                float bestX = 0f;
                float bestDistance = float.MaxValue;
                for (int i = 0; i < strokePoints.Count; i++)
                {
                    float distance = Mathf.Abs(strokePoints[i].z - zTarget);
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        bestX = strokePoints[i].x;
                    }
                }
                profile[s] = Mathf.Clamp(bestX * 1.6f, -2.6f, 2.6f);
            }
            return profile;
        }
    }
}
