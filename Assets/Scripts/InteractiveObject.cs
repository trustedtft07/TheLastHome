using System.Collections;
using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Menangani interaksi klik pada pohon, buah apel, satwa, dan pohon tumbang.
    /// Menampilkan dialog edukasi tentang fungsi hutan serta dampak kerusakan habitat.
    /// </summary>
    public class InteractiveObject : MonoBehaviour
    {
        public enum ObjectType
        {
            Pohon,
            Buah,
            Prisbim,
            PohonTumbang
        }

        public ObjectType type = ObjectType.Pohon;

        [Header("Edukasi")]
        [TextArea(2, 5)]
        public string educationTitle = "";
        [TextArea(3, 12)]
        public string educationDescription = "";

        private Vector3 initialScale;
        private bool isReacting = false;

        [Header("Petunjuk Visual Interaktif")]
        [Tooltip("Apakah objek ini memiliki animasi denyut petunjuk sentuh")]
        public bool showPulseHint = true;
        public float hintPulseSpeed = 2.4f;
        public float hintPulseAmount = 0.06f;
        private float hintRandomOffset;

        private void Start()
        {
            initialScale = transform.localScale;
            hintRandomOffset = Random.Range(0f, 5f);

            // Jika objek adalah pohon tumbang, batang, atau ranting: matikan pulse hint agar diam total
            if (type == ObjectType.PohonTumbang || gameObject.name.ToLower().Contains("ranting") || gameObject.name.ToLower().Contains("tunggul") || gameObject.name.ToLower().Contains("pohon"))
            {
                showPulseHint = false;
            }

            if (GetComponent<Collider2D>() == null)
            {
                var sr = GetComponent<SpriteRenderer>();
                var col = gameObject.AddComponent<BoxCollider2D>();
                if (sr != null && sr.sprite != null)
                {
                    col.size = sr.sprite.rect.size / sr.sprite.pixelsPerUnit;
                }
                else
                {
                    col.size = Vector2.one * 1.5f;
                }
            }

            // Pesan edukasi default jika belum diset
            if (string.IsNullOrEmpty(educationDescription))
            {
                SetDefaultEducation();
            }
        }

        private void Update()
        {
            // Efek denyut lembut petunjuk sentuh (hint pulse) saat idle
            if (showPulseHint && !isReacting)
            {
                float pulse = Mathf.Sin((Time.time + hintRandomOffset) * hintPulseSpeed) * hintPulseAmount;
                transform.localScale = new Vector3(
                    initialScale.x * (1f + pulse),
                    initialScale.y * (1f + pulse),
                    initialScale.z
                );
            }
        }

        private void SetDefaultEducation()
        {
            switch (type)
            {
                case ObjectType.Pohon:
                    educationTitle = "🌳 Pohon Rindang: Rumah & Pelindung Hutan";
                    educationDescription = "Pohon-pohon di hutan adalah tempat tinggal alami bagi Prisbim dan berbagai satwa. Ranting serta dedaunan lebat menjadi tempat berlindung dari hujan, terik matahari, dan pemangsa, sekaligus tempat aman untuk berkembang biak!";
                    break;

                case ObjectType.Buah:
                    educationTitle = "🍎 Buah Hutan: Sumber Makanan Alami Satwa";
                    educationDescription = "Pohon-pohon di hutan menghasilkan berbagai jenis buah yang segar dan bergizi. Buah-buahan tersebut menjadi salah satu sumber makanan utama bagi satwa liar, seperti monyet, burung, orangutan, dan berbagai hewan lainnya. Selain buah, beberapa satwa juga memakan daun, biji-bijian, dan bagian tumbuhan lainnya untuk memenuhi kebutuhan hidup mereka.\n\n" +
                        "Saat satwa memakan buah dan berpindah dari satu tempat ke tempat lain, mereka turut membantu menyebarkan biji melalui kotoran yang dikeluarkan. Biji-biji tersebut kemudian dapat tumbuh menjadi pohon baru jika berada di lingkungan yang sesuai.\n\n" +
                        "Proses ini sangat penting bagi kelestarian hutan karena membantu menjaga regenerasi tumbuhan secara alami. Hubungan antara pohon dan satwa saling menguntungkan. Pohon menyediakan makanan bagi satwa, sedangkan satwa membantu menyebarkan biji agar tumbuhan baru dapat tumbuh.\n\n" +
                        "Namun, jika pohon-pohon di hutan terus ditebang atau mengalami kerusakan, sumber makanan satwa akan semakin berkurang. Akibatnya, satwa dapat kesulitan mencari makanan dan kehilangan tempat hidupnya.\n\n" +
                        "Tahukah kamu? Satwa bukan hanya penghuni hutan, tetapi juga berperan penting dalam membantu menjaga hutan agar tetap tumbuh dan lestari. Yuk, jaga hutan sebagai sumber kehidupan bagi semua makhluk!";
                    break;

                case ObjectType.Prisbim:
                    educationTitle = "🐒 Prisbim: Anak Monyet yang Ceria";
                    educationDescription = "Halo, namaku Prisbim! Aku hidup bahagia bersama keluargaku di atas pohon hutan yang masih hijau dan asri ini. Hutan adalah rumah terindah kami, tempat kami mencari makan dan bermain setiap hari!";
                    break;

                case ObjectType.PohonTumbang:
                    educationTitle = "🪵 Kerusakan Habitat & Penebangan Hutan";
                    educationDescription = "Hutan dapat mengalami kerusakan akibat berbagai aktivitas manusia, salah satunya penebangan pohon secara berlebihan dan kebakaran hutan. Penebangan pohon biasanya dilakukan untuk mengambil kayu, membuka lahan perkebunan, atau membangun permukiman. Sementara itu, kebakaran hutan dapat terjadi akibat aktivitas manusia, seperti membakar lahan sembarangan, maupun faktor alam seperti cuaca panas dan kekeringan.\n\n" +
                        "Kedua hal tersebut dapat merusak habitat alami berbagai jenis satwa. Ketika pohon-pohon ditebang atau hutan terbakar, hewan kehilangan tempat tinggal, sumber makanan, dan tempat berlindung. Sarang serta tempat berkembang biak mereka juga dapat ikut hancur. Akibatnya, satwa terpaksa berpindah ke wilayah lain untuk bertahan hidup. Bahkan, beberapa hewan dapat mengalami luka, kelaparan, hingga kematian akibat kebakaran hutan.\n\n" +
                        "Ayo lindungi hutan! Hindari penebangan liar dan pembakaran hutan karena hutan bukan hanya kumpulan pepohonan, tetapi juga rumah bagi berbagai jenis satwa yang harus kita jaga bersama.";
                    break;
            }
        }

        private void OnMouseEnter()
        {
            if (!isReacting)
            {
                // Sedikit membesar ketika mouse diarahkan (hover)
                transform.localScale = initialScale * 1.12f;
            }
        }

        private void OnMouseExit()
        {
            if (!isReacting)
            {
                transform.localScale = initialScale;
            }
        }

        private void OnMouseDown()
        {
            if (!isReacting)
            {
                StartCoroutine(BounceReaction());
            }

            // Tampilkan popup dialog edukasi
            EducationDialogUI.ShowDialog(educationTitle, educationDescription);
        }

        private IEnumerator BounceReaction()
        {
            isReacting = true;
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                float scaleMod = 1f + Mathf.Sin(t * Mathf.PI / 0.35f) * 0.16f;
                transform.localScale = initialScale * scaleMod;
                yield return null;
            }
            transform.localScale = initialScale;
            isReacting = false;
        }
    }
}
