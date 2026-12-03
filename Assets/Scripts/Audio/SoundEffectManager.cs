using UnityEngine;

namespace TheLastHome
{
    public class SoundEffectManager : MonoBehaviour
    {
        public static SoundEffectManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            AudioListener.volume = 0f;

            AudioSource src = GetComponent<AudioSource>();
            if (src != null)
            {
                src.mute = true;
                src.volume = 0f;
                src.Stop();
            }
        }

        public static void PlayClueSound(int clueIndex = 1)
        {
        }

        public static void PlayAllCluesCompleteSound()
        {
        }

        public static void PlayTapSound()
        {
        }
    }
}
