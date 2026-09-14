using System.Collections.Generic;
using UnityEngine;

namespace OffRoadGame
{
    public class SplineRoute : MonoBehaviour
    {
        [Header("Spline Waypoints")]
        public List<Transform> waypoints = new List<Transform>();
        public bool isLoop = false;

        public Vector3 GetPoint(float t)
        {
            if (waypoints == null || waypoints.Count < 2) return transform.position;

            int count = waypoints.Count;
            float total = isLoop ? count : (count - 1);
            float progress = Mathf.Clamp01(t) * total;
            int i = Mathf.FloorToInt(progress);
            float frac = progress - i;

            if (i >= count - 1 && !isLoop) return waypoints[count - 1].position;

            Vector3 p0 = waypoints[(i - 1 + count) % count].position;
            Vector3 p1 = waypoints[i % count].position;
            Vector3 p2 = waypoints[(i + 1) % count].position;
            Vector3 p3 = waypoints[(i + 2) % count].position;

            return CatmullRom(p0, p1, p2, p3, frac);
        }

        public Vector3 GetTangent(float t)
        {
            float delta = 0.005f;
            float t1 = Mathf.Clamp01(t - delta);
            float t2 = Mathf.Clamp01(t + delta);
            return (GetPoint(t2) - GetPoint(t1)).normalized;
        }

        private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            return 0.5f * (
                (2f * p1) +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * (t * t) +
                (-p0 + 3f * p1 - 3f * p2 + p3) * (t * t * t)
            );
        }

        private void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Count < 2) return;
            Gizmos.color = Color.cyan;
            int steps = 100;
            Vector3 prev = GetPoint(0f);
            for (int i = 1; i <= steps; i++)
            {
                Vector3 current = GetPoint((float)i / steps);
                Gizmos.DrawLine(prev, current);
                prev = current;
            }
        }
    }
}
