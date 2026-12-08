using System.Collections.Generic;
using UnityEngine;

namespace TheLastHome
{
    public class SoundEffectManager : MonoBehaviour
    {
        public static SoundEffectManager Instance { get; private set; }

        private const string PrefSfxVolumeKey = "TLH_SFX_Volume";
        private const string PrefSfxMutedKey = "TLH_SFX_Muted";
        private const float DefaultSfxVolume = 0.50f;
        private const float MaxSfxOutputGain = 1.05f;

        private const string ClipTap = "Audio/SFX/sfx_klik";
        private const string ClipNextStage = "Audio/SFX/sfx_next_stage";
        private const string ClipInfoPopup = "Audio/SFX/sfx_muncul_info";
        private const string ClipQuizCorrect = "Audio/SFX/sfx_klik_benar_quiz";
        private const string ClipQuizWrong = "Audio/SFX/sfx_klik_salah_quiz";
        private const string ClipQuizLowScore = "Audio/SFX/sfx_quiz_nilai_kecil";

        [Range(0f, 1f)] public float volume = DefaultSfxVolume;
        public bool isMuted = false;

        private readonly Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();
        private AudioSource tapSource;
        private AudioSource stingerSource;

        private float lastTapTime = -10f;
        private float lastInfoTime = -10f;
        private float lastNextStageTime = -10f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BootstrapAfterSceneLoad()
        {
            EnsureInstance();
        }

        public static SoundEffectManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            SoundEffectManager existing = FindObjectOfType<SoundEffectManager>();
            if (existing != null) return existing;

            GameObject go = new GameObject("SoundEffectManager");
            return go.AddComponent<SoundEffectManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                AudioSource extra = GetComponent<AudioSource>();
                if (extra != null) extra.Stop();
                Destroy(this);
                return;
            }

            Instance = this;
            if (transform.parent != null)
            {
                transform.SetParent(null, false);
            }
            DontDestroyOnLoad(gameObject);

            AudioListener.volume = 1f;
            AudioListener.pause = false;

            LoadPreferences();
            SetupSources();
            PreloadClips();
        }

        private void LoadPreferences()
        {
            volume = PlayerPrefs.HasKey(PrefSfxVolumeKey)
                ? Mathf.Clamp01(PlayerPrefs.GetFloat(PrefSfxVolumeKey, DefaultSfxVolume))
                : DefaultSfxVolume;
            isMuted = PlayerPrefs.GetInt(PrefSfxMutedKey, 0) == 1;
        }

        private void SavePreferences()
        {
            PlayerPrefs.SetFloat(PrefSfxVolumeKey, volume);
            PlayerPrefs.SetInt(PrefSfxMutedKey, isMuted ? 1 : 0);
        }

        private void SetupSources()
        {
            tapSource = GetComponent<AudioSource>();
            if (tapSource == null)
            {
                tapSource = gameObject.AddComponent<AudioSource>();
            }
            ConfigureOneShotSource(tapSource);

            stingerSource = gameObject.AddComponent<AudioSource>();
            ConfigureOneShotSource(stingerSource);
        }

        private static void ConfigureOneShotSource(AudioSource src)
        {
            src.playOnAwake = false;
            src.loop = false;
            src.spatialBlend = 0f;
            src.mute = false;
            src.volume = 1f;
            src.priority = 32;
        }

        private void PreloadClips()
        {
            LoadClip(ClipTap);
            LoadClip(ClipNextStage);
            LoadClip(ClipInfoPopup);
            LoadClip(ClipQuizCorrect);
            LoadClip(ClipQuizWrong);
            LoadClip(ClipQuizLowScore);
        }

        private AudioClip LoadClip(string resourcePath)
        {
            if (clipCache.TryGetValue(resourcePath, out AudioClip cached) && cached != null)
            {
                return cached;
            }
            AudioClip loaded = Resources.Load<AudioClip>(resourcePath);
            if (loaded != null)
            {
                clipCache[resourcePath] = loaded;
            }
            return loaded;
        }

        private float GetEffectiveScale()
        {
            if (isMuted) return 0f;
            return Mathf.Pow(Mathf.Clamp01(volume), 1.10f) * MaxSfxOutputGain;
        }

        private void PlayTapInternal(float clipGain)
        {
            float gain = clipGain * GetEffectiveScale();
            if (gain <= 0.001f || tapSource == null) return;

            if (Time.unscaledTime - lastTapTime < 0.05f) return;
            lastTapTime = Time.unscaledTime;

            AudioClip clip = LoadClip(ClipTap);
            if (clip == null) return;

            tapSource.pitch = Random.Range(0.97f, 1.03f);
            tapSource.PlayOneShot(clip, gain);
        }

        private void PlayStingerInternal(string resourcePath, float clipGain)
        {
            float gain = clipGain * GetEffectiveScale();
            if (gain <= 0.001f || stingerSource == null) return;

            AudioClip clip = LoadClip(resourcePath);
            if (clip == null) return;

            stingerSource.pitch = 1f;
            stingerSource.PlayOneShot(clip, gain);
        }

        public void SetVolume(float newVolume)
        {
            volume = Mathf.Clamp01(newVolume);
            if (volume > 0.001f && isMuted)
            {
                isMuted = false;
            }
            SavePreferences();
        }

        public void IncreaseVolume(float amount = 0.1f)
        {
            isMuted = false;
            SetVolume(volume + amount);
        }

        public void DecreaseVolume(float amount = 0.1f)
        {
            SetVolume(volume - amount);
        }

        public void ToggleMute()
        {
            isMuted = !isMuted;
            if (!isMuted && volume <= 0.01f)
            {
                volume = DefaultSfxVolume;
            }
            SavePreferences();
        }

        public static void PlayTapSound()
        {
            EnsureInstance().PlayTapInternal(0.84f);
        }

        public static void PlayNextStageSound()
        {
            SoundEffectManager mgr = EnsureInstance();
            if (Time.unscaledTime - mgr.lastNextStageTime < 0.15f) return;
            mgr.lastNextStageTime = Time.unscaledTime;
            mgr.PlayStingerInternal(ClipNextStage, 0.92f);
        }

        public static void PlayInfoPopupSound()
        {
            SoundEffectManager mgr = EnsureInstance();
            if (Time.unscaledTime - mgr.lastInfoTime < 0.12f) return;
            mgr.lastInfoTime = Time.unscaledTime;
            mgr.PlayStingerInternal(ClipInfoPopup, 0.88f);
        }

        public static void PlayQuizCorrectSound()
        {
            EnsureInstance().PlayStingerInternal(ClipQuizCorrect, 0.86f);
        }

        public static void PlayQuizWrongSound()
        {
            EnsureInstance().PlayStingerInternal(ClipQuizWrong, 0.84f);
        }

        public static void PlayQuizLowScoreSound()
        {
            EnsureInstance().PlayStingerInternal(ClipQuizLowScore, 0.90f);
        }

        public static void PlayQuizHighScoreSound()
        {
            PlayNextStageSound();
        }

        public static void PlayClueSound(int clueIndex = 1)
        {
            PlayInfoPopupSound();
        }

        public static void PlayAllCluesCompleteSound()
        {
            PlayNextStageSound();
        }
    }
}
