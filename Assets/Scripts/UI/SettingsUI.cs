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
        private bool updatingFromCode = false;
        private float lastSfxPreviewTime = -10f;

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
                SoundEffectManager.PlayTapSound();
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
                view.closeButton.onClick.AddListener(() =>
                {
                    SoundEffectManager.PlayTapSound();
                    CloseMenu();
                });
            }

            WireBgmControls();
            WireSfxControls();
            RefreshVisibility();
        }

        private void WireBgmControls()
        {
            if (view.bgmMuteButton != null)
            {
                view.bgmMuteButton.onClick.AddListener(() =>
                {
                    SoundEffectManager.PlayTapSound();
                    BGMManager.EnsureInstance().ToggleMute();
                    SyncAudioState();
                });
            }
            if (view.bgmVolDownButton != null)
            {
                view.bgmVolDownButton.onClick.AddListener(() =>
                {
                    SoundEffectManager.PlayTapSound();
                    BGMManager.EnsureInstance().DecreaseVolume(0.1f);
                    SyncAudioState();
                });
            }
            if (view.bgmVolUpButton != null)
            {
                view.bgmVolUpButton.onClick.AddListener(() =>
                {
                    SoundEffectManager.PlayTapSound();
                    BGMManager.EnsureInstance().IncreaseVolume(0.1f);
                    SyncAudioState();
                });
            }
            if (view.bgmVolumeSlider != null)
            {
                view.bgmVolumeSlider.onValueChanged.AddListener(val =>
                {
                    if (updatingFromCode) return;
                    BGMManager.EnsureInstance().SetVolume(val);
                    SyncAudioState();
                });
            }
        }

        private void WireSfxControls()
        {
            if (view.sfxMuteButton != null)
            {
                view.sfxMuteButton.onClick.AddListener(() =>
                {
                    SoundEffectManager sfx = SoundEffectManager.EnsureInstance();
                    sfx.ToggleMute();
                    if (!sfx.isMuted) SoundEffectManager.PlayTapSound();
                    SyncAudioState();
                });
            }
            if (view.sfxVolDownButton != null)
            {
                view.sfxVolDownButton.onClick.AddListener(() =>
                {
                    SoundEffectManager.EnsureInstance().DecreaseVolume(0.1f);
                    SoundEffectManager.PlayTapSound();
                    SyncAudioState();
                });
            }
            if (view.sfxVolUpButton != null)
            {
                view.sfxVolUpButton.onClick.AddListener(() =>
                {
                    SoundEffectManager.EnsureInstance().IncreaseVolume(0.1f);
                    SoundEffectManager.PlayTapSound();
                    SyncAudioState();
                });
            }
            if (view.sfxVolumeSlider != null)
            {
                view.sfxVolumeSlider.onValueChanged.AddListener(val =>
                {
                    if (updatingFromCode) return;
                    SoundEffectManager.EnsureInstance().SetVolume(val);
                    if (Time.unscaledTime - lastSfxPreviewTime >= 0.14f)
                    {
                        lastSfxPreviewTime = Time.unscaledTime;
                        SoundEffectManager.PlayTapSound();
                    }
                    SyncAudioState();
                });
            }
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

            BGMManager bgm = BGMManager.EnsureInstance();
            SyncChannelUI(
                bgm.isMuted,
                bgm.volume,
                view.bgmMuteButton,
                view.bgmMuteLabel,
                view.bgmVolDownButton,
                view.bgmVolUpButton,
                view.bgmVolumeSlider,
                view.bgmVolumeValueText
            );

            SoundEffectManager sfx = SoundEffectManager.EnsureInstance();
            SyncChannelUI(
                sfx.isMuted,
                sfx.volume,
                view.sfxMuteButton,
                view.sfxMuteLabel,
                view.sfxVolDownButton,
                view.sfxVolUpButton,
                view.sfxVolumeSlider,
                view.sfxVolumeValueText
            );
        }

        private void SyncChannelUI(
            bool muted,
            float vol,
            Button muteButton,
            Text muteLabel,
            Button volDownButton,
            Button volUpButton,
            Slider volumeSlider,
            Text volumeValueText)
        {
            if (muteButton != null)
            {
                muteButton.interactable = true;
                Image img = muteButton.GetComponent<Image>();
                if (img != null)
                {
                    Sprite targetSprite = muted ? view.muteMutedSprite : view.muteActiveSprite;
                    if (targetSprite != null) img.sprite = targetSprite;
                    img.color = Color.white;
                }
            }
            if (muteLabel != null)
            {
                muteLabel.text = muted ? view.audioMutedLabel : view.audioActiveLabel;
            }
            if (volDownButton != null) volDownButton.interactable = true;
            if (volUpButton != null) volUpButton.interactable = true;
            if (volumeSlider != null)
            {
                volumeSlider.interactable = true;
                if (Mathf.Abs(volumeSlider.value - vol) > 0.005f)
                {
                    updatingFromCode = true;
                    volumeSlider.value = vol;
                    updatingFromCode = false;
                }
            }
            if (volumeValueText != null)
            {
                volumeValueText.text = $"{Mathf.RoundToInt(vol * 100f)}%";
            }
        }
    }
}
