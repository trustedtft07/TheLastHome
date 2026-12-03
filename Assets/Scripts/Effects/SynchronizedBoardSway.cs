using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Mengatur ayunan lambat & lembut (slow motion) pada papan THE LAST HOME dan teksnya
    /// </summary>
    public class SynchronizedBoardSway : MonoBehaviour
    {
        [Header("Pengaturan Ayunan Slow")]
        [Tooltip("Kecepatan ayunan santai/slow")]
        public float swingSpeed = 0.8f;

        [Tooltip("Sudut kemiringan ayunan lembut (derajat)")]
        public float swingAngle = 3.5f;

        [Tooltip("Naik-turun halus saat mengayun")]
        public float bobAmount = 0.03f;

        private Vector3 initialPos;
        private Quaternion initialRot;

        private void Start()
        {
            initialPos = transform.localPosition;
            initialRot = transform.localRotation;
        }

        private void Update()
        {
            // Gerakan mengayun lambat dan santai ditiup angin sepoi-sepoi
            float time = Time.time * swingSpeed;

            // Ayunan rotasi miring kiri-kanan pelan
            float angle = Mathf.Sin(time) * swingAngle;
            transform.localRotation = initialRot * Quaternion.Euler(0, 0, angle);

            // Gerakan melengkung naik-turun halus
            float offsetY = Mathf.Abs(Mathf.Sin(time)) * bobAmount;
            float offsetX = Mathf.Sin(time) * (bobAmount * 0.5f);
            transform.localPosition = initialPos + new Vector3(offsetX, offsetY, 0);
        }
    }
}
