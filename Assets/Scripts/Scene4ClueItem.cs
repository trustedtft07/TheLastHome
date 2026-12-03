using System.Collections;
using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Objek interaktif pencarian petunjuk di Scene 4 (Buah, Cabang Pohon, Jejak Kaki).
    /// Ketika diklik:
    /// - Memainkan suara penemuan petunjuk (SoundEffectManager).
    /// - Menampilkan efek partikel pop / bintang kecil dan memantul.
    /// - Menampilkan popup dialog penjelasan petunjuk.
    /// - Melaporkan ke Scene4ClueManager (setelah 3 petunjuk lengkap -> lanjut ke Scene 5 Reuni Induk).
    /// </summary>
    public class Scene4ClueItem : MonoBehaviour
    {
        public enum ClueType
        {
            Buah,
            CabangPohon,
            JejakKaki
        }

        public ClueType clueType = ClueType.Buah;
        public int clueIndex = 1;

        [Header("Teks Penjelasan Petunjuk")]
        public string clueTitle = "";
        [TextArea(3, 8)]
        public string clueDescription = "";

        private Vector3 initialScale;
        private bool isDiscovered = false;
        private bool isReacting = false;
        private float pulseOffset;

        private void Start()
        {
            initialScale = transform.localScale;
            pulseOffset = Random.Range(0f, 5f);

            if (GetComponent<Collider2D>() == null)
            {
                var col = gameObject.AddComponent<BoxCollider2D>();
                var sr = GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    col.size = sr.sprite.rect.size / sr.sprite.pixelsPerUnit;
                }
                else
                {
                    col.size = Vector2.one * 1.5f;
                }
            }

            SetDefaultClueText();
        }

        private void SetDefaultClueText()
        {
            if (!string.IsNullOrEmpty(clueDescription)) return;

            switch (clueType)
            {
                case ClueType.Buah:
                    clueIndex = 1;
                    clueTitle = "🍎 Petunjuk 1: Sisa Buah Hutan";
                    clueDescription = "Ada bekas gigitan buah segar di tanah! Ibu monyet pasti sempat lewat sini untuk mencari makan saat menyelamatkan diri. Arah gigitannya menuju ke bagian hutan yang lebih hijau!";
                    break;

                case ClueType.CabangPohon:
                    clueIndex = 2;
                    clueTitle = "🌿 Petunjuk 2: Ranting & Dahan Patah";
                    clueDescription = "Dahan dan ranting pohon ini patah dengan jejak bulu monyet yang tersangkut. Ibu monyet melompat melewati jalur pepohonan rindang ini untuk menghindari kepulan asap kebakaran!";
                    break;

                case ClueType.JejakKaki:
                    clueIndex = 3;
                    clueTitle = "🐾 Petunjuk 3: Jejak Kaki di Tanah";
                    clueDescription = "Lihat! Ada bekas jejak telapak tangan dan kaki monyet dewasa yang sangat jelas di atas tanah lembap ini. Jejaknya mengarah langsung ke tempat perlindungan di balik bukit hijau!";
                    break;
            }
        }

        private void Update()
        {
            // Efek denyut lembut petunjuk interaktif sampai pemain mengkliknya
            if (!isDiscovered && !isReacting)
            {
                float pulse = Mathf.Sin((Time.time + pulseOffset) * 2.5f) * 0.08f;
                transform.localScale = initialScale * (1f + pulse);
            }
        }

        private void OnMouseEnter()
        {
            if (!isReacting)
            {
                transform.localScale = initialScale * 1.15f;
            }
        }

        private void OnMouseExit()
        {
            if (!isReacting)
            {
                transform.localScale = initialScale;
            }
        }

        private void OnMouseDown()
        {
            if (isDiscovered) return;

            // 1. Mainkan Suara Efek Petunjuk Berdentang Khas Game
            SoundEffectManager.PlayClueSound(clueIndex);

            if (!isReacting)
            {
                StartCoroutine(ClickBounceAnimation());
            }

            isDiscovered = true;

            // Beri warna sedikit redup/keemasan sebagai tanda sudah ditemukan
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(sr.color.r * 0.7f, sr.color.g * 0.9f, sr.color.b * 0.7f, 0.85f);
            }

            // 2. Laporkan ke Scene4ClueManager
            if (Scene4ClueManager.Instance != null)
            {
                Scene4ClueManager.Instance.RegisterClue(clueType.ToString());
            }

            // 3. Tampilkan penjelasan popup hanya jika masih ada sisa petunjuk lain (bukan yang terakhir)
            if (Scene4ClueManager.Instance == null || Scene4ClueManager.Instance.TotalFound < 3)
            {
                EducationDialogUI.ShowDialog(clueTitle, clueDescription);
            }
        }

        private IEnumerator ClickBounceAnimation()
        {
            isReacting = true;
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                float mod = 1f + Mathf.Sin(t * Mathf.PI / 0.35f) * 0.25f;
                transform.localScale = initialScale * mod;
                yield return null;
            }
            transform.localScale = initialScale;
            isReacting = false;
        }
    }
}
