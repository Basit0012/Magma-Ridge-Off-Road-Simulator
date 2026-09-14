using UnityEngine;

namespace OffRoadGame
{
    public class CheckpointTrigger : MonoBehaviour
    {
        public int checkpointIndex = 0;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<OffRoadVehicleController>() != null ||
                other.CompareTag("Player") ||
                other.GetComponentInParent<Rigidbody>() != null)
            {
                if (CheckpointSystem.Instance != null)
                {
                    CheckpointSystem.Instance.ReachCheckpoint(checkpointIndex);
                }

                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowCheckpointNotification($"CHECKPOINT {checkpointIndex + 1} CLEARED!");
                }
            }
        }
    }
}
