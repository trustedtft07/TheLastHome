using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    public class EducationDialogUI : MonoBehaviour
    {
        private const string PrefabResourcePath = "UI/Prefabs/VNDialogueUI";
        private const float TypingInterval = 0.018f;
        private const int MaxCharsPerPage = 270;

        private static EducationDialogUI instance;

        private VnDialogueBoxView view;
        private readonly List<string> pages = new List<string>();
        private int pageIndex = 0;
        private bool isShowing = false;
        private bool isTyping = false;
        private float openTimestamp = -10f;
        private Coroutine typingCoroutine;
        private Action onClosedCallback;

        public static bool IsDialogOpen => instance != null && instance.isShowing;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(this);
                return;
            }
            instance = this;
            // DontDestroyOnLoad only works on root GameObjects; scenes may place this under a System parent.
            if (transform.parent != null)
            {
                transform.SetParent(null, false);
            }
            DontDestroyOnLoad(gameObject);
            EnsureUI();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StopTyping();
            isShowing = false;
            onClosedCallback = null;
            if (view != null && view.rootContainer != null)
            {
                view.rootContainer.SetActive(false);
            }
        }

        public static void ShowDialog(string dialogTitle, string dialogMessage, Action onClosed = null)
        {
            EnsureInstance();
            instance.Open(dialogTitle, dialogMessage, onClosed);
        }

        public static void CloseDialog()
        {
            if (instance != null)
            {
                instance.Close();
            }
        }

        private static void EnsureInstance()
        {
            if (instance != null) return;
            GameObject go = new GameObject("EducationDialogUI");
            instance = go.AddComponent<EducationDialogUI>();
        }

        private void Update()
        {
            if (!isShowing || view == null) return;

            view.AnimateAdvanceArrow();

            if (StorybookUI.IsOverlayMenuOpen) return;
            if (Time.unscaledTime - openTimestamp < 0.14f) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Close();
            }
            else if (Input.GetKeyDown(KeyCode.Space) ||
                     Input.GetKeyDown(KeyCode.Return) ||
                     Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                HandleAdvanceInput();
            }
        }

        private void EnsureUI()
        {
            StorybookUI.EnsureEventSystem();
            if (view != null) return;

            GameObject prefab = Resources.Load<GameObject>(PrefabResourcePath);
            if (prefab == null)
            {
                Debug.LogError($"[EducationDialogUI] Missing prefab at Resources/{PrefabResourcePath}");
                return;
            }

            GameObject uiObj = Instantiate(prefab, transform);
            uiObj.name = "EducationDialog_Canvas";
            view = uiObj.GetComponent<VnDialogueBoxView>();
            if (view == null) return;

            if (view.backdropAdvanceButton != null)
            {
                view.backdropAdvanceButton.onClick.RemoveAllListeners();
                view.backdropAdvanceButton.onClick.AddListener(HandleAdvanceInput);
            }
            if (view.boxAdvanceButton != null)
            {
                view.boxAdvanceButton.onClick.RemoveAllListeners();
                view.boxAdvanceButton.onClick.AddListener(HandleAdvanceInput);
                // Let the full-screen backdrop handle clicks when present so minor drags off the panel edge still advance.
                if (view.backdropAdvanceButton != null && view.boxAdvanceButton.targetGraphic != null)
                {
                    view.boxAdvanceButton.targetGraphic.raycastTarget = false;
                }
            }
            if (view.rootContainer != null)
            {
                view.rootContainer.SetActive(false);
            }
        }

        private void Open(string title, string message, Action onClosed)
        {
            EnsureUI();
            if (view == null)
            {
                onClosed?.Invoke();
                return;
            }

            StopTyping();

            Action previousCallback = onClosedCallback;
            onClosedCallback = onClosed;
            if (isShowing && previousCallback != null)
            {
                previousCallback.Invoke();
            }

            pages.Clear();
            pages.AddRange(PaginateMessage(message ?? ""));
            if (pages.Count == 0) pages.Add("");

            pageIndex = 0;
            isShowing = true;
            openTimestamp = Time.unscaledTime;

            view.SetSpeaker(title, IsCharacterTitle(title));
            if (view.rootContainer != null)
            {
                view.rootContainer.SetActive(true);
            }
            DisplayCurrentPage();
        }

        private void DisplayCurrentPage()
        {
            if (view.pageCounterText != null)
            {
                view.pageCounterText.text = pages.Count > 1 ? $"{pageIndex + 1} / {pages.Count}" : "";
            }

            view.SetAdvanceCue(false);
            StopTyping();
            typingCoroutine = StartCoroutine(TypePageRoutine(pages[pageIndex]));
        }

        private IEnumerator TypePageRoutine(string fullText)
        {
            isTyping = true;
            view.bodyText.text = "";

            for (int i = 0; i < fullText.Length; i++)
            {
                view.bodyText.text += fullText[i];
                yield return new WaitForSecondsRealtime(TypingInterval);
            }

            isTyping = false;
            typingCoroutine = null;
            bool isLast = pageIndex >= pages.Count - 1;
            view.SetAdvanceCue(true, isLast ? view.closePromptText : view.continuePromptText);
        }

        private void HandleAdvanceInput()
        {
            if (!isShowing || view == null || StorybookUI.IsOverlayMenuOpen) return;
            if (Time.unscaledTime - openTimestamp < 0.10f) return;

            if (isTyping)
            {
                StopTyping();
                view.bodyText.text = pages[pageIndex];
                bool isLast = pageIndex >= pages.Count - 1;
                view.SetAdvanceCue(true, isLast ? view.closePromptText : view.continuePromptText);
                return;
            }

            if (pageIndex < pages.Count - 1)
            {
                pageIndex++;
                DisplayCurrentPage();
            }
            else
            {
                Close();
            }
        }

        private void StopTyping()
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }
            isTyping = false;
        }

        private void Close()
        {
            if (!isShowing) return;

            StopTyping();
            isShowing = false;
            if (view != null && view.rootContainer != null)
            {
                view.rootContainer.SetActive(false);
            }

            Action cb = onClosedCallback;
            onClosedCallback = null;
            cb?.Invoke();
        }

        private static bool IsCharacterTitle(string title)
        {
            if (string.IsNullOrEmpty(title)) return false;
            string low = title.ToLowerInvariant();
            return low.Contains("prisbim") || low.Contains("ibu monyet") || low.Contains("pablo");
        }

        private static List<string> PaginateMessage(string raw)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrWhiteSpace(raw))
            {
                result.Add("");
                return result;
            }

            string normalized = raw.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
            string[] paragraphs = normalized.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

            string buffer = "";
            for (int p = 0; p < paragraphs.Length; p++)
            {
                string para = paragraphs[p].Trim();
                if (string.IsNullOrEmpty(para)) continue;

                if (para.Length <= MaxCharsPerPage)
                {
                    if (buffer.Length == 0)
                    {
                        buffer = para;
                    }
                    else if (buffer.Length + 2 + para.Length <= MaxCharsPerPage)
                    {
                        buffer = buffer + "\n" + para;
                    }
                    else
                    {
                        result.Add(buffer);
                        buffer = para;
                    }
                    continue;
                }

                if (buffer.Length > 0)
                {
                    result.Add(buffer);
                    buffer = "";
                }

                string[] sentences = SplitIntoSentences(para);
                string current = "";
                for (int s = 0; s < sentences.Length; s++)
                {
                    string piece = sentences[s].Trim();
                    if (string.IsNullOrEmpty(piece)) continue;

                    if (current.Length == 0)
                    {
                        current = piece;
                    }
                    else if (current.Length + 1 + piece.Length <= MaxCharsPerPage)
                    {
                        current = current + " " + piece;
                    }
                    else
                    {
                        result.Add(current);
                        current = piece;
                    }
                }

                if (current.Length > 0)
                {
                    result.Add(current);
                }
            }

            if (buffer.Length > 0)
            {
                result.Add(buffer);
            }

            return result;
        }

        private static string[] SplitIntoSentences(string paragraph)
        {
            List<string> sentences = new List<string>();
            int start = 0;
            for (int i = 0; i < paragraph.Length; i++)
            {
                char ch = paragraph[i];
                bool isLineBreak = ch == '\n';
                bool isPunctEnd = (ch == '.' || ch == '!' || ch == '?') &&
                                  (i + 1 >= paragraph.Length || char.IsWhiteSpace(paragraph[i + 1]));

                if (isLineBreak || isPunctEnd)
                {
                    int len = i - start + (isLineBreak ? 0 : 1);
                    if (len > 0)
                    {
                        string sub = paragraph.Substring(start, len).Trim();
                        if (!string.IsNullOrEmpty(sub)) sentences.Add(sub);
                    }
                    start = i + 1;
                }
            }

            if (start < paragraph.Length)
            {
                string tail = paragraph.Substring(start).Trim();
                if (!string.IsNullOrEmpty(tail)) sentences.Add(tail);
            }

            return sentences.ToArray();
        }
    }
}
