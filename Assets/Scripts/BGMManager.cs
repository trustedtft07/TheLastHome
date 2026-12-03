using UnityEngine;

namespace TheLastHome
{
    public class BGMManager : MonoBehaviour
    {
        public static BGMManager Instance { get; private set; }

        [Header("Audio Components")]
        public AudioSource bgmSource;
        public AudioClip bgmClip;

        [Header("Volume Settings")]
        [Range(0f, 1f)] public float volume = 0.5f;
        public bool isMuted = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Pastikan di Scene ada AudioListener (di Camera atau di objek ini) agar telinga pendengar aktif
            if (FindObjectOfType<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }

            if (bgmSource == null)
            {
                bgmSource = GetComponent<AudioSource>();
                if (bgmSource == null)
                {
                    bgmSource = gameObject.AddComponent<AudioSource>();
                }
            }

            // Pastikan audio beroperasi sebagai 2D Audio (bukan 3D yang suaranya hilang berdasarkan posisi)
            bgmSource.spatialBlend = 0f; // 0 = 2D (terdengar jelas di seluruh layar)

            if (bgmClip != null && bgmSource.clip == null)
            {
                bgmSource.clip = bgmClip;
            }

            bgmSource.loop = true;
            bgmSource.volume = volume;

            PlayBGM();
        }

        private void Start()
        {
            // Pastikan AudioListener aktif di awal game
            AudioListener.pause = false;

            if (FindObjectOfType<AudioListener>() == null)
            {
                if (Camera.main != null && Camera.main.GetComponent<AudioListener>() == null)
                {
                    Camera.main.gameObject.AddComponent<AudioListener>();
                }
                else
                {
                    gameObject.AddComponent<AudioListener>();
                }
            }

            PlayBGM();
        }

        public void PlayBGM()
        {
            if (bgmSource != null && bgmSource.clip != null)
            {
                if (!bgmSource.isPlaying)
                {
                    bgmSource.Play();
                    Debug.Log($"[BGMManager] Memutar BGM: {bgmSource.clip.name}");
                }
            }
        }

        public void SetVolume(float newVolume)
        {
            volume = Mathf.Clamp01(newVolume);
            if (bgmSource != null)
            {
                bgmSource.volume = isMuted ? 0f : volume;
            }
        }

        public void IncreaseVolume(float amount = 0.1f)
        {
            if (isMuted) isMuted = false;
            SetVolume(volume + amount);
            Debug.Log($"[BGMManager] Volume naik: {Mathf.RoundToInt(volume * 100)}%");
        }

        public void DecreaseVolume(float amount = 0.1f)
        {
            SetVolume(volume - amount);
            Debug.Log($"[BGMManager] Volume turun: {Mathf.RoundToInt(volume * 100)}%");
        }

        public void ToggleMute()
        {
            isMuted = !isMuted;
            if (bgmSource != null)
            {
                bgmSource.volume = isMuted ? 0f : volume;
            }
            Debug.Log($"[BGMManager] Mute: {isMuted}");
        }
    }
}
