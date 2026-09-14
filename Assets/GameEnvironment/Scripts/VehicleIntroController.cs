using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OffRoadGame
{
    public class VehicleIntroController : MonoBehaviour
    {
        [Header("Spline References")]
        public SplineRoute introSpline;
        public float introDuration = 8f;
        public AnimationCurve speedCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Components to Enable After Intro")]
        public OffRoadVehicleController playerVehicleController;
        public Rigidbody vehicleRigidbody;

        [Header("Status")]
        public bool isIntroPlaying = true;
        public float introProgress = 0f;

        public event Action OnIntroCompleted;

        private void Start()
        {
            if (introSpline != null && isIntroPlaying)
            {
                if (playerVehicleController != null)
                {
                    playerVehicleController.enabled = false;
                }
                if (vehicleRigidbody != null)
                {
                    vehicleRigidbody.isKinematic = true;
                }
            }
            else
            {
                EndIntro();
            }
        }

        private void Update()
        {
            if (!isIntroPlaying) return;

            // Allow skipping with Escape, Return, or Space
            #if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
                {
                    introProgress = 1f;
                }
            }
            #else
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                introProgress = 1f;
            }
            #endif

            introProgress += Time.deltaTime / Mathf.Max(introDuration, 1f);
            float evaluatedT = speedCurve.Evaluate(Mathf.Clamp01(introProgress));

            if (introSpline != null)
            {
                Vector3 splinePos = introSpline.GetPoint(evaluatedT);
                Vector3 splineDir = introSpline.GetTangent(evaluatedT);

                // Sample terrain normal and height to align vehicle realistically
                RaycastHit hit;
                Vector3 surfaceNormal = Vector3.up;
                if (Physics.Raycast(splinePos + Vector3.up * 5f, Vector3.down, out hit, 15f))
                {
                    splinePos.y = hit.point.y + 0.35f;
                    surfaceNormal = hit.normal;
                }

                transform.position = Vector3.Lerp(transform.position, splinePos, Time.deltaTime * 12f);

                if (splineDir.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(splineDir, surfaceNormal);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 8f);
                }
            }

            if (introProgress >= 1f)
            {
                EndIntro();
            }
        }

        public void EndIntro()
        {
            isIntroPlaying = false;
            if (vehicleRigidbody != null)
            {
                vehicleRigidbody.isKinematic = false;
                // Preserve forward momentum on handover
                #if UNITY_6000_0_OR_NEWER
                vehicleRigidbody.linearVelocity = transform.forward * 8f;
                #else
                vehicleRigidbody.velocity = transform.forward * 8f;
                #endif
            }
            if (playerVehicleController != null)
            {
                playerVehicleController.enabled = true;
            }

            if (UIManager.Instance != null)
            {
                UIManager.Instance.HideIntroOverlay();
            }

            OnIntroCompleted?.Invoke();
        }
    }
}
