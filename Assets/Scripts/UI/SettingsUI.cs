using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    public class SettingsUI : MonoBehaviour
    {
        private const string PrefabResourcePath = "UI/Prefabs/SettingsUI";

        private static SettingsUI instance;
        public static bool ShowMenu = false;

        private SettingsUIView view;
        private bool updatingSliderFromCode = false;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(this);
                return;
            }
            instance = this;
            if (transform.parent != null)
            {
                transform.SetParent(null, false);
            }
            DontDestroyOnLoad(gameObject);
            EnsureUI();
        }

        public static void ToggleMenu()
        {
            EnsureInstance();
            if (ShowMenu)
            {
                CloseMenu();
                return;
            }
            OpenMenu();
        }

        public static void OpenMenu()
        {
            EnsureInstance();
            StorybookUI.EnsureEventSystem();
            GuideAboutUI.CloseMenu();
            ShowMenu = true;
            instance.RefreshVisibility();
        }

        public static void CloseMenu()
        {
            ShowMenu = false;
            if (instance != null)
            {
                instance.RefreshVisibility();
            }
        }

        private static void EnsureInstance()
        {
            if (instance != null) return;
            GameObject go = new GameObject("SettingsUI");
            instance = go.AddComponent<SettingsUI>();
        }

        private void Update()
        {
            if (!ShowMenu) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseMenu();
            }
            else
            {
                SyncAudioState();
            }
        }

        private void EnsureUI()
        {
            StorybookUI.EnsureEventSystem();
            if (view != null) return;

            GameObject prefab = Resources.Load<GameObject>(PrefabResourcePath);
            if (prefab == null)
            {
                Debug.LogError($"[SettingsUI] Missing prefab at Resources/{PrefabResourcePath}");
                return;
            }

            GameObject uiObj = Instantiate(prefab, transform);
            uiObj.name = "SettingsUI_Canvas";
            view = uiObj.GetComponent<SettingsUIView>();
            if (view == null) return;

            if (view.closeButton != null)
            {
                view.closeButton.onClick.AddListener(CloseMenu);
            }
            if (view.muteToggleButton != null)
            {
                view.muteToggleButton.onClick.AddListener(() =>
                {
                    if (BGMManager.Instance != null) BGMManager.Instance.ToggleMute();
                    SyncAudioState();
                });
            }
            if (view.volDownButton != null)
            {
                view.volDownButton.onClick.AddListener(() =>
                {
                    if (BGMManager.Instance != null) BGMManager.Instance.DecreaseVolume(0.1f);
                    SyncAudioState();
                });
            }
            if (view.volUpButton != null)
            {
                view.volUpButton.onClick.AddListener(() =>
                {
                    if (BGMManager.Instance != null) BGMManager.Instance.IncreaseVolume(0.1f);
                    SyncAudioState();
                });
            }
            if (view.volumeSlider != null)
            {
                view.volumeSlider.onValueChanged.AddListener(val =>
                {
                    if (updatingSliderFromCode) return;
                    if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(val);
                    SyncAudioState();
                });
            }

            RefreshVisibility();
        }

        private void RefreshVisibility()
        {
            if (view == null || view.rootOverlay == null) return;

            view.rootOverlay.SetActive(ShowMenu);
            if (ShowMenu)
            {
                SyncAudioState();
            }
        }

        private void SyncAudioState()
        {
            if (view == null) return;

            bool disabled = BGMManager.GlobalAudioDisabled;
            bool muted = disabled || (BGMManager.Instance != null && BGMManager.Instance.isMuted);
            float vol = disabled ? 0f : (BGMManager.Instance != null ? BGMManager.Instance.volume : 0f);

            if (view.muteToggleButton != null)
            {
                view.muteToggleButton.interactable = !disabled;
                Image img = view.muteToggleButton.GetComponent<Image>();
                if (img != null)
                {
                    Sprite targetSprite = muted ? view.muteMutedSprite : view.muteActiveSprite;
                    if (targetSprite != null) img.sprite = targetSprite;
                    img.color = Color.white;
                }
            }
            if (view.muteButtonLabel != null)
            {
                view.muteButtonLabel.text = disabled
                    ? view.audioDisabledLabel
                    : (muted ? view.audioMutedLabel : view.audioActiveLabel);
            }
            if (view.volDownButton != null) view.volDownButton.interactable = !disabled;
            if (view.volUpButton != null) view.volUpButton.interactable = !disabled;
            if (view.volumeSlider != null)
            {
                view.volumeSlider.interactable = !disabled;
                if (Mathf.Abs(view.volumeSlider.value - vol) > 0.005f)
                {
                    updatingSliderFromCode = true;
                    view.volumeSlider.value = vol;
                    updatingSliderFromCode = false;
                }
            }
            if (view.volumeValueText != null)
            {
                view.volumeValueText.text = $"{Mathf.RoundToInt(vol * 100f)}%";
            }
        }
    }
}
