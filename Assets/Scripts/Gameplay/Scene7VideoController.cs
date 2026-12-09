using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

namespace TheLastHome
{
    public class Scene7VideoController : MonoBehaviour
    {
        [Header("Sumber Video Edukasi")]
        public VideoClip videoClip;
        public string streamingVideoFileName = "edukasi_hutan.mp4";

        [Header("Referensi UI Scene")]
        public RectTransform videoCanvasRect;
        public RawImage videoScreenImage;
        public Slider videoSeekSlider;
        public Text playPauseLabel;
        public Text speedBadgeText;
        public Text statusInfoText;
        public Button btnRewind10;
        public Button btnPlayPause;
        public Button btnForward10;
        public Button btnSpeedCycle;
        public Button btnReplay;

        [Header("Label Status UI")]
        public string labelPlay = "Putar";
        public string labelPause = "Jeda";
        public string statePlaying = "Diputar";
        public string statePaused = "Dijeda";
        public string stateLoading = "Memuat...";
        public string stateScrubbing = "Geser";
        public string stateError = "Video gagal dimuat";

        [Header("Tombol Lanjutkan")]
        public GameObject nextButtonObject;

        private readonly float[] speedSteps = new float[] { 0.5f, 0.75f, 1.0f, 1.25f, 1.5f, 2.0f };
        private int speedIndex = 2;

        private VideoPlayer videoPlayer;
        private AudioSource videoAudioSource;
        private RenderTexture renderTexture;
        private SpriteRenderer polaroidRenderer;
        private RectTransform videoScreenRect;

        private Vector3 nextButtonBaseScale = Vector3.one;
        private bool isPrepared = false;
        private bool nextButtonShown = false;
        private bool isScrubbing = false;
        private bool updatingSliderFromCode = false;
        private int lastScreenWidth = -1;
        private int lastScreenHeight = -1;

        private void Start()
        {
            StorybookUI.EnsureEventSystem();

            if (nextButtonObject == null) nextButtonObject = GameObject.Find("tombol lanjutkan");
            if (nextButtonObject != null)
            {
                nextButtonBaseScale = nextButtonObject.transform.localScale;
                nextButtonObject.SetActive(false);
            }

            GameObject polaroidGo = GameObject.Find("THE LAST HOME (23)");
            polaroidRenderer = polaroidGo != null ? polaroidGo.GetComponent<SpriteRenderer>() : null;

            SetupVideoPlayer();
            WireSceneUI();
            SyncVideoScreenToPolaroid();

            videoPlayer.Prepare();
        }

        private void SetupVideoPlayer()
        {
            renderTexture = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32);
            renderTexture.Create();

            videoPlayer = gameObject.AddComponent<VideoPlayer>();
            videoPlayer.playOnAwake = false;
            videoPlayer.waitForFirstFrame = true;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = renderTexture;
            videoPlayer.isLooping = false;

#if UNITY_WEBGL && !UNITY_EDITOR
            videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;
#else
            videoAudioSource = gameObject.AddComponent<AudioSource>();
            videoAudioSource.spatialBlend = 0f;
            videoAudioSource.playOnAwake = false;
            videoAudioSource.mute = false;
            videoAudioSource.volume = 0.8f;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            videoPlayer.SetTargetAudioSource(0, videoAudioSource);
#endif

            if (videoClip != null)
            {
                videoPlayer.source = VideoSource.VideoClip;
                videoPlayer.clip = videoClip;
            }
            else if (!string.IsNullOrEmpty(streamingVideoFileName))
            {
                string basePath = Application.streamingAssetsPath.TrimEnd('/', '\\');
                videoPlayer.source = VideoSource.Url;
                videoPlayer.url = $"{basePath}/{streamingVideoFileName}";
            }

            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.loopPointReached += OnVideoFinished;
            videoPlayer.errorReceived += OnVideoError;
        }

        private void WireSceneUI()
        {
            if (videoScreenImage != null)
            {
                videoScreenRect = videoScreenImage.rectTransform;
                videoScreenImage.texture = renderTexture;
                videoScreenImage.color = Color.white;

                Button screenBtn = videoScreenImage.GetComponent<Button>();
                if (screenBtn != null)
                {
                    screenBtn.onClick.RemoveAllListeners();
                    screenBtn.onClick.AddListener(TogglePlayPause);
                }
            }

            BindButton(btnRewind10, Rewind10Seconds);
            BindButton(btnPlayPause, TogglePlayPause);
            BindButton(btnForward10, Forward10Seconds);
            BindButton(btnSpeedCycle, CycleSpeed);
            BindButton(btnReplay, ReplayVideo);

            if (videoSeekSlider != null)
            {
                videoSeekSlider.onValueChanged.RemoveAllListeners();
                videoSeekSlider.onValueChanged.AddListener(val =>
                {
                    if (updatingSliderFromCode) return;
                    if (!isScrubbing) SeekToNormalized(val);
                    else UpdateStatusUI();
                });

                SeekSliderDragBridge bridge = videoSeekSlider.GetComponent<SeekSliderDragBridge>();
                if (bridge == null) bridge = videoSeekSlider.gameObject.AddComponent<SeekSliderDragBridge>();
                bridge.onBeginScrub = () =>
                {
                    isScrubbing = true;
                    UpdateStatusUI();
                };
                bridge.onEndScrub = () =>
                {
                    if (!isScrubbing) return;
                    isScrubbing = false;
                    SeekToNormalized(videoSeekSlider.value);
                };
            }
        }

