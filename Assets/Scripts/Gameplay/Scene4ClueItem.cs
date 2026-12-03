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

            CreateHintDropShadow();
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
            if (sr == null || sr.sprite == null) return;

            GameObject shadowGo = new GameObject("ClueHintShadow");
            shadowGo.transform.SetParent(transform, false);

            Vector3 parentScale = transform.lossyScale;
            float sx = Mathf.Max(0.01f, Mathf.Abs(parentScale.x));
            float sy = Mathf.Max(0.01f, Mathf.Abs(parentScale.y));
            // Keep the white drop shadow thin and uniform in world space across scaled sprites.
            shadowGo.transform.localPosition = new Vector3(0.036f / sx, -0.036f / sy, 0.001f);
            shadowGo.transform.localScale = Vector3.one;

            int baseOrder = sr.sortingOrder;
            sr.sortingOrder = baseOrder + 1;

            hintShadowRenderer = shadowGo.AddComponent<SpriteRenderer>();
            hintShadowRenderer.sprite = sr.sprite;
            hintShadowRenderer.flipX = sr.flipX;
            hintShadowRenderer.flipY = sr.flipY;
            hintShadowRenderer.sortingLayerID = sr.sortingLayerID;
            hintShadowRenderer.sortingOrder = baseOrder;

            Material shadowMat = Resources.Load<Material>("Materials/ClueWhiteShadow");
            if (shadowMat == null)
            {
                Shader shader = Shader.Find("Custom/ClueWhiteShadow");
                if (shader != null)
                {
                    runtimeShadowMaterial = new Material(shader);
                    shadowMat = runtimeShadowMaterial;
                }
            }

            if (shadowMat != null)
            {
                hintShadowRenderer.sharedMaterial = shadowMat;
                MaterialPropertyBlock props = new MaterialPropertyBlock();
                hintShadowRenderer.GetPropertyBlock(props);
                props.SetFloat("_Softness", Mathf.Clamp(sr.sprite.rect.width * 0.007f, 3.2f, 9.0f));
                hintShadowRenderer.SetPropertyBlock(props);
            }

            hintShadowRenderer.color = new Color(1f, 1f, 1f, 0.36f);
        }

        private void Update()
        {
            if (!isDiscovered && !isReacting)
            {
                float pulse = Mathf.Sin((Time.time + pulseOffset) * 2.5f) * 0.07f;
                transform.localScale = initialScale * (1f + pulse);
            }

            if (hintShadowRenderer != null)
            {
                bool showShadow = !isDiscovered && !EducationDialogUI.IsDialogOpen && !StorybookUI.IsOverlayMenuOpen && !Scene4ClueManager.IsCompletionModalOpen;
                hintShadowRenderer.enabled = showShadow;
                if (showShadow)
                {
                    float wave = (Mathf.Sin((Time.time + pulseOffset) * 2.6f) + 1f) * 0.5f;
                    hintShadowRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.26f, 0.48f, wave));
                }
            }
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
            if (hintShadowRenderer != null) hintShadowRenderer.enabled = false;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(sr.color.r * 0.7f, sr.color.g * 0.9f, sr.color.b * 0.7f, 0.85f);
            }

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
                   Scene4ClueManager.IsCompletionModalOpen ||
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
