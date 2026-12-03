using UnityEngine;

namespace TheLastHome
{
    /// <summary>
    /// Menghasilkan efek suara interaktif game (SFX) yang jernih dan menyenangkan secara prosedural:
    /// - Suara klik/sentuh jejak (Chime / Bell / Pop penemuan jejak petualangan)
    /// - Suara petunjuk lengkap / sukses (Fanfare / Sukses)
    /// - Suara langkah kaki monyet / tap
    /// Bekerja mandiri tanpa ketergantungan file eksternal dan bisa di-trigger dari mana saja.
    /// </summary>
    public class SoundEffectManager : MonoBehaviour
    {
        public static SoundEffectManager Instance { get; private set; }

        private AudioSource audioSource;
        private static AudioClip clueFoundClip;
        private static AudioClip allCluesCompleteClip;
        private static AudioClip tapClickClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            audioSource.spatialBlend = 0f; // 2D Sound (terdengar jelas di seluruh layar)
            audioSource.playOnAwake = false;

            if (clueFoundClip == null) clueFoundClip = CreateClueFoundSound();
            if (allCluesCompleteClip == null) allCluesCompleteClip = CreateSuccessFanfareSound();
            if (tapClickClip == null) tapClickClip = CreateTapClickSound();
        }

        public static void PlayClueSound(int clueIndex = 1)
        {
            if (Instance == null)
            {
                var go = new GameObject("SoundEffectManager");
                Instance = go.AddComponent<SoundEffectManager>();
            }

            // Variasi nada per petunjuk (nada makin tinggi seiring petunjuk ditemukan)
            float pitch = 1.0f + (clueIndex * 0.15f);
            Instance.audioSource.pitch = pitch;
            Instance.audioSource.PlayOneShot(clueFoundClip, 0.9f);
        }

        public static void PlayAllCluesCompleteSound()
        {
            if (Instance == null)
            {
                var go = new GameObject("SoundEffectManager");
                Instance = go.AddComponent<SoundEffectManager>();
            }

            Instance.audioSource.pitch = 1.0f;
            Instance.audioSource.PlayOneShot(allCluesCompleteClip, 1.0f);
        }

        public static void PlayTapSound()
        {
            if (Instance == null)
            {
                var go = new GameObject("SoundEffectManager");
                Instance = go.AddComponent<SoundEffectManager>();
            }

            Instance.audioSource.pitch = Random.Range(0.95f, 1.05f);
            Instance.audioSource.PlayOneShot(tapClickClip, 0.7f);
        }

        /// <summary>
        /// Nada lonceng magis penemuan jejak (Ding / Chime)
        /// </summary>
        private static AudioClip CreateClueFoundSound()
        {
            int sampleRate = 44100;
            float duration = 0.55f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            float freq1 = 587.33f; // D5
            float freq2 = 880.00f; // A5
            float freq3 = 1174.66f; // D6

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 6.5f); // Fade out lembut

                // Harmonik lonceng kristal yang manis khas game petualangan
                float wave = Mathf.Sin(2f * Mathf.PI * freq1 * t) * 0.45f
                           + Mathf.Sin(2f * Mathf.PI * freq2 * t) * 0.35f
                           + Mathf.Sin(2f * Mathf.PI * freq3 * t) * 0.20f;

                samples[i] = wave * envelope * 0.65f;
            }

            AudioClip clip = AudioClip.Create("ClueFoundSFX", totalSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>
        /// Melodi riang sukses 3 petunjuk lengkap (Arpeggio gembira)
        /// </summary>
        private static AudioClip CreateSuccessFanfareSound()
        {
            int sampleRate = 44100;
            float duration = 1.1f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            // Rangkaian nada riang: C5 -> E5 -> G5 -> C6
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
            float noteDur = duration / notes.Length;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int noteIdx = Mathf.Clamp((int)(t / noteDur), 0, notes.Length - 1);
                float noteTime = t - (noteIdx * noteDur);

                float freq = notes[noteIdx];
                float env = Mathf.Exp(-noteTime * 4.8f);

                float wave = Mathf.Sin(2f * Mathf.PI * freq * noteTime)
                           + Mathf.Sin(2f * Mathf.PI * freq * 2f * noteTime) * 0.3f;

                samples[i] = wave * env * 0.55f;
            }

            AudioClip clip = AudioClip.Create("CluesCompleteSFX", totalSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>
        /// Suara klik / tap lembut
        /// </summary>
        private static AudioClip CreateTapClickSound()
        {
            int sampleRate = 44100;
            float duration = 0.08f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = 1f - (t / duration);
                samples[i] = Mathf.Sin(2f * Mathf.PI * 620f * t) * env * 0.4f;
            }

            AudioClip clip = AudioClip.Create("TapClickSFX", totalSamples, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
