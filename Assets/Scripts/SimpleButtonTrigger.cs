using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    public class SimpleButtonTrigger : MonoBehaviour
    {
        public enum ActionType
        {
            LoadScene2,       // Untuk tombol play -> Pindah ke Scene 2
            ToggleSettings,   // Untuk tombol pengaturan -> Buka/tutup panel pengaturan
            ToggleSound,      // Untuk tombol suara -> Buka kontrol suara / volume
            ExitGame,         // Untuk tombol kekiri -> Keluar dari Game
            LoadScene,        // Pindah ke scene tertentu sesuai sceneToLoad
            ReturnToLevel1,   // Kembali ke Level 1 (Menu Utama)
            ShowQuizScoringInfo // Buka popup Info Penilaian pada Scene9QuizController
        }

        public ActionType action = ActionType.LoadScene2;
        public string sceneToLoad = "Scene 2";

        private Vector3 initialScale;

        private void Start()
        {
            initialScale = transform.localScale;

            // Pastikan objek memiliki BoxCollider2D agar bisa mendeteksi klik mouse
            if (GetComponent<Collider2D>() == null)
            {
                gameObject.AddComponent<BoxCollider2D>();
            }
        }

        private void OnMouseEnter()
        {
            transform.localScale = initialScale * 1.08f;
        }

        private void OnMouseExit()
        {
            transform.localScale = initialScale;
        }

        private void OnMouseDown()
        {
            transform.localScale = initialScale * 0.95f;
        }

        private void OnMouseUpAsButton()
        {
            transform.localScale = initialScale;
            ExecuteAction();
        }

        public void ExecuteAction()
        {
            switch (action)
            {
                case ActionType.LoadScene2:
                    Debug.Log("[Game] Tombol Play diklik! Membuka Scene 2...");
                    SceneManager.LoadScene(sceneToLoad);
                    break;

                case ActionType.ToggleSettings:
                    Debug.Log("[Game] Tombol Pengaturan diklik!");
                    SettingsUI.OpenSettingsTab(SettingsUI.Tab.General);
                    break;

                case ActionType.ToggleSound:
                    Debug.Log("[Game] Tombol Speaker Suara diklik! Membuka Kontrol Suara...");
                    SettingsUI.OpenSettingsTab(SettingsUI.Tab.Audio);
                    break;

                case ActionType.ExitGame:
                    Debug.Log("[Game] Tombol Keluar (kekiri) diklik!");
                    ExitGameHelper();
                    break;

                case ActionType.LoadScene:
                    Debug.Log($"[Game] Membuka scene: {sceneToLoad}...");
                    SceneManager.LoadScene(sceneToLoad);
                    break;

                case ActionType.ShowQuizScoringInfo:
                    SoundEffectManager.PlayTapSound();
                    Scene9QuizController quiz = FindObjectOfType<Scene9QuizController>();
                    if (quiz != null)
                    {
                        quiz.ShowScoringInfoModal();
                    }
                    break;

                case ActionType.ReturnToLevel1:
                    Debug.Log("[Game] Kembali ke Level 1 (Menu Utama)...");
                    SceneManager.LoadScene("Level 1");
                    break;
            }
        }

        private void ExitGameHelper()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
