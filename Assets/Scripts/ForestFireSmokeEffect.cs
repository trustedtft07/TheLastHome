using System.Collections.Generic;
using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Menghasilkan efek animasi asap kebakaran hutan yang artistik, lembut, dan natural.
    /// Gumpalan asap semi-transparan bergulung ke atas, membesar pelan-pelan, dan menghilang lembut di udara.
    /// Disesuaikan otomatis dengan tema kebakaran hutan 2D di Scene 3 tanpa merusak atau mengubah desain user.
    /// </summary>
    public class ForestFireSmokeEffect : MonoBehaviour
    {
        [Header("Pengaturan Asap Kebakaran")]
        [Tooltip("Jumlah gumpalan asap per titik kobaran api")]
        public int puffsPerFire = 12; // Diperbanyak agar kepulan asap padat dan ramai

        [Tooltip("Kecepatan naik asap ke atas")]
        public float riseSpeed = 0.95f;

        [Tooltip("Lama hidup satu gumpalan asap sebelum hilang")]
        public float puffLifetime = 4.5f;

        [Tooltip("Warna dasar asap kobaran api")]
        public Color smokeColor = new Color(0.24f, 0.18f, 0.16f, 0.42f);

        [Header("Kabut Asap Melayang Area Sekitar (Ambient Smog)")]
        [Tooltip("Jumlah gumpalan kabut asap besar melayang di langit")]
        public int ambientHazeCount = 10;
        public Color ambientHazeColor = new Color(0.35f, 0.22f, 0.18f, 0.22f);

        private static Sprite smokeSpriteCache;

        private class SmokePuff
        {
            public GameObject go;
            public SpriteRenderer sr;
            public Vector3 startPos;
            public float age;
            public float maxAge;
            public float baseScale;
            public float swayOffset;
            public float swayFrequency;
        }

        private List<SmokePuff> puffs = new List<SmokePuff>();
        private List<Vector3> fireEmitters = new List<Vector3>();

        private void Start()
        {
            // Ambil semua objek api yang ada di scene sebagai sumber asal asap
            var allFlames = FindObjectsOfType<FireFlameFlicker>();
            if (allFlames != null && allFlames.Length > 0)
            {
                foreach (var f in allFlames)
                {
                    // Beri offset sedikit di atas nyala api
                    fireEmitters.Add(f.transform.position + new Vector3(0f, 0.45f, 0f));
                }
            }
            else
            {
                // Fallback jika tidak ada FireFlameFlicker, gunakan titik api default
                fireEmitters.Add(new Vector3(-6.93f, -3.5f, 0f));
                fireEmitters.Add(new Vector3(-7.93f, -1.2f, 0f));
                fireEmitters.Add(new Vector3(2.35f, -3.8f, 0f));
                fireEmitters.Add(new Vector3(3.92f, -3.8f, 0f));
            }

            if (smokeSpriteCache == null)
            {
                smokeSpriteCache = CreateSoftSmokeSprite();
            }

            // Inisialisasi gumpalan-gumpalan asap dengan waktu acak agar tidak serentak
            foreach (var emitter in fireEmitters)
            {
                for (int i = 0; i < puffsPerFire; i++)
                {
                    float initAge = (puffLifetime / puffsPerFire) * i + Random.Range(0f, 0.4f);
                    puffs.Add(CreatePuff(emitter, initAge));
                }
            }
        }

        private SmokePuff CreatePuff(Vector3 emitterPos, float startAge)
        {
            var puffGo = new GameObject("SmokePuff");
            puffGo.transform.SetParent(this.transform);

            var sr = puffGo.AddComponent<SpriteRenderer>();
            sr.sprite = smokeSpriteCache;
            sr.sortingOrder = 3; // Di depan api (order 1-2) tapi di belakang dialog/UI (order 10+)
            sr.material = new Material(Shader.Find("Sprites/Default"));

            var puff = new SmokePuff
            {
                go = puffGo,
                sr = sr,
                startPos = emitterPos + new Vector3(Random.Range(-0.15f, 0.15f), 0f, 0f),
                age = startAge,
                maxAge = puffLifetime + Random.Range(-0.4f, 0.4f),
                baseScale = Random.Range(0.28f, 0.42f),
                swayOffset = Random.Range(0f, 10f),
                swayFrequency = Random.Range(1.2f, 1.8f)
            };

            UpdatePuffTransform(puff);
            return puff;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            foreach (var p in puffs)
            {
                p.age += dt;

                // Jika sudah melewati batas hidupnya, reset kembali ke bawah nyala api
                if (p.age >= p.maxAge)
                {
                    p.age = 0f;
                    p.maxAge = puffLifetime + Random.Range(-0.4f, 0.4f);
                    p.swayOffset = Random.Range(0f, 10f);
                }

                UpdatePuffTransform(p);
            }
        }

        private void UpdatePuffTransform(SmokePuff p)
        {
            float progress = p.age / p.maxAge; // 0.0 (baru keluar) sampai 1.0 (lenyap di udara)

            // 1. Naik ke atas dengan kecepatan yang sedikit melambat di puncak
            float currentY = p.startPos.y + (progress * riseSpeed * p.maxAge);

            // 2. Meliuk-liuk tertiup angin panas ke arah atas kanan/kiri
            float swayX = Mathf.Sin(p.age * p.swayFrequency + p.swayOffset) * (0.15f + progress * 0.4f);
            // Angin sedikit mendorong ke kanan atas secara alami
            float windDriftX = progress * 0.35f;

            p.go.transform.position = new Vector3(p.startPos.x + swayX + windDriftX, currentY, 0f);

            // 3. Mengembang (membesar) seiring naiknya asap
            float scale = p.baseScale * (1f + progress * 2.8f);
            p.go.transform.localScale = new Vector3(scale, scale, 1f);

            // 4. Perubahan rotasi pelan saat bergulung
            p.go.transform.rotation = Quaternion.Euler(0, 0, (p.age + p.swayOffset) * 12f);

            // 5. Transparansi (Fade In lembut saat keluar, lalu Fade Out menghilang di langit)
            float alpha;
            if (progress < 0.2f)
            {
                alpha = Mathf.Lerp(0f, smokeColor.a, progress / 0.2f);
            }
            else
            {
                alpha = Mathf.Lerp(smokeColor.a, 0f, (progress - 0.2f) / 0.8f);
            }

            p.sr.color = new Color(smokeColor.r, smokeColor.g, smokeColor.b, alpha);
        }

        /// <summary>
        /// Membuat tekstur bulatan asap lembut (soft radial cloud puff) secara prosedural
        /// sehingga tidak butuh dependensi file gambar luar dan langsung terlihat halus
        /// </summary>
        private Sprite CreateSoftSmokeSprite()
        {
            int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float maxRadius = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    float normalizedDist = dist / maxRadius;

                    if (normalizedDist < 1f)
                    {
                        // Falloff halus kurva cosinus (sangat lembut tanpa garis tepi)
                        float a = Mathf.Cos(normalizedDist * Mathf.PI * 0.5f);
                        a = a * a; // quadratic smoothing
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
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
