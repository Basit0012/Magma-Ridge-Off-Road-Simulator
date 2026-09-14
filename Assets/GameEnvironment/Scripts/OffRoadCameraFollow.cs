using UnityEngine;

namespace OffRoadGame
{
    public class OffRoadCameraFollow : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;

        [Header("Follow Settings")]
        public Vector3 offset = new Vector3(0f, 3.2f, -6.5f);
        public float followSpeed = 10f;
        public float rotationSpeed = 6f;
        public float lookAheadDistance = 2f;

        private void LateUpdate()
        {
            if (target == null) return;

            // Target position behind vehicle based on vehicle's rotation
            Vector3 desiredPosition = target.TransformPoint(offset);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

            // Look slightly ahead of target
            Vector3 lookTarget = target.position + target.forward * lookAheadDistance + Vector3.up * 1.2f;
            Vector3 direction = (lookTarget - transform.position).normalized;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }
}
