using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    public class SimpleButtonTrigger : MonoBehaviour
    {
        public enum ActionType
        {
            LoadScene2,
            ToggleSettings,
            ToggleSound,
            ExitGame,
            LoadScene,
            ReturnToLevel1,
            ShowQuizScoringInfo,
            ToggleGuideAbout
        }

        public ActionType action = ActionType.LoadScene2;
        public string sceneToLoad = "Scene 2";

        private Vector3 originalScale;
        private bool hasOriginalScale;

        private void Awake()
        {
            CaptureScaleIfValid(transform.localScale);
        }

        private void Start()
        {
            CaptureScaleIfValid(transform.localScale);
            if (GetComponent<Collider2D>() == null)
            {
                gameObject.AddComponent<BoxCollider2D>();
            }
        }

        public void SetBaseScale(Vector3 scale)
        {
            if (scale.sqrMagnitude > 0.0001f)
            {
                originalScale = scale;
                hasOriginalScale = true;
            }
        }

        private void CaptureScaleIfValid(Vector3 scale)
        {
            if (!hasOriginalScale && scale.sqrMagnitude > 0.0001f)
            {
                originalScale = scale;
                hasOriginalScale = true;
            }
        }

        private static bool IsUiBlocked()
        {
            return StorybookUI.IsModalOpen || StorybookUI.IsPointerOverUI();
        }

        private void OnMouseEnter()
        {
            if (IsUiBlocked()) return;
            CaptureScaleIfValid(transform.localScale);
            if (hasOriginalScale) transform.localScale = originalScale * 1.08f;
        }

        private void OnMouseExit()
        {
            if (hasOriginalScale) transform.localScale = originalScale;
        }

        private void OnMouseDown()
        {
            if (IsUiBlocked()) return;
            CaptureScaleIfValid(transform.localScale);
            if (hasOriginalScale) transform.localScale = originalScale * 0.94f;
        }

        private void OnMouseUpAsButton()
        {
            if (hasOriginalScale) transform.localScale = originalScale;
            if (IsUiBlocked()) return;
            ExecuteAction();
        }

        public void ExecuteAction()
        {
            switch (action)
            {
                case ActionType.LoadScene2:
                    SoundEffectManager.PlayTapSound();
                    SceneManager.LoadScene(sceneToLoad);
                    break;

                case ActionType.ToggleSettings:
                case ActionType.ToggleSound:
                    SoundEffectManager.PlayTapSound();
                    SettingsUI.ToggleMenu();
                    break;

                case ActionType.ToggleGuideAbout:
                    SoundEffectManager.PlayTapSound();
                    GuideAboutUI.ToggleMenu();
                    break;

                case ActionType.ExitGame:
                    SoundEffectManager.PlayTapSound();
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                    break;

                case ActionType.LoadScene:
                    if (!string.IsNullOrEmpty(sceneToLoad))
                    {
                        SoundEffectManager.PlayTapSound();
                        SceneManager.LoadScene(sceneToLoad);
                    }
                    break;

                case ActionType.ShowQuizScoringInfo:
                    Scene9QuizController quiz = FindObjectOfType<Scene9QuizController>();
                    if (quiz != null) quiz.ShowScoringInfoModal();
                    break;

                case ActionType.ReturnToLevel1:
                    SoundEffectManager.PlayTapSound();
                    SceneManager.LoadScene("Level 1");
                    break;
            }
        }
    }
}
