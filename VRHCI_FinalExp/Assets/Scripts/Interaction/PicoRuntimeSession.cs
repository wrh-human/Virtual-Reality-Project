using UnityEngine;

namespace NightVoyage
{
    public sealed class PicoRuntimeSession
    {
        public Transform SessionRoot { get; private set; }
        public Transform Head { get; private set; }
        public Camera EyeCamera { get; private set; }

        public bool TryCreate(Vector3 initialRootPosition)
        {
            if (!PicoInputBridge.IsHeadsetBuild)
            {
                return false;
            }

            GameObject sdkPrefab = Resources.Load<GameObject>("Pico/Pvr_UnitySDK");
            GameObject controllerPrefab = Resources.Load<GameObject>("Pico/ControllerManager");
            if (sdkPrefab == null || controllerPrefab == null)
            {
                Debug.LogError("PICO runtime prefabs are missing from Resources/Pico.");
                return false;
            }

            GameObject rootObject = new GameObject("PICO Session Root");
            rootObject.transform.position = initialRootPosition;
            SessionRoot = rootObject.transform;

            GameObject sdkInstance = Object.Instantiate(sdkPrefab, SessionRoot, false);
            sdkInstance.name = "Pvr_UnitySDK";
            sdkInstance.transform.localPosition = Vector3.zero;
            sdkInstance.transform.localRotation = Quaternion.identity;

            GameObject controllerInstance = Object.Instantiate(controllerPrefab, SessionRoot, false);
            controllerInstance.name = "ControllerManager";
            controllerInstance.transform.localPosition = Vector3.zero;
            controllerInstance.transform.localRotation = Quaternion.identity;

            Head = FindChildByName(sdkInstance.transform, "Head");
            if (Head == null)
            {
                Debug.LogError("PICO SDK loaded, but the Head transform was not found.");
                return false;
            }

            EyeCamera = Head.GetComponentInChildren<Camera>(true);
            if (EyeCamera == null)
            {
                EyeCamera = sdkInstance.GetComponentInChildren<Camera>(true);
            }

            Application.targetFrameRate = 72;
            QualitySettings.vSyncCount = 1;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            return EyeCamera != null;
        }

        private static Transform FindChildByName(Transform root, string name)
        {
            Transform[] children = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i].name == name)
                {
                    return children[i];
                }
            }
            return null;
        }
    }
}
