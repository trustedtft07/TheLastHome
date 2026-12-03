using System.Collections.Generic;
using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Menghasilkan efek atmosferik daun-daun terbang melayang tertiup angin dan kelopak bunga berjatuhan lembut.
    /// Didesain khusus untuk Scene 1 (Level 1 - Menu Utama) dan Scene 2 (Hutan Asri)
    /// tanpa mengubah tata letak objek asli atau warna yang sudah ada.
    /// </summary>
    public class FallingLeavesEffect : MonoBehaviour
    {
        [Header("Pengaturan Jumlah Partikel")]
        [Tooltip("Jumlah total daun dan kelopak bunga yang melayang")]
        public int totalLeavesCount = 20;

        [Tooltip("Aktifkan untuk suasana pasca kebakaran: daun gosong & serpihan abu berterbangan")]
        public bool scorchedFireMode = false;

        [Header("Kecepatan & Angin")]
        [Tooltip("Kecepatan jatuh ke bawah")]
        public float fallSpeedMin = 0.45f;
        public float fallSpeedMax = 1.15f;

        [Tooltip("Kekuatan hembusan angin ke samping (kiri / kanan)")]
        public float windSpeed = 0.55f;

        [Tooltip("Keliukan goyangan ayunan daun di udara")]
        public float swayAmplitude = 0.45f;
        public float swayFrequency = 1.6f;

        [Header("Skala & Ukuran")]
        public float minScale = 0.025f;
        public float maxScale = 0.055f;

        [Header("Area Jatuh Partikel (Sesuai Kamera)")]
        public float spawnAreaWidth = 20f;
        public float spawnAreaTop = 6.2f;
        public float spawnAreaBottom = -5.8f;

        private class LeafParticle
        {
            public GameObject go;
            public SpriteRenderer sr;
            public Vector3 position;
            public float fallSpeed;
            public float horizontalDrift;
            public float swayOffset;
            public float swayFreq;
            public float rotSpeed;
            public float baseScale;
            public float currentRot;
            public float flipProgress;
            public float flipSpeed;
        }

        private List<LeafParticle> particles = new List<LeafParticle>();
        private static List<Sprite> leafSpritesCache;
        private static Sprite petalSpriteCache;

        private void Start()
        {
            LoadSprites();

            // Inisialisasi daun-daun bertebaran di seluruh layar sejak awal (tidak mulai dari kosong)
            for (int i = 0; i < totalLeavesCount; i++)
            {
                particles.Add(CreateLeafParticle(true));
            }
        }

        private void LoadSprites()
        {
            if (leafSpritesCache == null)
            {
                leafSpritesCache = new List<Sprite>();

                // Coba muat sprite daun dari project
#if UNITY_EDITOR
                var s1 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Foliage/daun_1.png");
                var s2 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Foliage/daun_7.png");
                if (s1 != null) leafSpritesCache.Add(s1);
                if (s2 != null) leafSpritesCache.Add(s2);
#endif
                if (leafSpritesCache.Count == 0)
                {
                    leafSpritesCache.Add(CreateProceduralLeafSprite());
                }
            }

            if (petalSpriteCache == null)
            {
                petalSpriteCache = CreateProceduralPetalSprite();
            }
        }

        private LeafParticle CreateLeafParticle(bool randomizeY)
        {
            var leafGo = new GameObject("FallingLeaf");
            leafGo.transform.SetParent(this.transform);

            var sr = leafGo.AddComponent<SpriteRenderer>();
            sr.sortingOrder = scorchedFireMode ? 4 : 7; // Di depan background & pohon, di belakang UI
            sr.material = new Material(Shader.Find("Sprites/Default"));

            bool isPetal = Random.value < 0.3f;
            if (scorchedFireMode)
            {
                // Mode Kebakaran: 70% Daun Gosong / Hangus, 30% Serpihan Abu & Bara Kecil
                if (isPetal && petalSpriteCache != null)
                {
                    sr.sprite = petalSpriteCache;
                    Color[] ashColors = {
                        new Color(0.18f, 0.16f, 0.16f, 0.78f), // Abu arang gelap
                        new Color(0.32f, 0.28f, 0.26f, 0.72f), // Abu kebakaran
                        new Color(0.95f, 0.42f, 0.12f, 0.85f)  // Bara api kecil menyala
                    };
                    sr.color = ashColors[Random.Range(0, ashColors.Length)];
                }
                else
                {
                    if (leafSpritesCache != null && leafSpritesCache.Count > 0)
                    {
                        sr.sprite = leafSpritesCache[Random.Range(0, leafSpritesCache.Count)];
                    }
                    Color[] burntLeafColors = {
                        new Color(0.15f, 0.11f, 0.10f, 0.92f), // Daun gosong hitam arang
                        new Color(0.28f, 0.16f, 0.11f, 0.90f), // Daun cokelat hangus
                        new Color(0.24f, 0.21f, 0.20f, 0.88f), // Daun abu gelap
                        new Color(0.45f, 0.20f, 0.10f, 0.88f)  // Daun kering terbakar kemerahan
                    };
                    sr.color = burntLeafColors[Random.Range(0, burntLeafColors.Length)];
                }
            }
            else if (isPetal && petalSpriteCache != null)
            {
                sr.sprite = petalSpriteCache;
                // Nuansa kelopak bunga merah muda lembut / krem keemasan
                Color[] petalColors = {
                    new Color(1f, 0.72f, 0.82f, 0.88f), // Soft Pink
                    new Color(1f, 0.82f, 0.65f, 0.88f), // Peach Gold
                    new Color(0.95f, 0.88f, 0.98f, 0.85f) // Soft Violet
                };
                sr.color = petalColors[Random.Range(0, petalColors.Length)];
            }
            else
            {
                if (leafSpritesCache != null && leafSpritesCache.Count > 0)
                {
                    sr.sprite = leafSpritesCache[Random.Range(0, leafSpritesCache.Count)];
                }
                // Nuansa daun hutan segar & daun emas gugur
                Color[] leafColors = {
                    new Color(0.48f, 0.82f, 0.35f, 0.9f), // Fresh Forest Green
                    new Color(0.68f, 0.88f, 0.42f, 0.92f), // Lime Green
                    new Color(0.88f, 0.78f, 0.32f, 0.85f), // Golden Leaf
                    new Color(0.38f, 0.68f, 0.30f, 0.88f)  // Emerald
                };
                sr.color = leafColors[Random.Range(0, leafColors.Length)];
            }

            float startX = Random.Range(-spawnAreaWidth * 0.5f, spawnAreaWidth * 0.5f);
            float startY = randomizeY ? Random.Range(spawnAreaBottom, spawnAreaTop) : spawnAreaTop + Random.Range(0.2f, 1.5f);

            var p = new LeafParticle
            {
                go = leafGo,
                sr = sr,
                position = new Vector3(startX, startY, 0f),
                fallSpeed = Random.Range(fallSpeedMin, fallSpeedMax),
                horizontalDrift = windSpeed + Random.Range(-0.15f, 0.25f),
                swayOffset = Random.Range(0f, 10f),
                swayFreq = Random.Range(swayFrequency * 0.8f, swayFrequency * 1.3f),
                rotSpeed = Random.Range(25f, 65f) * (Random.value > 0.5f ? 1f : -1f),
                baseScale = Random.Range(minScale, maxScale) * (isPetal ? 0.85f : 1f),
                currentRot = Random.Range(0f, 360f),
                flipProgress = Random.Range(0f, 10f),
                flipSpeed = Random.Range(1.8f, 3.5f)
            };

            UpdateTransform(p);
            return p;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            foreach (var p in particles)
            {
                // 1. Jatuh ke bawah
                p.position.y -= p.fallSpeed * dt;

                // 2. Tertiup angin ke samping kanan
                p.position.x += p.horizontalDrift * dt;

                // 3. Efek ayunan sinusoidal melayang letoy di udara
                float sway = Mathf.Sin(Time.time * p.swayFreq + p.swayOffset) * swayAmplitude * dt;
                p.position.x += sway;

                // 4. Rotasi pelan
                p.currentRot += p.rotSpeed * dt;

                // 5. Efek berputar 3D tipis (daun tampak berputar bolak-balik seperti terbalik di angin)
                p.flipProgress += dt * p.flipSpeed;

                // Reset bila sudah melewati batas bawah layar atau sisi kanan layar
                if (p.position.y < spawnAreaBottom || p.position.x > (spawnAreaWidth * 0.55f))
                {
                    p.position.y = spawnAreaTop + Random.Range(0.2f, 1.8f);
                    p.position.x = Random.Range(-spawnAreaWidth * 0.55f, spawnAreaWidth * 0.2f);
                    p.fallSpeed = Random.Range(fallSpeedMin, fallSpeedMax);
                    p.swayOffset = Random.Range(0f, 10f);
                }

                UpdateTransform(p);
            }
        }

        private void UpdateTransform(LeafParticle p)
        {
            p.go.transform.position = p.position;

            // Skala X diberi efek lipatan (flutter) saat berputar di udara
            float flutter = Mathf.Cos(p.flipProgress);
            p.go.transform.localScale = new Vector3(p.baseScale * flutter, p.baseScale, 1f);
            p.go.transform.rotation = Quaternion.Euler(0f, 0f, p.currentRot);
        }

        /// <summary>
        /// Tekstur daun prosedural lembut bila aset gambar belum siap
        /// </summary>
        private static Sprite CreateProceduralLeafSprite()
        {
            int w = 64, h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(w * 0.5f, h * 0.5f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - center.x) / (w * 0.35f);
                    float dy = (y - center.y) / (h * 0.5f);
                    float r2 = dx * dx + dy * dy;
                    if (r2 <= 1.0f)
                    {
                        float alpha = Mathf.SmoothStep(1.0f, 0.4f, r2);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        /// <summary>
        /// Tekstur kelopak bunga berbentuk oval tetesan lembut
        /// </summary>
        private static Sprite CreateProceduralPetalSprite()
        {
            int w = 48, h = 48;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(w * 0.5f, h * 0.45f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - center.x) / (w * 0.32f);
                    float dy = (y - center.y) / (h * 0.42f);
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r <= 1.0f)
                    {
                        float a = Mathf.Cos(r * Mathf.PI * 0.5f);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
