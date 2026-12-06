using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Memberikan efek animasi kobaran api hidup (flickering flame):
    /// - Mengubah skala kembang-kempis dan sedikit bergoyang ke kanan-kiri
    /// - Sedikit mengubah intensitas kecerahan warna api secara dinamis
    /// </summary>
    public class FireFlameFlicker : MonoBehaviour
    {
        [Tooltip("Kecepatan kobaran api")]
        public float flickerSpeed = 8.0f;

        [Tooltip("Intensitas perubahan ukuran kobaran")]
        public float scaleIntensity = 0.08f;

        [Tooltip("Intensitas goyangan nyala api")]
        public float swayIntensity = 3.0f;

        private Vector3 initialScale;
        private Quaternion initialRotation;
        private float randomOffset;
        private SpriteRenderer spriteRenderer;
        private Color initialColor;

        private void Start()
        {
            initialScale = transform.localScale;
            initialRotation = transform.localRotation;
            randomOffset = Random.Range(0f, 100f);

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                initialColor = spriteRenderer.color;
            }
        }

        private void Update()
        {
            float t = (Time.time + randomOffset) * flickerSpeed;

            // Variasi pernapasan kobaran api (sinus ganda)
            float scaleY = 1.0f + Mathf.Sin(t) * scaleIntensity + Mathf.Sin(t * 2.3f) * (scaleIntensity * 0.5f);
            float scaleX = 1.0f + Mathf.Cos(t * 1.4f) * (scaleIntensity * 0.6f);

            transform.localScale = new Vector3(initialScale.x * scaleX, initialScale.y * scaleY, initialScale.z);

            // Sedikit goyangan lidah api
            float rotZ = Mathf.Sin(t * 0.8f) * swayIntensity;
            transform.localRotation = initialRotation * Quaternion.Euler(0, 0, rotZ);

            // Sedikit kedipan cahaya api
            if (spriteRenderer != null)
            {
                float brightness = 1.0f + Mathf.Sin(t * 1.7f) * 0.06f;
                spriteRenderer.color = new Color(
                    Mathf.Clamp01(initialColor.r * brightness),
                    Mathf.Clamp01(initialColor.g * brightness),
                    Mathf.Clamp01(initialColor.b * brightness),
                    initialColor.a
                );
            }
        }
    }
}
