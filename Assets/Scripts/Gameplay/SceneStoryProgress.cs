using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastHome
{
    public class SceneStoryProgress : MonoBehaviour
    {
        private const string PrefabResourcePath = "UI/Prefabs/ExplorationTrackerUI";

        private static SceneStoryProgress instance;

        private class TopicEntry
        {
            public string key;
            public string label;
            public bool isRead;
            public Image chipBg;
            public Image checkIcon;
            public Text chipText;
        }

        private readonly List<TopicEntry> topics = new List<TopicEntry>();
        private readonly Dictionary<string, TopicEntry> topicByKey = new Dictionary<string, TopicEntry>();

        private ExplorationTrackerView view;
        private GameObject nextButtonObject;
        private Vector3 nextButtonBaseScale = Vector3.one;
        private GameObject companionBirdObject;
        private Vector3 companionBirdBaseScale = Vector3.one;

        private bool nextButtonRevealed = false;
        private bool introRead = false;
        private bool isActiveInScene = false;

        public static bool IsTopicRead(string key)
        {
            return instance != null &&
                   !string.IsNullOrEmpty(key) &&
                   instance.topicByKey.TryGetValue(key, out TopicEntry entry) &&
                   entry.isRead;
        }

        public static void NotifyIntroClosed()
        {
            if (instance == null || !instance.isActiveInScene) return;
            instance.introRead = true;
            instance.TryUnlockContinueButton();
        }

        public static void MarkTopicRead(string key)
        {
            if (instance == null || !instance.isActiveInScene) return;
            if (string.IsNullOrEmpty(key) || !instance.topicByKey.TryGetValue(key, out TopicEntry entry)) return;
            if (entry.isRead) return;

            entry.isRead = true;
            instance.UpdateHud();
            instance.TryUnlockContinueButton();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (instance != null) return;
            GameObject go = new GameObject("SceneStoryProgress");
            instance = go.AddComponent<SceneStoryProgress>();
            DontDestroyOnLoad(go);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            CleanupSceneUI();
            StartCoroutine(InitializeSceneRoutine());
        }

        private void CleanupSceneUI()
        {
            StopAllCoroutines();
            topics.Clear();
            topicByKey.Clear();
            nextButtonObject = null;
            companionBirdObject = null;
            nextButtonRevealed = false;
            introRead = false;
            isActiveInScene = false;

            if (view != null)
            {
                Destroy(view.gameObject);
                view = null;
            }
        }

        private IEnumerator InitializeSceneRoutine()
        {
            InteractiveObject[] found = FindObjectsOfType<InteractiveObject>();
            if (found == null || found.Length == 0) yield break;

            nextButtonObject = GameObject.Find("tombol lanjutkan");
            if (nextButtonObject != null)
            {
                nextButtonBaseScale = nextButtonObject.transform.localScale;
                nextButtonObject.SetActive(false);

                BouncingBird[] birds = FindObjectsOfType<BouncingBird>();
                for (int i = 0; i < birds.Length; i++)
                {
                    if (birds[i] == null) continue;
                    if (Vector2.Distance(birds[i].transform.position, nextButtonObject.transform.position) <= 2.6f)
                    {
                        companionBirdObject = birds[i].gameObject;
                        companionBirdBaseScale = companionBirdObject.transform.localScale;
                        companionBirdObject.SetActive(false);
                        break;
                    }
                }
            }

            yield return null;

            found = FindObjectsOfType<InteractiveObject>();
            if (found == null || found.Length == 0) yield break;

            SceneIntroMessage intro = FindObjectOfType<SceneIntroMessage>();
            introRead = intro == null || !intro.isActiveAndEnabled;

            Dictionary<string, List<InteractiveObject>> grouped = new Dictionary<string, List<InteractiveObject>>();
            List<string> orderedKeys = new List<string>();

            for (int i = 0; i < found.Length; i++)
            {
                InteractiveObject obj = found[i];
                if (obj == null || !obj.isActiveAndEnabled) continue;

                string key = obj.TopicKey;
                if (!grouped.TryGetValue(key, out List<InteractiveObject> bucket))
                {
                    bucket = new List<InteractiveObject>();
                    grouped[key] = bucket;
                    orderedKeys.Add(key);
                }
                bucket.Add(obj);
            }

            if (orderedKeys.Count == 0) yield break;

            orderedKeys.Sort((a, b) => GetTopicOrder(grouped[a][0]).CompareTo(GetTopicOrder(grouped[b][0])));

            for (int i = 0; i < orderedKeys.Count; i++)
            {
                string key = orderedKeys[i];
                InteractiveObject first = grouped[key][0];
                TopicEntry entry = new TopicEntry
                {
                    key = key,
                    label = first.GetHintLabel(),
                    isRead = false
                };
                topics.Add(entry);
                topicByKey[key] = entry;
            }

            isActiveInScene = true;
            InstantiateTrackerUI();
            UpdateHud();
        }

        private void InstantiateTrackerUI()
        {
            StorybookUI.EnsureEventSystem();
            GameObject prefab = Resources.Load<GameObject>(PrefabResourcePath);
            if (prefab == null)
            {
                Debug.LogError($"[SceneStoryProgress] Missing prefab at Resources/{PrefabResourcePath}");
                return;
            }

            GameObject go = Instantiate(prefab);
            go.name = "SceneStoryProgress_Canvas";
            view = go.GetComponent<ExplorationTrackerView>();
            if (view == null) return;

            if (view.hintsContainer != null)
            {
                view.hintsContainer.SetActive(false);
            }

            const float chipW = 166f;
            const float chipGap = 12f;
            float panelW = Mathf.Max(460f, topics.Count * chipW + Mathf.Max(0, topics.Count - 1) * chipGap + 44f);
            if (view.panelRect != null)
            {
                view.panelRect.sizeDelta = new Vector2(panelW, view.panelRect.sizeDelta.y);
            }

            float totalRowW = topics.Count * chipW + Mathf.Max(0, topics.Count - 1) * chipGap;
            float startX = -totalRowW * 0.5f + chipW * 0.5f;

            for (int i = 0; i < topics.Count; i++)
            {
                TopicEntry entry = topics[i];

                if (view.chipTemplate != null && view.chipsContainer != null)
                {
                    GameObject chipGo = Instantiate(view.chipTemplate, view.chipsContainer);
                    chipGo.name = $"TopicChip_{i}";
                    chipGo.SetActive(true);
                    RectTransform chipRt = chipGo.GetComponent<RectTransform>();
                    chipRt.anchoredPosition = new Vector2(startX + i * (chipW + chipGap), 16f);
                    chipRt.sizeDelta = new Vector2(chipW, 40f);

                    entry.chipBg = chipGo.GetComponent<Image>();
                    Transform checkTr = chipGo.transform.Find("CheckIcon");
                    entry.checkIcon = checkTr != null ? checkTr.GetComponent<Image>() : null;
                    Transform lblTr = chipGo.transform.Find("Label");
                    entry.chipText = lblTr != null ? lblTr.GetComponent<Text>() : chipGo.GetComponentInChildren<Text>(true);
                    if (entry.chipText != null) entry.chipText.text = entry.label;
                }
            }
        }

        private void UpdateHud()
        {
            if (view == null) return;

            int readCount = 0;
            for (int i = 0; i < topics.Count; i++)
            {
                TopicEntry entry = topics[i];
                if (entry.isRead) readCount++;

                StorybookUI.ApplyChipState(entry.chipBg, entry.checkIcon, entry.chipText, entry.isRead);
                if (entry.chipText != null)
                {
                    RectTransform lrt = entry.chipText.rectTransform;
                    lrt.offsetMin = new Vector2(entry.isRead ? 34f : 12f, 2f);
                    lrt.offsetMax = new Vector2(-10f, -2f);
                }
            }

            bool allDone = readCount >= topics.Count;
            if (view.titleText != null)
            {
                string fmt = allDone ? view.completeTitleFormat : view.progressTitleFormat;
                view.titleText.text = string.Format(fmt, readCount, topics.Count);
            }
            if (view.subtitleText != null)
            {
                view.subtitleText.text = allDone ? view.completeSubtitle : view.progressSubtitle;
            }
        }

        private void TryUnlockContinueButton()
        {
            if (nextButtonRevealed || !introRead) return;

            for (int i = 0; i < topics.Count; i++)
            {
                if (!topics[i].isRead) return;
            }

            nextButtonRevealed = true;
            if (nextButtonObject != null)
            {
                StartCoroutine(RevealNextButtonRoutine());
            }
        }

        private IEnumerator RevealNextButtonRoutine()
        {
            SimpleButtonTrigger trigger = nextButtonObject.GetComponent<SimpleButtonTrigger>();
            if (trigger != null) trigger.SetBaseScale(nextButtonBaseScale);

            nextButtonObject.SetActive(true);
            nextButtonObject.transform.localScale = Vector3.zero;
            if (companionBirdObject != null)
            {
                companionBirdObject.SetActive(true);
                companionBirdObject.transform.localScale = Vector3.zero;
            }

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 3.5f;
                float s = Mathf.SmoothStep(0f, 1f, t);
                nextButtonObject.transform.localScale = nextButtonBaseScale * s;
                if (companionBirdObject != null)
                {
                    companionBirdObject.transform.localScale = companionBirdBaseScale * s;
                }
                yield return null;
            }
            nextButtonObject.transform.localScale = nextButtonBaseScale;
            if (companionBirdObject != null)
            {
                companionBirdObject.transform.localScale = companionBirdBaseScale;
            }
        }

        private static int GetTopicOrder(InteractiveObject obj)
        {
            switch (obj.type)
            {
                case InteractiveObject.ObjectType.Prisbim: return 0;
                case InteractiveObject.ObjectType.Pohon:
                case InteractiveObject.ObjectType.PohonTumbang: return 1;
                case InteractiveObject.ObjectType.Buah: return 2;
                default: return 3;
            }
        }
    }
}
