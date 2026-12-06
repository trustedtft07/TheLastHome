using UnityEngine;

namespace TheLastHome
{
    public class BGMManager : MonoBehaviour
    {
        public static BGMManager Instance { get; private set; }
        public static bool GlobalAudioDisabled => true;

        [Header("Audio Components")]
        public AudioSource bgmSource;
        public AudioClip bgmClip;

        [Header("Volume Settings")]
        [Range(0f, 1f)] public float volume = 0f;
        public bool isMuted = true;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            AudioListener.volume = 0f;
            isMuted = true;
            volume = 0f;

            if (bgmSource == null)
            {
                bgmSource = GetComponent<AudioSource>();
            }
            if (bgmSource != null)
            {
                bgmSource.playOnAwake = false;
                bgmSource.mute = true;
                bgmSource.volume = 0f;
                bgmSource.Stop();
            }
        }

        public void PlayBGM()
        {
            AudioListener.volume = 0f;
            if (bgmSource != null)
            {
                bgmSource.mute = true;
                bgmSource.volume = 0f;
                bgmSource.Stop();
            }
        }

        public void SetVolume(float newVolume)
        {
            volume = GlobalAudioDisabled ? 0f : Mathf.Clamp01(newVolume);
            if (bgmSource != null)
            {
                bgmSource.mute = true;
                bgmSource.volume = 0f;
            }
        }

        public void IncreaseVolume(float amount = 0.1f)
        {
            SetVolume(volume + amount);
        }

        public void DecreaseVolume(float amount = 0.1f)
        {
            SetVolume(volume - amount);
        }

        public void ToggleMute()
        {
            isMuted = true;
            SetVolume(0f);
        }
    }
}
