using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    public class Scene6PabloIntroController : MonoBehaviour
    {
        [Header("Karakter Pablo")]
        public Transform pabloTransform;
        public float typingSpeed = 0.032f;

        [Header("Referensi UI Scene")]
        public VnDialogueBoxView dialogueView;
        public GameObject nextButtonObject;

        [Header("Data Dialog")]
        public string speakerName = "Pablo";
        [TextArea(2, 4)]
        public string[] customLines;

        private int currentLineIndex = 0;
        private Vector3 pabloBasePos;
        private Vector3 nextButtonBaseScale = Vector3.one;
        private bool isSpeaking = false;
        private bool isTyping = false;
        private bool finishedAllLines = false;
        private bool nextButtonShown = false;
        private Coroutine typingCoroutine;

        private void Start()
        {
            StorybookUI.EnsureEventSystem();

            if (pabloTransform != null) pabloBasePos = pabloTransform.position;

            if (nextButtonObject == null) nextButtonObject = GameObject.Find("tombol lanjutkan");
            if (nextButtonObject != null)
            {
                nextButtonBaseScale = nextButtonObject.transform.localScale;
                nextButtonObject.SetActive(false);
            }

            if (dialogueView != null)
            {
                dialogueView.SetSpeaker(speakerName, true);
                if (dialogueView.boxAdvanceButton != null)
                {
                    dialogueView.boxAdvanceButton.onClick.RemoveAllListeners();
                    dialogueView.boxAdvanceButton.onClick.AddListener(HandleBoxClick);
                }
            }

            if (SceneStoryProgress.IsDialogueSeen(SceneManager.GetActiveScene().name) &&
                customLines != null &&
                customLines.Length > 0)
            {
                currentLineIndex = customLines.Length - 1;
                CompleteCurrentLine(instantNext: true);
            }
            else
            {
                StartCoroutine(BeginDialogueRoutine());
            }
        }

        private void Update()
        {
            UpdatePabloIdleMotion();
            if (dialogueView != null) dialogueView.AnimateAdvanceArrow();

            if (StorybookUI.IsOverlayMenuOpen || EducationDialogUI.IsDialogOpen) return;

            if (Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                HandleBoxClick();
            }
        }

        private void UpdatePabloIdleMotion()
        {
            if (pabloTransform == null) return;

            if (isSpeaking)
            {
                float waveTilt = Mathf.Sin(Time.time * 4.2f) * 2.2f;
                float talkBob = Mathf.Abs(Mathf.Sin(Time.time * 5.4f)) * 0.03f;
                pabloTransform.rotation = Quaternion.Euler(0f, 0f, waveTilt);
                pabloTransform.position = pabloBasePos + new Vector3(0f, talkBob, 0f);
            }
            else
            {
                pabloTransform.rotation = Quaternion.Lerp(pabloTransform.rotation, Quaternion.identity, Time.deltaTime * 6f);
                pabloTransform.position = Vector3.Lerp(pabloTransform.position, pabloBasePos, Time.deltaTime * 6f);
            }
        }

        private IEnumerator BeginDialogueRoutine()
        {
            yield return new WaitForSeconds(0.2f);
            if (customLines == null || customLines.Length == 0)
            {
                RevealNextButton();
                yield break;
            }
            ShowLine(0);
        }

        private void ShowLine(int index)
        {
            if (customLines == null || customLines.Length == 0 || dialogueView == null) return;

            currentLineIndex = Mathf.Clamp(index, 0, customLines.Length - 1);
            finishedAllLines = false;

            if (dialogueView.pageCounterText != null)
            {
                dialogueView.pageCounterText.text = $"{currentLineIndex + 1} / {customLines.Length}";
            }

            dialogueView.SetAdvanceCue(false);
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypeLineRoutine(customLines[currentLineIndex]));
        }

        private IEnumerator TypeLineRoutine(string line)
        {
            isTyping = true;
            isSpeaking = true;
            dialogueView.bodyText.text = "";

            float speed = Mathf.Clamp(typingSpeed, 0.015f, 0.045f);
            for (int c = 0; c < line.Length; c++)
            {
                dialogueView.bodyText.text += line[c];
                yield return new WaitForSeconds(speed);
            }

            CompleteCurrentLine();
        }

        private void CompleteCurrentLine(bool instantNext = false)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }

            isTyping = false;
            isSpeaking = false;
            dialogueView.bodyText.text = customLines[currentLineIndex];
            if (dialogueView.pageCounterText != null)
            {
                dialogueView.pageCounterText.text = $"{currentLineIndex + 1} / {customLines.Length}";
            }

            bool isLast = currentLineIndex >= customLines.Length - 1;
            if (isLast)
            {
                finishedAllLines = true;
                SceneStoryProgress.MarkDialogueSeen(SceneManager.GetActiveScene().name);
                dialogueView.SetAdvanceCue(false);
                RevealNextButton(instantNext);
            }
            else
            {
                dialogueView.SetAdvanceCue(true, dialogueView.continuePromptText);
            }
        }

        private void HandleBoxClick()
        {
            if (StorybookUI.IsOverlayMenuOpen || EducationDialogUI.IsDialogOpen) return;
            if (customLines == null || customLines.Length == 0) return;

            if (isTyping)
            {
                SoundEffectManager.PlayTapSound();
                CompleteCurrentLine();
                return;
            }

            if (!finishedAllLines && currentLineIndex < customLines.Length - 1)
            {
                SoundEffectManager.PlayTapSound();
                ShowLine(currentLineIndex + 1);
            }
        }

        private void RevealNextButton(bool instant = false)
        {
            if (nextButtonShown || nextButtonObject == null) return;
            nextButtonShown = true;

            if (instant)
            {
                StorybookUI.RevealObjectImmediate(nextButtonObject, nextButtonBaseScale);
                return;
            }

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
    }
}
