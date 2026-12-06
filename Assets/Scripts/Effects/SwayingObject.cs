using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    /// <summary>
    /// Memberikan efek goyangan alami letoy pada daun, sulur, jamur.
    /// Di Scene 3 (Kebakaran Hutan), pohon dan batang kayu di-disable sepenuhnya agar diam total.
    /// </summary>
    public class SwayingObject : MonoBehaviour
    {
        [Header("Pengaturan Goyangan (Sway)")]
        [Tooltip("Kecepatan goyangan")]
        public float speed = 1.8f;

        [Tooltip("Sudut kemiringan goyangan letoy (dalam derajat)")]
        public float swayAngle = 3.5f;

        [Tooltip("Goyangan posisi naik-turun / meliuk")]
        public float swayAmountPosition = 0.04f;

        private Vector3 initialPosition;
        private Quaternion initialRotation;
        private Vector3 initialScale;
        private float randomOffset;
        private bool isTreeOrBranch = false;
        private bool shouldStayStill = false;

        private void Start()
        {
            initialPosition = transform.localPosition;
            initialRotation = transform.localRotation;
            initialScale = transform.localScale;
            randomOffset = Random.Range(0f, 10f);

            string objName = gameObject.name.ToLower();
            string currentScene = SceneManager.GetActiveScene().name;

            // Di Scene 3 atau jika objek adalah pohon/batang/ranting/tunggul: buat DIAM TOTAL
            if (currentScene == "Scene 3" && (objName.Contains("pohon") || objName.Contains("ranting") || objName.Contains("tunggul") || objName.Contains("tree") || objName.Contains("batang")))
            {
                shouldStayStill = true;
                enabled = false; // Matikan script sepenuhnya agar tidak ada Update
                return;
            }

            // Khusus pohon dan ranting di scene lain
            if (objName.Contains("pohon") || objName.Contains("ranting") || objName.Contains("tree") || objName.Contains("batang"))
            {
                isTreeOrBranch = true;
                speed = 1.0f;
                swayAngle = 0.25f;
                swayAmountPosition = 0.008f;
            }
            else if (objName.Contains("sulur") || objName.Contains("akar"))
            {
                swayAngle = 2.0f;
                speed = 0.8f;
                swayAmountPosition = 0.015f;
            }
            else if (objName.Contains("daun"))
            {
                swayAngle = 3.0f;
                speed = 1.4f;
                swayAmountPosition = 0.025f;
            }
            else if (objName.Contains("jamur"))
            {
                swayAngle = 2.5f;
                speed = 1.4f;
                swayAmountPosition = 0.02f;
            }
        }

        private void Update()
        {
            if (shouldStayStill) return;

            float time = Time.time * speed + randomOffset;

            if (isTreeOrBranch)
            {
                // Efek bernapas slow alami
                float breath = Mathf.Sin(time) * 0.018f;
                transform.localScale = new Vector3(
                    initialScale.x * (1f + breath * 0.6f),
                    initialScale.y * (1f + breath),
                    initialScale.z
                );

                float breathY = Mathf.Sin(time) * swayAmountPosition;
                transform.localPosition = initialPosition + new Vector3(0, breathY, 0);

                float microTilt = Mathf.Cos(time * 0.5f) * swayAngle;
                transform.localRotation = initialRotation * Quaternion.Euler(0, 0, microTilt);
            }
            else
            {
                // Efek goyangan alami untuk daun/sulur
                float angle = Mathf.Sin(time) * swayAngle;
                transform.localRotation = initialRotation * Quaternion.Euler(0, 0, angle);

                float offsetX = Mathf.Cos(time * 0.7f) * swayAmountPosition;
                float offsetY = Mathf.Abs(Mathf.Sin(time)) * (swayAmountPosition * 0.4f);
                transform.localPosition = initialPosition + new Vector3(offsetX, offsetY, 0);
            }
        }
    }
}
