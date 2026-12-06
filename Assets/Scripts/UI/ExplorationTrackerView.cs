using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    public class ExplorationTrackerView : MonoBehaviour
    {
        public RectTransform canvasRect;
        public RectTransform panelRect;
        public Text titleText;
        public Text subtitleText;
        public RectTransform chipsContainer;
        public GameObject chipTemplate;
        public GameObject hintsContainer;
        public GameObject hintTagTemplate;

        [Header("Template Teks UI")]
        public string progressTitleFormat = "Baca Semua Info ({0} / {1})";
        public string completeTitleFormat = "Semua Info Terbaca ({0} / {1})";
        public string progressSubtitle = "Temukan dan ketuk objek di layar untuk membuka tombol Lanjutkan";
        public string completeSubtitle = "Semua teks selesai dibaca. Tekan Lanjutkan!";
        public string hintPrefix = "Ketuk: ";
    }
}
