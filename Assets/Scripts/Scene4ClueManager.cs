using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    /// <summary>
    /// Mengelola game pencarian jejak di Scene 4 (Apel, Ranting, Jejak Kaki).
    /// - Menampilkan HUD progres pencarian jejak secara otomatis (0/3) di kiri atas layar.
    /// - Menampilkan gambar ikon asli Apel, Ranting, dan Jejak Kaki di sebelah masing-masing nama.
    /// - Begitu ketiga objek ditemukan, langsung otomatis pindah ke Scene 5 tanpa memencet tombol apapun.
    /// </summary>
    public class Scene4ClueManager : MonoBehaviour
    {
        public static Scene4ClueManager Instance { get; private set; }

        [Header("Status Petunjuk")]
        public bool clueAppleFound = false;
        public bool clueBranchFound = false;
        public bool clueFootprintFound = false;

        [Header("Ikon Gambar Petunjuk (Otomatis dari Scene jika kosong)")]
        public Sprite appleIconSprite;
        public Sprite branchIconSprite;
        public Sprite footprintIconSprite;

        [Header("Referensi Opsional")]
        public GameObject continueButton;
        public string nextSceneName = "Scene 5";

        private Text hudProgressText;
        private Text hudStatusBannerText;
        private Image appleIconImg;
        private Image branchIconImg;
        private Image footprintIconImg;
        private Text appleLabelText;
        private Text branchLabelText;
        private Text footprintLabelText;
        private bool isTransitioning = false;

        public int TotalFound => (clueAppleFound ? 1 : 0) + (clueBranchFound ? 1 : 0) + (clueFootprintFound ? 1 : 0);

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (continueButton != null)
            {
                continueButton.SetActive(false);
            }

            LoadClueSpritesFromScene();
            CreateClueTrackerHUD();
            UpdateHUD();
        }

        private void LoadClueSpritesFromScene()
        {
            var items = FindObjectsOfType<Scene4ClueItem>();
            foreach (var item in items)
            {
                var sr = item.GetComponent<SpriteRenderer>();
                if (sr == null || sr.sprite == null) continue;

                switch (item.clueType)
                {
                    case Scene4ClueItem.ClueType.Buah:
                        if (appleIconSprite == null) appleIconSprite = sr.sprite;
                        break;
                    case Scene4ClueItem.ClueType.CabangPohon:
                        if (branchIconSprite == null) branchIconSprite = sr.sprite;
                        break;
                    case Scene4ClueItem.ClueType.JejakKaki:
                        if (footprintIconSprite == null) footprintIconSprite = sr.sprite;
                        break;
                }
            }
        }

        public void RegisterClue(string clueType)
        {
            if (isTransitioning) return;

            bool newlyFound = false;
            switch (clueType.ToLower())
            {
                case "apple":
                case "buah":
                    if (!clueAppleFound) { clueAppleFound = true; newlyFound = true; }
                    break;
                case "branch":
                case "ranting":
                case "cabang":
                case "cabangpohon":
                    if (!clueBranchFound) { clueBranchFound = true; newlyFound = true; }
                    break;
                case "footprint":
                case "jejak":
                case "jejakkaki":
                    if (!clueFootprintFound) { clueFootprintFound = true; newlyFound = true; }
                    break;
            }

            if (!newlyFound) return;

            UpdateHUD();

            if (clueAppleFound && clueBranchFound && clueFootprintFound)
            {
                OnAllCluesDiscovered();
            }
            else
            {
                int remaining = 3 - TotalFound;
                ShowTemporaryBanner($"Bagus! Cari {remaining} petunjuk lagi untuk bertemu Ibu Prisbim.");
            }
        }

        private void UpdateHUD()
        {
            if (hudProgressText != null)
            {
                hudProgressText.text = $"Jejak Ibu Ditemukan: {TotalFound} / 3";
            }

            UpdateSlotVisual(appleIconImg, appleLabelText, clueAppleFound);
            UpdateSlotVisual(branchIconImg, branchLabelText, clueBranchFound);
            UpdateSlotVisual(footprintIconImg, footprintLabelText, clueFootprintFound);
        }

        private void UpdateSlotVisual(Image icon, Text label, bool found)
        {
            if (icon != null)
            {
                // Saat belum ketemu agak redup, saat sudah ketemu menyala cerah penuh
                icon.color = found ? Color.white : new Color(1f, 1f, 1f, 0.55f);
            }
            if (label != null)
            {
                label.color = found ? new Color(0.48f, 1f, 0.54f, 1f) : Color.white;
            }
        }

        private void OnAllCluesDiscovered()
        {
            isTransitioning = true;
            SoundEffectManager.PlayAllCluesCompleteSound();
            ShowTemporaryBanner("Semua jejak ditemukan! (3 / 3)");

            StartCoroutine(ShowCompletionMessageRoutine());
        }

        private IEnumerator ShowCompletionMessageRoutine()
        {
            yield return new WaitForSeconds(0.85f);
            ShowCompletionPopup();
        }

        private void ShowCompletionPopup()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }

            GameObject popupCanvasGo = new GameObject("Scene4CompletionPopup_Canvas");
            Canvas popupCanvas = popupCanvasGo.AddComponent<Canvas>();
            popupCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            popupCanvas.sortingOrder = 100;

            CanvasScaler scaler = popupCanvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            popupCanvasGo.AddComponent<GraphicRaycaster>();
            Font uiFont = LoadSharpUIFont();

            // Latar belakang redup
            GameObject overlayGo = new GameObject("Overlay");
            overlayGo.transform.SetParent(popupCanvasGo.transform, false);
            RectTransform overlayRect = overlayGo.AddComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;
            Image overlayImg = overlayGo.AddComponent<Image>();
            overlayImg.color = new Color(0f, 0f, 0f, 0.62f);

            // Papan pengumuman di tengah layar
            GameObject boxGo = new GameObject("CompletionBox");
            boxGo.transform.SetParent(popupCanvasGo.transform, false);
            RectTransform boxRect = boxGo.AddComponent<RectTransform>();
            boxRect.anchorMin = new Vector2(0.5f, 0.5f);
            boxRect.anchorMax = new Vector2(0.5f, 0.5f);
            boxRect.pivot = new Vector2(0.5f, 0.5f);
            boxRect.sizeDelta = new Vector2(960f, 520f);

            Image boxImg = boxGo.AddComponent<Image>();
            boxImg.color = new Color(0.22f, 0.14f, 0.08f, 0.97f);

            Outline boxOutline = boxGo.AddComponent<Outline>();
            boxOutline.effectColor = new Color(0.92f, 0.72f, 0.30f, 1f);
            boxOutline.effectDistance = new Vector2(4f, -4f);

            Shadow boxShadow = boxGo.AddComponent<Shadow>();
            boxShadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
            boxShadow.effectDistance = new Vector2(8f, -10f);

            // Judul
            Text titleTxt = CreateSupersampledText(
                boxGo.transform,
                "CompletionTitle",
                new Vector2(0f, 0.72f),
                new Vector2(1f, 0.94f),
                new Vector2(36f, 0f),
                new Vector2(-36f, 0f),
                uiFont,
                60,
                FontStyle.Bold,
                new Color(1f, 0.92f, 0.48f, 1f)
            );
            titleTxt.text = "Hore! Semua Jejak Berhasil Ditemukan!";
            titleTxt.rectTransform.sizeDelta = new Vector2(1680f, 120f);
            titleTxt.raycastTarget = false;

            // Isi pesan keberhasilan
            Text bodyTxt = CreateSupersampledText(
                boxGo.transform,
                "CompletionBody",
                new Vector2(0f, 0.24f),
                new Vector2(1f, 0.72f),
                new Vector2(48f, 0f),
                new Vector2(-48f, 0f),
                uiFont,
                42,
                FontStyle.Normal,
                new Color(0.97f, 0.97f, 0.94f, 1f)
            );
            bodyTxt.text =
                "Hebat! Kamu berhasil membantu Prisbim menemukan ketiga petunjuk keberadaan ibunya:\n\n" +
                "• Buah Apel yang terjatuh\n" +
                "• Ranting pohon yang patah\n" +
                "• Jejak Kaki Ibu Monyet\n\n" +
                "Semua jejak ini mengarah ke tempat yang aman. Yuk, ikuti jejaknya untuk bertemu Ibu Prisbim!";
            bodyTxt.rectTransform.sizeDelta = new Vector2(1660f, 500f);
            bodyTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
            bodyTxt.raycastTarget = false;

            // Tombol Lanjut ke Scene 5
            GameObject btnGo = new GameObject("BtnLanjutScene5");
            btnGo.transform.SetParent(boxGo.transform, false);
            RectTransform btnRect = btnGo.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0.5f);
            btnRect.anchorMax = new Vector2(0.5f, 0.5f);
            btnRect.pivot = new Vector2(0.5f, 0.5f);
            btnRect.anchoredPosition = new Vector2(0f, -185f);
            btnRect.sizeDelta = new Vector2(420f, 76f);

            Image btnImg = btnGo.AddComponent<Image>();
            btnImg.color = new Color(0.28f, 0.62f, 0.22f, 1f);

            Outline btnOutline = btnGo.AddComponent<Outline>();
            btnOutline.effectColor = new Color(0.95f, 0.82f, 0.38f, 1f);
            btnOutline.effectDistance = new Vector2(3f, -3f);

            Button btn = btnGo.AddComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                SoundEffectManager.PlayTapSound();
                SceneManager.LoadScene(nextSceneName);
            });

            Text btnTxt = CreateSupersampledText(
                btnGo.transform,
                "BtnText",
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                uiFont,
                46,
                FontStyle.Bold,
                Color.white
            );
            btnTxt.text = "Lanjut Bertemu Ibu →";
            btnTxt.rectTransform.sizeDelta = new Vector2(780f, 120f);
            btnTxt.raycastTarget = false;
        }

        private void ShowTemporaryBanner(string message)
        {
            if (hudStatusBannerText != null)
            {
                hudStatusBannerText.text = message;
            }
        }

        private Font LoadSharpUIFont()
        {
            string[] preferredFonts = { "Trebuchet MS", "Segoe UI", "Verdana", "Arial" };
            Font osFont = Font.CreateDynamicFontFromOSFont(preferredFonts, 48);
            if (osFont != null) return osFont;

            Font fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fallback == null) fallback = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return fallback;
        }

        private void CreateClueTrackerHUD()
        {
            GameObject canvasGo = new GameObject("Scene4ClueHUD_Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // Kartu Utama di KIRI ATAS (rapi, lega, tidak menimpa tombol KEMBALI di kanan atas)
            GameObject panelGo = new GameObject("ClueTrackerPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRect = panelGo.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 1f);
            panelRect.anchorMax = new Vector2(0f, 1f);
            panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(32f, -24f);
            panelRect.sizeDelta = new Vector2(730f, 162f);

            Image panelImg = panelGo.AddComponent<Image>();
            panelImg.color = new Color(0.16f, 0.07f, 0.03f, 0.90f);

            Outline panelOutline = panelGo.AddComponent<Outline>();
            panelOutline.effectColor = new Color(0.94f, 0.68f, 0.25f, 0.95f);
            panelOutline.effectDistance = new Vector2(3f, -3f);

            Shadow panelShadow = panelGo.AddComponent<Shadow>();
            panelShadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
            panelShadow.effectDistance = new Vector2(5f, -7f);

            Font uiFont = LoadSharpUIFont();

            // Baris 1: Judul Progres
            hudProgressText = CreateSupersampledText(
                panelGo.transform,
                "ProgressText",
                new Vector2(0f, 0.64f),
                new Vector2(1f, 0.96f),
                new Vector2(20f, 0f),
                new Vector2(-20f, -4f),
                uiFont,
                64,
                FontStyle.Bold,
                new Color(1f, 0.88f, 0.42f, 1f)
            );

            // Baris 2: Baris Ikon + Nama Masing-Masing Objek
            GameObject rowGo = new GameObject("ClueIconsRow");
            rowGo.transform.SetParent(panelGo.transform, false);
            RectTransform rowRect = rowGo.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0.03f, 0.30f);
            rowRect.anchorMax = new Vector2(0.97f, 0.64f);
            rowRect.offsetMin = Vector2.zero;
            rowRect.offsetMax = Vector2.zero;

            HorizontalLayoutGroup hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 24f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            CreateClueSlot(rowGo.transform, "Slot_Apel", appleIconSprite, "Apel", uiFont, 150f, out appleIconImg, out appleLabelText);
            CreateClueSlot(rowGo.transform, "Slot_Ranting", branchIconSprite, "Ranting", uiFont, 190f, out branchIconImg, out branchLabelText);
            CreateClueSlot(rowGo.transform, "Slot_JejakKaki", footprintIconSprite, "Jejak Kaki", uiFont, 215f, out footprintIconImg, out footprintLabelText);

            // Baris 3: Pesan Arahan Singkat
            hudStatusBannerText = CreateSupersampledText(
                panelGo.transform,
                "StatusText",
                new Vector2(0f, 0.04f),
                new Vector2(1f, 0.30f),
                new Vector2(20f, 4f),
                new Vector2(-20f, 0f),
                uiFont,
                38,
                FontStyle.Normal,
                new Color(1f, 0.94f, 0.85f, 0.98f)
            );

            ShowTemporaryBanner("Cari & tekan Apel, Ranting, serta Jejak Kaki Ibu Prisbim!");
        }

        private void CreateClueSlot(
            Transform parent,
            string slotName,
            Sprite iconSprite,
            string label,
            Font font,
            float slotWidth,
            out Image iconOut,
            out Text labelOut)
        {
            GameObject slotGo = new GameObject(slotName);
            slotGo.transform.SetParent(parent, false);
            RectTransform slotRt = slotGo.AddComponent<RectTransform>();
            slotRt.sizeDelta = new Vector2(slotWidth, 46f);

            // Gambar Ikon di kiri slot
            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(slotGo.transform, false);
            RectTransform iconRt = iconGo.AddComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0f, 0.5f);
            iconRt.anchorMax = new Vector2(0f, 0.5f);
            iconRt.pivot = new Vector2(0f, 0.5f);
            iconRt.anchoredPosition = new Vector2(4f, 0f);
            iconRt.sizeDelta = new Vector2(40f, 40f);

            iconOut = iconGo.AddComponent<Image>();
            iconOut.sprite = iconSprite;
            iconOut.preserveAspect = true;
            if (iconSprite == null)
            {
                iconOut.color = Color.clear;
            }

            // Label Nama di kanan ikon (Supersampled 2x agar tajam)
            GameObject txtGo = new GameObject("Label");
            txtGo.transform.SetParent(slotGo.transform, false);
            RectTransform txtRt = txtGo.AddComponent<RectTransform>();
            txtRt.anchorMin = new Vector2(0f, 0.5f);
            txtRt.anchorMax = new Vector2(0f, 0.5f);
            txtRt.pivot = new Vector2(0f, 0.5f);
            txtRt.anchoredPosition = new Vector2(52f, 0f);
            txtRt.sizeDelta = new Vector2((slotWidth - 52f) * 2f, 80f);
            txtRt.localScale = new Vector3(0.5f, 0.5f, 1f);

            labelOut = txtGo.AddComponent<Text>();
            labelOut.font = font;
            labelOut.text = label;
            labelOut.fontSize = 48;
            labelOut.fontStyle = FontStyle.Bold;
            labelOut.color = Color.white;
            labelOut.alignment = TextAnchor.MiddleLeft;
            labelOut.horizontalOverflow = HorizontalWrapMode.Overflow;

            Shadow shadow = txtGo.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(3f, -3f);
        }

        private Text CreateSupersampledText(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax,
            Font font,
            int renderFontSize,
            FontStyle style,
            Color color)
        {
            GameObject holder = new GameObject(name + "_Holder");
            holder.transform.SetParent(parent, false);
            RectTransform holderRect = holder.AddComponent<RectTransform>();
            holderRect.anchorMin = anchorMin;
            holderRect.anchorMax = anchorMax;
            holderRect.offsetMin = offsetMin;
            holderRect.offsetMax = offsetMax;

            GameObject txtGo = new GameObject(name);
            txtGo.transform.SetParent(holder.transform, false);
            RectTransform txtRect = txtGo.AddComponent<RectTransform>();
            txtRect.anchorMin = new Vector2(0.5f, 0.5f);
            txtRect.anchorMax = new Vector2(0.5f, 0.5f);
            txtRect.pivot = new Vector2(0.5f, 0.5f);
            txtRect.sizeDelta = new Vector2(1380f, 110f);
            txtRect.localScale = new Vector3(0.5f, 0.5f, 1f);

            Text txt = txtGo.AddComponent<Text>();
            txt.font = font;
            txt.fontSize = renderFontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;

            Shadow shadow = txtGo.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(3f, -3f);

            return txt;
        }

        public void OnClickContinueToNextScene()
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    public class Scene4ContinueButtonTrigger : MonoBehaviour
    {
        public Vector3 baseScale = Vector3.zero;
    }
}
