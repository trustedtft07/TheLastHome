using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Popup Pengaturan Bertema Papan Kayu dengan Kertas Perkamen Terang (Parchment):
    /// - Luar: Bingkai kayu kokoh dengan aksen emas.
    /// - Dalam: Kertas perkamen krem terang (Ivory/Parchment) yang bersih, sangat jelas dibaca, dan elegan.
    /// - Teks: Gelap kontras tinggi (Cokelat tua espresso), diproteksi pada semua state (normal, hover, active, focused, onNormal, dll.)
    ///   sehingga saat disentuh mouse atau di-scroll, teks TIDAK AKAN HILANG atau berubah transparan!
    /// </summary>
    public class SettingsUI : MonoBehaviour
    {
        public enum Tab
        {
            Audio,
            General
        }

        public static bool ShowMenu = false;
        public static Tab ActiveTab = Tab.Audio;
        private static SettingsUI instance;

        // Texture Palet Desain Perkamen Terang & Kayu
        private static Texture2D overlayTex;
        private static Texture2D woodFrameTex;
        private static Texture2D parchmentTex;      // Kertas perkamen krem terang
        private static Texture2D parchmentCardTex;  // Kartu aksen sedikit lebih terang
        private static Texture2D tabActiveTex;
        private static Texture2D tabInactiveTex;
        private static Texture2D btnAmberTex;
        private static Texture2D btnGreenTex;
        private static Texture2D btnRedTex;
        private static Texture2D btnCloseTex;
        private static Texture2D goldBorderTex;
        private static Texture2D dividerLineTex;

        private Vector2 scrollPosEdu = Vector2.zero;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                InitTextures();
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        private static void InitTextures()
        {
            overlayTex = MakeTex(new Color(0f, 0f, 0f, 0.70f));
            
            // Bingkai kayu luar
            woodFrameTex = MakeTex(new Color(0.24f, 0.15f, 0.08f, 0.98f)); 
            
            // Kertas perkamen krem / ivory terang yang sejuk dan bersih
            parchmentTex = MakeTex(new Color(0.96f, 0.93f, 0.86f, 1f));     
            parchmentCardTex = MakeTex(new Color(0.90f, 0.86f, 0.77f, 1f)); 
            
            // Tab Aktif (Emas hangat terang) vs Tidak Aktif (Kayu tenang)
            tabActiveTex = MakeTex(new Color(0.88f, 0.65f, 0.28f, 1f));     
            tabInactiveTex = MakeTex(new Color(0.35f, 0.24f, 0.16f, 0.90f)); 
            
            // Tombol-tombol kontrol suara
            btnAmberTex = MakeTex(new Color(0.88f, 0.52f, 0.18f, 1f));     // Jingga cerah
            btnGreenTex = MakeTex(new Color(0.24f, 0.62f, 0.32f, 1f));     // Hijau zamrud segar
            btnRedTex = MakeTex(new Color(0.82f, 0.24f, 0.22f, 1f));       // Merah koral
            btnCloseTex = MakeTex(new Color(0.24f, 0.55f, 0.28f, 1f));     // Hijau daun bersahabat
            
            goldBorderTex = MakeTex(new Color(0.80f, 0.62f, 0.30f, 1f));   // Lis emas mewah
            dividerLineTex = MakeTex(new Color(0.70f, 0.58f, 0.42f, 0.6f)); // Garis pemisah cokelat elegan
        }

        private static Texture2D MakeTex(Color c)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, c);
            tex.Apply();
            return tex;
        }

        // Helper untuk memastikan warna teks tidak berubah saat disentuh/di-klik/di-hover mouse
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

        public static void OpenSettingsTab(Tab tab)
        {
            ActiveTab = tab;
            ShowMenu = true;

            if (instance == null)
            {
                GameObject go = new GameObject("SettingsUI_Manager");
                instance = go.AddComponent<SettingsUI>();
            }
        }

        private void OnGUI()
        {
            if (!ShowMenu) return;

            if (woodFrameTex == null) InitTextures();

            // 1. Overlay Gelap di Layar Belakang
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), overlayTex);

            // 2. Dimensi Pop-Up
            float boxW = Mathf.Min(600f, Screen.width * 0.92f);
            float boxH = Mathf.Min(450f, Screen.height * 0.88f);
            float x = (Screen.width - boxW) / 2f;
            float y = (Screen.height - boxH) / 2f;

            // Border Luar Emas
            GUI.DrawTexture(new Rect(x - 4, y - 4, boxW + 8, boxH + 8), goldBorderTex);

            // Papan Bingkai Kayu
            GUI.DrawTexture(new Rect(x, y, boxW, boxH), woodFrameTex);

            // Hiasan Daun di Pojok
            GUIStyle cornerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            GUI.Label(new Rect(x + 10, y + 8, 30, 30), "🍃", cornerStyle);
            GUI.Label(new Rect(x + boxW - 40, y + 8, 30, 30), "🍃", cornerStyle);

            // 3. Tab Navigasi Atas
            float tabW = (boxW - 60f) / 2f;
            float tabH = 38f;
            float tabY = y + 18f;

            Color tabActiveTextColor = new Color(0.20f, 0.12f, 0.05f);
            Color tabInactiveTextColor = new Color(0.92f, 0.90f, 0.85f);

            GUIStyle tabAudioStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            tabAudioStyle.normal.background = (ActiveTab == Tab.Audio) ? tabActiveTex : tabInactiveTex;
            SetAllTextColors(tabAudioStyle, (ActiveTab == Tab.Audio) ? tabActiveTextColor : tabInactiveTextColor);

            GUIStyle tabGenStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            tabGenStyle.normal.background = (ActiveTab == Tab.General) ? tabActiveTex : tabInactiveTex;
            SetAllTextColors(tabGenStyle, (ActiveTab == Tab.General) ? tabActiveTextColor : tabInactiveTextColor);

            if (GUI.Button(new Rect(x + 25f, tabY, tabW, tabH), "🔊 PENGATURAN SUARA", tabAudioStyle))
            {
                ActiveTab = Tab.Audio;
            }
            if (GUI.Button(new Rect(x + 35f + tabW, tabY, tabW, tabH), "📖 EDUKASI & TENTANG", tabGenStyle))
            {
                ActiveTab = Tab.General;
            }

            // 4. Panel Kertas Perkamen Terang (Bersih, Segar, dan Sangat Jelas Dibaca)
            float innerX = x + 25f;
            float innerY = tabY + tabH + 12f;
            float innerW = boxW - 50f;
            float innerH = boxH - 140f;

            // Border emas halus panel kertas
            GUI.DrawTexture(new Rect(innerX - 2, innerY - 2, innerW + 4, innerH + 4), goldBorderTex);
            // Kertas perkamen krem terang
            GUI.DrawTexture(new Rect(innerX, innerY, innerW, innerH), parchmentTex);

            // 5. KONTEN TAB SUARA
            if (ActiveTab == Tab.Audio)
            {
                float currentVol = BGMManager.Instance != null ? BGMManager.Instance.volume : 0.5f;
                bool isMuted = BGMManager.Instance != null && BGMManager.Instance.isMuted;

                // Judul
                GUIStyle subTitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                SetAllTextColors(subTitle, new Color(0.30f, 0.18f, 0.08f)); // Cokelat espresso gelap tajam
                GUI.Label(new Rect(innerX, innerY + 12f, innerW, 24f), "🎵 Kontrol Suara Musik Hutan", subTitle);

                // Garis pemisah lembut
                GUI.DrawTexture(new Rect(innerX + 35f, innerY + 38f, innerW - 70f, 1f), dividerLineTex);

                // Status Kekuatan Volume (Didalam kotak kartu lembut)
                float cardY = innerY + 46f;
                float cardW = innerW - 40f;
                float cardH = 36f;
                float cardX = innerX + 20f;
                GUI.DrawTexture(new Rect(cardX, cardY, cardW, cardH), parchmentCardTex);

                string volStr = isMuted ? "<color=#D92B2B>🔇 SUARA SENYAP (MUTE)</color>" : $"<color=#1E6B2A>🔊 {Mathf.RoundToInt(currentVol * 100)}%</color>";
                GUIStyle volLabel = new GUIStyle(GUI.skin.label)
                {
                    richText = true,
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 15,
                    fontStyle = FontStyle.Bold
                };
                SetAllTextColors(volLabel, new Color(0.25f, 0.15f, 0.08f));
                GUI.Label(new Rect(cardX, cardY + 5f, cardW, 26f), $"Kekuatan Volume: {volStr}", volLabel);

                // Baris Tombol Kontrol (Kecilkan, Mute/Nyalakan, Perbesar)
                float btnY = innerY + 94f;
                float btnSpace = 10f;
                float btnItemW = (innerW - 40f - (btnSpace * 2)) / 3f;

                GUIStyle actionBtnStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 13,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                SetAllTextColors(actionBtnStyle, Color.white);

                // Tombol Kecilkan (-)
                actionBtnStyle.normal.background = btnAmberTex;
                if (GUI.Button(new Rect(innerX + 20f, btnY, btnItemW, 40f), "➖ KECILKAN", actionBtnStyle))
                {
                    if (BGMManager.Instance != null) BGMManager.Instance.DecreaseVolume(0.1f);
                }

                // Tombol Mute / Nyalakan
                actionBtnStyle.normal.background = isMuted ? btnGreenTex : btnRedTex;
                string muteLabel = isMuted ? "🔊 NYALAKAN" : "🔇 SENYAP";
                if (GUI.Button(new Rect(innerX + 20f + btnItemW + btnSpace, btnY, btnItemW, 40f), muteLabel, actionBtnStyle))
                {
                    if (BGMManager.Instance != null) BGMManager.Instance.ToggleMute();
                }

                // Tombol Perbesar (+)
                actionBtnStyle.normal.background = btnAmberTex;
                if (GUI.Button(new Rect(innerX + 20f + (btnItemW + btnSpace) * 2, btnY, btnItemW, 40f), "➕ PERBESAR", actionBtnStyle))
                {
                    if (BGMManager.Instance != null) BGMManager.Instance.IncreaseVolume(0.1f);
                }

                // Slider Bebas
                GUIStyle sliderHeader = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft
                };
                SetAllTextColors(sliderHeader, new Color(0.35f, 0.22f, 0.10f));
                GUI.Label(new Rect(innerX + 24f, innerY + 146f, innerW - 48f, 22f), "🎚️ Geser Kekuatan Volume Bebas:", sliderHeader);

                float newVol = GUI.HorizontalSlider(new Rect(innerX + 24f, innerY + 172f, innerW - 48f, 20f), currentVol, 0f, 1f);
                if (Mathf.Abs(newVol - currentVol) > 0.01f)
                {
                    if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(newVol);
                }
            }
            else // KONTEN TAB EDUKASI (DENGAN KERTAS TERANG & SCROLL)
            {
                GUIStyle eduTitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 17,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                SetAllTextColors(eduTitle, new Color(0.24f, 0.14f, 0.06f));
                GUI.Label(new Rect(innerX, innerY + 10f, innerW, 26f), "🌳 Hutan: Habitat Utama Kehidupan Satwa", eduTitle);

                // Garis pemisah
                GUI.DrawTexture(new Rect(innerX + 30f, innerY + 36f, innerW - 60f, 1f), dividerLineTex);

                // Area ScrollView Edukasi
                float scrollAreaX = innerX + 16f;
                float scrollAreaY = innerY + 44f;
                float scrollAreaW = innerW - 32f;
                float scrollAreaH = innerH - 52f;

                GUIStyle eduTextStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    wordWrap = true,
                    alignment = TextAnchor.UpperLeft,
                    richText = true
                };
                // Kunci semua state warna (normal, hover, active, dll) ke cokelat gelap tegas
                SetAllTextColors(eduTextStyle, new Color(0.20f, 0.14f, 0.08f));

                string fullEduText =
                    "Hutan merupakan habitat alami bagi berbagai jenis satwa, mulai dari hewan kecil seperti serangga dan burung hingga hewan besar seperti harimau, gajah, dan orangutan.\n\n" +
                    "Hutan menyediakan segala kebutuhan yang diperlukan satwa untuk bertahan hidup, seperti makanan, air, dan tempat berlindung dari ancaman predator maupun perubahan cuaca.\n\n" +
                    "Selain itu, hutan juga menjadi tempat bagi satwa untuk berkembang biak dan merawat anak-anaknya hingga mampu hidup mandiri. Setiap satwa memiliki peran dan ketergantungan terhadap lingkungan hutan.\n\n" +
                    "Oleh karena itu, menjaga kelestarian hutan sangat penting agar satwa tetap memiliki tempat tinggal yang aman, sumber makanan yang cukup, serta lingkungan yang mendukung kelangsungan hidup mereka. Jika hutan rusak atau ditebang secara berlebihan, satwa dapat kehilangan habitatnya, kesulitan mencari makanan, bahkan terancam punah.\n\n" +
                    "───────────────────────\n" +
                    "🎮 <b>THE LAST HOME</b>\n" +
                    "• <b>Karakter Utama:</b> Prisbim (Anak Monyet Ceria)\n" +
                    "• <b>Musik:</b> Amit Weiner - Undercover Rabbit";

                GUIContent eduContent = new GUIContent(fullEduText);
                float calcHeight = eduTextStyle.CalcHeight(eduContent, scrollAreaW - 25f);
                float contentHeight = Mathf.Max(calcHeight + 20f, scrollAreaH);

                scrollPosEdu = GUI.BeginScrollView(
                    new Rect(scrollAreaX, scrollAreaY, scrollAreaW, scrollAreaH),
                    scrollPosEdu,
                    new Rect(0, 0, scrollAreaW - 20f, contentHeight),
                    false,
                    true
                );

                GUI.Label(new Rect(0, 0, scrollAreaW - 20f, contentHeight), eduContent, eduTextStyle);

                GUI.EndScrollView();
            }

            // 6. Tombol "Tutup Pengaturan" (Hijau Daun Segar di Bawah)
            GUIStyle closeBtnStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            closeBtnStyle.normal.background = btnCloseTex;
            SetAllTextColors(closeBtnStyle, Color.white);

            float closeW = 210f;
            float closeH = 40f;
            float closeX = x + (boxW - closeW) / 2f;
            float closeY = y + boxH - closeH - 14f;

            if (GUI.Button(new Rect(closeX, closeY, closeW, closeH), "✓ TUTUP PENGATURAN", closeBtnStyle))
            {
                ShowMenu = false;
            }
        }
    }
}
