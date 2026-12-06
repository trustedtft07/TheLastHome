using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    public class Scene4ReunionController : MonoBehaviour
    {
        [Header("Karakter Monyet")]
        public GameObject huggingPairObject;

        [Header("Pesan Reuni")]
        public string reunionTitle = "";
        [TextArea(4, 12)]
        public string reunionMessage = "";

        [Header("Animasi Hati")]
        public Sprite heartSprite;
        public float heartSpawnInterval = 0.52f;

        [Header("Tombol Lanjutkan")]
        public GameObject nextButtonObject;

        private Vector3 nextButtonBaseScale = Vector3.one;
        private bool nextButtonRevealed = false;

        private void Start()
        {
            StorybookUI.EnsureEventSystem();

            if (nextButtonObject == null) nextButtonObject = GameObject.Find("tombol lanjutkan");
            if (nextButtonObject != null)
            {
                nextButtonBaseScale = nextButtonObject.transform.localScale;
                nextButtonObject.SetActive(false);
            }

            if (heartSprite == null)
            {
                heartSprite = StorybookUI.LoadSprite("UI/ui_heart");
            }

            StartCoroutine(ReunionRoutine());
            if (huggingPairObject != null && heartSprite != null)
            {
                StartCoroutine(SpawnFloatingHeartsRoutine());
            }
        }

        private IEnumerator ReunionRoutine()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            bool alreadySeen = SceneStoryProgress.IsReunionSeen(sceneName);
            if (alreadySeen) RevealNextButton();

            yield return new WaitForSeconds(0.4f);

            if (huggingPairObject == null)
            {
                if (!alreadySeen) ShowReunionMessage();
                yield break;
            }

            Vector3 baseScale = huggingPairObject.transform.localScale;
            float hugTime = 0f;
            bool dialogShown = alreadySeen;

            while (true)
            {
                hugTime += Time.deltaTime;
                float sway = Mathf.Sin(hugTime * 2.0f) * 1.4f;
                float breath = Mathf.Sin(hugTime * 2.6f) * 0.02f;

                huggingPairObject.transform.localScale = new Vector3(
                    baseScale.x * (1f + breath),
                    baseScale.y * (1f - breath * 0.4f),
                    baseScale.z
                );
                huggingPairObject.transform.rotation = Quaternion.Euler(0f, 0f, sway);

                if (!dialogShown && hugTime >= 1.8f)
                {
                    dialogShown = true;
                    ShowReunionMessage();
                }

                yield return null;
            }
        }

        private IEnumerator SpawnFloatingHeartsRoutine()
        {
            SpriteRenderer pairSr = huggingPairObject.GetComponent<SpriteRenderer>();
            int heartSortingOrder = pairSr != null ? pairSr.sortingOrder + 2 : 5;
            int heartSortingLayer = pairSr != null ? pairSr.sortingLayerID : 0;

            yield return new WaitForSeconds(0.15f);

            int index = 0;
            while (huggingPairObject != null)
            {
                Bounds b = pairSr != null
                    ? pairSr.bounds
                    : new Bounds(huggingPairObject.transform.position, new Vector3(2f, 2.5f, 0f));

                float spreadX = Mathf.Lerp(-0.85f, 0.85f, (index % 3) * 0.5f) + Random.Range(-0.20f, 0.20f);
                Vector3 spawnPos = new Vector3(b.center.x + spreadX, b.max.y - 0.12f + Random.Range(-0.08f, 0.14f), 0f);
                float targetScale = Random.Range(0.42f, 0.62f);
                StartCoroutine(AnimateSingleHeart(spawnPos, targetScale, heartSortingLayer, heartSortingOrder));

                index++;
                yield return new WaitForSeconds(heartSpawnInterval + Random.Range(-0.10f, 0.14f));
            }
        }

        private IEnumerator AnimateSingleHeart(Vector3 startPos, float targetScale, int sortingLayerId, int sortingOrder)
        {
            GameObject heartGo = new GameObject("FloatingHeart");
            heartGo.transform.position = startPos;
            heartGo.transform.localScale = Vector3.zero;

            SpriteRenderer sr = heartGo.AddComponent<SpriteRenderer>();
            sr.sprite = heartSprite;
            sr.sortingLayerID = sortingLayerId;
            sr.sortingOrder = sortingOrder;

            float duration = Random.Range(2.0f, 2.6f);
            float riseHeight = Random.Range(1.5f, 2.2f);
            float swayAmp = Random.Range(0.18f, 0.34f);
            float swayFreq = Random.Range(2.4f, 3.6f);
            float swayPhase = Random.Range(0f, 6.28f);
            float tiltDir = Random.value > 0.5f ? 1f : -1f;

            float elapsed = 0f;
            while (elapsed < duration && heartGo != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                float x = startPos.x + Mathf.Sin(elapsed * swayFreq + swayPhase) * swayAmp;
                float y = startPos.y + Mathf.SmoothStep(0f, riseHeight, t);
                heartGo.transform.position = new Vector3(x, y, 0f);

                // Pop in smoothly during the first 20%, gently pulse, then shrink slightly at the top.
                float pop = t < 0.2f
                    ? Mathf.SmoothStep(0f, 1.12f, t / 0.2f)
                    : Mathf.Lerp(1.12f, 0.92f, (t - 0.2f) / 0.8f);
                heartGo.transform.localScale = Vector3.one * (targetScale * pop);
                heartGo.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(elapsed * 3f + swayPhase) * 10f * tiltDir);

                float alpha = t < 0.15f
                    ? t / 0.15f
                    : (t > 0.65f ? 1f - ((t - 0.65f) / 0.35f) : 1f);
                sr.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));

                yield return null;
            }

            if (heartGo != null) Destroy(heartGo);
        }

        private void ShowReunionMessage()
        {
            if (string.IsNullOrWhiteSpace(reunionMessage))
            {
                RevealNextButton();
                return;
            }
            string sceneName = SceneManager.GetActiveScene().name;
            EducationDialogUI.ShowDialog(reunionTitle, reunionMessage, () =>
            {
                SceneStoryProgress.MarkReunionSeen(sceneName);
                RevealNextButton();
            });
        }

        private void RevealNextButton()
        {
            if (nextButtonRevealed || nextButtonObject == null) return;
            nextButtonRevealed = true;
            StartCoroutine(RevealNextButtonRoutine());
        }

        private IEnumerator RevealNextButtonRoutine()
        {
            SimpleButtonTrigger trigger = nextButtonObject.GetComponent<SimpleButtonTrigger>();
            if (trigger != null) trigger.SetBaseScale(nextButtonBaseScale);

            nextButtonObject.SetActive(true);
            nextButtonObject.transform.localScale = Vector3.zero;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 3.5f;
                nextButtonObject.transform.localScale = nextButtonBaseScale * Mathf.SmoothStep(0f, 1f, t);
                yield return null;
            }
            nextButtonObject.transform.localScale = nextButtonBaseScale;
        }
    }
}
