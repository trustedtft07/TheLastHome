using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Gerakan burung memantul santai ke kanan dan ke kiri dengan kepakan dan pantulan halus
    /// </summary>
    public class BouncingBird : MonoBehaviour
    {
        [Header("Gerakan Kanan - Kiri")]
        [Tooltip("Jarak pantulan ke kiri dan kanan")]
        public float moveDistance = 0.8f;

        [Tooltip("Kecepatan meluncur bolak-balik")]
        public float moveSpeed = 1.2f;

        [Header("Pantulan Naik - Turun (Bouncing)")]
        [Tooltip("Tinggi pantulan")]
        public float bounceHeight = 0.18f;

        [Tooltip("Kecepatan pantulan (frekuensi membal)")]
        public float bounceSpeed = 3.6f;

        [Header("Kemiringan Tubuh (Tilting)")]
        [Tooltip("Kemiringan tubuh saat bergerak")]
        public float tiltAngle = 8f;

        private Vector3 startPosition;
        private Vector3 initialScale;

        private void Start()
        {
            startPosition = transform.localPosition;
            initialScale = transform.localScale;
        }

        private void Update()
        {
            // Bergerak sinusoidal bolak-balik kiri - kanan
            float sinX = Mathf.Sin(Time.time * moveSpeed);
            float currentX = startPosition.x + sinX * moveDistance;

            // Pantulan naik turun (menggunakan nilai absolut sin agar selalu membal ke atas/bouncing)
            float bounceY = Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed)) * bounceHeight;
            float currentY = startPosition.y + bounceY;

            transform.localPosition = new Vector3(currentX, currentY, startPosition.z);

            // Miringkan badan sedikit sesuai arah gerak
            float tiltZ = -Mathf.Cos(Time.time * moveSpeed) * tiltAngle;
            transform.localRotation = Quaternion.Euler(0, 0, tiltZ);

            // Menghadap ke arah pergerakan (flip horizontal secara halus)
            // Jika bergerak ke kanan arah X positif, jika ke kiri hadap kiri
            float velocityX = Mathf.Cos(Time.time * moveSpeed);
            if (Mathf.Abs(velocityX) > 0.05f)
            {
                float sign = Mathf.Sign(velocityX);
                // Pertahankan skala asli namun sesuaikan flip arah hadap
                transform.localScale = new Vector3(Mathf.Abs(initialScale.x) * sign, initialScale.y, initialScale.z);
            }
        }
    }
}
