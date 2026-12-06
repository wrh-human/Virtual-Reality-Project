using System.Collections.Generic;
using UnityEngine;

namespace NightVoyage
{
    public sealed class SeaLane : MonoBehaviour
    {
        private readonly List<Transform> driftingObjects = new List<Transform>();
        private readonly List<float> driftSpeeds = new List<float>();
        private Transform laneRoot;
        private Transform port;

        public void Initialize(Transform movingObjects, Transform portRoot, Transform[] objects)
        {
            laneRoot = movingObjects;
            port = portRoot;
            driftingObjects.Clear();
            driftSpeeds.Clear();
            for (int i = 0; i < objects.Length; i++)
            {
                driftingObjects.Add(objects[i]);
                driftSpeeds.Add(Random.Range(0.72f, 1.38f));
            }
        }

        public void Tick(float cruiseSpeed, float heading, float milestone)
        {
            if (laneRoot != null)
            {
                float targetLateral = -heading * 0.075f;
                Vector3 local = laneRoot.localPosition;
                local.x = Mathf.Lerp(local.x, targetLateral, Time.deltaTime * 1.7f);
                laneRoot.localPosition = local;
            }

            for (int i = 0; i < driftingObjects.Count; i++)
            {
                Transform item = driftingObjects[i];
                if (item == null)
                {
                    continue;
                }
                item.position += Vector3.back * cruiseSpeed * driftSpeeds[i] * Time.deltaTime;
                if (item.position.z < -18f)
                {
                    Vector3 position = item.position;
                    position.z = Random.Range(58f, 118f);
                    float side = Random.value > 0.5f ? 1f : -1f;
                    position.x = side * Random.Range(8f, 28f);
                    item.position = position;
                }
            }

            if (port != null)
            {
                float arrivalT = Mathf.Clamp01((milestone - 0.66f) / 0.34f);
                Vector3 portPosition = port.position;
                portPosition.z = Mathf.Lerp(145f, 22f, Mathf.SmoothStep(0f, 1f, arrivalT));
                port.position = portPosition;
            }
        }
    }
}
