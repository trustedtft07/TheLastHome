using UnityEngine;

namespace TheLastHome
{
    public class GuideAboutUI : MonoBehaviour
    {
        private const string PrefabResourcePath = "UI/Prefabs/GuideAboutUI";

        private static GuideAboutUI instance;
        public static bool ShowMenu = false;

        private GuideAboutUIView view;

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
                view.closeButton.onClick.AddListener(CloseMenu);
            }

            RefreshVisibility();
        }

        private void RefreshVisibility()
        {
            if (view == null || view.rootOverlay == null) return;

            view.rootOverlay.SetActive(ShowMenu);
            if (ShowMenu && view.contentScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                view.contentScrollRect.verticalNormalizedPosition = 1f;
            }
        }
    }
}
