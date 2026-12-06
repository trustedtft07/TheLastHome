using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    public class VnDialogueBoxView : MonoBehaviour
    {
        [Header("Referensi UI Kotak Dialog")]
        public GameObject rootContainer;
        public Button backdropAdvanceButton;
        public Button boxAdvanceButton;
        public RectTransform panelRoot;
        public RectTransform speakerTabRoot;
        public Image speakerTabFill;
        public Text speakerLabel;
        public Text pageCounterText;
        public Text bodyText;
        public GameObject advanceCueGroup;
        public Text advanceHintText;
        public RectTransform advanceArrow;

        [Header("Teks Default UI")]
        public string defaultSpeakerLabel = "Narator";
        public string continuePromptText = "Ketuk untuk lanjut";
        public string closePromptText = "Ketuk untuk tutup";
        public string replayPromptText = "Ketuk untuk ulangi";

        private Vector2 arrowBasePos;
        private bool basePosInitialized = false;

        private void Awake()
        {
            CacheArrowBasePosition();
        }

        private void CacheArrowBasePosition()
        {
            if (basePosInitialized || advanceArrow == null) return;
            arrowBasePos = advanceArrow.anchoredPosition;
            basePosInitialized = true;
        }

        public void SetSpeaker(string speaker, bool isCharacter)
        {
            string label = string.IsNullOrEmpty(speaker) ? defaultSpeakerLabel : speaker.Trim();
            if (speakerLabel != null)
            {
                speakerLabel.text = label;
            }
            if (speakerTabFill != null)
            {
                speakerTabFill.color = isCharacter
                    ? StorybookUI.GreenPrimary
                    : new Color(0.45f, 0.25f, 0.11f, 0.96f);
            }
            if (speakerTabRoot != null)
            {
                float maxTabW = panelRoot != null && panelRoot.rect.width > 300f
                    ? Mathf.Min(700f, panelRoot.rect.width - 56f)
                    : 640f;
                float width = Mathf.Clamp(label.Length * 14.2f + 64f, 200f, maxTabW);
                speakerTabRoot.sizeDelta = new Vector2(width, 48f);
            }
        }

        public void SetAdvanceCue(bool visible, string promptText = null)
        {
            if (advanceCueGroup != null)
            {
                advanceCueGroup.SetActive(visible);
            }
            if (advanceHintText != null && promptText != null)
            {
                advanceHintText.text = promptText;
            }
        }

        public void AnimateAdvanceArrow()
        {
            CacheArrowBasePosition();
            if (advanceArrow == null || advanceCueGroup == null || !advanceCueGroup.activeSelf) return;

            float bob = Mathf.Sin(Time.unscaledTime * 5.2f) * 3.5f;
            advanceArrow.anchoredPosition = arrowBasePos + new Vector2(0f, bob);
        }
    }
}
