using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Menampilkan ikon petunjuk melayang (floating pulse/glow icon) di atas objek interaktif
    /// agar pemain tahu objek tersebut (apel di Scene 2, tunggul besar di Scene 3) bisa disentuh/diklik.
    /// </summary>
    public class InteractiveHintPrompt : MonoBehaviour
    {
        [Header("Pengaturan Posisi Petunjuk")]
        public Vector3 offset = new Vector3(0f, 1.2f, 0f);

        [Header("Animasi Melayang & Denyut")]
        public float bobSpeed = 2.4f;
        public float bobHeight = 0.14f;
        public float pulseSpeed = 3.2f;

        private GameObject hintObj;
        private SpriteRenderer hintRenderer;
        private Vector3 baseWorldPos;
        private float randomOffset;

        private void Start()
        {
            randomOffset = Random.Range(0f, 3f);
            CreateHintVisual();
        }

        private void CreateHintVisual()
        {
            hintObj = new GameObject("Hint_TouchIndicator");
            hintObj.transform.SetParent(this.transform);
            
            // Tempatkan di atas objek
            hintObj.transform.localPosition = offset;
            hintObj.transform.localScale = Vector3.one * 0.45f;

            hintRenderer = hintObj.AddComponent<SpriteRenderer>();

            // Cari sprite ikon info/tanda seru bawaan project jika ada
            Sprite iconSprite = Resources.Load<Sprite>("ui_icon_info");
            if (iconSprite == null)
            {
                // Fallback cari di Aset Item
                var loaded = Resources.FindObjectsOfTypeAll<Sprite>();
                foreach (var s in loaded)
                {
                    if (s.name == "ui_icon_info" || s.name.Contains("ui_icon_alert") || s.name.Contains("ui_icon_info"))
                    {
                        iconSprite = s;
                        break;
                    }
                }
            }

            if (iconSprite != null)
            {
                hintRenderer.sprite = iconSprite;
            }
            else
            {
                // Jika sprite tidak ada di Resources, buat procedural icon lingkaran berkilau
                hintRenderer.sprite = CreateCircularHintSprite();
            }

            hintRenderer.sortingOrder = 20; // Di atas objek lainnya
            hintRenderer.color = new Color(1f, 0.95f, 0.35f, 0.95f); // Kuning cerah bersinar
        }

        private void Update()
        {
            if (hintObj == null) return;

            float t = Time.time * bobSpeed + randomOffset;
            float p = Time.time * pulseSpeed + randomOffset;

            // Efek melayang naik turun
            float currentY = offset.y + Mathf.Sin(t) * bobHeight;
            hintObj.transform.localPosition = new Vector3(offset.x, currentY, offset.z);

            // Efek berdenyut (pulse scale)
            float scalePulse = 0.45f + Mathf.Sin(p) * 0.05f;
            hintObj.transform.localScale = new Vector3(scalePulse, scalePulse, 1f);
        }

        private Sprite CreateCircularHintSprite()
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f - 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    if (dist <= radius)
                    {
                        // Lingkaran dengan lingkaran luar putih dan isi transparan / glowing
                        float alpha = Mathf.Clamp01((radius - dist) / 3f);
                        if (dist > radius - 6f)
                        {
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                        }
                        else
                        {
                            tex.SetPixel(x, y, new Color(1f, 0.85f, 0.1f, 0.85f * alpha));
                        }
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
