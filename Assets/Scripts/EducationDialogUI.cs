using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Menampilkan modal/popup edukasi tentang hutan dan satwa di Scene 2.
    /// Dilengkapi dengan ScrollView agar seluruh teks edukasi panjang dapat di-scroll dengan leluasa.
    /// Warna teks dikunci pada semua state (normal, hover, active, dll.) agar teks tidak hilang saat disentuh/diklik!
    /// </summary>
    public class EducationDialogUI : MonoBehaviour
    {
        private static EducationDialogUI instance;

        private bool isOpen = false;
        private string title = "";
        private string message = "";
        private Vector2 scrollPos = Vector2.zero;
        private bool hasScrolledToBottom = false;

        private Texture2D darkBgTex;
        private Texture2D boardTex;
        private Texture2D buttonTex;

        private void Awake()
        {
            instance = this;
            CreateTextures();
        }

        private void CreateTextures()
        {
            darkBgTex = MakeColorTex(new Color(0f, 0f, 0f, 0.65f));
            boardTex = MakeColorTex(new Color(0.24f, 0.16f, 0.10f, 0.98f)); // Cokelat kayu hangat
            buttonTex = MakeColorTex(new Color(0.35f, 0.58f, 0.22f, 1f));   // Hijau daun segar
        }

        private Texture2D MakeColorTex(Color col)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, col);
            tex.Apply();
            return tex;
        }

        private static void SetAllTextColors(GUIStyle style, Color color)
        {
            style.normal.textColor = color;
            style.hover.textColor = color;
            style.active.textColor = color;
            style.focused.textColor = color;
            style.onNormal.textColor = color;
            style.onHover.textColor = color;
            style.onActive.textColor = color;
            style.onFocused.textColor = color;
        }

        public static void ShowDialog(string dialogTitle, string dialogMessage)
        {
            if (instance == null)
            {
                var go = new GameObject("EducationDialogUI");
                instance = go.AddComponent<EducationDialogUI>();
            }

            instance.title = dialogTitle;
            instance.message = dialogMessage;
            instance.scrollPos = Vector2.zero; // Reset scroll ke atas setiap kali dibuka
            instance.hasScrolledToBottom = false;
            instance.isOpen = true;
        }

        public static void CloseDialog()
        {
            if (instance != null)
            {
                instance.isOpen = false;
            }
        }

        private void OnGUI()
        {
            if (!isOpen) return;

            // Pastikan tekstur siap
            if (darkBgTex == null) CreateTextures();

            // Overlay gelap di belakang
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), darkBgTex);

            // Kotak papan informasi di tengah
            float boxWidth = Mathf.Min(680, Screen.width * 0.90f);
            float boxHeight = Mathf.Min(400, Screen.height * 0.82f);
            float x = (Screen.width - boxWidth) / 2f;
            float y = (Screen.height - boxHeight) / 2f;

            // Border emas luar
            GUI.color = new Color(0.85f, 0.70f, 0.35f, 1f);
            GUI.DrawTexture(new Rect(x - 4, y - 4, boxWidth + 8, boxHeight + 8), Texture2D.whiteTexture);

            // Background papan cokelat
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(x, y, boxWidth, boxHeight), boardTex);

            // 1. Judul (otomatis wrap & hitung tinggi agar tidak pernah mepet/terpotong garis)
            GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 19,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter
            };
            SetAllTextColors(titleStyle, new Color(1f, 0.92f, 0.55f));

            GUIContent titleContent = new GUIContent(title);
            float titleWidth = boxWidth - 50;
            float titleHeight = Mathf.Max(32f, titleStyle.CalcHeight(titleContent, titleWidth));
            GUI.Label(new Rect(x + 25, y + 16, titleWidth, titleHeight), titleContent, titleStyle);

            // Garis pembatas bawah judul
            float dividerY = y + 16 + titleHeight + 8;
            GUI.color = new Color(1f, 0.9f, 0.5f, 0.45f);
            GUI.DrawTexture(new Rect(x + 35, dividerY, boxWidth - 70, 2), Texture2D.whiteTexture);
            GUI.color = Color.white;

            // 2. Scrollable Area untuk Isi Edukasi
            float scrollAreaX = x + 30;
            float scrollAreaY = dividerY + 12;
            float scrollAreaWidth = boxWidth - 60;
            float scrollAreaHeight = (y + boxHeight - 76) - scrollAreaY;

            GUIStyle bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };
            SetAllTextColors(bodyStyle, new Color(0.96f, 0.96f, 0.93f));

            // Hitung tinggi konten teks sebenarnya
            GUIContent content = new GUIContent(message);
            float calculatedHeight = bodyStyle.CalcHeight(content, scrollAreaWidth - 25);
            float contentHeight = Mathf.Max(calculatedHeight + 20, scrollAreaHeight);

            // Mulai ScrollView
            scrollPos = GUI.BeginScrollView(
                new Rect(scrollAreaX, scrollAreaY, scrollAreaWidth, scrollAreaHeight),
                scrollPos,
                new Rect(0, 0, scrollAreaWidth - 20, contentHeight),
                false,
                true
            );

            GUI.Label(new Rect(0, 0, scrollAreaWidth - 20, contentHeight), content, bodyStyle);

            GUI.EndScrollView();

            // Cek apakah pemain sudah scroll sampai ke bagian paling bawah
            float maxScrollY = Mathf.Max(0f, contentHeight - scrollAreaHeight);
            if (maxScrollY <= 2f || scrollPos.y >= maxScrollY - 6f)
            {
                hasScrolledToBottom = true;
            }

            // 3. Tombol "Mengerti" (baru muncul setelah scroll sampai bawah)
            float btnW = 180;
            float btnH = 46;
            float btnX = x + (boxWidth - btnW) / 2f;
            float btnY = y + boxHeight - btnH - 18;

            if (hasScrolledToBottom)
            {
                GUIStyle btnStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 17,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                btnStyle.normal.background = buttonTex;
                SetAllTextColors(btnStyle, Color.white);

                if (GUI.Button(new Rect(btnX, btnY, btnW, btnH), "🌿 Mengerti", btnStyle))
                {
                    isOpen = false;
                }
            }
            else
            {
                GUIStyle hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    fontStyle = FontStyle.Italic,
                    alignment = TextAnchor.MiddleCenter
                };
                SetAllTextColors(hintStyle, new Color(1f, 0.88f, 0.52f, 0.95f));
                GUI.Label(new Rect(x + 20, btnY, boxWidth - 40, btnH), "⬇ Scroll ke bawah sampai selesai untuk melanjutkan...", hintStyle);
            }
        }
    }
}
