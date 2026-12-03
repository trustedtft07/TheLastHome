using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Gerakan berayun lembut untuk buah apel yang menggantung di dahan pohon
    /// </summary>
    public class HangingFruitSway : MonoBehaviour
    {
        [Tooltip("Kecepatan ayunan buah")]
        public float swaySpeed = 1.4f;

        [Tooltip("Sudut ayunan buah (derajat)")]
        public float swayAngle = 3.0f;

        private Quaternion initialRotation;
        private float randomOffset;

        private void Start()
        {
            initialRotation = transform.localRotation;
            randomOffset = Random.Range(0f, 10f);
        }

        private void Update()
        {
            float angle = Mathf.Sin((Time.time + randomOffset) * swaySpeed) * swayAngle;
            transform.localRotation = initialRotation * Quaternion.Euler(0, 0, angle);
        }
    }
}