        private static void BindButton(Button btn, Action handler)
        {
            if (btn == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => handler());
        }

        private void OnVideoError(VideoPlayer vp, string message)
        {
            Debug.LogWarning($"[Scene7VideoController] Video error: {message}");
            if (statusInfoText != null) statusInfoText.text = stateError;
        }

        private void OnVideoPrepared(VideoPlayer vp)
        {
            isPrepared = true;
            vp.playbackSpeed = speedSteps[speedIndex];
            vp.Pause();
            UpdateStatusUI();
        }

        private void OnVideoFinished(VideoPlayer vp)
        {
            if (playPauseLabel != null) playPauseLabel.text = labelPlay;
            UpdateStatusUI();
            UnlockNextButton();
        }

        private void Update()
        {
            if (videoScreenRect != null && (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight))
            {
                SyncVideoScreenToPolaroid();
            }

            if (videoPlayer == null) return;

            SyncVideoAudioState();

            if (!videoPlayer.isPlaying && !isScrubbing && !nextButtonShown && isPrepared &&
                videoPlayer.length > 0.5d && videoPlayer.time >= videoPlayer.length - 0.35d)
            {
                UnlockNextButton();
            }

            UpdateStatusUI();
        }

        private void OnDestroy()
        {
            BGMManager.SetVideoPlaying(false);
            if (renderTexture != null) renderTexture.Release();
        }

        private void SyncVideoAudioState()
        {
            if (videoPlayer == null) return;

            BGMManager bgm = BGMManager.Instance;
            SoundEffectManager sfx = SoundEffectManager.Instance;

            bool bgmMuted = bgm != null && bgm.isMuted;
            bool sfxMuted = sfx != null && sfx.isMuted;
            bool muteVideo = bgmMuted && sfxMuted;

            float refVol = !sfxMuted
                ? (sfx != null ? sfx.volume : 0.5f)
                : (bgm != null ? bgm.volume : 0.5f);
            float targetVol = muteVideo ? 0f : Mathf.Clamp01(0.45f + 0.55f * refVol);

            if (videoAudioSource != null)
            {
                videoAudioSource.mute = muteVideo;
                videoAudioSource.volume = targetVol;
            }
            else
            {
                videoPlayer.SetDirectAudioMute(0, muteVideo);
                videoPlayer.SetDirectAudioVolume(0, targetVol);
            }

            BGMManager.SetVideoPlaying(videoPlayer.isPlaying);
        }

        public void TogglePlayPause()
        {
            if (videoPlayer == null || !isPrepared) return;

            SoundEffectManager.PlayTapSound();
            if (videoPlayer.isPlaying)
            {
                videoPlayer.Pause();
                if (playPauseLabel != null) playPauseLabel.text = labelPlay;
            }
            else
            {
                videoPlayer.Play();
                videoPlayer.playbackSpeed = speedSteps[speedIndex];
                if (playPauseLabel != null) playPauseLabel.text = labelPause;
            }
            SyncVideoAudioState();
            UpdateStatusUI();
        }

        public void Rewind10Seconds()
        {
            if (videoPlayer == null || !isPrepared) return;
            SoundEffectManager.PlayTapSound();
            videoPlayer.time = Math.Max(0d, videoPlayer.time - 10d);
            UpdateStatusUI();
        }

        public void Forward10Seconds()
        {
            if (videoPlayer == null || !isPrepared) return;
            SoundEffectManager.PlayTapSound();
            double maxTime = Math.Max(0d, videoPlayer.length - 0.1d);
            videoPlayer.time = Math.Min(maxTime, videoPlayer.time + 10d);
            if (videoPlayer.time >= videoPlayer.length - 0.35d) UnlockNextButton();
            UpdateStatusUI();
        }

