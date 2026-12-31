using UnityEngine;

namespace TechnologyEmpire.World
{
    public sealed class WorkerWalker : MonoBehaviour
    {
        public Vector3 PointA;
        public Vector3 PointB;
        public float Speed = 1.1f;

        private float t;
        private int direction = 1;

        private void Update()
        {
            t += direction * Speed * Time.deltaTime / Mathf.Max(0.1f, Vector3.Distance(PointA, PointB));
            if (t >= 1f)
            {
                t = 1f;
                direction = -1;
            }
            else if (t <= 0f)
            {
                t = 0f;
                direction = 1;
            }

            transform.position = Vector3.Lerp(PointA, PointB, t);
            Vector3 look = direction > 0 ? PointB - PointA : PointA - PointB;
            if (look.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 4f);
            }
        }
    }
}
