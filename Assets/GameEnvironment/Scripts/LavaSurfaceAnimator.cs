using UnityEngine;

namespace OffRoadGame
{
    public class LavaSurfaceAnimator : MonoBehaviour
    {
        public Vector2 scrollSpeed = new Vector2(0.04f, 0.02f);
        [ColorUsage(true, true)]
        public Color baseEmissionColor = new Color(2.0f, 0.6f, 0.05f);
        public float pulseSpeed = 1.8f;
        public float pulseIntensity = 0.5f;

        private Renderer rend;
        private Material mat;
        private Vector2 currentOffset = Vector2.zero;
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

        private void Start()
        {
            rend = GetComponent<Renderer>();
            if (rend != null)
            {
                mat = rend.material;
            }
        }

        private void Update()
        {
            if (mat == null) return;

            currentOffset += scrollSpeed * Time.deltaTime;
            mat.SetTextureOffset(BaseMapId, currentOffset);

            float pulse = 1.0f + Mathf.Sin(Time.time * pulseSpeed) * pulseIntensity;
            mat.SetColor(EmissionColorId, baseEmissionColor * pulse);
        }
    }
}
