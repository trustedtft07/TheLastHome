using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastHome
{
    public class Scene9QuizController : MonoBehaviour
    {
        public enum QuizStage
        {
            Intro = 0,
            Instructions = 1,
            Question1 = 2,
            Question2 = 3,
            Question3 = 4,
            Results = 5
        }

        private static readonly bool[] SharedAnswersCorrect = new bool[3];
        private static Scene9QuizController activeInstance;

        public static bool IsModalOpen =>
            activeInstance != null &&
            ((activeInstance.scoringInfoOverlay != null && activeInstance.scoringInfoOverlay.activeSelf) ||
             (activeInstance.feedbackOverlay != null && activeInstance.feedbackOverlay.activeSelf));

        [Header("Mode & Navigasi Scene")]
        public QuizStage stage = QuizStage.Intro;
        public string nextSceneName = "";
        public string previousSceneName = "Scene 8";
        public string storyStartSceneName = "Level 1";

        [Header("HUD Skor")]
        public Text topScoreText;
        public Image topScoreFillImage;
        public string scoreHudFormat = "Skor: {0} / 30";

        [Header("Tombol Intro & Petunjuk")]
        public Button btnStartQuiz;
        public Button btnBackToIntro;
        public Button btnOpenScoringInfo;
        public Button btnStartQuestions;
        public GameObject scoringInfoOverlay;
        public Button btnCloseScoringInfo;

        [Header("Soal & Feedback (Scene 11-13)")]
        public int correctOptionIndex = 0;
        public Button[] optionButtons;
        public GameObject feedbackOverlay;
        public Image feedbackHeaderBg;
        public Text feedbackHeaderText;
        public Text feedbackBodyText;
        public Button btnFeedbackNext;
        public string correctHeaderLabel = "JAWABAN BENAR!";
        public string wrongHeaderLabel = "BELUM TEPAT";
        [TextArea(2, 5)] public string correctFeedbackMessage = "";
        [TextArea(2, 5)] public string wrongFeedbackMessage = "";

        [Header("Hasil Akhir (Scene 14)")]
        public Image resultsHeaderBg;
        public Image[] resultStars;
        public Image resultMedalImage;
        public Text resultScoreText;
        public Text resultMessageText;
        public Button btnRetryQuiz;
        public Button btnReturnHome;
        public string resultScoreFormat = "Nilai: {0} / 30  ({1} dari 3 Bintang)";
        [TextArea(2, 4)] public string highScoreMessage = "";
        [TextArea(2, 4)] public string midScoreMessage = "";
        [TextArea(2, 4)] public string lowScoreMessage = "";

        private bool questionAnswered = false;

        private static int CurrentCorrectCount
        {
            get
            {
                int total = 0;
                for (int i = 0; i < SharedAnswersCorrect.Length; i++)
                {
                    if (SharedAnswersCorrect[i]) total++;
                }
                return total;
            }
        }

        private static int CurrentScore => CurrentCorrectCount * 10;

        private static void ResetSharedScore()
        {
            for (int i = 0; i < SharedAnswersCorrect.Length; i++)
            {
                SharedAnswersCorrect[i] = false;
            }
        }

        private void Awake()
        {
            activeInstance = this;
        }

        private void OnDestroy()
        {
            if (activeInstance == this) activeInstance = null;
        }

        private void Start()
        {
            StorybookUI.EnsureEventSystem();

            if (stage == QuizStage.Intro || stage == QuizStage.Instructions)
            {
                ResetSharedScore();
            }

            if (scoringInfoOverlay != null) scoringInfoOverlay.SetActive(false);
            if (feedbackOverlay != null) feedbackOverlay.SetActive(false);

            WireButtons();
            UpdateScoreHud();

            if (stage == QuizStage.Results)
            {
                PopulateResultsUI();
            }
        }

        private void Update()
        {
            if (scoringInfoOverlay != null &&
                scoringInfoOverlay.activeSelf &&
                !StorybookUI.IsOverlayMenuOpen &&
                Input.GetKeyDown(KeyCode.Escape))
            {
                SoundEffectManager.PlayTapSound();
                scoringInfoOverlay.SetActive(false);
            }
        }

        public void ShowScoringInfoModal()
        {
            if (scoringInfoOverlay != null)
            {
                SoundEffectManager.PlayInfoPopupSound();
                scoringInfoOverlay.SetActive(true);
            }
        }

        private void WireButtons()
        {
            BindNav(btnStartQuiz, nextSceneName);
            BindNav(btnBackToIntro, previousSceneName);
            BindNav(btnStartQuestions, nextSceneName);
            BindNav(btnFeedbackNext, nextSceneName);

            if (btnReturnHome != null && !string.IsNullOrEmpty(storyStartSceneName))
            {
                btnReturnHome.onClick.RemoveAllListeners();
                btnReturnHome.onClick.AddListener(() =>
                {
                    SoundEffectManager.PlayTapSound();
                    ResetSharedScore();
                    SceneStoryProgress.ResetProgress();
                    SceneManager.LoadScene(storyStartSceneName);
                });
            }

            if (btnOpenScoringInfo != null)
            {
                btnOpenScoringInfo.onClick.RemoveAllListeners();
                btnOpenScoringInfo.onClick.AddListener(ShowScoringInfoModal);
            }
            if (btnCloseScoringInfo != null)
            {
                btnCloseScoringInfo.onClick.RemoveAllListeners();
                btnCloseScoringInfo.onClick.AddListener(() =>
                {
                    SoundEffectManager.PlayTapSound();
                    if (scoringInfoOverlay != null) scoringInfoOverlay.SetActive(false);
                });
            }
            if (btnRetryQuiz != null)
            {
                btnRetryQuiz.onClick.RemoveAllListeners();
                btnRetryQuiz.onClick.AddListener(() =>
                {
                    SoundEffectManager.PlayTapSound();
                    ResetSharedScore();
                    if (!string.IsNullOrEmpty(nextSceneName)) SceneManager.LoadScene(nextSceneName);
                });
            }

            if (optionButtons != null)
            {
                for (int i = 0; i < optionButtons.Length; i++)
                {
                    if (optionButtons[i] == null) continue;
                    int idx = i;
                    optionButtons[i].onClick.RemoveAllListeners();
                    optionButtons[i].onClick.AddListener(() => OnOptionSelected(idx));
                }
            }
        }

        private static void BindNav(Button btn, string targetScene)
        {
            if (btn == null || string.IsNullOrEmpty(targetScene)) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                SoundEffectManager.PlayTapSound();
                SceneManager.LoadScene(targetScene);
            });
        }

        private void OnOptionSelected(int chosenIndex)
        {
            if (questionAnswered) return;
            questionAnswered = true;

            int qSlot = (int)stage - (int)QuizStage.Question1;
            bool isCorrect = chosenIndex == correctOptionIndex;
            if (qSlot >= 0 && qSlot < SharedAnswersCorrect.Length)
            {
                SharedAnswersCorrect[qSlot] = isCorrect;
            }

            UpdateScoreHud();

            for (int i = 0; i < optionButtons.Length; i++)
            {
                Button btn = optionButtons[i];
                if (btn == null) continue;
                btn.interactable = false;

                Image bg = btn.GetComponent<Image>();
                if (i == chosenIndex && isCorrect)
                {
                    StyleOption(btn, bg, "UI/pill_quiz_correct", new Color(0.08f, 0.25f, 0.08f, 1f), 1f);
                }
                else if (i == chosenIndex)
                {
                    StyleOption(btn, bg, "UI/pill_quiz_wrong", new Color(0.32f, 0.08f, 0.06f, 1f), 1f);
                }
                else if (i == correctOptionIndex)
                {
                    StyleOption(btn, bg, "UI/pill_quiz_correct", new Color(0.08f, 0.25f, 0.08f, 1f), 1f);
                }
                else if (bg != null)
                {
                    bg.color = new Color(1f, 1f, 1f, 0.72f);
                }
            }

            if (isCorrect)
            {
                SoundEffectManager.PlayQuizCorrectSound();
            }
            else
            {
                SoundEffectManager.PlayQuizWrongSound();
            }

            ShowFeedback(isCorrect);
        }

        private static void StyleOption(Button btn, Image bg, string spritePath, Color outlineColor, float alpha)
        {
            if (bg != null)
            {
                Sprite sp = StorybookUI.LoadSprite(spritePath);
                if (sp != null) bg.sprite = sp;
                bg.color = new Color(1f, 1f, 1f, alpha);
            }
            Outline outline = btn.GetComponentInChildren<Outline>(true);
            if (outline != null) outline.effectColor = outlineColor;
        }

        private void ShowFeedback(bool isCorrect)
        {
            if (feedbackOverlay == null) return;

            if (feedbackHeaderBg != null)
            {
                Sprite pill = StorybookUI.LoadSprite(isCorrect ? "UI/pill_quiz_correct" : "UI/pill_quiz_wrong");
                if (pill != null) feedbackHeaderBg.sprite = pill;
            }
            if (feedbackHeaderText != null)
            {
                feedbackHeaderText.text = isCorrect ? correctHeaderLabel : wrongHeaderLabel;
                Outline outline = feedbackHeaderText.GetComponent<Outline>();
                if (outline != null)
                {
                    outline.effectColor = isCorrect
                        ? new Color(0.08f, 0.25f, 0.08f, 1f)
                        : new Color(0.32f, 0.08f, 0.06f, 1f);
                }
            }
            if (feedbackBodyText != null)
            {
                feedbackBodyText.text = isCorrect ? correctFeedbackMessage : wrongFeedbackMessage;
            }

            feedbackOverlay.SetActive(true);
        }

        private void UpdateScoreHud()
        {
            int score = CurrentScore;
            if (topScoreText != null)
            {
                topScoreText.text = string.Format(scoreHudFormat, score);
            }
            if (topScoreFillImage != null)
            {
                topScoreFillImage.fillAmount = Mathf.Clamp01(score / 30f);
            }
        }

        private void PopulateResultsUI()
        {
            int score = CurrentScore;
            int correct = CurrentCorrectCount;

            if (resultsHeaderBg != null)
            {
                Sprite pill = StorybookUI.LoadSprite(score >= 20 ? "UI/pill_quiz_correct" : "UI/pill_quiz_info");
                if (pill != null) resultsHeaderBg.sprite = pill;
            }

            Sprite starGold = StorybookUI.LoadSprite("UI/ui_star_gold");
            Sprite starEmpty = StorybookUI.LoadSprite("UI/ui_star_empty");
            if (resultStars != null)
            {
                for (int i = 0; i < resultStars.Length; i++)
                {
                    if (resultStars[i] == null) continue;
                    bool earned = i < correct;
                    resultStars[i].sprite = earned ? starGold : starEmpty;
                    resultStars[i].color = Color.white;
                }
            }

            if (resultMedalImage != null)
            {
                Sprite medal = StorybookUI.LoadSprite(score >= 20 ? "UI/ui_medal_gold" : "UI/ui_medal_silver");
                if (medal != null) resultMedalImage.sprite = medal;
            }

            if (resultScoreText != null)
            {
                resultScoreText.text = string.Format(resultScoreFormat, score, correct);
            }

            if (resultMessageText != null)
            {
                resultMessageText.text = score >= 30
                    ? highScoreMessage
                    : (score >= 20 ? midScoreMessage : lowScoreMessage);
            }

            if (score < 20)
            {
                SoundEffectManager.PlayQuizLowScoreSound();
            }
            else
            {
                SoundEffectManager.PlayQuizHighScoreSound();
            }
        }
    }
}
