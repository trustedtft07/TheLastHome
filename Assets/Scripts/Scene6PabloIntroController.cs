using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    /// <summary>
    /// Mengatur perkenalan Pablo di Scene 6:
    /// 1. Menampilkan judul "Petualangan Pablo" saat scene dibuka.
    /// 2. Memberikan animasi ramah & melambaikan badan/sapaan pada Pablo.
    /// 3. Menampilkan balon bicara (speech bubble) yang mengambang di atas kepala Pablo
    ///    dengan efek teks berjalan/mengetik seperti sedang berbicara langsung.
    /// </summary>
    public class Scene6PabloIntroController : MonoBehaviour
    {
        [Header("Karakter Pablo")]
        public Transform pabloTransform;
        public float bubbleHeightOffset = 2.65f;

        [Header("Pengaturan Efek Mengetik")]
        public float typingSpeed = 0.075f;
        public float pauseBetweenLines = 3.6f;

        [Header("Tombol Lanjutkan")]
        public GameObject nextButtonObject;

        [Header("Kustomisasi Judul & Narasi (Opsional)")]
        public string titleBannerText = "Petualangan Pablo";
        [TextArea(2, 4)]
        public string[] customLines;

        private readonly string[] pabloLines = new string[]
        {
            "Halo, teman-teman! Kenalin, namaku Pablo!",
            "Setelah melihat kisah Prisbim dan ibunya, sekarang kita masuk ke sudut pandang manusia.",
            "Sebagai manusia, kita harus lebih peduli dan tahu cara menyayangi hutan agar rumah satwa tetap aman.",
            "Aku suka menjelajahi hutan dan mengenal makhluk hidup di dalamnya. Yuk, belajar cara merawat hutan!",
            "Sekarang, yuk tekan tombol Lanjutkan untuk menonton video edukasi selanjutnya!"
        };

        private RectTransform bubbleRect;
        private Text bubbleText;
        private RectTransform titleBannerRect;
        private Canvas uiCanvas;
        private Camera mainCam;

        private Vector3 pabloBasePos;
        private Vector3 pabloBaseScale;
        private Vector3 nextButtonBaseScale = Vector3.one;
        private bool isSpeaking = true;
        private bool skipCurrentLine = false;
        private bool nextButtonShown = false;

        private void Start()
        {
            mainCam = Camera.main;

            if (pabloTransform != null)
            {
                pabloBasePos = pabloTransform.position;
                pabloBaseScale = pabloTransform.localScale;
            }

            if (nextButtonObject == null)
            {
                nextButtonObject = GameObject.Find("tombol lanjutkan");
            }

            if (nextButtonObject != null)
            {
                nextButtonBaseScale = nextButtonObject.transform.localScale;
                nextButtonObject.SetActive(false);
            }

            CreatePabloIntroUI();
            StartCoroutine(PabloIntroSequence());
        }

        private void Update()
        {
            // 1. Posisikan balon bicara selalu tepat di atas kepala Pablo + efek mengambang lembut
            if (bubbleRect != null && pabloTransform != null && mainCam != null)
            {
                float floatBob = Mathf.Sin(Time.time * 2.4f) * 8f;
                Vector3 headWorldPos = pabloTransform.position + new Vector3(0f, bubbleHeightOffset, 0f);
                Vector3 screenPos = mainCam.WorldToScreenPoint(headWorldPos);

                bubbleRect.position = new Vector3(screenPos.x, screenPos.y + floatBob, 0f);
            }

            // 2. Animasi Pablo menyapa/berbicara ramah (sedikit ayunan lambaian & gerakan berbicara)
            if (pabloTransform != null)
            {
                if (isSpeaking)
                {
                    float waveTilt = Mathf.Sin(Time.time * 4.5f) * 2.8f;
                    float talkBounce = Mathf.Abs(Mathf.Sin(Time.time * 6.0f)) * 0.04f;
                    pabloTransform.rotation = Quaternion.Euler(0f, 0f, waveTilt);
                    pabloTransform.position = pabloBasePos + new Vector3(0f, talkBounce, 0f);
                }
                else
                {
                    pabloTransform.rotation = Quaternion.Lerp(pabloTransform.rotation, Quaternion.identity, Time.deltaTime * 4f);
                    pabloTransform.position = Vector3.Lerp(pabloTransform.position, pabloBasePos, Time.deltaTime * 4f);
                }
            }
        }

        private IEnumerator PabloIntroSequence()
        {
            // Animasi pop-in judul Petualangan Pablo
            if (titleBannerRect != null)
            {
                titleBannerRect.localScale = Vector3.zero;
                float t = 0f;
                while (t < 1f)
                {
                    t += Time.deltaTime * 3.0f;
                    float s = Mathf.SmoothStep(0f, 1f, t);
                    titleBannerRect.localScale = Vector3.one * s;
                    yield return null;
                }
                titleBannerRect.localScale = Vector3.one;
            }

            yield return new WaitForSeconds(0.35f);

            // Mulai bicara baris demi baris di atas kepala Pablo
            string[] activeLines = (customLines != null && customLines.Length > 0) ? customLines : pabloLines;
            while (true)
            {
                for (int i = 0; i < activeLines.Length; i++)
                {
                    isSpeaking = true;
                    skipCurrentLine = false;
                    yield return StartCoroutine(TypeLineRoutine(activeLines[i]));

                    if (i == activeLines.Length - 1 && !nextButtonShown)
                    {
                        nextButtonShown = true;
                        StartCoroutine(RevealNextButtonRoutine());
                    }

                    isSpeaking = false;
                    float wait = 0f;
                    float waitTarget = (i == activeLines.Length - 1) ? 7.5f : pauseBetweenLines;
                    while (wait < waitTarget && !skipCurrentLine)
                    {
                        wait += Time.deltaTime;
                        yield return null;
                    }
                }
            }
        }

        private IEnumerator RevealNextButtonRoutine()
        {
            if (nextButtonObject == null) yield break;

            nextButtonObject.SetActive(true);
            nextButtonObject.transform.localScale = Vector3.zero;
            SoundEffectManager.PlayClueSound(2);

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 3.2f;
                float s = Mathf.SmoothStep(0f, 1f, t);
                nextButtonObject.transform.localScale = nextButtonBaseScale * s;
                yield return null;
            }

            nextButtonObject.transform.localScale = nextButtonBaseScale;
        }

        private IEnumerator TypeLineRoutine(string line)
        {
            if (bubbleText == null) yield break;

            bubbleText.text = "";
            for (int c = 0; c < line.Length; c++)
            {
                if (skipCurrentLine)
                {
                    bubbleText.text = line;
                    break;
                }

                bubbleText.text += line[c];

                // Mainkan suara ketik/suara bicara halus setiap beberapa huruf
                if (c % 4 == 0 && line[c] != ' ')
                {
                    SoundEffectManager.PlayTapSound();
                }

                yield return new WaitForSeconds(typingSpeed);
            }
        }

        private Font LoadSharpFont()
        {
            string[] preferred = { "Trebuchet MS", "Segoe UI", "Verdana", "Arial" };
            Font f = Font.CreateDynamicFontFromOSFont(preferred, 48);
            if (f != null) return f;
            f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private void CreatePabloIntroUI()
        {
            GameObject canvasGo = new GameObject("Scene6PabloIntro_Canvas");
            uiCanvas = canvasGo.AddComponent<Canvas>();
            uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            uiCanvas.sortingOrder = 40;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            Font font = LoadSharpFont();

            // 1. Papan Judul "Petualangan Pablo" di kiri atas (aman tidak menimpa tombol kanan atas)
            GameObject titleGo = new GameObject("JudulPetualanganPablo");
            titleGo.transform.SetParent(canvasGo.transform, false);
            titleBannerRect = titleGo.AddComponent<RectTransform>();
            titleBannerRect.anchorMin = new Vector2(0f, 1f);
            titleBannerRect.anchorMax = new Vector2(0f, 1f);
            titleBannerRect.pivot = new Vector2(0f, 1f);
            titleBannerRect.anchoredPosition = new Vector2(36f, -26f);
            titleBannerRect.sizeDelta = new Vector2(520f, 92f);

            Image titleBg = titleGo.AddComponent<Image>();
            titleBg.color = new Color(0.18f, 0.36f, 0.14f, 0.92f);

            Outline titleOutline = titleGo.AddComponent<Outline>();
            titleOutline.effectColor = new Color(0.95f, 0.78f, 0.32f, 1f);
            titleOutline.effectDistance = new Vector2(3f, -3f);

            Shadow titleShadow = titleGo.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            titleShadow.effectDistance = new Vector2(4f, -6f);

            CreateSupersampledText(
                titleGo.transform,
                "TitleText",
                string.IsNullOrEmpty(titleBannerText) ? "Petualangan Pablo" : titleBannerText,
                font,
                72,
                FontStyle.Bold,
                new Color(1f, 0.93f, 0.52f, 1f),
                960f
            );

            // 2. Balon Pikiran / Awan Mikir (Thought Cloud) di atas kepala Pablo
            GameObject bubbleGo = new GameObject("PabloSpeechBubble");
            bubbleGo.transform.SetParent(canvasGo.transform, false);
            bubbleRect = bubbleGo.AddComponent<RectTransform>();
            bubbleRect.pivot = new Vector2(0.5f, 0f); // Titik bawah tepat di atas kepala Pablo
            bubbleRect.sizeDelta = new Vector2(740f, 340f);

            Image bubbleBg = bubbleGo.AddComponent<Image>();
            bubbleBg.sprite = CreateThoughtCloudSprite();
            bubbleBg.color = Color.white;
            bubbleBg.preserveAspect = true;

            Shadow bubbleShadow = bubbleGo.AddComponent<Shadow>();
            bubbleShadow.effectColor = new Color(0f, 0f, 0f, 0.32f);
            bubbleShadow.effectDistance = new Vector2(5f, -7f);

            // Klik awan untuk skip/lanjut cepat ke kalimat berikutnya
            Button bubbleBtn = bubbleGo.AddComponent<Button>();
            bubbleBtn.onClick.AddListener(() => skipCurrentLine = true);

            // Teks di dalam awan mikir (Supersampled 2x agar super tajam!)
            GameObject txtGo = new GameObject("SpeechText");
            txtGo.transform.SetParent(bubbleGo.transform, false);
            RectTransform txtRect = txtGo.AddComponent<RectTransform>();
            txtRect.anchorMin = new Vector2(0.5f, 0.5f);
            txtRect.anchorMax = new Vector2(0.5f, 0.5f);
            txtRect.pivot = new Vector2(0.5f, 0.5f);
            txtRect.anchoredPosition = new Vector2(0f, 28f);
            txtRect.sizeDelta = new Vector2(1040f, 300f);
            txtRect.localScale = new Vector3(0.5f, 0.5f, 1f);

            bubbleText = txtGo.AddComponent<Text>();
            bubbleText.font = font;
            bubbleText.fontSize = 48; // Dirender 48px lalu scale 0.5x = 24px tajam
            bubbleText.fontStyle = FontStyle.Bold;
            bubbleText.color = new Color(0.22f, 0.14f, 0.08f, 1f);
            bubbleText.alignment = TextAnchor.MiddleCenter;
            bubbleText.horizontalOverflow = HorizontalWrapMode.Wrap;
            bubbleText.verticalOverflow = VerticalWrapMode.Overflow;
        }

        private Sprite CreateThoughtCloudSprite()
        {
            const int w = 512;
            const int h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            // Kumpulan lingkaran pembentuk awan utama + 2 bulatan kecil "awan mikir" di bawah
            Vector3[] cloudCircles = new Vector3[]
            {
                // Isi tengah agar luas untuk teks
                new Vector3(175f, 150f, 68f),
                new Vector3(256f, 152f, 72f),
                new Vector3(337f, 150f, 68f),
                // Tonjolan atas
                new Vector3(135f, 168f, 48f),
                new Vector3(195f, 186f, 52f),
                new Vector3(256f, 192f, 54f),
                new Vector3(317f, 186f, 52f),
                new Vector3(377f, 168f, 48f),
                // Tonjolan samping kiri & kanan
                new Vector3(94f, 144f, 46f),
                new Vector3(418f, 144f, 46f),
                // Tonjolan bawah
                new Vector3(134f, 118f, 44f),
                new Vector3(196f, 108f, 46f),
                new Vector3(256f, 104f, 48f),
                new Vector3(316f, 108f, 46f),
                new Vector3(378f, 118f, 44f),
                // Dua bulatan kecil khas awan berpikir mengarah ke kepala Pablo
                new Vector3(244f, 37f, 12f),
                new Vector3(256f, 15f, 8f)
            };

            Color fillColor = new Color(1f, 0.985f, 0.93f, 0.97f);
            Color outlineColor = new Color(0.44f, 0.25f, 0.12f, 1f);
            Color[] pixels = new Color[w * h];

            const float outlineWidth = 4.2f;
            const float aa = 1.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float d = float.MaxValue;
                    for (int i = 0; i < cloudCircles.Length; i++)
                    {
                        float dx = x - cloudCircles[i].x;
                        float dy = y - cloudCircles[i].y;
                        float dist = Mathf.Sqrt(dx * dx + dy * dy) - cloudCircles[i].z;
                        if (dist < d) d = dist;
                    }

                    if (d <= 0f)
                    {
                        pixels[y * w + x] = fillColor;
                    }
                    else if (d <= outlineWidth)
                    {
                        float t = Mathf.Clamp01(d / aa);
                        pixels[y * w + x] = Color.Lerp(fillColor, outlineColor, t);
                    }
                    else if (d <= outlineWidth + aa)
                    {
                        float alpha = 1f - Mathf.Clamp01((d - outlineWidth) / aa);
                        pixels[y * w + x] = new Color(outlineColor.r, outlineColor.g, outlineColor.b, outlineColor.a * alpha);
                    }
                    else
                    {
                        pixels[y * w + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), 100f);
        }

        private Text CreateSupersampledText(
            Transform parent,
            string name,
            string textValue,
            Font font,
            int renderFontSize,
            FontStyle style,
            Color color,
            float boxWidth)
        {
            GameObject txtGo = new GameObject(name);
            txtGo.transform.SetParent(parent, false);
            RectTransform rt = txtGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(boxWidth, 140f);
            rt.localScale = new Vector3(0.5f, 0.5f, 1f);

            Text txt = txtGo.AddComponent<Text>();
            txt.font = font;
            txt.text = textValue;
            txt.fontSize = renderFontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;

            Shadow shadow = txtGo.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(3f, -3f);

            return txt;
        }
    }
}
