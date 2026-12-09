using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    public class BGMManager : MonoBehaviour
    {
        public static BGMManager Instance { get; private set; }
        public static bool GlobalAudioDisabled => false;

        private const string PrefBgmVolumeKey = "TLH_BGM_Volume";
        private const string PrefBgmMutedKey = "TLH_BGM_Muted";
        private const float DefaultBgmVolume = 0.50f;
        private const float MaxBgmOutputGain = 0.88f;
        private const float MaxAmbienceOutputGain = 0.76f;
        private const float CrossfadeDuration = 0.90f;

        private const string ClipMainGame = "Audio/BGM/bgm_utama_game";
        private const string ClipFireReunion = "Audio/BGM/bgm_kebakaran_reunion";
        private const string ClipPabloAdventure = "Audio/BGM/bgm_petualangan_pablo";
        private const string ClipForestAmbience = "Audio/BGM/ambience_hutan";

        private struct SceneAudioProfile
        {
            public string bgmResourcePath;
            public float ambienceWeight;

            public SceneAudioProfile(string bgmPath, float ambience)
            {
                bgmResourcePath = bgmPath;
                ambienceWeight = ambience;
            }
        }

        private static readonly Dictionary<string, SceneAudioProfile> SceneProfiles =
            new Dictionary<string, SceneAudioProfile>
            {
                { "Level 1",  new SceneAudioProfile(ClipMainGame, 1.00f) },
                { "Scene 2",  new SceneAudioProfile(ClipMainGame, 1.00f) },
                { "Scene 3",  new SceneAudioProfile(ClipFireReunion, 0.00f) },
                { "Scene 4",  new SceneAudioProfile(ClipFireReunion, 0.00f) },
                { "Scene 5",  new SceneAudioProfile(ClipFireReunion, 0.72f) },
                { "Scene 6",  new SceneAudioProfile(ClipPabloAdventure, 0.80f) },
                { "Scene 7",  new SceneAudioProfile(ClipPabloAdventure, 0.65f) },
                { "Scene 8",  new SceneAudioProfile(ClipPabloAdventure, 0.80f) },
                { "Scene 9",  new SceneAudioProfile(ClipMainGame, 0.62f) },
                { "Scene 10", new SceneAudioProfile(ClipMainGame, 0.62f) },
                { "Scene 11", new SceneAudioProfile(ClipMainGame, 0.62f) },
                { "Scene 12", new SceneAudioProfile(ClipMainGame, 0.00f) },
                { "Scene 13", new SceneAudioProfile(ClipMainGame, 0.62f) },
                { "Scene 14", new SceneAudioProfile(ClipMainGame, 0.62f) }
            };

        [Header("Audio Components")]
        public AudioSource bgmSource;
        public AudioClip bgmClip;

        [Header("Volume Settings")]
        [Range(0f, 1f)] public float volume = DefaultBgmVolume;
        public bool isMuted = false;

        private readonly Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();
        private AudioSource deckA;
        private AudioSource deckB;
        private AudioSource ambienceSource;
        private bool deckAIsPrimary = true;
        private string activeBgmPath = "";
        private float crossfadeProgress = 1f;

        private float targetAmbienceWeight = 0f;
        private float currentAmbienceWeight = 0f;
        private float videoDuckMultiplier = 1f;
        private float modalDuckMultiplier = 1f;
        private bool isVideoPlaying = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BootstrapAfterSceneLoad()
        {
            EnsureInstance();
        }

        public static BGMManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            BGMManager existing = FindObjectOfType<BGMManager>();
            if (existing != null) return existing;

            GameObject go = new GameObject("BGMManager");
            return go.AddComponent<BGMManager>();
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
            SetupAudioSources();

            Scene active = SceneManager.GetActiveScene();
            ApplySceneAudio(active.name, immediate: true);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (Instance != this) return;
            isVideoPlaying = false;
            ApplySceneAudio(scene.name, immediate: false);
        }

        private void Update()
        {
            if (Instance != this) return;

            float dt = Time.unscaledDeltaTime;

            if (crossfadeProgress < 1f)
            {
                crossfadeProgress = Mathf.Min(1f, crossfadeProgress + dt / CrossfadeDuration);
                if (crossfadeProgress >= 1f)
                {
                    AudioSource outgoing = deckAIsPrimary ? deckB : deckA;
                    if (outgoing != null && outgoing.isPlaying)
                    {
                        outgoing.Stop();
                    }
                }
            }

            currentAmbienceWeight = Mathf.MoveTowards(currentAmbienceWeight, targetAmbienceWeight, dt * 1.25f);
            if (currentAmbienceWeight <= 0.001f && ambienceSource != null && ambienceSource.isPlaying)
            {
                ambienceSource.Pause();
            }

            float targetVideoDuck = isVideoPlaying ? 0f : 1f;
            videoDuckMultiplier = Mathf.MoveTowards(videoDuckMultiplier, targetVideoDuck, dt * (isVideoPlaying ? 3.5f : 2.2f));

            float targetModalDuck = EducationDialogUI.IsDialogOpen ? 0.82f : 1f;
            modalDuckMultiplier = Mathf.MoveTowards(modalDuckMultiplier, targetModalDuck, dt * 3.0f);

            TryUnlockWebAudioOnGesture();
            ApplyMixVolumes();
        }

        private void LoadPreferences()
        {
            volume = PlayerPrefs.HasKey(PrefBgmVolumeKey)
                ? Mathf.Clamp01(PlayerPrefs.GetFloat(PrefBgmVolumeKey, DefaultBgmVolume))
                : DefaultBgmVolume;
            isMuted = PlayerPrefs.GetInt(PrefBgmMutedKey, 0) == 1;
        }

        private void SavePreferences()
        {
            PlayerPrefs.SetFloat(PrefBgmVolumeKey, volume);
            PlayerPrefs.SetInt(PrefBgmMutedKey, isMuted ? 1 : 0);
        }

        private void SetupAudioSources()
        {
            deckA = bgmSource != null ? bgmSource : GetComponent<AudioSource>();
            if (deckA == null)
            {
                deckA = gameObject.AddComponent<AudioSource>();
            }
            bgmSource = deckA;
            ConfigureLoopSource(deckA);

            deckB = gameObject.AddComponent<AudioSource>();
            ConfigureLoopSource(deckB);

            ambienceSource = gameObject.AddComponent<AudioSource>();
            ConfigureLoopSource(ambienceSource);
            ambienceSource.clip = LoadClip(ClipForestAmbience);
        }

        private static void ConfigureLoopSource(AudioSource src)
        {
            src.playOnAwake = false;
            src.loop = true;
            src.spatialBlend = 0f;
            src.mute = false;
            src.volume = 0f;
            src.priority = 64;
        }

        private AudioClip LoadClip(string resourcePath)
        {
            if (string.IsNullOrEmpty(resourcePath)) return null;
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

        private void ApplySceneAudio(string sceneName, bool immediate)
        {
            SceneAudioProfile profile = SceneProfiles.TryGetValue(sceneName, out SceneAudioProfile mapped)
                ? mapped
                : new SceneAudioProfile(ClipMainGame, 0.70f);

            targetAmbienceWeight = profile.ambienceWeight;
            if (immediate)
            {
                currentAmbienceWeight = targetAmbienceWeight;
            }

            if (targetAmbienceWeight > 0.001f && ambienceSource != null && ambienceSource.clip != null && !ambienceSource.isPlaying)
            {
                ambienceSource.Play();
            }

            if (profile.bgmResourcePath != activeBgmPath)
            {
                AudioClip nextClip = LoadClip(profile.bgmResourcePath);
                if (nextClip == null && bgmClip != null)
                {
                    nextClip = bgmClip;
                }

                if (nextClip != null)
                {
                    SwitchBgmClip(profile.bgmResourcePath, nextClip, immediate);
                }
            }
            else
            {
                AudioSource primary = deckAIsPrimary ? deckA : deckB;
                if (primary != null && primary.clip != null && !primary.isPlaying)
                {
                    primary.Play();
                }
            }

            ApplyMixVolumes();
        }

        private void SwitchBgmClip(string path, AudioClip clip, bool immediate)
        {
            activeBgmPath = path;

            AudioSource currentPrimary = deckAIsPrimary ? deckA : deckB;
            if (immediate || currentPrimary == null || !currentPrimary.isPlaying || currentPrimary.clip == null)
            {
                AudioSource target = currentPrimary ?? deckA;
                AudioSource other = target == deckA ? deckB : deckA;
                if (other != null && other.isPlaying) other.Stop();

                target.clip = clip;
                target.volume = 0f;
                target.Play();
                deckAIsPrimary = (target == deckA);
                crossfadeProgress = 1f;
                return;
            }

            deckAIsPrimary = !deckAIsPrimary;
            AudioSource incoming = deckAIsPrimary ? deckA : deckB;
            incoming.clip = clip;
            incoming.volume = 0f;
            incoming.Play();
            crossfadeProgress = 0f;
        }

        private void TryUnlockWebAudioOnGesture()
        {
            if (isMuted || volume <= 0.001f || isVideoPlaying) return;
            if (!Input.GetMouseButtonDown(0) && Input.touchCount == 0 && !Input.anyKeyDown) return;

            AudioSource primary = deckAIsPrimary ? deckA : deckB;
            if (primary != null && primary.clip != null && !primary.isPlaying)
            {
                primary.Play();
            }
            if (targetAmbienceWeight > 0.001f && ambienceSource != null && ambienceSource.clip != null && !ambienceSource.isPlaying)
            {
                ambienceSource.Play();
            }
        }

        private void ApplyMixVolumes()
        {
            float userGain = isMuted ? 0f : Mathf.Pow(Mathf.Clamp01(volume), 1.25f);
            float sharedDuck = videoDuckMultiplier * modalDuckMultiplier;

            float primaryFade = crossfadeProgress < 1f ? Mathf.Sin(crossfadeProgress * Mathf.PI * 0.5f) : 1f;
            float secondaryFade = crossfadeProgress < 1f ? Mathf.Cos(crossfadeProgress * Mathf.PI * 0.5f) : 0f;

            float musicBase = userGain * MaxBgmOutputGain * sharedDuck;
            AudioSource primary = deckAIsPrimary ? deckA : deckB;
            AudioSource secondary = deckAIsPrimary ? deckB : deckA;

            if (primary != null)
            {
                primary.mute = isMuted;
                primary.volume = musicBase * primaryFade;
            }
            if (secondary != null)
            {
                secondary.mute = isMuted;
                secondary.volume = musicBase * secondaryFade;
            }
            if (ambienceSource != null)
            {
                ambienceSource.mute = isMuted;
                ambienceSource.volume = userGain * MaxAmbienceOutputGain * currentAmbienceWeight * sharedDuck;
            }
        }

        public static void SetVideoPlaying(bool playing)
        {
            EnsureInstance();
            if (Instance != null)
            {
                Instance.isVideoPlaying = playing;
            }
        }

        public void PlayBGM()
        {
            AudioSource primary = deckAIsPrimary ? deckA : deckB;
            if (primary != null && primary.clip != null && !primary.isPlaying)
            {
                primary.Play();
            }
            if (targetAmbienceWeight > 0.001f && ambienceSource != null && ambienceSource.clip != null && !ambienceSource.isPlaying)
            {
                ambienceSource.Play();
            }
            ApplyMixVolumes();
        }

        public void SetVolume(float newVolume)
        {
            volume = Mathf.Clamp01(newVolume);
            if (volume > 0.001f && isMuted)
            {
                isMuted = false;
            }
            SavePreferences();
            PlayBGM();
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
                volume = DefaultBgmVolume;
            }
            SavePreferences();
            ApplyMixVolumes();
        }
    }
}
