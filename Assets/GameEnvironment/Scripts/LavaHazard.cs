using UnityEngine;
using System;

namespace OffRoadGame
{
    public class LavaHazard : MonoBehaviour
    {
        [Header("Hazard Configuration")]
        public float damagePerSecond = 25f;
        public GameObject lavaContactVFXPrefab;
        public float warningCooldown = 1f;

        public static event Action<float> OnVehicleDamaged;
        public static event Action<bool> OnLavaZoneStatusChanged;

        private float nextVFXTime = 0f;
        private bool vehicleInside = false;

        private void OnTriggerEnter(Collider other)
        {
            if (IsVehicle(other))
            {
                vehicleInside = true;
                OnLavaZoneStatusChanged?.Invoke(true);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (IsVehicle(other))
            {
                OnVehicleDamaged?.Invoke(damagePerSecond * Time.deltaTime);

                if (Time.time >= nextVFXTime)
                {
                    nextVFXTime = Time.time + 0.35f;
                    SpawnLavaContactVFX(other.transform.position);
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsVehicle(other))
            {
                vehicleInside = false;
                OnLavaZoneStatusChanged?.Invoke(false);
            }
        }

        private bool IsVehicle(Collider col)
        {
            return col.GetComponentInParent<OffRoadVehicleController>() != null ||
                   col.CompareTag("Player") ||
                   col.GetComponentInParent<Rigidbody>() != null;
        }

        private void SpawnLavaContactVFX(Vector3 pos)
        {
            if (lavaContactVFXPrefab != null)
            {
                GameObject vfx = Instantiate(lavaContactVFXPrefab, pos + Vector3.up * 0.2f, Quaternion.identity);
                Destroy(vfx, 3f);
            }
        }
    }
}
