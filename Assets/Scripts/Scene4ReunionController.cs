using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    /// <summary>
    /// Mengatur momen emosional bertemunya kembali induk monyet dan anak monyet (Prisbim) di Scene 5.
    /// - Menggerakkan induk dan anak mendekat & berpelukan erat.
    /// - Memunculkan partikel hati hangat yang melayang ke atas.
    /// - Menampilkan pesan edukasi penutup tentang menjaga hutan sebagai rumah satwa.
    /// - Menyediakan tombol UI berlabel: Kembali, Selesai Cerita, dan Lanjut ke Petualangan Pablo.
    /// </summary>
    public class Scene4ReunionController : MonoBehaviour
    {
        [Header("Karakter Monyet")]
        public GameObject huggingPairObject; // Sprite gabungan Prisbim & Ibu berpelukan (THE LAST HOME (19) 1)
        public GameObject childMonkey;       // Anak monyet (opsional jika terpisah)
        public GameObject motherMonkey;      // Induk monyet (opsional jika terpisah)

        [Header("Target Posisi Reuni")]
        public Transform reunionPoint;

        [Header("Panel Penutup & Pesan Edukasi")]
        public GameObject finalEndingPanel;
        public TMPro.TextMeshProUGUI finalEducationTitleText;
        public TMPro.TextMeshProUGUI finalEducationBodyText;

        [Header("Tombol Navigasi Penutup")]
        public Button btnKembali;
        public Button btnSelesaiCerita;
        public Button btnLanjutPablo;

        [Header("Efek Hati Bahagia")]
        public GameObject heartEffectPrefab;

        private bool hasReunited = false;

        private void Start()
        {
            if (finalEndingPanel != null)
            {
                finalEndingPanel.SetActive(false);
            }

            if (btnKembali != null) btnKembali.onClick.AddListener(OnClickKembali);
            if (btnSelesaiCerita != null) btnSelesaiCerita.onClick.AddListener(OnClickSelesaiCerita);
            if (btnLanjutPablo != null) btnLanjutPablo.onClick.AddListener(OnClickLanjutPablo);

            StartCoroutine(DelayedAutoStartReunion());
        }

        private IEnumerator DelayedAutoStartReunion()
        {
            yield return new WaitForSeconds(0.5f);
            StartReunionSequence();
        }

        public void StartReunionSequence()
        {
            if (hasReunited) return;
            hasReunited = true;
            StartCoroutine(ReunionCutsceneRoutine());
        }

        private IEnumerator ReunionCutsceneRoutine()
        {
            // Mode 1: Jika menggunakan 1 sprite berpelukan langsung dari desain user (THE LAST HOME (19) 1)
            if (huggingPairObject != null)
            {
                Vector3 basePos = huggingPairObject.transform.position;
                Vector3 baseScale = huggingPairObject.transform.localScale;
                Vector3 headCenter = basePos + new Vector3(0f, 1.85f, 0f);

                // Mainkan suara kebahagiaan saat bertemu
                SoundEffectManager.PlayAllCluesCompleteSound();

                // Munculkan love-love di atas kepala monyet secara berkelanjutan
                StartCoroutine(SpawnFloatingHeartsRoutine(headCenter));

                float hugTime = 0f;
                bool dialogShown = false;

                while (true)
                {
                    hugTime += Time.deltaTime;
                    float sway = Mathf.Sin(hugTime * 2.2f) * 1.8f;
                    float breath = Mathf.Sin(hugTime * 2.8f) * 0.025f;

                    huggingPairObject.transform.localScale = new Vector3(
                        baseScale.x * (1f + breath),
                        baseScale.y * (1f - breath * 0.4f),
                        baseScale.z
                    );
                    huggingPairObject.transform.rotation = Quaternion.Euler(0f, 0f, sway);

                    if (!dialogShown && hugTime >= 2.8f)
                    {
                        dialogShown = true;
                        ShowFinalEndingMessage();
                    }

                    yield return null;
                }
            }

            // Mode 2: Jika menggunakan 2 karakter terpisah
            if (motherMonkey != null)
            {
                motherMonkey.SetActive(true);
            }

            Vector3 childStart = childMonkey != null ? childMonkey.transform.position : new Vector3(-4.5f, -3.2f, 0f);
            Vector3 motherStart = motherMonkey != null ? motherMonkey.transform.position : new Vector3(5.5f, -3.2f, 0f);

            // Titik pertemuan berpelukan di tengah layar
            Vector3 childEnd = new Vector3(-0.35f, -3.1f, 0f);
            Vector3 motherEnd = new Vector3(0.45f, -3.05f, 0f);

            Vector3 childBaseScale = childMonkey != null ? childMonkey.transform.localScale : new Vector3(0.045f, 0.045f, 1f);
            Vector3 motherBaseScale = motherMonkey != null ? motherMonkey.transform.localScale : new Vector3(0.065f, 0.065f, 1f);

            // 1. Berlari mendekat saling menyongsong (2.0 detik)
            float elapsed = 0f;
            float runDuration = 2.0f;

            while (elapsed < runDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / runDuration);
                float hop = Mathf.Abs(Mathf.Sin(elapsed * 9f)) * 0.25f;

                if (childMonkey != null)
                {
                    childMonkey.transform.position = Vector3.Lerp(childStart, childEnd, t) + new Vector3(0f, hop, 0f);
                }
                if (motherMonkey != null)
                {
                    motherMonkey.transform.position = Vector3.Lerp(motherStart, motherEnd, t) + new Vector3(0f, hop, 0f);
                }

                yield return null;
            }

            // Mainkan suara kebahagiaan saat bertemu
            SoundEffectManager.PlayAllCluesCompleteSound();

            // Munculkan partikel hati hangat
            StartCoroutine(SpawnFloatingHeartsRoutine(new Vector3(0f, -1.6f, 0f)));

            // 2. Momen Berpelukan Erat & Hangat
            float hugTime2 = 0f;
            bool dialogShown2 = false;

            while (true)
            {
                hugTime2 += Time.deltaTime;
                float sway = Mathf.Sin(hugTime2 * 2.5f) * 3.5f;
                float breath = Mathf.Sin(hugTime2 * 3.2f) * 0.04f;

                if (childMonkey != null)
                {
                    childMonkey.transform.position = childEnd + new Vector3(Mathf.Sin(hugTime2 * 2.5f) * 0.04f, 0f, 0f);
                    childMonkey.transform.localScale = new Vector3(childBaseScale.x * (1f + breath), childBaseScale.y * (1f - breath * 0.5f), 1f);
                    childMonkey.transform.rotation = Quaternion.Euler(0f, 0f, -10f + sway);
                }
                if (motherMonkey != null)
                {
                    motherMonkey.transform.position = motherEnd + new Vector3(Mathf.Sin(hugTime2 * 2.5f) * 0.04f, 0f, 0f);
                    motherMonkey.transform.localScale = new Vector3(motherBaseScale.x * (1f - breath * 0.5f), motherBaseScale.y * (1f + breath), 1f);
                    motherMonkey.transform.rotation = Quaternion.Euler(0f, 0f, 8f + sway);
                }

                if (!dialogShown2 && hugTime2 >= 2.2f)
                {
                    dialogShown2 = true;
                    ShowFinalEndingMessage();
                }

                yield return null;
            }
        }

        private IEnumerator SpawnFloatingHeartsRoutine(Vector3 headCenter)
        {
            Sprite heartSprite = CreateHeartSprite();
            while (true)
            {
                Vector3 spawnPos = headCenter + new Vector3(Random.Range(-0.85f, 0.85f), Random.Range(-0.15f, 0.25f), 0f);
                StartCoroutine(AnimateSingleHeart(heartSprite, spawnPos));
                yield return new WaitForSeconds(0.4f);
            }
        }

        private IEnumerator AnimateSingleHeart(Sprite sprite, Vector3 startPos)
        {
            GameObject heartGo = new GameObject("FloatingHeart");
            heartGo.transform.position = startPos;
            float baseScale = Random.Range(0.45f, 0.72f);
            heartGo.transform.localScale = Vector3.one * baseScale;

            var sr = heartGo.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 15;
            Color heartColor = Random.value > 0.4f
                ? new Color(1f, 0.25f, 0.42f, 0.95f)   // Merah cinta cerah
                : new Color(1f, 0.52f, 0.72f, 0.95f);  // Merah muda hangat
            sr.color = heartColor;

            float age = 0f;
            float maxAge = 2.4f;
            float drift = Random.Range(-0.45f, 0.45f);

            while (age < maxAge)
            {
                age += Time.deltaTime;
                float p = age / maxAge;
                heartGo.transform.position = startPos + new Vector3(Mathf.Sin(age * 3.5f) * 0.22f + drift * p, p * 2.2f, 0f);
                float pop = p < 0.2f ? Mathf.Lerp(0.4f, 1.1f, p / 0.2f) : Mathf.Lerp(1.1f, 0.9f, (p - 0.2f) / 0.8f);
                heartGo.transform.localScale = Vector3.one * baseScale * pop;
                sr.color = new Color(heartColor.r, heartColor.g, heartColor.b, 1f - Mathf.Pow(p, 2f));
                yield return null;
            }

            Destroy(heartGo);
        }

        private Sprite CreateHeartSprite()
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x - size * 0.5f) / (size * 0.38f);
                    float ny = (y - size * 0.42f) / (size * 0.38f);
                    float eq = Mathf.Pow(nx * nx + ny * ny - 1f, 3f) - (nx * nx * ny * ny * ny);
                    tex.SetPixel(x, y, eq <= 0f ? Color.white : Color.clear);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private void ShowFinalEndingMessage()
        {
            if (finalEndingPanel != null)
            {
                finalEndingPanel.SetActive(true);
                if (finalEducationTitleText != null)
                    finalEducationTitleText.text = "❤️ Bertemu Kembali: Lindungi Rumah Mereka";
                if (finalEducationBodyText != null)
                    finalEducationBodyText.text = GetEndingMessageBody();
            }
            else
            {
                EducationDialogUI.ShowDialog(
                    "❤️ Bertemu Kembali: Lindungi Rumah Mereka",
                    GetEndingMessageBody()
                );
            }
        }

        private string GetEndingMessageBody()
        {
            return "\"Ibu! Prisbim sangat merindukan Ibu... akhirnya kita bertemu lagi!\"\n\n" +
                   "Berkat bantuanmu mengikuti jejak buah, ranting patah, dan jejak kaki, Prisbim akhirnya kembali ke pelukan hangat Ibunya.\n\n" +
                   "Hutan bukan sekadar pepohonan, melainkan RUMAH bagi seluruh satwa untuk hidup dengan aman, damai, dan bahagia bersama keluarganya. Mari kita jaga hutan kita bersama!";
        }

        private void CreateEndingNavigationUI()
        {
            if (GameObject.Find("Scene5EndingNavCanvas") != null) return;

            GameObject canvasGo = new GameObject("Scene5EndingNavCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            CreateUIButton(canvasGo.transform, "Kembali", new Vector2(-360f, 75f), new Color(0.85f, 0.55f, 0.2f, 1f), uiFont, OnClickKembali);
            CreateUIButton(canvasGo.transform, "Selesai Cerita", new Vector2(0f, 75f), new Color(0.22f, 0.68f, 0.35f, 1f), uiFont, OnClickSelesaiCerita);
            CreateUIButton(canvasGo.transform, "Lanjut ke Petualangan Pablo", new Vector2(390f, 75f), new Color(0.22f, 0.52f, 0.85f, 1f), uiFont, OnClickLanjutPablo);
        }

        private void CreateUIButton(Transform parent, string label, Vector2 anchoredPos, Color bgColor, Font font, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject("Btn_" + label);
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(320f, 68f);

            Image img = btnGo.AddComponent<Image>();
            img.color = bgColor;

            Button btn = btnGo.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            GameObject txtGo = new GameObject("Text");
            txtGo.transform.SetParent(btnGo.transform, false);
            RectTransform trt = txtGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            Text txt = txtGo.AddComponent<Text>();
            txt.font = font;
            txt.text = label;
            txt.fontSize = 22;
            txt.fontStyle = FontStyle.Bold;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
        }

        public void OnClickKembali()
        {
            SoundEffectManager.PlayTapSound();
            SceneManager.LoadScene("Scene 4");
        }

        public void OnClickSelesaiCerita()
        {
            SoundEffectManager.PlayTapSound();
            SceneManager.LoadScene("Level 1");
        }

        public void OnClickLanjutPablo()
        {
            SoundEffectManager.PlayTapSound();
            if (Application.CanStreamedLevelBeLoaded("Petualangan Pablo"))
            {
                SceneManager.LoadScene("Petualangan Pablo");
            }
            else
            {
                EducationDialogUI.ShowDialog(
                    "🐾 Petualangan Pablo",
                    "Selamat! Kamu telah berhasil membantu Prisbim bertemu kembali dengan sang Ibu.\n\nPetualangan Pablo berikutnya segera hadir! Menuju ke menu utama..."
                );
                StartCoroutine(DelayedGoToMenu());
            }
        }

        private IEnumerator DelayedGoToMenu()
        {
            yield return new WaitForSeconds(3.5f);
            SceneManager.LoadScene("Level 1");
        }
    }

    public class Scene4NavButtonTrigger : MonoBehaviour
    {
        public System.Action onClicked;
        private Vector3 initialScale;

        private void Start()
        {
            initialScale = transform.localScale;
        }

        private void OnMouseEnter()
        {
            transform.localScale = initialScale * 1.1f;
        }

        private void OnMouseExit()
        {
            transform.localScale = initialScale;
        }

        private void OnMouseDown()
        {
            onClicked?.Invoke();
        }
    }
}
