using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TheLastHome
{
    public static class StorybookUI
    {
        public static readonly Color ParchmentMuted = new Color(0.937f, 0.890f, 0.784f, 1f);
        public static readonly Color ParchmentSelected = new Color(0.898f, 0.824f, 0.682f, 1f);
        public static readonly Color WoodRim = new Color(0.427f, 0.231f, 0.102f, 1f);
        public static readonly Color HudBg = new Color(0.227f, 0.133f, 0.063f, 0.94f);

        public static readonly Color InkPrimary = new Color(0.149f, 0.082f, 0.035f, 1f);
        public static readonly Color InkIvory = new Color(1f, 0.992f, 0.969f, 1f);
        public static readonly Color InkWarmIvory = new Color(1f, 0.973f, 0.925f, 1f);

        public static readonly Color GreenPrimary = new Color(0.133f, 0.369f, 0.165f, 1f);
        public static readonly Color GreenHover = new Color(0.106f, 0.294f, 0.133f, 1f);
        public static readonly Color WalnutBtn = new Color(0.349f, 0.200f, 0.098f, 1f);
        public static readonly Color WalnutHover = new Color(0.278f, 0.157f, 0.078f, 1f);

        public static readonly Color ChipIdleBg = new Color(0.32f, 0.19f, 0.10f, 0.88f);
        public static readonly Color ChipIdleInk = new Color(0.95f, 0.89f, 0.80f, 0.92f);

        public static bool IsOverlayMenuOpen =>
            SettingsUI.ShowMenu || GuideAboutUI.ShowMenu;

        public static bool IsModalOpen =>
            EducationDialogUI.IsDialogOpen ||
            IsOverlayMenuOpen ||
            Scene4ClueManager.IsCompletionModalOpen ||
            Scene9QuizController.IsModalOpen;

        public static Sprite LoadSprite(string resourcePath)
        {
            return Resources.Load<Sprite>(resourcePath);
        }

        public static void EnsureEventSystem()
        {
            EventSystem existing = Object.FindObjectOfType<EventSystem>();
            if (existing != null)
            {
                if (!existing.enabled) existing.enabled = true;
                if (existing.GetComponent<BaseInputModule>() == null)
                {
                    existing.gameObject.AddComponent<StandaloneInputModule>();
                }
                return;
            }

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();
        }

        public static bool IsPointerOverUI()
        {
            EventSystem es = EventSystem.current;
            if (es == null) return false;
            if (es.IsPointerOverGameObject()) return true;

            for (int i = 0; i < Input.touchCount; i++)
            {
                if (es.IsPointerOverGameObject(Input.GetTouch(i).fingerId)) return true;
            }
            return false;
        }

        public static void ApplyButtonColors(Button btn, Color bgColor, Color hoverColor, Color textColor)
        {
            if (btn == null) return;

            Image img = btn.GetComponent<Image>();
            if (img != null) img.color = bgColor;

            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = MultiplyTint(bgColor, hoverColor);
            cb.pressedColor = new Color(0.86f, 0.86f, 0.86f, 1f);
            cb.selectedColor = cb.highlightedColor;
            btn.colors = cb;

            Text txt = btn.GetComponentInChildren<Text>(true);
            if (txt != null) txt.color = textColor;
        }

        public static void ApplyChipState(Image bg, Image checkIcon, Text label, bool completed)
        {
            if (bg != null)
            {
                bg.color = completed ? GreenPrimary : ChipIdleBg;
            }
            if (checkIcon != null)
            {
                checkIcon.gameObject.SetActive(completed);
            }
            if (label != null)
            {
                label.color = completed ? InkIvory : ChipIdleInk;
            }
        }

        private static Color MultiplyTint(Color baseCol, Color targetCol)
        {
            float r = baseCol.r > 0.01f ? targetCol.r / baseCol.r : 0.9f;
            float g = baseCol.g > 0.01f ? targetCol.g / baseCol.g : 0.9f;
            float b = baseCol.b > 0.01f ? targetCol.b / baseCol.b : 0.9f;
            return new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
        }
    }
}
