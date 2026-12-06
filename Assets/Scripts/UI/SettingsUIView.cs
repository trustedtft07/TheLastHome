using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    public class SettingsUIView : MonoBehaviour
    {
        public GameObject rootOverlay;
        public Button closeButton;
        public Button muteToggleButton;
        public Text muteButtonLabel;
        public Button volDownButton;
        public Button volUpButton;
        public Slider volumeSlider;
        public Text volumeValueText;

        [Header("Sprite Tombol Mute")]
        public Sprite muteActiveSprite;
        public Sprite muteMutedSprite;

        [Header("Label Status Audio")]
        public string audioDisabledLabel = "Nonaktif";
        public string audioMutedLabel = "Mati";
        public string audioActiveLabel = "Aktif";
    }
}
