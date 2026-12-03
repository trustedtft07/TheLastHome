using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Video;

namespace TheLastHome
{
    /// <summary>
    /// Mengatur pemutaran video edukasi di Scene 7 lengkap dengan tombol:
    /// - Play / Pause (Putar / Jeda)
    /// - Percepat (Speed Up)
    /// - Perlambat (Slow Down)
    /// - Ulangi (Replay) & Progress Bar waktu video
    /// Otomatis meredam BGM saat video diputar dan mengembalikannya saat dijeda/selesai.
    /// </summary>
    public class Scene7VideoController : MonoBehaviour
    {
        [Header("Video Edukasi")]
        public VideoClip videoClip;

        [Header("Referensi UI di Scene (Bisa Diedit Posisi & Ukurannya di Scene View)")]
        public RawImage videoScreenImage;
        public Image progressFillImage;
        public Text playPauseLabel;
        public Text statusInfoText;
        public Button btnSlowDown;
        public Button btnRewind10;
        public Button btnPlayPause;
        public Button btnForward10;
        public Button btnSpeedUp;
        public Button btnReplay;

        [Header("Tombol Lanjutkan (Muncul Setelah Video Selesai)")]
        public GameObject nextButtonObject;

        private VideoPlayer videoPlayer;
        private AudioSource videoAudioSource;
        private RenderTexture renderTexture;

        private readonly float[] speedSteps = new float[] { 0.5f, 0.75f, 1.0f, 1.25f, 1.5f, 2.0f };
        private int speedIndex = 2; // Default 1.0x
        private bool isPrepared = false;
        private bool bgmDucked = false;
        private bool nextButtonShown = false;
        private Vector3 nextButtonBaseScale = Vector3.one;

        private void Start()
        {
            if (nextButtonObject == null)
            {
                nextButtonObject = GameObject.Find("tombol lanjutkan");
            }
            if (nextButtonObject != null)
            {
                nextButtonBaseScale = nextButtonObject.transform.localScale;
                nextButtonObject.SetActive(false);
            }

            EnsureEventSystem();
            SetupVideoPlayer();

            if (videoScreenImage != null)
            {
                WireExistingSceneUI();
            }
            else
            {
                CreateVideoUI();
            }

            if (videoClip != null)
            {
                videoPlayer.Prepare();
            }
            else if (statusInfoText != null)
            {
                statusInfoText.text = "Video belum terpasang.";
            }
        }

        private void WireExistingSceneUI()
        {
            videoScreenImage.texture = renderTexture;
            videoScreenImage.color = Color.white;

            Button screenBtn = videoScreenImage.GetComponent<Button>();
            if (screenBtn == null) screenBtn = videoScreenImage.gameObject.AddComponent<Button>();
            screenBtn.transition = Selectable.Transition.None;
            screenBtn.onClick.RemoveAllListeners();
            screenBtn.onClick.AddListener(TogglePlayPause);

            if (btnSlowDown != null) { btnSlowDown.onClick.RemoveAllListeners(); btnSlowDown.onClick.AddListener(SlowDown); }
            if (btnRewind10 != null) { btnRewind10.onClick.RemoveAllListeners(); btnRewind10.onClick.AddListener(Rewind10Seconds); }
            if (btnPlayPause != null) { btnPlayPause.onClick.RemoveAllListeners(); btnPlayPause.onClick.AddListener(TogglePlayPause); }
            if (btnForward10 != null) { btnForward10.onClick.RemoveAllListeners(); btnForward10.onClick.AddListener(Forward10Seconds); }
            if (btnSpeedUp != null) { btnSpeedUp.onClick.RemoveAllListeners(); btnSpeedUp.onClick.AddListener(SpeedUp); }
            if (btnReplay != null) { btnReplay.onClick.RemoveAllListeners(); btnReplay.onClick.AddListener(ReplayVideo); }
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }
        }

        private void SetupVideoPlayer()
        {
            renderTexture = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32);
            renderTexture.Create();

            videoAudioSource = gameObject.AddComponent<AudioSource>();
            videoAudioSource.spatialBlend = 0f;
            videoAudioSource.playOnAwake = false;

