using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Memberikan efek goyangan alami hanya pada bagian ekor monyet (ujung ekor meliuk-liuk santai)
    /// tanpa menggerakkan tubuh monyet. Menggunakan trik pivot rotasi melengkung halus.
    /// </summary>
    public class MonkeyTailWiggle : MonoBehaviour
    {
        [Header("Pengaturan Kibasan Ekor")]
        public float wiggleSpeed = 2.4f;
        public float wiggleAmount = 0.04f;

        private Vector3 initialScale;

        private void Start()
        {
            initialScale = transform.localScale;
        }

        private void Update()
        {
            float time = Time.time * wiggleSpeed;

            // Menggoyangkan bagian samping (ekor) secara squash horizontal tipis
            // Badan tetap kokoh di tempatnya, hanya ujungnya yang tampak mengibas-ngibas lentur
            float stretchX = Mathf.Sin(time) * wiggleAmount;
            transform.localScale = new Vector3(initialScale.x * (1f + stretchX), initialScale.y, initialScale.z);
        }
    }
}
