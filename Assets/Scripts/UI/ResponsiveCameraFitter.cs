using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastHome
{
    public class ResponsiveCameraFitter : MonoBehaviour
    {
        private const float BaseOrthoSize = 5f;
        private const float TargetAspect = 16f / 9f;

        private static ResponsiveCameraFitter instance;

        private struct BgSpriteEntry
        {
            public Transform transform;
            public Vector3 baseScale;
            public Vector2 unscaledSize;
        }

        private struct EdgeTreeEntry
        {
            public Transform transform;
            public Vector3 basePos;
            public bool alignRightEdge;
            public float halfWorldWidth;
        }

        private readonly List<BgSpriteEntry> bgSprites = new List<BgSpriteEntry>();
        private readonly List<EdgeTreeEntry> edgeTrees = new List<EdgeTreeEntry>();
        private Camera trackedCam;
        private int lastWidth = -1;
        private int lastHeight = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (instance != null) return;
            GameObject go = new GameObject("ResponsiveCameraFitter");
            instance = go.AddComponent<ResponsiveCameraFitter>();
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
            CacheSceneCameraAndBackgrounds();
            ApplyFit();
        }

        private void LateUpdate()
        {
            if (trackedCam == null)
            {
                CacheSceneCameraAndBackgrounds();
                if (trackedCam != null)
                {
                    ApplyFit();
                    return;
                }
            }

            if (Screen.width != lastWidth || Screen.height != lastHeight)
            {
                ApplyFit();
            }
        }

        private void CacheSceneCameraAndBackgrounds()
        {
            bgSprites.Clear();
            edgeTrees.Clear();

            trackedCam = Camera.main;
            if (trackedCam == null)
            {
                trackedCam = FindObjectOfType<Camera>();
            }
            if (trackedCam == null) return;

            trackedCam.backgroundColor = Color.black;

            SpriteRenderer[] renderers = FindObjectsOfType<SpriteRenderer>();
            foreach (SpriteRenderer sr in renderers)
            {
                if (sr == null || sr.sprite == null) continue;

                string spriteName = sr.sprite.name;
                if (spriteName.IndexOf("pohon_tepi_besar", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    float worldHalfW = sr.sprite.bounds.size.x * Mathf.Abs(sr.transform.localScale.x) * 0.5f;
                    edgeTrees.Add(new EdgeTreeEntry
                    {
                        transform = sr.transform,
                        basePos = sr.transform.position,
                        alignRightEdge = sr.flipX,
                        halfWorldWidth = worldHalfW
                    });
                    continue;
                }

                if (sr.sortingOrder > 0) continue;

                // Full-scene backgrounds sit near origin and span at least ~13x7.5 world units at base scale.
                Bounds b = sr.bounds;
                Vector3 pos = sr.transform.position;
                if (Mathf.Abs(pos.x) > 1.5f || Mathf.Abs(pos.y) > 1.5f) continue;
                if (b.size.x < 13f || b.size.y < 7.5f) continue;

                Vector2 spriteUnits = sr.sprite.bounds.size;
                if (spriteUnits.x <= 0.01f || spriteUnits.y <= 0.01f) continue;

                bgSprites.Add(new BgSpriteEntry
                {
                    transform = sr.transform,
                    baseScale = sr.transform.localScale,
                    unscaledSize = spriteUnits
                });
            }
        }

        private void ApplyFit()
        {
            if (trackedCam == null || !trackedCam.orthographic) return;
            if (Screen.width <= 0 || Screen.height <= 0) return;

            lastWidth = Screen.width;
            lastHeight = Screen.height;

            float aspect = (float)Screen.width / Screen.height;
            float ortho = aspect < TargetAspect
                ? BaseOrthoSize * (TargetAspect / aspect)
                : BaseOrthoSize;

            trackedCam.orthographicSize = ortho;
            trackedCam.rect = new Rect(0f, 0f, 1f, 1f);
            trackedCam.backgroundColor = Color.black;

            float viewH = ortho * 2f;
            float viewW = viewH * aspect;
            float viewHalfW = viewW * 0.5f;

            for (int i = 0; i < bgSprites.Count; i++)
            {
                BgSpriteEntry entry = bgSprites[i];
                if (entry.transform == null) continue;

                float baseW = Mathf.Abs(entry.baseScale.x) * entry.unscaledSize.x;
                float baseH = Mathf.Abs(entry.baseScale.y) * entry.unscaledSize.y;
                if (baseW <= 0.01f || baseH <= 0.01f) continue;

                float multX = viewW / baseW;
                float multY = viewH / baseH;
                float mult = Mathf.Max(1f, Mathf.Max(multX, multY) * 1.04f);

                entry.transform.localScale = new Vector3(
                    entry.baseScale.x * mult,
                    entry.baseScale.y * mult,
                    entry.baseScale.z
                );
            }

            // Pin partial edge trees flush to the left/right viewport edge at all screen widths.
            for (int i = 0; i < edgeTrees.Count; i++)
            {
                EdgeTreeEntry tree = edgeTrees[i];
                if (tree.transform == null) continue;

                float targetX = tree.alignRightEdge
                    ? (viewHalfW + 0.12f) - tree.halfWorldWidth
                    : -(viewHalfW + 0.12f) + tree.halfWorldWidth;

                Vector3 pos = tree.basePos;
                pos.x = targetX;
                tree.transform.position = pos;
            }
        }
    }
}
