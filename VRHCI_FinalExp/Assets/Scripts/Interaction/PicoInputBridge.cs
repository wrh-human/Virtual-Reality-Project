using UnityEngine;

#if UNITY_ANDROID && !UNITY_EDITOR
using Pvr_UnitySDKAPI;
#endif

namespace NightVoyage
{
    public static class PicoInputBridge
    {
        public static bool IsHeadsetBuild
        {
            get { return Application.platform == RuntimePlatform.Android; }
        }

        public static bool ConfirmPressed
        {
            get
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                try
                {
                    return Controller.UPvr_GetKey(1, Pvr_KeyCode.TRIGGER)
                        || Controller.UPvr_GetKey(1, Pvr_KeyCode.TOUCHPAD);
                }
                catch
                {
                    return false;
                }
#else
                return false;
#endif
            }
        }

        public static bool ConfirmDown
        {
            get
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                try
                {
                    return Controller.UPvr_GetKeyDown(1, Pvr_KeyCode.TRIGGER)
                        || Controller.UPvr_GetKeyDown(1, Pvr_KeyCode.TOUCHPAD);
                }
                catch
                {
                    return false;
                }
#else
                return false;
#endif
            }
        }

        public static bool GripPressed
        {
            get
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                try
                {
                    return Controller.UPvr_GetKey(1, Pvr_KeyCode.APP);
                }
                catch
                {
                    return false;
                }
#else
                return false;
#endif
            }
        }

        public static float SteeringAxis
        {
            get
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                try
                {
                    return Controller.UPvr_GetTouchPadPosition(1).x;
                }
                catch
                {
                    return 0f;
                }
#else
                return 0f;
#endif
            }
        }

        public static void HapticPulse(float strength, int milliseconds)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                Controller.UPvr_VibrateNeo2Controller(
                    Mathf.Clamp01(strength),
                    Mathf.Max(1, milliseconds),
                    1);
            }
            catch
            {
                // Older PICO controllers may not expose vibration. Input still works.
            }
#endif
        }
    }
}
