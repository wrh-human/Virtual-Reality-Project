using UnityEngine;

namespace NightVoyage
{
    public sealed class WorldPointer : MonoBehaviour
    {
        private Camera viewCamera;
        private Transform pointerOrigin;
        private LineRenderer line;
        private Transform reticle;
        private Material lineMaterial;
        private IPointerTarget currentTarget;
        private MonoBehaviour currentBehaviour;
        private float maxDistance = 24f;

        public void Initialize(Camera cameraForPointer, Material pointerMaterial, Transform overrideOrigin = null)
        {
            viewCamera = cameraForPointer;
            pointerOrigin = overrideOrigin;
            lineMaterial = new Material(pointerMaterial);

            GameObject lineObject = new GameObject("World Pointer Line");
            lineObject.transform.SetParent(transform, false);
            line = lineObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.012f;
            line.endWidth = 0.004f;
            line.material = lineMaterial;
            line.useWorldSpace = true;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;

            GameObject reticleObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            reticleObject.name = "Pointer Reticle";
            reticleObject.transform.SetParent(transform, false);
            reticleObject.transform.localScale = Vector3.one * 0.038f;
            Object.Destroy(reticleObject.GetComponent<Collider>());
            Renderer reticleRenderer = reticleObject.GetComponent<Renderer>();
            reticleRenderer.sharedMaterial = pointerMaterial;
            reticle = reticleObject.transform;
        }

        private void Update()
        {
            if (viewCamera == null || line == null)
            {
                return;
            }

            Transform origin = pointerOrigin != null ? pointerOrigin : viewCamera.transform;
            Ray ray = new Ray(origin.position, origin.forward);
            RaycastHit hit;
            IPointerTarget nextTarget = null;
            MonoBehaviour nextBehaviour = null;
            Vector3 endPoint = ray.origin + ray.direction * maxDistance;

            if (Physics.Raycast(ray, out hit, maxDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;
                MonoBehaviour[] behaviours = hit.collider.GetComponents<MonoBehaviour>();
                for (int i = 0; i < behaviours.Length; i++)
                {
                    IPointerTarget candidate = behaviours[i] as IPointerTarget;
                    if (candidate != null)
                    {
                        nextTarget = candidate;
                        nextBehaviour = behaviours[i];
                        break;
                    }
                }
            }

            if (nextBehaviour != currentBehaviour)
            {
                if (currentTarget != null && currentBehaviour != null)
                {
                    currentTarget.OnPointerExit();
                }
                currentTarget = nextTarget;
                currentBehaviour = nextBehaviour;
                if (currentTarget != null && currentBehaviour != null)
                {
                    currentTarget.OnPointerEnter();
                }
            }

            if (currentTarget != null && currentBehaviour != null)
            {
                currentTarget.OnPointerStay(
                    Time.deltaTime,
                    Input.GetMouseButton(0) || PicoInputBridge.ConfirmPressed || PicoInputBridge.GripPressed);
                lineMaterial.color = new Color(0.99f, 0.72f, 0.24f, 0.95f);
                reticle.localScale = Vector3.one * 0.055f;
                if (Input.GetMouseButtonDown(0) || PicoInputBridge.ConfirmDown)
                {
                    currentTarget.OnPointerClick();
                }
            }
            else
            {
                lineMaterial.color = new Color(0.28f, 0.72f, 0.82f, 0.68f);
                reticle.localScale = Vector3.one * 0.038f;
            }

            line.SetPosition(0, ray.origin);
            line.SetPosition(1, endPoint);
            reticle.position = endPoint;
        }
    }
}
