using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    public class GuideAboutUI : MonoBehaviour
    {
        private enum InfoTab
        {
            GuideAbout,
            Credits
        }

        private const string PrefabResourcePath = "UI/Prefabs/GuideAboutUI";

        private static readonly Color ActiveTabOutlineColor = new Color(0.090f, 0.259f, 0.102f, 1f);
        private static readonly Color ActiveTabFillColor = new Color(0.200f, 0.510f, 0.192f, 1f);
        private static readonly Color IdleTabOutlineColor = new Color(0.561f, 0.380f, 0.200f, 1f);
        private static readonly Color IdleTabFillColor = new Color(0.878f, 0.812f, 0.671f, 1f);
        private static readonly Color IdleTabInkColor = new Color(0.239f, 0.129f, 0.051f, 1f);

        private static GuideAboutUI instance;
        public static bool ShowMenu = false;

        private GuideAboutUIView view;
        private InfoTab activeTab = InfoTab.GuideAbout;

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
            SettingsUI.CloseMenu();
            ShowMenu = true;
            instance.activeTab = InfoTab.GuideAbout;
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
            GameObject go = new GameObject("GuideAboutUI");
            instance = go.AddComponent<GuideAboutUI>();
        }

        private void Update()
        {
            if (ShowMenu && Input.GetKeyDown(KeyCode.Escape))
            {
                SoundEffectManager.PlayTapSound();
                CloseMenu();
            }
        }

        private void EnsureUI()
        {
            StorybookUI.EnsureEventSystem();
            if (view != null) return;

            GameObject prefab = Resources.Load<GameObject>(PrefabResourcePath);
            if (prefab == null)
            {
                Debug.LogError($"[GuideAboutUI] Missing prefab at Resources/{PrefabResourcePath}");
                return;
            }

            GameObject uiObj = Instantiate(prefab, transform);
            uiObj.name = "GuideAboutUI_Canvas";
            view = uiObj.GetComponent<GuideAboutUIView>();
            if (view == null) return;

            if (view.closeButton != null)
            {
                view.closeButton.onClick.AddListener(() =>
                {
                    SoundEffectManager.PlayTapSound();
                    CloseMenu();
                });
            }
            if (view.guideTabButton != null)
            {
                view.guideTabButton.onClick.AddListener(() => SelectTab(InfoTab.GuideAbout));
            }
            if (view.creditsTabButton != null)
            {
                view.creditsTabButton.onClick.AddListener(() => SelectTab(InfoTab.Credits));
            }

            RefreshVisibility();
        }

        private void SelectTab(InfoTab tab)
        {
            if (activeTab == tab) return;
            SoundEffectManager.PlayTapSound();
            activeTab = tab;
            ApplyTabState(resetScroll: true);
        }

        private void RefreshVisibility()
        {
            if (view == null || view.rootOverlay == null) return;

            view.rootOverlay.SetActive(ShowMenu);
            ApplyTabState(resetScroll: ShowMenu);
        }

        private void ApplyTabState(bool resetScroll)
        {
            if (view == null) return;

            bool isCredits = activeTab == InfoTab.Credits;
            if (view.guideAboutGroup != null) view.guideAboutGroup.SetActive(!isCredits);
            if (view.creditsGroup != null) view.creditsGroup.SetActive(isCredits);

            ApplyTabVisuals(
                view.guideTabOutline,
                view.guideTabFill,
                view.guideTabLabel,
                view.guideTabLabelOutline,
                !isCredits);
            ApplyTabVisuals(
                view.creditsTabOutline,
                view.creditsTabFill,
                view.creditsTabLabel,
                view.creditsTabLabelOutline,
                isCredits);

            if (!resetScroll || view.contentScrollRect == null) return;

            Canvas.ForceUpdateCanvases();
            GameObject activeGroup = isCredits ? view.creditsGroup : view.guideAboutGroup;
            if (activeGroup != null)
            {
                RectTransform groupRt = activeGroup.GetComponent<RectTransform>();
                if (groupRt != null)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(groupRt);
                }
            }
            if (view.contentScrollRect.content != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(view.contentScrollRect.content);
            }
            view.contentScrollRect.verticalNormalizedPosition = 1f;
        }

        private static void ApplyTabVisuals(Image outline, Image fill, Text label, Outline labelOutline, bool isActive)
        {
            if (outline != null)
            {
                outline.color = isActive ? ActiveTabOutlineColor : IdleTabOutlineColor;
            }
            if (fill != null)
            {
                fill.color = isActive ? ActiveTabFillColor : IdleTabFillColor;
            }
            if (label != null)
            {
                label.color = isActive ? StorybookUI.InkIvory : IdleTabInkColor;
            }
            if (labelOutline != null)
            {
                labelOutline.enabled = isActive;
            }
        }
    }
}
