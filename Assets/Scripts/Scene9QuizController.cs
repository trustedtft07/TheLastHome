using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    /// <summary>
    /// Mengatur keseluruhan Kuis Edukasi Interaktif (QUIZ TIME!) di Scene 9:
    /// 1. Pembuka Kuis (Halaman Awal)
    /// 2. Petunjuk Kuis (Cara Bermain & Info Penilaian)
    /// 3. Pertanyaan 1: Habitat & Kehidupan Satwa
    /// 4. Pertanyaan 2: Kebakaran & Kerusakan Hutan
    /// 5. Pertanyaan 3: Menjaga & Melestarikan Hutan
    /// 6. Hasil Kuis (Skor, Gelar Penjaga Hutan, Konfeti Bintang & Navigasi)
    /// </summary>
    public class Scene9QuizController : MonoBehaviour
    {
        [Header("Background & Karakter (Otomatis dari Asset)")]
        public Sprite bgGreenForestSprite;
        public Sprite bgFireForestSprite;
        public Sprite bgRecoveryForestSprite;
        public Sprite pabloSprite;
        public Sprite prisbimHappySprite;
        public Sprite prisbimSadSprite;
        public Sprite motherMonkeySprite;
        public Sprite huggingPairSprite;
        public Sprite birdSprite;

        [Header("Mode Per-Scene (Bisa Diedit Langsung di Scene View)")]
        public bool perSceneMode = false;
        public int fixedStageIndex = 0; // 0=Intro, 1=Instructions, 2=Q1, 3=Q2, 4=Q3, 5=Results
        public string nextSceneName = "";
        public string previousSceneName = "";

        [Header("Referensi Objek di Scene (Jika Mode Per-Scene Aktif)")]
        public Canvas sceneCanvas;
        public Image sceneBgImage;
        public RectTransform sceneLeftChar;
        public RectTransform sceneRightChar;
        public RectTransform sceneExtraChar;
        public Image sceneBoardImage;
        public Text sceneScoreText;
        public Button sceneBtnA;
        public Button sceneBtnB;
        public Button sceneBtnC;
        public Image sceneStar1;
        public Image sceneStar2;
        public Image sceneStar3;
        public Text sceneResultScoreText;
        public Text sceneResultMsgText;

        [Header("Navigasi Scene")]
        public string storyStartSceneName = "Level 1";

        public static int SharedScore = 0;
        public static int SharedCorrectCount = 0;

        private enum QuizStage
        {
            Intro = 0,
            Instructions = 1,
            Question1 = 2,
            Question2 = 3,
            Question3 = 4,
            Results = 5
        }

        private struct QuizQuestion
        {
            public string headerTitle;
            public string narrationPrompt;
            public string[] options;
            public int correctIndex;
            public string correctFeedback;
            public string wrongFeedback;
        }

        private QuizQuestion[] questions;
        private QuizStage currentStage = QuizStage.Intro;
        private int score = 0;
        private int correctCount = 0;
        private bool questionAnswered = false;

        private Canvas quizCanvas;
        private Font uiFont;
        private Font titleCartoonFont;
        private Sprite woodenBoardSprite;
        private Sprite roundedBtnSprite;

        // Layer visual dinamis
        private Image bgImage;
        private RectTransform leftCharRect;
        private Image leftCharImg;
        private RectTransform rightCharRect;
        private Image rightCharImg;
        private RectTransform extraCharRect;
        private Image extraCharImg;

        // Kontainer UI utama
        private GameObject stageContainer;
        private GameObject feedbackOverlay;
        private GameObject infoModalOverlay;
        private Text topScoreHudText;
        private GameObject topScoreHudGo;

        private readonly List<RectTransform> activeParticles = new List<RectTransform>();
        private Coroutine confettiCoroutine;

        private void Awake()
        {
            BuildQuestions();
        }

        private void Start()
        {
            EnsureEventSystem();
            uiFont = LoadSharpFont();
            titleCartoonFont = LoadTitleCartoonFont();
            woodenBoardSprite = CreateWoodenBoardSprite();
            roundedBtnSprite = CreateRoundedButtonSprite();

            if (perSceneMode && sceneCanvas != null)
            {
                InitPerSceneMode();
            }
            else
            {
                BuildBaseCanvas();
                ShowStage(QuizStage.Intro);
            }
        }

        private void InitPerSceneMode()
        {
            quizCanvas = sceneCanvas;
            bgImage = sceneBgImage;
            leftCharRect = sceneLeftChar;
            rightCharRect = sceneRightChar;
            extraCharRect = sceneExtraChar;
            topScoreHudText = sceneScoreText;

            currentStage = (QuizStage)Mathf.Clamp(fixedStageIndex, 0, 5);
            score = SharedScore;
            correctCount = SharedCorrectCount;
            questionAnswered = false;

            // Terapkan sprite papan kayu membulat & tombol pil membulat serta font lucu ke objek di scene
            if (sceneBoardImage != null)
            {
                sceneBoardImage.sprite = woodenBoardSprite;
                sceneBoardImage.type = Image.Type.Sliced;
                sceneBoardImage.color = Color.white;
            }

            foreach (Text t in quizCanvas.GetComponentsInChildren<Text>(true))
            {
                if (t.gameObject.name == "TitleTxt" || t.gameObject.name == "ResTitle" || t.gameObject.name == "QHeader")
                {
                    t.font = titleCartoonFont != null ? titleCartoonFont : uiFont;
                    if (t.gameObject.name == "TitleTxt" && currentStage == QuizStage.Intro)
                    {
                        ApplyCartoonLogoStyle(t, 108);
                    }
                }
                else
                {
                    t.font = uiFont;
                }
            }

            foreach (Button b in quizCanvas.GetComponentsInChildren<Button>(true))
            {
                Image bImg = b.GetComponent<Image>();
                if (bImg != null && roundedBtnSprite != null)
                {
                    bImg.sprite = roundedBtnSprite;
                    bImg.type = Image.Type.Sliced;
                }
                if (b.gameObject.name.StartsWith("Opt_"))
                {
                    Outline ol = b.GetComponent<Outline>();
                    if (ol == null) ol = b.gameObject.AddComponent<Outline>();
                    ol.effectColor = new Color(1f, 0.96f, 0.84f, 0.88f);
                    ol.effectDistance = new Vector2(2.2f, -2.2f);
                }
            }

            if (topScoreHudText != null)
            {
                topScoreHudText.text = $"Skor: {SharedScore} / 30";
            }

            switch (currentStage)
            {
                case QuizStage.Intro:
                    if (sceneBtnA != null) sceneBtnA.onClick.AddListener(() =>
                    {
                        SoundEffectManager.PlayTapSound();
                        SceneManager.LoadScene(nextSceneName);
                    });
                    if (sceneBtnB != null) sceneBtnB.onClick.AddListener(() =>
                    {
                        SoundEffectManager.PlayTapSound();
                        SceneManager.LoadScene(storyStartSceneName);
                    });
                    break;

                case QuizStage.Instructions:
                    SharedScore = 0;
                    SharedCorrectCount = 0;
                    if (sceneBtnA != null) sceneBtnA.onClick.AddListener(() =>
                    {
                        SoundEffectManager.PlayTapSound();
                        SharedScore = 0;
                        SharedCorrectCount = 0;
                        SceneManager.LoadScene(nextSceneName);
                    });
                    if (sceneBtnB != null) sceneBtnB.onClick.AddListener(() =>
                    {
                        SoundEffectManager.PlayTapSound();
                        SceneManager.LoadScene(previousSceneName);
                    });
                    if (sceneBtnC != null) sceneBtnC.onClick.AddListener(() =>
                    {
                        SoundEffectManager.PlayTapSound();
                        ShowScoringInfoModal();
                    });
                    break;

                case QuizStage.Question1:
                case QuizStage.Question2:
                case QuizStage.Question3:
                    int qIdx = (int)currentStage - 2;
                    Button[] opts = new Button[] { sceneBtnA, sceneBtnB, sceneBtnC };
                    Image[] optImgs = new Image[]
                    {
                        sceneBtnA != null ? sceneBtnA.GetComponent<Image>() : null,
                        sceneBtnB != null ? sceneBtnB.GetComponent<Image>() : null,
                        sceneBtnC != null ? sceneBtnC.GetComponent<Image>() : null
                    };
                    for (int i = 0; i < opts.Length; i++)
                    {
                        int chosen = i;
                        if (opts[i] != null)
                        {
                            opts[i].onClick.AddListener(() => OnOptionSelected(qIdx, chosen, opts, optImgs));
                        }
                    }
                    break;

                case QuizStage.Results:
                    SoundEffectManager.PlayAllCluesCompleteSound();
                    confettiCoroutine = StartCoroutine(ContinuousConfettiRoutine());

                    if (sceneResultScoreText != null)
                    {
                        sceneResultScoreText.text = $"Nilai: {SharedScore} / 30   •   Dapat {SharedCorrectCount} dari 3 Bintang!";
                    }
                    if (sceneResultMsgText != null)
                    {
                        string badgeMsg;
                        if (SharedScore >= 30)
                            badgeMsg = "Luar Biasa! Kamu adalah Pahlawan Penjaga Hutan Sejati!\nKamu memahami pentingnya melestarikan hutan bagi Pablo dan keluarga Prisbim.";
                        else if (SharedScore >= 20)
                            badgeMsg = "Bagus Sekali! Kamu adalah Sahabat Satwa Hutan!\nTeruslah menjaga kelestarian hutan bagi Pablo, Prisbim, dan seluruh makhluk hidup.";
                        else
                            badgeMsg = "Semangat! Kamu adalah Penjaga Hutan Pemula!\nYuk ulangi kuis atau pelajari lagi kisahnya agar semakin paham cara merawat hutan.";
                        sceneResultMsgText.text = badgeMsg + "\n\n\"Menjaga hutan berarti menjaga rumah bagi jutaan makhluk hidup. Yuk, mulai dari hal kecil untuk menjaga lingkungan kita!\"";
                    }

                    Sprite starSp = CreateStarSprite();
                    Image[] sImgs = new Image[] { sceneStar1, sceneStar2, sceneStar3 };
                    RectTransform[] sRects = new RectTransform[3];
                    for (int i = 0; i < 3; i++)
                    {
                        if (sImgs[i] != null)
                        {
                            sImgs[i].sprite = starSp;
                            sImgs[i].color = new Color(0.38f, 0.28f, 0.18f, 0.65f);
                            sRects[i] = sImgs[i].rectTransform;
                        }
                    }
                    StartCoroutine(RevealEarnedStarsRoutine(sRects, sImgs, SharedCorrectCount));

                    if (sceneBtnA != null) sceneBtnA.onClick.AddListener(() =>
                    {
                        SoundEffectManager.PlayTapSound();
                        SharedScore = 0;
                        SharedCorrectCount = 0;
                        SceneManager.LoadScene(nextSceneName); // Ulangi Kuis -> Scene 9
                    });
                    if (sceneBtnB != null) sceneBtnB.onClick.AddListener(() =>
                    {
                        SoundEffectManager.PlayTapSound();
                        SceneManager.LoadScene(storyStartSceneName);
                    });
                    if (sceneBtnC != null) sceneBtnC.onClick.AddListener(() =>
                    {
                        SoundEffectManager.PlayTapSound();
                        SceneManager.LoadScene(storyStartSceneName);
                    });
                    break;
            }
        }

        private void BuildQuestions()
        {
            questions = new QuizQuestion[]
            {
                new QuizQuestion
                {
                    headerTitle = "Pertanyaan 1: Habitat & Kehidupan Satwa",
                    narrationPrompt = "Pertanyaan pertama! Berdasarkan perjalanan Pablo dan Prisbim di hutan yang hijau, mengapa hutan yang terjaga sangat penting bagi orang utan dan satwa lainnya?",
                    options = new string[]
                    {
                        "A. Sebagai habitat alami untuk tinggal, mencari makan, dan berlindung.",
                        "B. Hanya untuk tempat manusia membangun gedung dan jalan raya.",
                        "C. Agar hewan-hewan bisa berpindah dan hidup di dalam laut."
                    },
                    correctIndex = 0,
                    correctFeedback = "Hebat! Seperti yang dilihat Pablo pada hutan yang terjaga, hutan adalah rumah alami bagi Prisbim dan seluruh satwa! (+10 poin)",
                    wrongFeedback = "Belum tepat, ya! Pohon dan hutan menyediakan tempat tinggal serta makanan bagi satwa. Yuk, lanjut belajar!"
                },
                new QuizQuestion
                {
                    headerTitle = "Pertanyaan 2: Kebakaran & Kerusakan Hutan",
                    narrationPrompt = "Pertanyaan kedua! Wah, Pablo melihat asap kebakaran dan pohon-pohon yang ditebang. Menurutmu, apa dampak buruk dari penebangan dan pembakaran hutan bagi Prisbim serta lingkungan?",
                    options = new string[]
                    {
                        "A. Satwa kehilangan tempat tinggal, terjadi kebakaran, dan Prisbim terpisah dari induknya.",
                        "B. Hutan menjadi semakin luas dan udara semakin segar.",
                        "C. Orang utan mendapatkan tempat tinggal baru yang nyaman di kota."
                    },
                    correctIndex = 0,
                    correctFeedback = "Benar sekali! Pembakaran dan penebangan hutan memusnahkan rumah satwa dan memisahkan Prisbim dari induknya. (+10 poin)",
                    wrongFeedback = "Coba ingat kembali saat Pablo melihat hutan terbakar! Pohon yang terbakar dan tumbang merusak habitat hewan."
                },
                new QuizQuestion
                {
                    headerTitle = "Pertanyaan 3: Menjaga & Melestarikan Hutan",
                    narrationPrompt = "Pertanyaan terakhir! Agar hutan kembali asri dan Prisbim dapat hidup aman bersama induknya, tindakan nyata apa yang harus dilakukan oleh Pablo dan kita semua?",
                    options = new string[]
                    {
                        "A. Menebang sisa-sisa pohon di hutan secara sembarangan.",
                        "B. Menjaga lingkungan, tidak membakar hutan, dan melakukan penanaman pohon (reboisasi).",
                        "C. Membuang sampah plastik ke sungai dan hutan."
                    },
                    correctIndex = 1,
                    correctFeedback = "Luar biasa! Menjaga lingkungan dan menanam pohon membantu memulihkan rumah Prisbim dan kelestarian bumi! (+10 poin)",
                    wrongFeedback = "Ayo coba lagi! Pilih tindakan positif yang membantu melestarikan hutan tempat tinggal satwa."
                }
            };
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

        private Font LoadSharpFont()
        {
            string[] preferred = { "Comic Sans MS", "Arial Rounded MT Bold", "Kristen ITC", "Trebuchet MS", "Segoe UI" };
            Font f = Font.CreateDynamicFontFromOSFont(preferred, 64);
            if (f != null) return f;
            f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private Font LoadTitleCartoonFont()
        {
            string[] preferred = { "Cooper Black", "Berlin Sans FB Demi", "Bauhaus 93", "Arial Rounded MT Bold", "Comic Sans MS", "Trebuchet MS" };
            Font f = Font.CreateDynamicFontFromOSFont(preferred, 88);
            if (f != null) return f;
            return uiFont;
        }

        private void ApplyCartoonLogoStyle(Text titleText, int fontSize)
        {
            if (titleText == null) return;
            titleText.font = titleCartoonFont != null ? titleCartoonFont : uiFont;
            titleText.fontSize = fontSize;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(1f, 0.89f, 0.24f, 1f); // Kuning emas cerah

            // Outline tebal hijau hutan tua seperti logo game alam
            Outline ol1 = titleText.gameObject.GetComponent<Outline>();
            if (ol1 == null) ol1 = titleText.gameObject.AddComponent<Outline>();
            ol1.effectColor = new Color(0.07f, 0.30f, 0.14f, 1f);
            ol1.effectDistance = new Vector2(4.5f, -4.5f);

            Outline ol2 = titleText.gameObject.AddComponent<Outline>();
            ol2.effectColor = new Color(0.05f, 0.22f, 0.10f, 1f);
            ol2.effectDistance = new Vector2(-3.5f, 3.5f);

            Shadow sh = titleText.gameObject.GetComponent<Shadow>();
            if (sh == null) sh = titleText.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0.10f, 0.04f, 0.85f);
            sh.effectDistance = new Vector2(3f, -7f);
        }

        private void BuildBaseCanvas()
        {
            GameObject canvasGo = new GameObject("Scene9Quiz_Canvas");
            quizCanvas = canvasGo.AddComponent<Canvas>();
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                quizCanvas.renderMode = RenderMode.ScreenSpaceCamera;
                quizCanvas.worldCamera = mainCam;
                quizCanvas.planeDistance = 10f;
            }
            else
            {
                quizCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            quizCanvas.sortingOrder = 2; // Di bawah tombol kanan atas (SortingOrder 10)

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // 1. Background Penuh
            GameObject bgGo = new GameObject("QuizBackground");
            bgGo.transform.SetParent(canvasGo.transform, false);
            RectTransform bgRect = bgGo.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            bgImage = bgGo.AddComponent<Image>();
            bgImage.preserveAspect = false;
            bgImage.raycastTarget = false;

            // Lapisan redup lembut agar teks & papan kuis selalu kontras terbaca
            GameObject tintGo = new GameObject("SoftContrastTint");
            tintGo.transform.SetParent(bgGo.transform, false);
            RectTransform tintRect = tintGo.AddComponent<RectTransform>();
            tintRect.anchorMin = Vector2.zero;
            tintRect.anchorMax = Vector2.one;
            tintRect.offsetMin = Vector2.zero;
            tintRect.offsetMax = Vector2.zero;
            Image tintImg = tintGo.AddComponent<Image>();
            tintImg.color = new Color(0f, 0f, 0f, 0.18f);
            tintImg.raycastTarget = false;

            woodenBoardSprite = CreateWoodenBoardSprite();
            roundedBtnSprite = CreateRoundedButtonSprite();

            // 2. Karakter Kiri, Kanan & Ekstra (rapi di kiri & kanan papan)
            leftCharRect = CreateCharacterImage(canvasGo.transform, "LeftCharacter", new Vector2(-695f, -135f), new Vector2(300f, 350f), out leftCharImg);
            extraCharRect = CreateCharacterImage(canvasGo.transform, "ExtraCharacter", new Vector2(-545f, -175f), new Vector2(175f, 220f), out extraCharImg);
            rightCharRect = CreateCharacterImage(canvasGo.transform, "RightCharacter", new Vector2(695f, -135f), new Vector2(300f, 400f), out rightCharImg);

            // 3. HUD Skor di Kiri Atas
            topScoreHudGo = new GameObject("TopScoreHUD");
            topScoreHudGo.transform.SetParent(canvasGo.transform, false);
            RectTransform hudRect = topScoreHudGo.AddComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0f, 1f);
            hudRect.anchorMax = new Vector2(0f, 1f);
            hudRect.pivot = new Vector2(0f, 1f);
            hudRect.anchoredPosition = new Vector2(36f, -26f);
            hudRect.sizeDelta = new Vector2(350f, 76f);

            Image hudBg = topScoreHudGo.AddComponent<Image>();
            hudBg.sprite = roundedBtnSprite;
            hudBg.color = new Color(0.32f, 0.20f, 0.09f, 0.96f);
            hudBg.raycastTarget = false;

            topScoreHudText = CreateSupersampledText(topScoreHudGo.transform, "ScoreTxt", "Skor: 0 / 30", 48, FontStyle.Bold, new Color(1f, 0.92f, 0.48f, 1f), 640f);

            // 4. Wadah Konten Stage
            stageContainer = new GameObject("StageContainer");
            stageContainer.transform.SetParent(canvasGo.transform, false);
            RectTransform stRect = stageContainer.AddComponent<RectTransform>();
            stRect.anchorMin = Vector2.zero;
            stRect.anchorMax = Vector2.one;
            stRect.offsetMin = Vector2.zero;
            stRect.offsetMax = Vector2.zero;
        }

        private RectTransform CreateCharacterImage(Transform parent, string name, Vector2 pos, Vector2 size, out Image imgOut)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            imgOut = go.AddComponent<Image>();
            imgOut.preserveAspect = true;
            imgOut.raycastTarget = false;
            return rt;
        }

        private void Update()
        {
            // Animasi bernapas lembut pada karakter kiri, kanan, ekstra
            float t = Time.time;
            if (leftCharRect != null && leftCharRect.gameObject.activeSelf)
            {
                float s = 1f + Mathf.Sin(t * 2.1f) * 0.025f;
                leftCharRect.localScale = new Vector3(s, 1f - (s - 1f) * 0.4f, 1f);
                leftCharRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.6f) * 2.2f);
            }
            if (rightCharRect != null && rightCharRect.gameObject.activeSelf)
            {
                float s = 1f + Mathf.Sin(t * 2.3f + 1.2f) * 0.025f;
                rightCharRect.localScale = new Vector3(s, 1f - (s - 1f) * 0.4f, 1f);
                rightCharRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.8f + 0.7f) * 2.5f);
            }
            if (extraCharRect != null && extraCharRect.gameObject.activeSelf)
            {
                float s = 1f + Mathf.Sin(t * 2.6f + 2.4f) * 0.03f;
                extraCharRect.localScale = new Vector3(s, s, 1f);
            }
        }

        private void ClearStageUI()
        {
            for (int i = stageContainer.transform.childCount - 1; i >= 0; i--)
            {
                Destroy(stageContainer.transform.GetChild(i).gameObject);
            }
            if (feedbackOverlay != null) { Destroy(feedbackOverlay); feedbackOverlay = null; }
            if (infoModalOverlay != null) { Destroy(infoModalOverlay); infoModalOverlay = null; }
            if (confettiCoroutine != null) { StopCoroutine(confettiCoroutine); confettiCoroutine = null; }
        }

        private void ShowStage(QuizStage stage)
        {
            currentStage = stage;
            questionAnswered = false;
            ClearStageUI();
            UpdateHUD();
            SetupStageAtmosphere(stage);

            switch (stage)
            {
                case QuizStage.Intro:
                    BuildIntroStage();
                    break;
                case QuizStage.Instructions:
                    BuildInstructionsStage();
                    break;
                case QuizStage.Question1:
                    BuildQuestionStage(0);
                    break;
                case QuizStage.Question2:
                    BuildQuestionStage(1);
                    break;
                case QuizStage.Question3:
                    BuildQuestionStage(2);
                    break;
                case QuizStage.Results:
                    BuildResultsStage();
                    break;
            }
        }

        private void UpdateHUD()
        {
            if (topScoreHudGo != null)
            {
                bool showHud = currentStage >= QuizStage.Question1 && currentStage <= QuizStage.Question3;
                topScoreHudGo.SetActive(showHud);
            }
            if (topScoreHudText != null)
            {
                topScoreHudText.text = $"Skor: {score} / 30";
            }
        }

        private void SetupStageAtmosphere(QuizStage stage)
        {
            // Default matikan ekstra dulu
            extraCharRect.gameObject.SetActive(false);

            switch (stage)
            {
                case QuizStage.Intro:
                    SetSprite(bgImage, bgGreenForestSprite, Color.white);
                    SetChar(leftCharRect, leftCharImg, motherMonkeySprite, new Vector2(-725f, -135f), new Vector2(270f, 300f));
                    SetChar(extraCharRect, extraCharImg, prisbimHappySprite, new Vector2(-550f, -175f), new Vector2(170f, 220f));
                    SetChar(rightCharRect, rightCharImg, pabloSprite, new Vector2(695f, -130f), new Vector2(300f, 410f));
                    break;

                case QuizStage.Instructions:
                    SetSprite(bgImage, bgGreenForestSprite, new Color(0.95f, 0.98f, 0.92f, 1f));
                    SetChar(leftCharRect, leftCharImg, prisbimHappySprite, new Vector2(-690f, -135f), new Vector2(240f, 320f));
                    SetChar(rightCharRect, rightCharImg, pabloSprite, new Vector2(695f, -130f), new Vector2(290f, 400f));
                    break;

                case QuizStage.Question1:
                    SetSprite(bgImage, bgGreenForestSprite, Color.white);
                    SetChar(leftCharRect, leftCharImg, prisbimHappySprite, new Vector2(-695f, -140f), new Vector2(240f, 320f));
                    SetChar(rightCharRect, rightCharImg, pabloSprite, new Vector2(700f, -135f), new Vector2(290f, 400f));
                    break;

                case QuizStage.Question2:
                    SetSprite(bgImage, bgFireForestSprite != null ? bgFireForestSprite : bgGreenForestSprite, new Color(1f, 0.85f, 0.78f, 1f));
                    SetChar(leftCharRect, leftCharImg, prisbimSadSprite != null ? prisbimSadSprite : prisbimHappySprite, new Vector2(-695f, -145f), new Vector2(250f, 330f));
                    SetChar(rightCharRect, rightCharImg, pabloSprite, new Vector2(700f, -135f), new Vector2(290f, 400f));
                    break;

                case QuizStage.Question3:
                    SetSprite(bgImage, bgRecoveryForestSprite != null ? bgRecoveryForestSprite : bgGreenForestSprite, Color.white);
                    SetChar(leftCharRect, leftCharImg, huggingPairSprite != null ? huggingPairSprite : prisbimHappySprite, new Vector2(-685f, -145f), new Vector2(300f, 340f));
                    SetChar(rightCharRect, rightCharImg, pabloSprite, new Vector2(700f, -135f), new Vector2(290f, 400f));
                    break;

                case QuizStage.Results:
                    SetSprite(bgImage, bgRecoveryForestSprite != null ? bgRecoveryForestSprite : bgGreenForestSprite, Color.white);
                    SetChar(leftCharRect, leftCharImg, huggingPairSprite != null ? huggingPairSprite : prisbimHappySprite, new Vector2(-685f, -145f), new Vector2(310f, 350f));
                    SetChar(rightCharRect, rightCharImg, pabloSprite, new Vector2(695f, -135f), new Vector2(300f, 410f));
                    break;
            }
        }

        private void SetSprite(Image img, Sprite sp, Color tint)
        {
            if (img == null) return;
            if (sp != null) img.sprite = sp;
            img.color = tint;
        }

        private void SetChar(RectTransform rt, Image img, Sprite sp, Vector2 pos, Vector2 size)
        {
            if (rt == null || img == null) return;
            if (sp == null)
            {
                rt.gameObject.SetActive(false);
                return;
            }
            img.sprite = sp;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            rt.gameObject.SetActive(true);
        }

        private GameObject CreateWoodenBoard(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            GameObject board = new GameObject(name);
            board.transform.SetParent(parent, false);
            RectTransform rt = board.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Image bg = board.AddComponent<Image>();
            bg.sprite = woodenBoardSprite;
            bg.color = Color.white;

            Shadow sh = board.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.45f);
            sh.effectDistance = new Vector2(8f, -10f);

            return board;
        }

        // ==================== STAGE 1: PEMBUKA KUIS ====================
        private void BuildIntroStage()
        {
            GameObject board = CreateWoodenBoard(stageContainer.transform, "IntroBoard", new Vector2(0f, -5f), new Vector2(860f, 540f));

            Text badge = CreateSupersampledText(board.transform, "BadgeTxt", "THE LAST HOME & PETUALANGAN PABLO", 44, FontStyle.Bold, new Color(0.62f, 0.96f, 0.48f, 1f), 1700f);
            badge.rectTransform.anchoredPosition = new Vector2(0f, 200f);

            Text title = CreateSupersampledText(board.transform, "TitleTxt", "QUIZ TIME!", 108, FontStyle.Bold, new Color(1f, 0.89f, 0.24f, 1f), 1600f);
            title.rectTransform.anchoredPosition = new Vector2(0f, 130f);
            ApplyCartoonLogoStyle(title, 108);

            Text body = CreateSupersampledText(
                board.transform,
                "NarrationTxt",
                "Hai, teman-teman! Setelah mengikuti petualangan Pablo di persimpangan hutan dan perjalanan Prisbim mencari rumahnya, sekarang saatnya menguji pengetahuanmu!\n\nYuk, jawab pertanyaannya dan buktikan bahwa kamu bisa menjadi pahlawan penjaga hutan!",
                52,
                FontStyle.Bold,
                new Color(0.98f, 0.98f, 0.94f, 1f),
                1720f
            );
            body.rectTransform.anchoredPosition = new Vector2(0f, -15f);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;

            CreateActionButton(board.transform, "BtnMulaiKuis", "Mulai Kuis →", new Vector2(150f, -190f), new Vector2(280f, 74f), new Color(0.24f, 0.62f, 0.22f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                ShowStage(QuizStage.Instructions);
            });

            CreateActionButton(board.transform, "BtnKembaliCerita", "Kembali ke Cerita", new Vector2(-170f, -190f), new Vector2(300f, 74f), new Color(0.62f, 0.38f, 0.16f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                SceneManager.LoadScene(storyStartSceneName);
            });
        }

        // ==================== STAGE 2: PETUNJUK KUIS ====================
        private void BuildInstructionsStage()
        {
            GameObject board = CreateWoodenBoard(stageContainer.transform, "InstructionsBoard", new Vector2(0f, -5f), new Vector2(880f, 560f));

            Text title = CreateSupersampledText(board.transform, "TitleTxt", "Cara Bermain Kuis", 68, FontStyle.Bold, new Color(1f, 0.92f, 0.48f, 1f), 1600f);
            title.rectTransform.anchoredPosition = new Vector2(0f, 200f);

            Text body = CreateSupersampledText(
                board.transform,
                "BodyTxt",
                "Sebelum mulai, baca petunjuknya dulu, ya!\n\n" +
                "1. Ada 3 pertanyaan seru tentang menjaga hutan & satwa.\n" +
                "2. Bacalah setiap pertanyaan dengan teliti, lalu pilih satu jawaban yang paling tepat.\n" +
                "3. Setiap jawaban benar bernilai 10 poin (skor maksimal 30 poin).\n\n" +
                "Kumpulkan poin sebanyak-banyaknya dan lihat gelar penjaga hutanmu di akhir kuis!",
                44,
                FontStyle.Bold,
                new Color(0.98f, 0.98f, 0.94f, 1f),
                1520f
            );
            body.rectTransform.anchoredPosition = new Vector2(0f, 12f);
            body.rectTransform.sizeDelta = new Vector2(1520f, 520f);
            body.alignment = TextAnchor.MiddleLeft;
            body.lineSpacing = 1.22f;
            body.horizontalOverflow = HorizontalWrapMode.Wrap;

            CreateActionButton(board.transform, "BtnKembali", "← Kembali", new Vector2(-285f, -205f), new Vector2(220f, 70f), new Color(0.55f, 0.34f, 0.16f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                ShowStage(QuizStage.Intro);
            });

            CreateActionButton(board.transform, "BtnInfoPenilaian", "ℹ Info Penilaian", new Vector2(-10f, -205f), new Vector2(260f, 70f), new Color(0.22f, 0.46f, 0.62f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                ShowScoringInfoModal();
            });

            CreateActionButton(board.transform, "BtnMulaiMenjawab", "Mulai Menjawab →", new Vector2(275f, -205f), new Vector2(270f, 74f), new Color(0.24f, 0.62f, 0.22f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                score = 0;
                correctCount = 0;
                ShowStage(QuizStage.Question1);
            });
        }

        public void ShowScoringInfoModal()
        {
            if (infoModalOverlay != null) Destroy(infoModalOverlay);
            if (quizCanvas == null) quizCanvas = sceneCanvas != null ? sceneCanvas : FindObjectOfType<Canvas>();
            if (quizCanvas == null) return;

            infoModalOverlay = new GameObject("ScoringInfoOverlay");
            infoModalOverlay.transform.SetParent(quizCanvas.transform, false);
            Canvas ovCanvas = infoModalOverlay.AddComponent<Canvas>();
            ovCanvas.overrideSorting = true;
            ovCanvas.sortingOrder = 50;
            infoModalOverlay.AddComponent<GraphicRaycaster>();
            RectTransform ovRect = infoModalOverlay.AddComponent<RectTransform>();
            ovRect.anchorMin = Vector2.zero;
            ovRect.anchorMax = Vector2.one;
            ovRect.offsetMin = Vector2.zero;
            ovRect.offsetMax = Vector2.zero;
            Image ovImg = infoModalOverlay.AddComponent<Image>();
            ovImg.color = new Color(0f, 0f, 0f, 0.62f);

            GameObject modal = CreateWoodenBoard(infoModalOverlay.transform, "ScoringModal", Vector2.zero, new Vector2(760f, 430f));

            Text t = CreateSupersampledText(modal.transform, "InfoTitle", "Aturan Penilaian & Gelar", 58, FontStyle.Bold, new Color(1f, 0.92f, 0.48f, 1f), 1300f);
            t.rectTransform.anchoredPosition = new Vector2(0f, 145f);

            Text b = CreateSupersampledText(
                modal.transform,
                "InfoBody",
                "• Setiap jawaban benar = +10 poin\n" +
                "• Skor Maksimal = 30 poin (3 dari 3 benar)\n\n" +
                "Gelar Penjaga Hutan:\n" +
                "★ 30 Poin: Pahlawan Penjaga Hutan Sejati!\n" +
                "★ 20 Poin: Sahabat Satwa Hutan\n" +
                "★ 0–10 Poin: Penjaga Hutan Pemula",
                40,
                FontStyle.Normal,
                Color.white,
                1320f
            );
            b.rectTransform.anchoredPosition = new Vector2(0f, 5f);
            b.horizontalOverflow = HorizontalWrapMode.Wrap;

            CreateActionButton(modal.transform, "BtnTutupInfo", "Mengerti", new Vector2(0f, -150f), new Vector2(220f, 66f), new Color(0.24f, 0.62f, 0.22f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                Destroy(infoModalOverlay);
                infoModalOverlay = null;
            });
        }

        // ==================== STAGE 3-5: PERTANYAAN 1-3 ====================
        private void BuildQuestionStage(int qIndex)
        {
            QuizQuestion q = questions[qIndex];
            GameObject board = CreateWoodenBoard(stageContainer.transform, $"QuestionBoard_{qIndex + 1}", new Vector2(0f, -10f), new Vector2(900f, 620f));

            Text hdr = CreateSupersampledText(board.transform, "QHeader", q.headerTitle, 54, FontStyle.Bold, new Color(1f, 0.92f, 0.48f, 1f), 1660f);
            hdr.rectTransform.anchoredPosition = new Vector2(0f, 248f);

            Text prompt = CreateSupersampledText(board.transform, "QPrompt", q.narrationPrompt, 44, FontStyle.Bold, new Color(0.98f, 0.98f, 0.94f, 1f), 1620f);
            prompt.rectTransform.anchoredPosition = new Vector2(0f, 142f);
            prompt.horizontalOverflow = HorizontalWrapMode.Wrap;

            Button[] optionButtons = new Button[q.options.Length];
            Image[] optionBgs = new Image[q.options.Length];

            for (int i = 0; i < q.options.Length; i++)
            {
                int idx = i;
                float yPos = -10f - (i * 108f);
                Button btn = CreateOptionButton(
                    board.transform,
                    $"Opt_{i}",
                    q.options[i],
                    new Vector2(0f, yPos),
                    new Vector2(800f, 90f),
                    out Image optBg,
                    () => OnOptionSelected(qIndex, idx, optionButtons, optionBgs)
                );
                optionButtons[i] = btn;
                optionBgs[i] = optBg;
            }
        }

        private void OnOptionSelected(int qIndex, int chosenIndex, Button[] optionButtons, Image[] optionBgs)
        {
            if (questionAnswered) return;
            questionAnswered = true;

            QuizQuestion q = questions[qIndex];
            bool isCorrect = (chosenIndex == q.correctIndex);

            for (int i = 0; i < optionButtons.Length; i++)
            {
                optionButtons[i].interactable = false;
            }

            if (isCorrect)
            {
                score += 10;
                correctCount++;
                SharedScore = score;
                SharedCorrectCount = correctCount;
                UpdateHUD();
                if (optionBgs[chosenIndex] != null) optionBgs[chosenIndex].color = new Color(0.22f, 0.65f, 0.24f, 1f);
                SoundEffectManager.PlayAllCluesCompleteSound();
                StartCoroutine(SpawnStarBurstRoutine(8));
                ShowFeedbackPopup(true, q.correctFeedback, qIndex);
            }
            else
            {
                if (optionBgs[chosenIndex] != null) optionBgs[chosenIndex].color = new Color(0.72f, 0.24f, 0.20f, 1f);
                if (optionBgs[q.correctIndex] != null) optionBgs[q.correctIndex].color = new Color(0.22f, 0.55f, 0.24f, 0.85f);
                SoundEffectManager.PlayTapSound();
                ShowFeedbackPopup(false, q.wrongFeedback, qIndex);
            }
        }

        private void ShowFeedbackPopup(bool isCorrect, string message, int qIndex)
        {
            feedbackOverlay = new GameObject("FeedbackOverlay");
            feedbackOverlay.transform.SetParent(quizCanvas.transform, false);
            RectTransform ovRect = feedbackOverlay.AddComponent<RectTransform>();
            ovRect.anchorMin = Vector2.zero;
            ovRect.anchorMax = Vector2.one;
            ovRect.offsetMin = Vector2.zero;
            ovRect.offsetMax = Vector2.zero;
            Image ovImg = feedbackOverlay.AddComponent<Image>();
            ovImg.color = new Color(0f, 0f, 0f, 0.58f);

            GameObject pop = CreateWoodenBoard(feedbackOverlay.transform, "FeedbackBox", Vector2.zero, new Vector2(820f, 390f));
            Image popImg = pop.GetComponent<Image>();
            if (popImg != null)
            {
                popImg.color = isCorrect ? new Color(0.90f, 1f, 0.90f, 1f) : new Color(1f, 0.92f, 0.86f, 1f);
            }

            string titleStr = isCorrect ? "★ Jawaban Benar! (+10 Poin)" : "Yuk, Perhatikan Lagi!";
            Color titleCol = isCorrect ? new Color(0.55f, 1f, 0.55f, 1f) : new Color(1f, 0.84f, 0.45f, 1f);

            Text titleTxt = CreateSupersampledText(pop.transform, "FbTitle", titleStr, 60, FontStyle.Bold, titleCol, 1500f);
            titleTxt.rectTransform.anchoredPosition = new Vector2(0f, 122f);

            Text bodyTxt = CreateSupersampledText(pop.transform, "FbBody", message, 48, FontStyle.Bold, Color.white, 1480f);
            bodyTxt.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            bodyTxt.horizontalOverflow = HorizontalWrapMode.Wrap;

            bool isLastQ = (qIndex == questions.Length - 1);
            string nextLabel = isLastQ ? "Lihat Hasil →" : "Lanjutkan →";
            QuizStage nextStage = isLastQ ? QuizStage.Results : (QuizStage)((int)currentStage + 1);

            CreateActionButton(pop.transform, "BtnNextStage", nextLabel, new Vector2(0f, -125f), new Vector2(280f, 68f), new Color(0.24f, 0.62f, 0.22f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                if (perSceneMode && !string.IsNullOrEmpty(nextSceneName))
                {
                    SceneManager.LoadScene(nextSceneName);
                }
                else
                {
                    ShowStage(nextStage);
                }
            });
        }

        // ==================== STAGE 6: HASIL KUIS ====================
        private void BuildResultsStage()
        {
            SoundEffectManager.PlayAllCluesCompleteSound();
            confettiCoroutine = StartCoroutine(ContinuousConfettiRoutine());

            GameObject board = CreateWoodenBoard(stageContainer.transform, "ResultsBoard", new Vector2(0f, -10f), new Vector2(900f, 640f));

            Text title = CreateSupersampledText(board.transform, "ResTitle", "Hore! Kuis Selesai!", 72, FontStyle.Bold, new Color(1f, 0.92f, 0.45f, 1f), 1760f);
            title.rectTransform.anchoredPosition = new Vector2(0f, 265f);

            // 3 Bintang Besar Beranimasi (sesuai jumlah jawaban benar)
            Sprite starSprite = CreateStarSprite();
            RectTransform[] starRects = new RectTransform[3];
            Image[] starImgs = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject sGo = new GameObject($"EarnedStar_{i + 1}");
                sGo.transform.SetParent(board.transform, false);
                RectTransform srt = sGo.AddComponent<RectTransform>();
                srt.anchorMin = new Vector2(0.5f, 0.5f);
                srt.anchorMax = new Vector2(0.5f, 0.5f);
                srt.pivot = new Vector2(0.5f, 0.5f);
                srt.anchoredPosition = new Vector2((i - 1) * 135f, 165f);
                srt.sizeDelta = new Vector2(110f, 110f);

                Image simg = sGo.AddComponent<Image>();
                simg.sprite = starSprite;
                simg.preserveAspect = true;
                simg.raycastTarget = false;
                simg.color = new Color(0.38f, 0.28f, 0.18f, 0.65f); // Bintang kosong awal

                starRects[i] = srt;
                starImgs[i] = simg;
            }
            StartCoroutine(RevealEarnedStarsRoutine(starRects, starImgs, correctCount));

            Text scoreTxt = CreateSupersampledText(board.transform, "ResScore", $"Nilai: {score} / 30   •   Dapat {correctCount} dari 3 Bintang!", 54, FontStyle.Bold, new Color(0.55f, 1f, 0.58f, 1f), 1880f);
            scoreTxt.rectTransform.anchoredPosition = new Vector2(0f, 75f);

            string badgeMsg;
            if (score >= 30)
            {
                badgeMsg = "Luar Biasa! Kamu adalah Pahlawan Penjaga Hutan Sejati!\nKamu memahami pentingnya melestarikan hutan bagi Pablo dan keluarga Prisbim.";
            }
            else if (score >= 20)
            {
                badgeMsg = "Bagus Sekali! Kamu adalah Sahabat Satwa Hutan!\nTeruslah menjaga kelestarian hutan bagi Pablo, Prisbim, dan seluruh makhluk hidup.";
            }
            else
            {
                badgeMsg = "Semangat! Kamu adalah Penjaga Hutan Pemula!\nYuk ulangi kuis atau pelajari lagi kisahnya agar semakin paham cara merawat hutan.";
            }

            Text msgTxt = CreateSupersampledText(
                board.transform,
                "ResMsg",
                badgeMsg + "\n\n\"Menjaga hutan berarti menjaga rumah bagi jutaan makhluk hidup. Yuk, mulai dari hal kecil untuk menjaga lingkungan kita!\"",
                46,
                FontStyle.Bold,
                new Color(0.98f, 0.98f, 0.94f, 1f),
                1860f
            );
            msgTxt.rectTransform.anchoredPosition = new Vector2(0f, -65f);
            msgTxt.horizontalOverflow = HorizontalWrapMode.Wrap;

            CreateActionButton(board.transform, "BtnUlangiKuis", "↻ Ulangi Kuis", new Vector2(-275f, -240f), new Vector2(240f, 74f), new Color(0.24f, 0.56f, 0.74f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                score = 0;
                correctCount = 0;
                ShowStage(QuizStage.Intro);
            });

            CreateActionButton(board.transform, "BtnKembaliCerita", "Kembali ke Cerita", new Vector2(0f, -240f), new Vector2(270f, 74f), new Color(0.76f, 0.48f, 0.20f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                SceneManager.LoadScene(storyStartSceneName);
            });

            CreateActionButton(board.transform, "BtnSelesai", "Selesai ✓", new Vector2(275f, -240f), new Vector2(230f, 74f), new Color(0.28f, 0.68f, 0.24f, 1f), () =>
            {
                SoundEffectManager.PlayTapSound();
                SceneManager.LoadScene(storyStartSceneName);
            });
        }

        private IEnumerator RevealEarnedStarsRoutine(RectTransform[] starRects, Image[] starImgs, int earned)
        {
            yield return new WaitForSeconds(0.25f);

            for (int i = 0; i < starRects.Length; i++)
            {
                if (i < earned && starRects[i] != null && starImgs[i] != null)
                {
                    SoundEffectManager.PlayClueSound(i + 1);
                    starImgs[i].color = new Color(1f, 0.88f, 0.22f, 1f);
                    SpawnFloatingStar(starRects[i].anchoredPosition + new Vector2(-20f, 20f), 1.4f);
                    SpawnFloatingStar(starRects[i].anchoredPosition + new Vector2(20f, 20f), 1.4f);

                    float t = 0f;
                    while (t < 1f && starRects[i] != null)
                    {
                        t += Time.deltaTime * 3.8f;
                        float s = (t < 0.6f)
                            ? Mathf.Lerp(0.4f, 1.32f, t / 0.6f)
                            : Mathf.Lerp(1.32f, 1.0f, (t - 0.6f) / 0.4f);
                        starRects[i].localScale = new Vector3(s, s, 1f);
                        yield return null;
                    }
                    if (starRects[i] != null) starRects[i].localScale = Vector3.one;
                    yield return new WaitForSeconds(0.18f);
                }
            }
        }

        private Sprite CreateStarSprite()
        {
            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float outerR = size * 0.44f;
            float innerR = size * 0.20f;

            Vector2[] pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.Deg2Rad * (90f + i * 36f);
                float r = (i % 2 == 0) ? outerR : innerR;
                pts[i] = center + new Vector2(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
            }

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    bool inside = false;
                    float minEdgeDist = float.MaxValue;

                    for (int i = 0, j = 9; i < 10; j = i++)
                    {
                        Vector2 a = pts[j];
                        Vector2 b = pts[i];
                        if (((a.y > p.y) != (b.y > p.y)) &&
                            (p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y + 1e-6f) + a.x))
                        {
                            inside = !inside;
                        }

                        Vector2 ab = b - a;
                        float proj = Mathf.Clamp01(Vector2.Dot(p - a, ab) / (ab.sqrMagnitude + 1e-6f));
                        float d = Vector2.Distance(p, a + ab * proj);
                        if (d < minEdgeDist) minEdgeDist = d;
                    }

                    if (inside)
                    {
                        if (minEdgeDist < 4.0f)
                            pixels[y * size + x] = new Color(0.65f, 0.38f, 0.05f, 1f);
                        else
                            pixels[y * size + x] = Color.white;
                    }
                    else if (minEdgeDist < 1.8f)
                    {
                        float alpha = 1f - Mathf.Clamp01(minEdgeDist / 1.8f);
                        pixels[y * size + x] = new Color(0.65f, 0.38f, 0.05f, alpha);
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        // ==================== EFEK BINTANG & KONFETI ====================
        private IEnumerator SpawnStarBurstRoutine(int count)
        {
            for (int i = 0; i < count; i++)
            {
                SpawnFloatingStar(new Vector2(Random.Range(-320f, 320f), Random.Range(-80f, 120f)), 1.5f);
                yield return new WaitForSeconds(0.06f);
            }
        }

        private IEnumerator ContinuousConfettiRoutine()
        {
            while (currentStage == QuizStage.Results)
            {
                SpawnFloatingStar(new Vector2(Random.Range(-820f, 820f), 540f), 3.0f, true);
                yield return new WaitForSeconds(0.18f);
            }
        }

        private void SpawnFloatingStar(Vector2 startPos, float duration, bool fallDown = false)
        {
            if (quizCanvas == null) return;
            GameObject starGo = new GameObject("StarParticle");
            starGo.transform.SetParent(quizCanvas.transform, false);
            RectTransform rt = starGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = startPos;
            rt.sizeDelta = new Vector2(70f, 70f);
            rt.localScale = new Vector3(0.5f, 0.5f, 1f);

            Text starTxt = starGo.AddComponent<Text>();
            starTxt.font = uiFont;
            starTxt.text = "★";
            starTxt.fontSize = 64;
            starTxt.alignment = TextAnchor.MiddleCenter;
            starTxt.raycastTarget = false;
            Color[] palette = { new Color(1f, 0.88f, 0.25f, 1f), new Color(0.55f, 0.95f, 0.45f, 1f), new Color(1f, 0.65f, 0.28f, 1f), new Color(0.55f, 0.85f, 1f, 1f) };
            starTxt.color = palette[Random.Range(0, palette.Length)];

            StartCoroutine(AnimateStarRoutine(rt, starTxt, startPos, duration, fallDown));
        }

        private IEnumerator AnimateStarRoutine(RectTransform rt, Text txt, Vector2 startPos, float duration, bool fallDown)
        {
            float elapsed = 0f;
            float driftX = Random.Range(-80f, 80f);
            float speedY = fallDown ? Random.Range(-320f, -200f) : Random.Range(140f, 240f);
            float spin = Random.Range(-160f, 160f);
            Color baseCol = txt.color;

            while (elapsed < duration && rt != null)
            {
                elapsed += Time.deltaTime;
                float p = elapsed / duration;
                rt.anchoredPosition = startPos + new Vector2(driftX * p, speedY * p);
                rt.localRotation = Quaternion.Euler(0f, 0f, spin * elapsed);
                txt.color = new Color(baseCol.r, baseCol.g, baseCol.b, 1f - Mathf.Pow(p, 2f));
                yield return null;
            }

            if (rt != null) Destroy(rt.gameObject);
        }

        // ==================== HELPER UI ====================
        private Button CreateActionButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color bgColor, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Image img = btnGo.AddComponent<Image>();
            img.sprite = roundedBtnSprite;
            img.type = Image.Type.Sliced;
            img.color = bgColor;

            Shadow sh = btnGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.45f);
            sh.effectDistance = new Vector2(3f, -5f);

            Button btn = btnGo.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            CreateSupersampledText(btnGo.transform, name + "_Txt", label, 48, FontStyle.Bold, Color.white, size.x * 1.9f);
            return btn;
        }

        private Button CreateOptionButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, out Image bgOut, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            bgOut = btnGo.AddComponent<Image>();
            bgOut.sprite = roundedBtnSprite;
            bgOut.type = Image.Type.Sliced;
            bgOut.color = new Color(0.45f, 0.30f, 0.16f, 0.98f);

            Shadow sh = btnGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.40f);
            sh.effectDistance = new Vector2(3f, -4f);

            Button btn = btnGo.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            Text txt = CreateSupersampledText(btnGo.transform, name + "_Txt", label, 42, FontStyle.Bold, new Color(1f, 0.98f, 0.92f, 1f), (size.x - 56f) * 2f);
            txt.alignment = TextAnchor.MiddleLeft;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            return btn;
        }

        private Sprite CreateWoodenBoardSprite()
        {
            const int w = 512;
            const int h = 320;
            const float r = 34f;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[w * h];
            Color goldOuter = new Color(0.92f, 0.72f, 0.28f, 1f);
            Color darkTrim = new Color(0.36f, 0.20f, 0.08f, 1f);
            Color woodLight = new Color(0.33f, 0.21f, 0.11f, 0.96f);
            Color woodDark = new Color(0.26f, 0.16f, 0.08f, 0.96f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs(x - w * 0.5f) - (w * 0.5f - r));
                    float dy = Mathf.Max(0f, Mathf.Abs(y - h * 0.5f) - (h * 0.5f - r));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy) - r;

                    if (dist > 1.5f)
                    {
                        pixels[y * w + x] = Color.clear;
                        continue;
                    }

                    float alpha = Mathf.Clamp01(1f - Mathf.Max(0f, dist) / 1.5f);
                    Color col;
                    if (dist > -8f)
                    {
                        col = goldOuter;
                    }
                    else if (dist > -13f)
                    {
                        col = darkTrim;
                    }
                    else
                    {
                        // Serat papan kayu horizontal lembut
                        float grain = Mathf.Sin((y + Mathf.Sin(x * 0.04f) * 4f) * 0.22f) * 0.5f + 0.5f;
                        col = Color.Lerp(woodDark, woodLight, grain * 0.65f);
                        if (y > h - 26) col = Color.Lerp(col, new Color(0.55f, 0.38f, 0.20f, 1f), 0.25f);
                    }
                    col.a *= alpha;
                    pixels[y * w + x] = col;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(44, 44, 44, 44));
        }

        private Sprite CreateRoundedButtonSprite()
        {
            const int w = 256;
            const int h = 96;
            const float r = 42f;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs(x - w * 0.5f) - (w * 0.5f - r));
                    float dy = Mathf.Max(0f, Mathf.Abs(y - h * 0.5f) - (h * 0.5f - r));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy) - r;

                    if (dist > 1.5f)
                    {
                        pixels[y * w + x] = Color.clear;
                        continue;
                    }

                    float alpha = Mathf.Clamp01(1f - Mathf.Max(0f, dist) / 1.5f);
                    Color col;
                    if (dist > -4.5f)
                    {
                        // Border krem-emas lembut
                        col = new Color(1f, 0.90f, 0.58f, 1f);
                    }
                    else
                    {
                        // Gradasi 3D tombol game (terang di atas, sedikit gelap di bawah)
                        float grad = (float)y / h;
                        float shade = Mathf.Lerp(0.78f, 1.12f, grad);
                        col = new Color(Mathf.Min(1f, shade), Mathf.Min(1f, shade), Mathf.Min(1f, shade), 1f);
                    }
                    col.a *= alpha;
                    pixels[y * w + x] = col;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(46, 20, 46, 20));
        }

        private Text CreateSupersampledText(Transform parent, string name, string textValue, int renderFontSize, FontStyle style, Color color, float boxWidth)
        {
            GameObject txtGo = new GameObject(name);
            txtGo.transform.SetParent(parent, false);
            RectTransform rt = txtGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(boxWidth, 420f);
            rt.localScale = new Vector3(0.5f, 0.5f, 1f);

            Text txt = txtGo.AddComponent<Text>();
            txt.font = uiFont;
            txt.text = textValue;
            txt.fontSize = renderFontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;

            Shadow shadow = txtGo.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);

            return txt;
        }
    }
}
