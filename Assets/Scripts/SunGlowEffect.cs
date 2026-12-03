using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Efek pulsating / denyut sinar hangat matahari di latar belakang
    /// </summary>
    public class SunGlowEffect : MonoBehaviour
    {
        [Tooltip("Kecepatan denyut cahaya")]
        public float glowSpeed = 1.2f;

        [Tooltip("Skala membesar-mengecil")]
        public float pulseAmount = 0.03f;

        private Vector3 initialScale;

        private void Start()
        {
            initialScale = transform.localScale;
        }

        private void Update()
        {
            float pulse = 1f + Mathf.Sin(Time.time * glowSpeed) * pulseAmount;
            transform.localScale = initialScale * pulse;
        }
    }
}
