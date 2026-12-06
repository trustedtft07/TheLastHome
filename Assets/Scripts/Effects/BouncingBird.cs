using UnityEngine;

namespace TheLastHome
{
    public class BouncingBird : MonoBehaviour
    {
        [Header("Gerakan Kanan - Kiri")]
        public float moveDistance = 0.8f;
        public float moveSpeed = 1.2f;

        [Header("Pantulan Naik - Turun (Bouncing)")]
        public float bounceHeight = 0.18f;
        public float bounceSpeed = 3.6f;

        [Header("Kemiringan Tubuh (Tilting)")]
        public float tiltAngle = 8f;

        private Vector3 startPosition;
        private bool initialized;

        private void Awake()
        {
            InitializePosition();
        }

        private void Start()
        {
            InitializePosition();
        }

        private void InitializePosition()
        {
            if (initialized) return;
            startPosition = transform.localPosition;
            initialized = true;
        }

        private void Update()
        {
            float sinX = Mathf.Sin(Time.time * moveSpeed);
            float currentX = startPosition.x + sinX * moveDistance;
            float bounceY = Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed)) * bounceHeight;

            transform.localPosition = new Vector3(currentX, startPosition.y + bounceY, startPosition.z);

            float tiltZ = -Mathf.Cos(Time.time * moveSpeed) * tiltAngle;
            transform.localRotation = Quaternion.Euler(0f, 0f, tiltZ);

            float velocityX = Mathf.Cos(Time.time * moveSpeed);
            if (Mathf.Abs(velocityX) > 0.05f)
            {
                Vector3 currentScale = transform.localScale;
                float sign = Mathf.Sign(velocityX);
                transform.localScale = new Vector3(Mathf.Abs(currentScale.x) * sign, currentScale.y, currentScale.z);
            }
        }
    }
}
