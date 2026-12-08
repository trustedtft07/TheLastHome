using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    public class SettingsUIView : MonoBehaviour
    {
        public GameObject rootOverlay;
        public Button closeButton;

        [Header("Kontrol Audio BGM")]
        public Button bgmMuteButton;
        public Text bgmMuteLabel;
        public Button bgmVolDownButton;
        public Button bgmVolUpButton;
        public Slider bgmVolumeSlider;
        public Text bgmVolumeValueText;

        [Header("Kontrol Audio SFX")]
        public Button sfxMuteButton;
        public Text sfxMuteLabel;
        public Button sfxVolDownButton;
        public Button sfxVolUpButton;
        public Slider sfxVolumeSlider;
        public Text sfxVolumeValueText;

        [Header("Sprite Tombol Mute")]
        public Sprite muteActiveSprite;
        public Sprite muteMutedSprite;

        [Header("Label Status Audio")]
        public string audioMutedLabel = "Mati";
        public string audioActiveLabel = "Aktif";
    }
}
