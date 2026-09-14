using UnityEngine;

namespace OffRoadGame
{
    [RequireComponent(typeof(AudioSource))]
    public class EngineAudioController : MonoBehaviour
    {
        public Rigidbody vehicleRigidbody;
        public float minPitch = 0.75f;
        public float maxPitch = 2.2f;
        public float maxSpeedForPitch = 80f; // km/h

        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (vehicleRigidbody == null)
            {
                vehicleRigidbody = GetComponentInParent<Rigidbody>();
            }

            audioSource.loop = true;
            audioSource.playOnAwake = true;
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }

        private void Update()
        {
            if (vehicleRigidbody == null || audioSource == null) return;

            #if UNITY_6000_0_OR_NEWER
            float speedKmh = vehicleRigidbody.linearVelocity.magnitude * 3.6f;
            #else
            float speedKmh = vehicleRigidbody.velocity.magnitude * 3.6f;
            #endif

            float targetPitch = Mathf.Lerp(minPitch, maxPitch, speedKmh / maxSpeedForPitch);
            audioSource.pitch = Mathf.Lerp(audioSource.pitch, targetPitch, Time.deltaTime * 5f);
        }
    }
}
