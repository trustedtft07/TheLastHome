using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastHome
{
    public class EducationDialogUI : MonoBehaviour
    {
        private const string PrefabResourcePath = "UI/Prefabs/VNDialogueUI";
        private const float BottomScrollThreshold = 0.03f;
        private const float OverflowTolerancePx = 8f;
        private const float KeyboardScrollSpeedPx = 680f;

        private static EducationDialogUI instance;

        private VnDialogueBoxView view;
        private bool isShowing;
        private bool hasUnlockedUnderstood;
        private bool isSyncingScroll;
        private float openTimestamp = -10f;
        private Coroutine scrollResetCoroutine;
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

        private void OnDestroy()
        {
            if (view != null && view.bodyScrollRect != null)
            {
                view.bodyScrollRect.onValueChanged.RemoveListener(OnBodyScrollChanged);
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StopScrollReset();
            isShowing = false;
            hasUnlockedUnderstood = false;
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

            view.AnimateScrollCueArrow();

            if (StorybookUI.IsOverlayMenuOpen || scrollResetCoroutine != null) return;
            if (Time.unscaledTime - openTimestamp < 0.14f) return;

            if (!hasUnlockedUnderstood)
            {
                HandleKeyboardScroll();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape) ||
                Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                Close();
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
            }
            if (view.boxAdvanceButton != null)
            {
                view.boxAdvanceButton.onClick.RemoveAllListeners();
            }
            if (view.understoodButton != null)
            {
                view.understoodButton.onClick.RemoveAllListeners();
                view.understoodButton.onClick.AddListener(HandleUnderstoodClicked);
            }
            if (view.bodyScrollRect != null)
            {
                view.bodyScrollRect.onValueChanged.RemoveListener(OnBodyScrollChanged);
                view.bodyScrollRect.onValueChanged.AddListener(OnBodyScrollChanged);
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

            StopScrollReset();

            Action previousCallback = onClosedCallback;
            onClosedCallback = onClosed;
            if (isShowing && previousCallback != null)
            {
                previousCallback.Invoke();
            }

            isShowing = true;
            hasUnlockedUnderstood = false;
            openTimestamp = Time.unscaledTime;

            view.SetSpeaker(title, IsCharacterTitle(title));
            if (view.pageCounterText != null)
            {
                view.pageCounterText.text = "";
            }
            view.SetAdvanceCue(false);

            string normalized = string.IsNullOrWhiteSpace(message)
                ? ""
                : message.Replace("\r\n", "\n").Replace('\r', '\n').Trim();

            if (view.bodyText != null)
            {
                view.bodyText.text = normalized;
            }

            if (view.rootContainer != null)
            {
                view.rootContainer.SetActive(true);
            }

            SoundEffectManager.PlayInfoPopupSound();

            view.SetScrollPromptState(false, false);
            SyncScrollLayout(resetToTop: true, allowUnlockCheck: false);
            scrollResetCoroutine = StartCoroutine(ResetScrollAfterLayoutRoutine());
        }

        private IEnumerator ResetScrollAfterLayoutRoutine()
        {
            // Tunggu satu frame agar CanvasScaler, ContentSizeFitter, dan text wrapping stabil
            // sebelum mengecek apakah isi narasi melampaui tinggi viewport.
            yield return null;

            scrollResetCoroutine = null;
            SyncScrollLayout(resetToTop: true, allowUnlockCheck: true);
        }

        private void SyncScrollLayout(bool resetToTop, bool allowUnlockCheck)
        {
            if (view == null) return;

            isSyncingScroll = true;
            try
            {
                Canvas.ForceUpdateCanvases();
                if (view.scrollContentRect != null)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(view.scrollContentRect);
                }
                if (view.bodyScrollRect != null && resetToTop)
                {
                    view.bodyScrollRect.StopMovement();
                    view.bodyScrollRect.verticalNormalizedPosition = 1f;
                }
            }
            finally
            {
                isSyncingScroll = false;
            }

            if (allowUnlockCheck)
            {
                ApplyInitialScrollPromptState();
            }
        }

        private void ApplyInitialScrollPromptState()
        {
            if (view == null) return;

            if (view.bodyScrollRect == null || view.understoodButton == null)
            {
                UnlockUnderstood();
                return;
            }

            if (HasScrollableOverflow(out _, out _))
            {
                hasUnlockedUnderstood = false;
                view.SetScrollPromptState(false, true);
                return;
            }

            UnlockUnderstood();
        }

        private void OnBodyScrollChanged(Vector2 _)
        {
            if (!isShowing || isSyncingScroll || hasUnlockedUnderstood || scrollResetCoroutine != null)
            {
                return;
            }
            EvaluateScrollCompletion();
        }

        private void EvaluateScrollCompletion()
        {
            if (view == null || hasUnlockedUnderstood) return;

            if (view.bodyScrollRect == null || view.understoodButton == null)
            {
                UnlockUnderstood();
                return;
            }

            if (!HasScrollableOverflow(out float viewportHeight, out float contentHeight))
            {
                if (viewportHeight > 10f && contentHeight > 1f)
                {
                    UnlockUnderstood();
                }
                return;
            }

            if (view.bodyScrollRect.verticalNormalizedPosition <= BottomScrollThreshold)
            {
                UnlockUnderstood();
            }
        }

        private bool HasScrollableOverflow(out float viewportHeight, out float contentHeight)
        {
            viewportHeight = 0f;
            contentHeight = 0f;
            if (view == null || view.bodyScrollRect == null || view.scrollContentRect == null)
            {
                return false;
            }

            RectTransform viewport = view.bodyScrollRect.viewport != null
                ? view.bodyScrollRect.viewport
                : (RectTransform)view.bodyScrollRect.transform;

            viewportHeight = viewport.rect.height;
            contentHeight = view.scrollContentRect.rect.height;
            return contentHeight > viewportHeight + OverflowTolerancePx;
        }

        private void HandleKeyboardScroll()
        {
            if (view == null || view.bodyScrollRect == null) return;
            if (!HasScrollableOverflow(out float viewportHeight, out float contentHeight)) return;

            float deltaPixels = 0f;
            if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            {
                deltaPixels -= KeyboardScrollSpeedPx * Time.unscaledDeltaTime;
            }
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            {
                deltaPixels += KeyboardScrollSpeedPx * Time.unscaledDeltaTime;
            }
            if (Input.GetKeyDown(KeyCode.PageDown) || Input.GetKeyDown(KeyCode.Space))
            {
                deltaPixels -= viewportHeight * 0.72f;
            }
            if (Input.GetKeyDown(KeyCode.PageUp))
            {
                deltaPixels += viewportHeight * 0.72f;
            }

            if (Mathf.Approximately(deltaPixels, 0f)) return;

            float scrollableRange = Mathf.Max(1f, contentHeight - viewportHeight);
            float nextPos = Mathf.Clamp01(view.bodyScrollRect.verticalNormalizedPosition + deltaPixels / scrollableRange);
            view.bodyScrollRect.StopMovement();
            view.bodyScrollRect.verticalNormalizedPosition = nextPos;
            EvaluateScrollCompletion();
        }

        private void HandleUnderstoodClicked()
        {
            if (!isShowing || StorybookUI.IsOverlayMenuOpen) return;
            if (Time.unscaledTime - openTimestamp < 0.10f) return;
            if (!hasUnlockedUnderstood && view != null && view.understoodButton != null) return;

            Close();
        }

        private void StopScrollReset()
        {
            if (scrollResetCoroutine != null)
            {
                StopCoroutine(scrollResetCoroutine);
                scrollResetCoroutine = null;
            }
        }

        private void Close()
        {
            if (!isShowing) return;

            SoundEffectManager.PlayTapSound();
            StopScrollReset();
            isShowing = false;
            hasUnlockedUnderstood = false;
            if (view != null && view.rootContainer != null)
            {
                view.rootContainer.SetActive(false);
            }

            Action cb = onClosedCallback;
            onClosedCallback = null;
            cb?.Invoke();
        }

        private void UnlockUnderstood()
        {
            hasUnlockedUnderstood = true;
            if (view != null)
            {
                view.SetScrollPromptState(true, false);
            }
        }

        private static bool IsCharacterTitle(string title)
        {
            if (string.IsNullOrEmpty(title)) return false;
            string low = title.ToLowerInvariant();
            return low.Contains("prisbim") || low.Contains("ibu monyet") || low.Contains("pablo");
        }
    }
}
