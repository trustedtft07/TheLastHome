using System.Collections;
using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Menampilkan pesan narasi pembuka otomatis saat Scene dimulai
    /// agar pemain memahami transisi cerita dan tidak kebingungan.
    /// </summary>
    public class SceneIntroMessage : MonoBehaviour
    {
        [Header("Pengaturan Pesan Pembuka Scene")]
        public float delaySeconds = 0.25f;
        public string introTitle = "🔥 Hutan Lestari Kini Rusak & Terbakar";

        [TextArea(4, 12)]
        public string introMessage =
            "Hutan yang awalnya hijau, lestari, dan rimbun tempat Prisbim serta satwa lain hidup dengan damai, kini berubah menjadi rusak dan penuh kobaran api...\n\n" +
            "Semua ini terjadi akibat ulah tangan manusia yang tidak bertanggung jawab—menebang pohon secara liar dan membakar lahan sembarangan.\n\n" +
            "Pohon-pohon tumbang, asap tebal menyelimuti udara, dan satwa kehilangan tempat tinggalnya.\n\n" +
            "💡 Petunjuk: Kamu bisa menekan batang/tunggul pohon yang tumbang maupun Prisbim untuk membaca penjelasan edukasi lebih lengkap, lalu tekan tombol panah untuk melanjutkan petualangan!";

        private IEnumerator Start()
        {
            // Tunggu sejenak agar EducationDialogUI selesai Awake()
            yield return new WaitForSeconds(delaySeconds);

            EducationDialogUI.ShowDialog(introTitle, introMessage);
        }
    }
}