        public void CycleSpeed()
        {
            SoundEffectManager.PlayTapSound();
            speedIndex = (speedIndex + 1) % speedSteps.Length;
            if (videoPlayer != null && videoPlayer.canSetPlaybackSpeed)
            {
                videoPlayer.playbackSpeed = speedSteps[speedIndex];
            }
            if (speedBadgeText != null)
            {
                speedBadgeText.text = $"{speedSteps[speedIndex]:0.##}x";
            }
            UpdateStatusUI();
        }

        public void ReplayVideo()
        {
            if (videoPlayer == null) return;
            SoundEffectManager.PlayTapSound();
            videoPlayer.time = 0d;
            videoPlayer.playbackSpeed = speedSteps[speedIndex];
            videoPlayer.Play();
            if (playPauseLabel != null) playPauseLabel.text = labelPause;
            SyncVideoAudioState();
            UpdateStatusUI();
        }

        private void SeekToNormalized(float normalized)
        {
            if (videoPlayer == null || !isPrepared || videoPlayer.length <= 0.1d) return;

            double target = Mathf.Clamp01(normalized) * videoPlayer.length;
            videoPlayer.time = target;
            if (target >= videoPlayer.length - 0.35d) UnlockNextButton();
            UpdateStatusUI();
        }

        private void UpdateStatusUI()
        {
            double len = (videoPlayer != null && videoPlayer.length > 0.01d) ? videoPlayer.length : 0d;
            double cur = (isScrubbing && videoSeekSlider != null && len > 0d)
                ? videoSeekSlider.value * len
                : (videoPlayer != null ? videoPlayer.time : 0d);

            float progress = len > 0d ? Mathf.Clamp01((float)(cur / len)) : 0f;

            if (videoSeekSlider != null && !isScrubbing)
            {
                updatingSliderFromCode = true;
                videoSeekSlider.value = progress;
                updatingSliderFromCode = false;
            }

            if (statusInfoText != null)
            {
                string state = isScrubbing
                    ? stateScrubbing
                    : (videoPlayer != null && videoPlayer.isPlaying
                        ? statePlaying
                        : (isPrepared ? statePaused : stateLoading));
                statusInfoText.text = $"{state} | {FormatTime(cur)} / {FormatTime(len)}";
            }
        }

        private void UnlockNextButton()
        {
            if (nextButtonShown || nextButtonObject == null) return;
            nextButtonShown = true;
            StartCoroutine(RevealNextButtonRoutine());
        }

        private IEnumerator RevealNextButtonRoutine()
        {
            SimpleButtonTrigger trigger = nextButtonObject.GetComponent<SimpleButtonTrigger>();
            if (trigger != null) trigger.SetBaseScale(nextButtonBaseScale);

            nextButtonObject.SetActive(true);
            nextButtonObject.transform.localScale = Vector3.zero;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 3.5f;
                nextButtonObject.transform.localScale = nextButtonBaseScale * Mathf.SmoothStep(0f, 1f, t);
                yield return null;
            }
            nextButtonObject.transform.localScale = nextButtonBaseScale;
        }

        private void SyncVideoScreenToPolaroid()
        {
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;
            if (videoScreenRect == null || videoCanvasRect == null || polaroidRenderer == null) return;

            Camera mainCam = Camera.main;
            if (mainCam == null) return;

            Bounds b = polaroidRenderer.bounds;
            Vector3 blWorld = new Vector3(
                Mathf.Lerp(b.min.x, b.max.x, 178f / 928f),
                Mathf.Lerp(b.min.y, b.max.y, 170f / 787f),
                0f
            );
            Vector3 trWorld = new Vector3(
                Mathf.Lerp(b.min.x, b.max.x, 762f / 928f),
                Mathf.Lerp(b.min.y, b.max.y, 551f / 787f),
                0f
            );

            Vector2 blScreen = mainCam.WorldToScreenPoint(blWorld);
            Vector2 trScreen = mainCam.WorldToScreenPoint(trWorld);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(videoCanvasRect, blScreen, mainCam, out Vector2 blLocal) &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(videoCanvasRect, trScreen, mainCam, out Vector2 trLocal))
            {
                videoScreenRect.anchoredPosition = (blLocal + trLocal) * 0.5f;
                videoScreenRect.sizeDelta = new Vector2(Mathf.Abs(trLocal.x - blLocal.x), Mathf.Abs(trLocal.y - blLocal.y));
            }
        }

        private static string FormatTime(double seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt((float)seconds));
            return $"{total / 60:00}:{total % 60:00}";
        }

        private class SeekSliderDragBridge : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IEndDragHandler
        {
            public Action onBeginScrub;
            public Action onEndScrub;

            public void OnPointerDown(PointerEventData eventData) => onBeginScrub?.Invoke();
            public void OnPointerUp(PointerEventData eventData) => onEndScrub?.Invoke();
            public void OnEndDrag(PointerEventData eventData) => onEndScrub?.Invoke();
        }
    }
}
