using System.Collections;
using UnityEngine;

namespace NightVoyage
{
    public sealed class PlayerView : MonoBehaviour
    {
        private Camera viewCamera;
        private float yaw;
        private float pitch;
        private bool transitionLocked;
        private Transform picoSessionRoot;
        private bool picoMode;

        public Camera ViewCamera { get { return viewCamera; } }
        public bool IsPicoMode { get { return picoMode; } }

        public void Initialize(Camera cameraForPlayer)
        {
            viewCamera = cameraForPlayer;
            SyncAnglesFromTransform();
        }

        public void EnablePicoMode(Transform sessionRoot)
        {
            picoSessionRoot = sessionRoot;
            picoMode = sessionRoot != null;
        }

        private void Update()
        {
            if (transitionLocked)
            {
                return;
            }

            if (!picoMode && Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * 2.1f;
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 1.6f, -38f, 42f);
                yaw = Mathf.Clamp(yaw, -82f, 82f);
                transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
            }

            if (!picoMode && Input.GetKeyDown(KeyCode.C))
            {
                yaw = 0f;
                pitch = 0f;
                transform.localRotation = Quaternion.identity;
            }
        }

        public IEnumerator TransitionTo(Vector3 localPosition, Quaternion localRotation, float duration)
        {
            transitionLocked = true;
            if (picoMode && picoSessionRoot != null)
            {
                Vector3 startWorld = picoSessionRoot.position;
                Vector3 targetWorld = new Vector3(localPosition.x, startWorld.y, localPosition.z);
                float picoElapsed = 0f;
                while (picoElapsed < duration)
                {
                    picoElapsed += Time.deltaTime;
                    float picoT = Mathf.SmoothStep(0f, 1f, picoElapsed / duration);
                    picoSessionRoot.position = Vector3.Lerp(startWorld, targetWorld, picoT);
                    yield return null;
                }
                picoSessionRoot.position = targetWorld;
                transitionLocked = false;
                yield break;
            }

            Vector3 startPosition = transform.localPosition;
            Quaternion startRotation = transform.localRotation;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                transform.localPosition = Vector3.Lerp(startPosition, localPosition, t);
                transform.localRotation = Quaternion.Slerp(startRotation, localRotation, t);
                yield return null;
            }
            transform.localPosition = localPosition;
            transform.localRotation = localRotation;
            SyncAnglesFromTransform();
            transitionLocked = false;
        }

        private void SyncAnglesFromTransform()
        {
            Vector3 euler = transform.localEulerAngles;
            pitch = NormalizeAngle(euler.x);
            yaw = NormalizeAngle(euler.y);
        }

        private static float NormalizeAngle(float angle)
        {
            angle %= 360f;
            if (angle > 180f)
            {
                angle -= 360f;
            }
            return angle;
        }
    }
}
