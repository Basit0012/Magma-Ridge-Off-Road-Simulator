using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OffRoadGame
{
    [RequireComponent(typeof(Rigidbody))]
    public class OffRoadVehicleController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        public WheelCollider frontLeftWheel;
        public WheelCollider frontRightWheel;
        public WheelCollider rearLeftWheel;
        public WheelCollider rearRightWheel;

        [Header("Wheel Visual Transforms")]
        public Transform frontLeftTransform;
        public Transform frontRightTransform;
        public Transform rearLeftTransform;
        public Transform rearRightTransform;

        [Header("Vehicle Settings")]
        public float motorTorque = 1800f;
        public float brakeTorque = 3800f;
        public float maxSteerAngle = 32f;
        public Vector3 centerOfMassOffset = new Vector3(0f, -0.45f, 0f);

        private Rigidbody rb;
        private float horizontalInput;
        private float verticalInput;
        private bool isHandbraking;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.centerOfMass += centerOfMassOffset;
        }

        private void Update()
        {
            horizontalInput = 0f;
            verticalInput = 0f;
            isHandbraking = false;

            #if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) horizontalInput -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) horizontalInput += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) verticalInput += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) verticalInput -= 1f;
                isHandbraking = kb.spaceKey.isPressed;

                if (kb.rKey.wasPressedThisFrame)
                {
                    ResetVehicle();
                }
            }
            #else
            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");
            isHandbraking = Input.GetKey(KeyCode.Space);

            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetVehicle();
            }
            #endif

            UpdateWheelVisuals(frontLeftWheel, frontLeftTransform);
            UpdateWheelVisuals(frontRightWheel, frontRightTransform);
            UpdateWheelVisuals(rearLeftWheel, rearLeftTransform);
            UpdateWheelVisuals(rearRightWheel, rearRightTransform);
        }

        private void FixedUpdate()
        {
            float currentSteer = horizontalInput * maxSteerAngle;
            if (frontLeftWheel != null) frontLeftWheel.steerAngle = currentSteer;
            if (frontRightWheel != null) frontRightWheel.steerAngle = currentSteer;

            float currentBrake = isHandbraking ? brakeTorque : 0f;
            float currentTorque = isHandbraking ? 0f : verticalInput * motorTorque;

            // 4WD power
            if (frontLeftWheel != null) { frontLeftWheel.motorTorque = currentTorque; frontLeftWheel.brakeTorque = currentBrake; }
            if (frontRightWheel != null) { frontRightWheel.motorTorque = currentTorque; frontRightWheel.brakeTorque = currentBrake; }
            if (rearLeftWheel != null) { rearLeftWheel.motorTorque = currentTorque; rearLeftWheel.brakeTorque = currentBrake; }
            if (rearRightWheel != null) { rearRightWheel.motorTorque = currentTorque; rearRightWheel.brakeTorque = currentBrake; }
        }

        private void UpdateWheelVisuals(WheelCollider col, Transform trans)
        {
            if (col == null || trans == null) return;
            Vector3 pos;
            Quaternion rot;
            col.GetWorldPose(out pos, out rot);
            trans.position = pos;
            trans.rotation = rot;
        }

        public void ResetVehicle()
        {
            transform.position += Vector3.up * 2f;
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            rb.position = transform.position;
            rb.rotation = transform.rotation;
            #if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.zero;
            #else
            rb.velocity = Vector3.zero;
            #endif
            rb.angularVelocity = Vector3.zero;
        }
    }
}
