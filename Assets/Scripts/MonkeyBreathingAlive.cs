using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Animasi gerakan bernapas dan ekor mengibas lembut untuk anak monyet Prisbim
    /// Membuat karakter tampak hidup dan lucu tanpa mengubah posisi aslinya
    /// </summary>
    public class MonkeyBreathingAlive : MonoBehaviour
    {
        [Header("Gerakan Bernapas (Breathing)")]
        [Tooltip("Kecepatan bernapas slow")]
        public float breathSpeed = 1.1f;

        [Tooltip("Intensitas kembang-kempis dada/tubuh")]
        public float breathAmount = 0.025f;

        [Header("Goyangan Santai Tubuh")]
        [Tooltip("Kemiringan badan (0 = tegak murni tanpa miring kanan-kiri)")]
        public float tiltAngle = 0f;

        [Header("Gerak Pelan Kiri-Kanan")]
        [Tooltip("Jarak gerak pelan kiri-kanan (0 = diam di tempat)")]
        public float moveXAmount = 0f;

        [Tooltip("Kecepatan gerak kiri-kanan")]
        public float moveXSpeed = 0.7f;

        private Vector3 initialPosition;
        private Vector3 initialScale;
        private Quaternion initialRotation;
        private float timeOffset;

        private void Start()
        {
            initialPosition = transform.localPosition;
            initialScale = transform.localScale;
            initialRotation = transform.localRotation;
            timeOffset = Random.Range(0f, 5f);
        }

        private void Update()
        {
            float t = (Time.time + timeOffset) * breathSpeed;

            // Kembang kempis dada dan perut sangat halus & pelan
            float scaleY = 1f + Mathf.Sin(t) * breathAmount;
            float scaleX = 1f - Mathf.Sin(t) * (breathAmount * 0.3f);
            transform.localScale = new Vector3(initialScale.x * scaleX, initialScale.y * scaleY, initialScale.z);

            // Jika tiltAngle 0, monyet tetap tegak tenang tanpa goyang kanan-kiri
            if (tiltAngle > 0.01f)
            {
                float tilt = Mathf.Sin(t * 0.8f) * tiltAngle;
                transform.localRotation = initialRotation * Quaternion.Euler(0, 0, tilt);
            }
            else
            {
                transform.localRotation = initialRotation;
            }

            if (moveXAmount > 0.001f)
            {
                float offsetX = Mathf.Sin((Time.time + timeOffset) * moveXSpeed) * moveXAmount;
                transform.localPosition = new Vector3(initialPosition.x + offsetX, initialPosition.y, initialPosition.z);
            }
        }
    }
}
