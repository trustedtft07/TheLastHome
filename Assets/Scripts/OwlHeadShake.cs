using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Gerakan burung menggeleng-gelengkan kepala dengan santai dan lucu
    /// </summary>
    public class OwlHeadShake : MonoBehaviour
    {
        [Header("Pengaturan Geleng-geleng Kepala")]
        [Tooltip("Kecepatan menggeleng")]
        public float shakeSpeed = 2.4f;

        [Tooltip("Sudut geleng kepala (derajat)")]
        public float maxShakeAngle = 8.0f;

        [Tooltip("Waktu jeda antar gelengan")]
        public float pauseDuration = 1.2f;

        private Quaternion initialRotation;
        private float timer = 0f;

        private void Start()
        {
            initialRotation = transform.localRotation;
            timer = Random.Range(0f, 2f);
        }

        private void Update()
        {
            timer += Time.deltaTime * shakeSpeed;
            float cycle = timer % (Mathf.PI * 2f + pauseDuration);

            float currentAngle = 0f;
            if (cycle < Mathf.PI * 2f)
            {
                // Menggeleng kiri-kanan secara halus menggunakan sinus
                currentAngle = Mathf.Sin(cycle * 2f) * maxShakeAngle;
            }

            transform.localRotation = initialRotation * Quaternion.Euler(0, 0, currentAngle);
        }
    }
}
