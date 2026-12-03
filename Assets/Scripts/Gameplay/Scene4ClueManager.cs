using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastHome
{
    public class Scene4ClueManager : MonoBehaviour
    {
        public static Scene4ClueManager Instance { get; private set; }

        [Header("Status Penemuan Petunjuk (0/3)")]
        public bool clueAppleFound = false;
        public bool clueBranchFound = false;
        public bool clueFootprintFound = false;

        [Header("Referensi UI Scene")]
        public Text hudCountText;
        public Text hudHintSubText;
        public Image appleChipBg;
        public Image appleCheckIcon;
        public Text appleLabelText;
        public Image branchChipBg;
        public Image branchCheckIcon;
        public Text branchLabelText;
        public Image footprintChipBg;
        public Image footprintCheckIcon;
        public Text footprintLabelText;

        public GameObject statusBannerPanel;
        public Text statusBannerText;
        public GameObject completionModal;
        public Button btnCloseModal;
        public Button btnContinueReunion;

        [Header("Template Teks UI")]
        public string progressTitleFormat = "Petunjuk Ibu Prisbim: {0} / 3";
        public string completeTitleText = "Semua Petunjuk Ditemukan (3 / 3)";
        public string progressHintText = "Cari & ketuk 3 objek berkilau di sekitar hutan";
        public string completeHintText = "Semua petunjuk terkumpul. Lanjut bertemu Ibu!";
        public string foundBannerFormat = "Petunjuk ditemukan: {0} / 3. Terus cari jejak lainnya.";

        [Header("Referensi Tombol Lanjut Scene 5")]
        public GameObject continueButton;
        public string nextSceneName = "Scene 5";

        private Coroutine bannerCoroutine;
        private bool completionTriggered = false;
        private int completionOpenedFrame = -1;

        public static bool IsCompletionModalOpen => Instance != null && Instance.completionModal != null && Instance.completionModal.activeSelf;
        public int TotalFound => (clueAppleFound ? 1 : 0) + (clueBranchFound ? 1 : 0) + (clueFootprintFound ? 1 : 0);

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            StorybookUI.EnsureEventSystem();

            if (continueButton == null) continueButton = GameObject.Find("tombol lanjutkan");
            if (continueButton != null) continueButton.SetActive(false);
            if (statusBannerPanel != null) statusBannerPanel.SetActive(false);
            if (completionModal != null) completionModal.SetActive(false);

            if (btnCloseModal != null)
            {
                btnCloseModal.onClick.RemoveAllListeners();
                btnCloseModal.onClick.AddListener(() =>
                {
                    if (completionModal != null) completionModal.SetActive(false);
                });
            }
            if (btnContinueReunion != null)
            {
                btnContinueReunion.onClick.RemoveAllListeners();
                btnContinueReunion.onClick.AddListener(OnClickContinueToNextScene);
            }

            UpdateHUD();
        }

        private void Update()
        {
            if (completionModal != null &&
                completionModal.activeSelf &&
                !StorybookUI.IsOverlayMenuOpen &&
                Time.frameCount != completionOpenedFrame &&
                Input.GetKeyDown(KeyCode.Escape))
            {
                completionModal.SetActive(false);
            }
        }

        public void RegisterClue(string clueType)
        {
            bool changed = false;
            switch (clueType)
            {
                case "Buah":
                    if (!clueAppleFound) { clueAppleFound = true; changed = true; }
                    break;
                case "CabangPohon":
                    if (!clueBranchFound) { clueBranchFound = true; changed = true; }
                    break;
                case "JejakKaki":
                    if (!clueFootprintFound) { clueFootprintFound = true; changed = true; }
                    break;
            }

            if (!changed) return;
            UpdateHUD();

            if (TotalFound < 3)
            {
                ShowTemporaryBanner(string.Format(foundBannerFormat, TotalFound));
            }
        }

        public void NotifyClueDialogClosed()
        {
            if (TotalFound < 3 || completionTriggered) return;

            completionTriggered = true;
            completionOpenedFrame = Time.frameCount;
            if (continueButton != null) continueButton.SetActive(true);
            if (completionModal != null) completionModal.SetActive(true);
        }

        private void UpdateHUD()
        {
            bool allFound = TotalFound >= 3;
            if (hudCountText != null)
            {
                hudCountText.text = allFound ? completeTitleText : string.Format(progressTitleFormat, TotalFound);
            }
            if (hudHintSubText != null)
            {
                hudHintSubText.text = allFound ? completeHintText : progressHintText;
            }

            ApplyChip(appleChipBg, appleCheckIcon, appleLabelText, clueAppleFound);
            ApplyChip(branchChipBg, branchCheckIcon, branchLabelText, clueBranchFound);
            ApplyChip(footprintChipBg, footprintCheckIcon, footprintLabelText, clueFootprintFound);
        }

        private static void ApplyChip(Image bg, Image checkIcon, Text label, bool found)
        {
            StorybookUI.ApplyChipState(bg, checkIcon, label, found);
            if (label != null)
            {
                RectTransform rt = label.rectTransform;
                rt.offsetMin = new Vector2(found ? 34f : 10f, 2f);
                rt.offsetMax = new Vector2(-10f, -2f);
            }
        }

        private void ShowTemporaryBanner(string message)
        {
            if (statusBannerPanel == null || statusBannerText == null) return;
            statusBannerText.text = message;
            statusBannerPanel.SetActive(true);

            if (bannerCoroutine != null) StopCoroutine(bannerCoroutine);
            bannerCoroutine = StartCoroutine(HideBannerAfterDelay());
        }

        private IEnumerator HideBannerAfterDelay()
        {
            yield return new WaitForSeconds(3.2f);
            if (statusBannerPanel != null) statusBannerPanel.SetActive(false);
        }

        public void OnClickContinueToNextScene()
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
