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

        [Header("Mode Modal Scroll Narator")]
        public ScrollRect bodyScrollRect;
        public RectTransform scrollContentRect;
        public Image speakerPillImage;
        public Sprite naratorPillSprite;
        public Sprite characterPillSprite;
        public bool autoResizeSpeakerTab = true;
        public GameObject scrollCueGroup;
        public RectTransform scrollCueArrow;
        public Button understoodButton;
        public Text understoodButtonLabel;

        [Header("Teks Default UI")]
        public string defaultSpeakerLabel = "Narator";
        public string continuePromptText = "Ketuk untuk lanjut";
        public string closePromptText = "Ketuk untuk tutup";
        public string replayPromptText = "Ketuk untuk ulangi";

        private Vector2 arrowBasePos;
        private Vector2 scrollCueArrowBasePos;
        private bool basePosInitialized = false;

        private void Awake()
        {
            CacheArrowBasePosition();
        }

        private void CacheArrowBasePosition()
        {
            if (basePosInitialized) return;
            if (advanceArrow != null)
            {
                arrowBasePos = advanceArrow.anchoredPosition;
            }
            if (scrollCueArrow != null)
            {
                scrollCueArrowBasePos = scrollCueArrow.anchoredPosition;
            }
            basePosInitialized = advanceArrow != null || scrollCueArrow != null;
        }

        public void SetSpeaker(string speaker, bool isCharacter)
        {
            string label = string.IsNullOrEmpty(speaker) ? defaultSpeakerLabel : speaker.Trim();
            if (speakerLabel != null)
            {
                speakerLabel.text = label;
            }
            if (speakerPillImage != null)
            {
                Sprite targetSprite = isCharacter ? characterPillSprite : naratorPillSprite;
                if (targetSprite != null)
                {
                    speakerPillImage.sprite = targetSprite;
                    speakerPillImage.color = Color.white;
                }
            }
            if (speakerTabFill != null)
            {
                speakerTabFill.color = isCharacter
                    ? StorybookUI.GreenPrimary
                    : new Color(0.45f, 0.25f, 0.11f, 0.96f);
            }
            if (speakerTabRoot != null && autoResizeSpeakerTab)
            {
                float maxTabW = panelRoot != null && panelRoot.rect.width > 300f
                    ? Mathf.Min(780f, panelRoot.rect.width - 56f)
                    : 680f;
                float fontSize = speakerLabel != null ? speakerLabel.fontSize : 24f;
                float minTabW = speakerPillImage != null
                    ? (fontSize >= 32f ? 344f : 280f)
                    : (fontSize >= 32f ? 280f : 220f);
                float tabHeight = speakerTabRoot.sizeDelta.y > 1f ? speakerTabRoot.sizeDelta.y : 48f;
                float charWidth = Mathf.Max(14.2f, fontSize * 0.60f);
                float horizontalPad = Mathf.Max(68f, fontSize * 2.1f);
                float width = Mathf.Clamp(label.Length * charWidth + horizontalPad, minTabW, maxTabW);
                speakerTabRoot.sizeDelta = new Vector2(width, tabHeight);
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

        public void SetScrollPromptState(bool canUnderstand, bool showScrollCue)
        {
            if (understoodButton != null)
            {
                understoodButton.gameObject.SetActive(canUnderstand);
                understoodButton.interactable = canUnderstand;
            }
            if (scrollCueGroup != null)
            {
                scrollCueGroup.SetActive(showScrollCue);
            }
        }

        public void AnimateAdvanceArrow()
        {
            CacheArrowBasePosition();
            if (advanceArrow == null || advanceCueGroup == null || !advanceCueGroup.activeSelf) return;

            ApplyBobOffset(advanceArrow, arrowBasePos);
        }

        public void AnimateScrollCueArrow()
        {
            CacheArrowBasePosition();
            if (scrollCueArrow == null || scrollCueGroup == null || !scrollCueGroup.activeSelf) return;

            ApplyBobOffset(scrollCueArrow, scrollCueArrowBasePos);
        }

        private static void ApplyBobOffset(RectTransform target, Vector2 basePos)
        {
            float bob = Mathf.Sin(Time.unscaledTime * 5.2f) * 3.5f;
            target.anchoredPosition = basePos + new Vector2(0f, bob);
        }
    }
}