            videoPlayer = gameObject.AddComponent<VideoPlayer>();
            videoPlayer.playOnAwake = false;
            videoPlayer.waitForFirstFrame = true;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = renderTexture;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            videoPlayer.SetTargetAudioSource(0, videoAudioSource);
            videoPlayer.isLooping = false;

            if (videoClip != null)
            {
                videoPlayer.clip = videoClip;
            }

            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.loopPointReached += OnVideoFinished;
        }

        private void OnVideoPrepared(VideoPlayer vp)
        {
            isPrepared = true;
            vp.playbackSpeed = speedSteps[speedIndex];
            // Tampilkan frame pertama sebagai preview di layar sebelum tombol Play ditekan
            vp.Pause();
            UpdateStatusUI();
        }

        private void OnVideoFinished(VideoPlayer vp)
        {
            RestoreBGM();
            if (playPauseLabel != null) playPauseLabel.text = "▶ Putar";
            UpdateStatusUI();

            if (!nextButtonShown)
            {
                nextButtonShown = true;
                StartCoroutine(RevealNextButtonRoutine());
            }
        }

        private IEnumerator RevealNextButtonRoutine()
        {
            if (nextButtonObject == null) yield break;

            nextButtonObject.SetActive(true);
            nextButtonObject.transform.localScale = Vector3.zero;
            SoundEffectManager.PlayClueSound(2);

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 3.2f;
                float s = Mathf.SmoothStep(0f, 1f, t);
                nextButtonObject.transform.localScale = nextButtonBaseScale * s;
                yield return null;
            }

            nextButtonObject.transform.localScale = nextButtonBaseScale;
        }

        private void Update()
        {
            if (videoPlayer == null) return;

            if (videoPlayer.isPlaying)
            {
                DuckBGM();
            }
            else if (!nextButtonShown && isPrepared && videoPlayer.length > 0.5d && videoPlayer.time >= videoPlayer.length - 0.35d)
            {
                nextButtonShown = true;
                StartCoroutine(RevealNextButtonRoutine());
            }

            UpdateStatusUI();
        }

        private void DuckBGM()
        {
            if (bgmDucked) return;
            if (BGMManager.Instance != null && BGMManager.Instance.bgmSource != null)
            {
                BGMManager.Instance.bgmSource.volume = 0f;
                bgmDucked = true;
            }
        }

        private void RestoreBGM()
        {
            if (!bgmDucked) return;
            bgmDucked = false;
            if (BGMManager.Instance != null && BGMManager.Instance.bgmSource != null)
            {
                BGMManager.Instance.bgmSource.volume = BGMManager.Instance.isMuted ? 0f : BGMManager.Instance.volume;
            }
        }

        private void OnDestroy()
        {
            RestoreBGM();
            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }
        }

        public void TogglePlayPause()
        {
            if (videoPlayer == null || videoClip == null) return;
            SoundEffectManager.PlayTapSound();

            if (!isPrepared)
            {
                videoPlayer.Prepare();
                StartCoroutine(PlayWhenPreparedRoutine());
                return;
            }

            if (videoPlayer.isPlaying)
            {
                videoPlayer.Pause();
                RestoreBGM();
                if (playPauseLabel != null) playPauseLabel.text = "▶ Putar";
            }
            else
            {
                videoPlayer.playbackSpeed = speedSteps[speedIndex];
                videoPlayer.Play();
                DuckBGM();
                if (playPauseLabel != null) playPauseLabel.text = "⏸ Jeda";
            }

            UpdateStatusUI();
        }

        private IEnumerator PlayWhenPreparedRoutine()
        {
            while (!videoPlayer.isPrepared)
            {
                yield return null;
            }
            isPrepared = true;
            videoPlayer.playbackSpeed = speedSteps[speedIndex];
            videoPlayer.Play();
            DuckBGM();
            if (playPauseLabel != null) playPauseLabel.text = "⏸ Jeda";
        }

        public void SpeedUp()
        {
            SoundEffectManager.PlayTapSound();
            if (speedIndex < speedSteps.Length - 1)
            {
                speedIndex++;
                ApplySpeed();
            }
        }

        public void SlowDown()
        {
            SoundEffectManager.PlayTapSound();
            if (speedIndex > 0)
            {
                speedIndex--;
                ApplySpeed();
            }
        }

        public void Rewind10Seconds()
        {
            if (videoPlayer == null || videoClip == null) return;
            SoundEffectManager.PlayTapSound();
            double target = videoPlayer.time - 10d;
            if (target < 0d) target = 0d;
            videoPlayer.time = target;
            UpdateStatusUI();
        }

        public void Forward10Seconds()
        {
            if (videoPlayer == null || videoClip == null) return;
            SoundEffectManager.PlayTapSound();
            double maxTime = videoPlayer.length > 0.2d ? videoPlayer.length - 0.1d : 0d;
            double target = videoPlayer.time + 10d;
            if (target > maxTime) target = maxTime;
            videoPlayer.time = target;
            UpdateStatusUI();
        }

        public void ReplayVideo()
        {
            if (videoPlayer == null || videoClip == null) return;
            SoundEffectManager.PlayTapSound();
            videoPlayer.time = 0;
            videoPlayer.playbackSpeed = speedSteps[speedIndex];
            videoPlayer.Play();
            DuckBGM();
            if (playPauseLabel != null) playPauseLabel.text = "⏸ Jeda";
            UpdateStatusUI();
        }

        private void ApplySpeed()
        {
            if (videoPlayer != null && videoPlayer.canSetPlaybackSpeed)
            {
                videoPlayer.playbackSpeed = speedSteps[speedIndex];
            }
            UpdateStatusUI();
        }

        private void UpdateStatusUI()
        {
            float speed = speedSteps[speedIndex];
            double cur = videoPlayer != null ? videoPlayer.time : 0d;
            double len = (videoPlayer != null && videoPlayer.length > 0.01d) ? videoPlayer.length : 0d;

            if (progressFillImage != null)
            {
                progressFillImage.fillAmount = len > 0d ? Mathf.Clamp01((float)(cur / len)) : 0f;
            }

            if (statusInfoText != null)
            {
                string statusState = (videoPlayer != null && videoPlayer.isPlaying) ? "Sedang Diputar" : (isPrepared ? "Siap / Dijeda" : "Memuat...");
                statusInfoText.text = $"{statusState}   |   {FormatTime(cur)} / {FormatTime(len)}";
            }
        }

        private string FormatTime(double seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt((float)seconds));
            int mins = total / 60;
            int secs = total % 60;
            return $"{mins:00}:{secs:00}";
        }

        private Font LoadSharpFont()
        {
            string[] preferred = { "Trebuchet MS", "Segoe UI", "Verdana", "Arial" };
            Font f = Font.CreateDynamicFontFromOSFont(preferred, 48);
            if (f != null) return f;
            f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private void CreateVideoUI()
        {
            GameObject canvasGo = new GameObject("Scene7Video_Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = mainCam;
                canvas.planeDistance = 10f;
            }
            else
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            canvas.sortingOrder = 5;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            Font font = LoadSharpFont();

            // 1. Papan Judul di Kiri Atas (aman tidak menimpa tombol kanan atas)
            GameObject titleGo = new GameObject("JudulVideoEdukasi");
            titleGo.transform.SetParent(canvasGo.transform, false);
            RectTransform titleRect = titleGo.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(0f, 1f);
            titleRect.pivot = new Vector2(0f, 1f);
            titleRect.anchoredPosition = new Vector2(36f, -26f);
            titleRect.sizeDelta = new Vector2(560f, 86f);

            Image titleBg = titleGo.AddComponent<Image>();
            titleBg.color = new Color(0.18f, 0.36f, 0.14f, 0.92f);
            titleBg.raycastTarget = false;

            Outline titleOutline = titleGo.AddComponent<Outline>();
            titleOutline.effectColor = new Color(0.95f, 0.78f, 0.32f, 1f);
            titleOutline.effectDistance = new Vector2(3f, -3f);

            CreateSupersampledText(titleGo.transform, "TitleTxt", "🎬 Video Edukasi Hutan", font, 64, FontStyle.Bold, new Color(1f, 0.93f, 0.52f, 1f), 1020f);

            // 2. Bingkai Layar Video di Tengah
            GameObject frameGo = new GameObject("VideoFrame");
            frameGo.transform.SetParent(canvasGo.transform, false);
            RectTransform frameRect = frameGo.AddComponent<RectTransform>();
            frameRect.anchorMin = new Vector2(0.5f, 0.5f);
            frameRect.anchorMax = new Vector2(0.5f, 0.5f);
            frameRect.pivot = new Vector2(0.5f, 0.5f);
            frameRect.anchoredPosition = new Vector2(0f, 38f);
            frameRect.sizeDelta = new Vector2(1140f, 648f);

            Image frameBg = frameGo.AddComponent<Image>();
            frameBg.color = new Color(0.20f, 0.12f, 0.06f, 0.96f);

            Outline frameOutline = frameGo.AddComponent<Outline>();
            frameOutline.effectColor = new Color(0.92f, 0.72f, 0.30f, 1f);
            frameOutline.effectDistance = new Vector2(5f, -5f);

            Shadow frameShadow = frameGo.AddComponent<Shadow>();
            frameShadow.effectColor = new Color(0f, 0f, 0f, 0.60f);
            frameShadow.effectDistance = new Vector2(8f, -10f);

            // Layar Video RawImage
            GameObject screenGo = new GameObject("VideoScreen");
            screenGo.transform.SetParent(frameGo.transform, false);
            RectTransform screenRect = screenGo.AddComponent<RectTransform>();
            screenRect.anchorMin = new Vector2(0.5f, 0.5f);
            screenRect.anchorMax = new Vector2(0.5f, 0.5f);
            screenRect.pivot = new Vector2(0.5f, 0.5f);
            screenRect.sizeDelta = new Vector2(1108f, 622f);

            videoScreenImage = screenGo.AddComponent<RawImage>();
            videoScreenImage.texture = renderTexture;
            videoScreenImage.color = Color.white;

            // Klik layar video langsung untuk Play/Pause juga
            Button screenBtn = screenGo.AddComponent<Button>();
            screenBtn.transition = Selectable.Transition.None;
            screenBtn.onClick.AddListener(TogglePlayPause);

            // 3. Progress Bar di bawah video
            GameObject progBgGo = new GameObject("ProgressBarBg");
            progBgGo.transform.SetParent(canvasGo.transform, false);
            RectTransform progBgRect = progBgGo.AddComponent<RectTransform>();
            progBgRect.anchorMin = new Vector2(0.5f, 0.5f);
            progBgRect.anchorMax = new Vector2(0.5f, 0.5f);
            progBgRect.pivot = new Vector2(0.5f, 0.5f);
            progBgRect.anchoredPosition = new Vector2(0f, -304f);
            progBgRect.sizeDelta = new Vector2(1140f, 14f);

            Image progBgImg = progBgGo.AddComponent<Image>();
            progBgImg.color = new Color(0.14f, 0.08f, 0.04f, 0.90f);
            progBgImg.raycastTarget = false;

            GameObject progFillGo = new GameObject("ProgressBarFill");
            progFillGo.transform.SetParent(progBgGo.transform, false);
            RectTransform progFillRect = progFillGo.AddComponent<RectTransform>();
            progFillRect.anchorMin = Vector2.zero;
            progFillRect.anchorMax = Vector2.one;
            progFillRect.offsetMin = Vector2.zero;
            progFillRect.offsetMax = Vector2.zero;

            progressFillImage = progFillGo.AddComponent<Image>();
            progressFillImage.color = new Color(0.45f, 0.85f, 0.30f, 1f);
            progressFillImage.type = Image.Type.Filled;
            progressFillImage.fillMethod = Image.FillMethod.Horizontal;
            progressFillImage.fillAmount = 0f;
            progressFillImage.raycastTarget = false;

            // 4. Panel Kontrol Tombol (Perlambat, Putar/Jeda, Percepat, Ulangi)
            GameObject ctrlGo = new GameObject("VideoControlsBar");
            ctrlGo.transform.SetParent(canvasGo.transform, false);
            RectTransform ctrlRect = ctrlGo.AddComponent<RectTransform>();
            ctrlRect.anchorMin = new Vector2(0.5f, 0.5f);
            ctrlRect.anchorMax = new Vector2(0.5f, 0.5f);
            ctrlRect.pivot = new Vector2(0.5f, 0.5f);
            ctrlRect.anchoredPosition = new Vector2(0f, -380f);
            ctrlRect.sizeDelta = new Vector2(1140f, 118f);

            Image ctrlBg = ctrlGo.AddComponent<Image>();
            ctrlBg.color = new Color(0.20f, 0.13f, 0.07f, 0.94f);

            Outline ctrlOutline = ctrlGo.AddComponent<Outline>();
            ctrlOutline.effectColor = new Color(0.90f, 0.72f, 0.32f, 1f);
            ctrlOutline.effectDistance = new Vector2(3f, -3f);

            // Tombol Kembali 10 Detik
            CreateControlButton(
                ctrlGo.transform,
                "BtnRewind10",
                "<< -10d",
                new Vector2(-330f, 16f),
                new Vector2(190f, 58f),
                new Color(0.24f, 0.48f, 0.62f, 1f),
                font,
                Rewind10Seconds
            );

            // Tombol Play / Pause
            playPauseLabel = CreateControlButton(
                ctrlGo.transform,
                "BtnPlayPause",
                "▶ Putar",
                new Vector2(-105f, 16f),
                new Vector2(215f, 62f),
                new Color(0.26f, 0.62f, 0.22f, 1f),
                font,
                TogglePlayPause
            );

            // Tombol Maju 10 Detik
            CreateControlButton(
                ctrlGo.transform,
                "BtnForward10",
                "+10d >>",
                new Vector2(120f, 16f),
                new Vector2(190f, 58f),
                new Color(0.24f, 0.48f, 0.62f, 1f),
                font,
                Forward10Seconds
            );

            // Tombol Ulangi
            CreateControlButton(
                ctrlGo.transform,
                "BtnReplay",
                "Ulangi",
                new Vector2(345f, 16f),
                new Vector2(190f, 58f),
                new Color(0.38f, 0.30f, 0.20f, 1f),
                font,
                ReplayVideo
            );

            // Teks Info Status, Kecepatan & Durasi
            GameObject infoHolder = new GameObject("StatusInfoHolder");
            infoHolder.transform.SetParent(ctrlGo.transform, false);
            RectTransform infoHolderRect = infoHolder.AddComponent<RectTransform>();
            infoHolderRect.anchorMin = new Vector2(0.5f, 0.5f);
            infoHolderRect.anchorMax = new Vector2(0.5f, 0.5f);
            infoHolderRect.anchoredPosition = new Vector2(0f, -36f);
            infoHolderRect.sizeDelta = new Vector2(1080f, 34f);

            statusInfoText = CreateSupersampledText(
                infoHolder.transform,
                "StatusInfoText",
                "Memuat video...",
                font,
                38,
                FontStyle.Bold,
                new Color(1f, 0.94f, 0.72f, 1f),
                1900f
            );
        }

        private Text CreateControlButton(
            Transform parent,
            string name,
            string label,
            Vector2 anchoredPos,
            Vector2 size,
            Color bgColor,
            Font font,
            UnityEngine.Events.UnityAction onClickAction)
        {
            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Image img = btnGo.AddComponent<Image>();
            img.color = bgColor;

            Outline ol = btnGo.AddComponent<Outline>();
            ol.effectColor = new Color(0.95f, 0.80f, 0.36f, 1f);
            ol.effectDistance = new Vector2(2.5f, -2.5f);

            Button btn = btnGo.AddComponent<Button>();
            btn.onClick.AddListener(onClickAction);

            return CreateSupersampledText(btnGo.transform, name + "_Txt", label, font, 44, FontStyle.Bold, Color.white, size.x * 1.9f);
        }

        private Text CreateSupersampledText(
            Transform parent,
            string name,
            string textValue,
            Font font,
            int renderFontSize,
            FontStyle style,
            Color color,
            float boxWidth)
        {
            GameObject txtGo = new GameObject(name);
            txtGo.transform.SetParent(parent, false);
            RectTransform rt = txtGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(boxWidth, 120f);
            rt.localScale = new Vector3(0.5f, 0.5f, 1f);

            Text txt = txtGo.AddComponent<Text>();
            txt.font = font;
            txt.text = textValue;
            txt.fontSize = renderFontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.raycastTarget = false;

            Shadow shadow = txtGo.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(2f, -2f);

            return txt;
        }
    }
}
