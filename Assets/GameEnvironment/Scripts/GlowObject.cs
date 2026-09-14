using UnityEngine;

namespace OffRoadGame
{
    public class GlowObject : MonoBehaviour
    {
        [Header("Glow Appearance")]
        [ColorUsage(true, true)]
        public Color emissionColor = new Color(1.0f, 0.4f, 0.05f) * 2.5f;
        public float minIntensity = 1.0f;
        public float maxIntensity = 3.5f;
        public float pulseSpeed = 2.0f;

        [Header("Optional Light Sync")]
        public Light targetLight;

        private Renderer targetRenderer;
        private MaterialPropertyBlock propBlock;
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            targetRenderer = GetComponent<Renderer>();
            propBlock = new MaterialPropertyBlock();
            if (targetLight == null) targetLight = GetComponentInChildren<Light>();
        }

        private void Update()
        {
            float sine = Mathf.Sin(Time.time * pulseSpeed) * 0.5f + 0.5f;
            float intensity = Mathf.Lerp(minIntensity, maxIntensity, sine);
            Color finalColor = emissionColor * intensity;

            if (targetRenderer != null)
            {
                targetRenderer.GetPropertyBlock(propBlock);
                propBlock.SetColor(EmissionColorId, finalColor);
                targetRenderer.SetPropertyBlock(propBlock);
            }

            if (targetLight != null)
            {
                targetLight.intensity = intensity * 1.5f;
                targetLight.color = emissionColor;
            }
        }
    }
}
