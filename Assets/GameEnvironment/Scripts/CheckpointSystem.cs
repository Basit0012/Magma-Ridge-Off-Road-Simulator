using System;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OffRoadGame
{
    public class CheckpointSystem : MonoBehaviour
    {
        private static CheckpointSystem _instance;
        public static CheckpointSystem Instance
        {
            get
            {
                if (_instance == null) _instance = FindObjectOfType<CheckpointSystem>();
                return _instance;
            }
        }

        [Header("Checkpoints")]
        public List<Transform> checkpoints = new List<Transform>();
        public int currentCheckpointIndex = 0;

        [Header("Target Vehicle")]
        public Transform vehicleTransform;
        public Rigidbody vehicleRigidbody;

        public event Action<int, int> OnCheckpointReached;

        private void Awake()
        {
            if (_instance == null) _instance = this;
            else if (_instance != this) Destroy(gameObject);
        }

        private void Update()
        {
            // Reset to last checkpoint on key R
            #if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                ResetToLastCheckpoint();
            }
            #else
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetToLastCheckpoint();
            }
            #endif
        }

        public void ReachCheckpoint(int index)
        {
            if (index > currentCheckpointIndex || (currentCheckpointIndex == checkpoints.Count - 1 && index == 0))
            {
                currentCheckpointIndex = index;
                OnCheckpointReached?.Invoke(currentCheckpointIndex + 1, checkpoints.Count);
            }
        }

        public void ResetToLastCheckpoint()
        {
            if (checkpoints == null || checkpoints.Count == 0 || vehicleTransform == null) return;

            Transform cp = checkpoints[Mathf.Clamp(currentCheckpointIndex, 0, checkpoints.Count - 1)];
            vehicleTransform.position = cp.position + Vector3.up * 1.5f;
            vehicleTransform.rotation = Quaternion.Euler(0f, cp.eulerAngles.y, 0f);

            if (vehicleRigidbody != null)
            {
                // Move the Rigidbody too, or interpolation puts the vehicle back where it was
                vehicleRigidbody.position = vehicleTransform.position;
                vehicleRigidbody.rotation = vehicleTransform.rotation;
                #if UNITY_6000_0_OR_NEWER
                vehicleRigidbody.linearVelocity = Vector3.zero;
                #else
                vehicleRigidbody.velocity = Vector3.zero;
                #endif
                vehicleRigidbody.angularVelocity = Vector3.zero;
            }
        }
    }
}
