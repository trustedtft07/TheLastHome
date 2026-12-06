using System.Collections;
using UnityEngine;

namespace TheLastHome
{
    public class Scene4ClueItem : MonoBehaviour
    {
        public enum ClueType
        {
            Buah,
            CabangPohon,
            JejakKaki
        }

        [Header("Pengaturan Petunjuk")]
        public ClueType clueType = ClueType.Buah;
        public int clueIndex = 1;
        public string clueTitle = "";
        [TextArea(3, 8)]
        public string clueDescription = "";

        private Vector3 initialScale;
        private bool isDiscovered = false;
        private bool isReacting = false;
        private float pulseOffset;
        private SpriteRenderer hintShadowRenderer;
        private Material runtimeShadowMaterial;

        private void Start()
        {
            initialScale = transform.localScale;
            pulseOffset = Random.Range(0f, 6.28f);

            Collider2D existingCollider = GetComponent<Collider2D>();
            if (existingCollider == null)
            {
                BoxCollider2D box = gameObject.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size *= 1.4f;
            }
            else if (existingCollider is BoxCollider2D box)
            {
                box.size *= 1.35f;
            }

            if (SceneStoryProgress.IsClueDiscovered(clueType.ToString()))
            {
                isDiscovered = true;
                ApplyDiscoveredVisual();
                return;
            }

            CreateHintDropShadow();
        }

        private void ApplyDiscoveredVisual()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(sr.color.r * 0.7f, sr.color.g * 0.9f, sr.color.b * 0.7f, 0.85f);
            }
        }

        private void OnDestroy()
        {
            if (runtimeShadowMaterial != null)
            {
                Destroy(runtimeShadowMaterial);
            }
        }

        private void CreateHintDropShadow()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            hintShadowRenderer = StorybookUI.AttachWhiteDropShadow(sr, "ClueHintShadow", out runtimeShadowMaterial);
        }

        private void Update()
        {
            if (!isDiscovered && !isReacting)
            {
                float pulse = Mathf.Sin((Time.time + pulseOffset) * 2.5f) * 0.07f;
                transform.localScale = initialScale * (1f + pulse);
            }

            bool showShadow = !isDiscovered && !EducationDialogUI.IsDialogOpen && !StorybookUI.IsOverlayMenuOpen;
            StorybookUI.UpdateWhiteDropShadow(hintShadowRenderer, showShadow, pulseOffset);
        }

        private void OnMouseEnter()
        {
            if (IsBlocked()) return;
            if (!isReacting) transform.localScale = initialScale * 1.12f;
        }

        private void OnMouseExit()
        {
            if (!isReacting) transform.localScale = initialScale;
        }

        private void OnMouseDown()
        {
            if (IsBlocked() || isDiscovered) return;

            if (!isReacting) StartCoroutine(ClickBounceAnimation());

            isDiscovered = true;
            SceneStoryProgress.MarkClueDiscovered(clueType.ToString());
            if (hintShadowRenderer != null) hintShadowRenderer.enabled = false;

            ApplyDiscoveredVisual();

            if (Scene4ClueManager.Instance != null)
            {
                Scene4ClueManager.Instance.RegisterClue(clueType.ToString());
            }

            EducationDialogUI.ShowDialog(clueTitle, clueDescription, () =>
            {
                if (Scene4ClueManager.Instance != null)
                {
                    Scene4ClueManager.Instance.NotifyClueDialogClosed();
                }
            });
        }

        private static bool IsBlocked()
        {
            return EducationDialogUI.IsDialogOpen ||
                   StorybookUI.IsOverlayMenuOpen ||
                   StorybookUI.IsPointerOverUI();
        }

        private IEnumerator ClickBounceAnimation()
        {
            isReacting = true;
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                transform.localScale = initialScale * (1f + Mathf.Sin(t * Mathf.PI / 0.35f) * 0.2f);
                yield return null;
            }
            transform.localScale = initialScale;
            isReacting = false;
        }
    }
}
