using System;
using System.Collections;
using UnityEngine;

namespace TheLastHome
{
    public class InteractiveObject : MonoBehaviour
    {
        public enum ObjectType
        {
            Pohon,
            Buah,
            Prisbim,
            PohonTumbang
        }

        [Header("Data Edukasi Objek")]
        public ObjectType type = ObjectType.Pohon;
        public string educationTitle = "";
        [TextArea(3, 10)]
        public string educationDescription = "";

        [Header("Efek Hint Interaktif")]
        public bool showPulseHint = true;
        public float hintPulseSpeed = 2.4f;
        public float hintPulseAmount = 0.06f;

        private Vector3 initialScale;
        private Vector3 initialPos;
        private bool isReacting = false;
        private float randomOffset;
        private SpriteRenderer hintShadowRenderer;
        private Material runtimeShadowMaterial;

        public string TopicKey => type.ToString();

        public string GetHintLabel()
        {
            switch (type)
            {
                case ObjectType.Prisbim:
                    if (!string.IsNullOrEmpty(educationTitle) &&
                        educationTitle.IndexOf("ibu monyet", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return "Ibu Monyet";
                    }
                    return "Prisbim";
                case ObjectType.Pohon:
                    return "Pohon Hutan";
                case ObjectType.Buah:
                    return "Buah Apel";
                case ObjectType.PohonTumbang:
                    return "Pohon Tumbang";
                default:
                    return educationTitle;
            }
        }

        private void Start()
        {
            initialScale = transform.localScale;
            initialPos = transform.localPosition;
            randomOffset = UnityEngine.Random.Range(0f, 6.28f);

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            bool isEdgeTree = sr != null && sr.sprite != null &&
                sr.sprite.name.IndexOf("pohon_tepi_besar", StringComparison.OrdinalIgnoreCase) >= 0;
            if (isEdgeTree)
            {
                showPulseHint = false;
            }

            if (GetComponent<Collider2D>() == null)
            {
                BoxCollider2D col = gameObject.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                if (isEdgeTree && sr.sprite != null)
                {
                    Vector2 spSize = sr.sprite.bounds.size;
                    col.offset = new Vector2(-spSize.x * 0.30f, -spSize.y * 0.06f);
                    col.size = new Vector2(spSize.x * 0.36f, spSize.y * 0.78f);
                }
                else
                {
                    col.size *= 1.15f;
                }
            }

            hintShadowRenderer = StorybookUI.AttachWhiteDropShadow(sr, "InteractiveHintShadow", out runtimeShadowMaterial);
        }

        private void OnDestroy()
        {
            if (runtimeShadowMaterial != null)
            {
                Destroy(runtimeShadowMaterial);
            }
        }

        private void Update()
        {
            bool topicRead = SceneStoryProgress.IsTopicRead(TopicKey);
            bool showShadow = !topicRead && !EducationDialogUI.IsDialogOpen && !StorybookUI.IsOverlayMenuOpen;
            StorybookUI.UpdateWhiteDropShadow(hintShadowRenderer, showShadow, randomOffset);

            if (!showPulseHint || isReacting) return;

            if (topicRead)
            {
                transform.localScale = Vector3.Lerp(transform.localScale, initialScale, Time.deltaTime * 6f);
                if (type == ObjectType.Buah)
                {
                    transform.localPosition = Vector3.Lerp(transform.localPosition, initialPos, Time.deltaTime * 6f);
                }
                return;
            }

            float pulse = Mathf.Sin((Time.time + randomOffset) * hintPulseSpeed);
            if (type == ObjectType.Buah || type == ObjectType.Prisbim || type == ObjectType.PohonTumbang)
            {
                transform.localScale = initialScale * (1f + pulse * hintPulseAmount);
            }

            if (type == ObjectType.Buah)
            {
                float bob = Mathf.Sin((Time.time + randomOffset) * 1.8f) * 0.025f;
                transform.localPosition = initialPos + new Vector3(0f, bob, 0f);
            }
        }

        private void OnMouseEnter()
        {
            if (SceneStoryProgress.IsTopicRead(TopicKey)) return;
            if (EducationDialogUI.IsDialogOpen || StorybookUI.IsOverlayMenuOpen || StorybookUI.IsPointerOverUI()) return;
            if (showPulseHint && !isReacting) transform.localScale = initialScale * 1.1f;
        }

        private void OnMouseExit()
        {
            if (!isReacting) transform.localScale = initialScale;
        }

        private void OnMouseDown()
        {
            if (StorybookUI.IsPointerOverUI()) return;
            TriggerInteraction();
        }

        public void TriggerInteraction()
        {
            if (SceneStoryProgress.IsTopicRead(TopicKey)) return;
            if (EducationDialogUI.IsDialogOpen || StorybookUI.IsOverlayMenuOpen) return;
            if (showPulseHint && !isReacting) StartCoroutine(BounceReaction());

            string key = TopicKey;
            EducationDialogUI.ShowDialog(educationTitle, educationDescription, () =>
            {
                SceneStoryProgress.MarkTopicRead(key);
            });
        }

        private IEnumerator BounceReaction()
        {
            isReacting = true;
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                transform.localScale = initialScale * (1f + Mathf.Sin(t * Mathf.PI / 0.35f) * 0.14f);
                yield return null;
            }
            transform.localScale = initialScale;
            isReacting = false;
        }
    }
}
