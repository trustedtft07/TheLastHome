using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    [RequireComponent(typeof(Text))]
    public class JustifiedTextEffect : BaseMeshEffect
    {
        private struct WordSpan
        {
            public int orderStart;
            public int orderEnd;
            public float maxX;
        }

        private readonly List<UIVertex> vertices = new List<UIVertex>();
        private readonly List<int> quadLineMap = new List<int>();
        private readonly List<int> quadOrder = new List<int>();
        private readonly List<float> spaceSplitXs = new List<float>();
        private readonly List<WordSpan> wordSpans = new List<WordSpan>();
        private Text cachedText;

        private Text TargetText
        {
            get
            {
                if (cachedText == null)
                {
                    cachedText = GetComponent<Text>();
                }
                return cachedText;
            }
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0) return;

            Text uiText = TargetText;
            if (uiText == null || uiText.horizontalOverflow != HorizontalWrapMode.Wrap) return;

            string raw = uiText.text;
            if (string.IsNullOrEmpty(raw)) return;

            TextGenerator gen = uiText.cachedTextGenerator;
            if (gen == null || gen.lines.Count < 2 || gen.characterCount == 0) return;

            vh.GetUIVertexStream(vertices);
            int quadCount = vertices.Count / 6;
            if (quadCount == 0) return;

            IList<UILineInfo> lines = gen.lines;
            IList<UICharInfo> chars = gen.characters;
            float ppu = Mathf.Max(0.01f, uiText.pixelsPerUnit);
            Rect rect = uiText.rectTransform.rect;
            if (rect.width <= 1f) return;

            AssignQuadsToLines(lines, ppu, quadCount);

            float maxExtraGap = uiText.fontSize * 0.90f;
            float targetRight = rect.xMax;
            bool modified = false;

            for (int li = 0; li < lines.Count - 1; li++)
            {
                if (!ShouldJustifyLine(raw, lines, li)) continue;

                quadOrder.Clear();
                for (int q = 0; q < quadCount; q++)
                {
                    if (quadLineMap[q] == li)
                    {
                        quadOrder.Add(q);
                    }
                }
                if (quadOrder.Count < 2) continue;

                quadOrder.Sort((a, b) => GetQuadMinX(a).CompareTo(GetQuadMinX(b)));
                CollectSpaceSplitPositions(raw, uiText.supportRichText, chars, lines[li].startCharIdx, lines[li + 1].startCharIdx, ppu);
                if (spaceSplitXs.Count == 0) continue;

                BuildWordSpans();
                int gapCount = wordSpans.Count - 1;
                if (gapCount <= 0) continue;

                float lastMaxX = wordSpans[wordSpans.Count - 1].maxX;
                float extraTotal = targetRight - lastMaxX;
                float usedWidth = lastMaxX - rect.xMin;
                if (extraTotal <= 0.5f || usedWidth < rect.width * 0.45f) continue;

                float stepPerGap = Mathf.Min(extraTotal / gapCount, maxExtraGap);
                for (int w = 1; w < wordSpans.Count; w++)
                {
                    float offsetX = stepPerGap * w;
                    WordSpan span = wordSpans[w];
                    for (int idx = span.orderStart; idx <= span.orderEnd; idx++)
                    {
                        ShiftQuadX(quadOrder[idx], offsetX);
                    }
                }
                modified = true;
            }

            if (modified)
            {
                vh.Clear();
                vh.AddUIVertexTriangleStream(vertices);
            }
        }

        private void AssignQuadsToLines(IList<UILineInfo> lines, float ppu, int quadCount)
        {
            quadLineMap.Clear();
            for (int q = 0; q < quadCount; q++)
            {
                int baseIdx = q * 6;
                float minX = vertices[baseIdx].position.x;
                float maxX = minX;
                float minY = vertices[baseIdx].position.y;
                float maxY = minY;

                for (int k = 1; k < 6; k++)
                {
                    Vector3 pos = vertices[baseIdx + k].position;
                    if (pos.x < minX) minX = pos.x;
                    if (pos.x > maxX) maxX = pos.x;
                    if (pos.y < minY) minY = pos.y;
                    if (pos.y > maxY) maxY = pos.y;
                }

                if (maxX - minX <= 0.01f && maxY - minY <= 0.01f)
                {
                    quadLineMap.Add(-1);
                    continue;
                }

                float midY = (minY + maxY) * 0.5f;
                int bestLine = 0;
                float bestDist = float.MaxValue;
                for (int li = 0; li < lines.Count; li++)
                {
                    float top = lines[li].topY / ppu;
                    float bottom = (lines[li].topY - lines[li].height) / ppu;
                    float center = (top + bottom) * 0.5f;
                    float dist = Mathf.Abs(midY - center);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestLine = li;
                    }
                }
                quadLineMap.Add(bestLine);
            }
        }

        private static bool ShouldJustifyLine(string raw, IList<UILineInfo> lines, int lineIdx)
        {
            int start = lines[lineIdx].startCharIdx;
            int nextStart = lines[lineIdx + 1].startCharIdx;
            if (nextStart <= start) return false;

            int end = Mathf.Min(nextStart - 1, raw.Length - 1);
            for (int i = end; i >= start; i--)
            {
                char ch = raw[i];
                if (ch == '\n' || ch == '\r') return false;
                if (!char.IsWhiteSpace(ch)) return true;
            }
            return false;
        }

        private void CollectSpaceSplitPositions(
            string raw,
            bool supportRichText,
            IList<UICharInfo> chars,
            int startIdx,
            int nextStartIdx,
            float ppu)
        {
            spaceSplitXs.Clear();
            int limit = Mathf.Min(nextStartIdx, Mathf.Min(raw.Length, chars.Count));
            bool inTag = false;

            for (int i = Mathf.Max(0, startIdx); i < limit; i++)
            {
                char ch = raw[i];
                if (supportRichText)
                {
                    if (ch == '<')
                    {
                        inTag = true;
                        continue;
                    }
                    if (ch == '>' && inTag)
                    {
                        inTag = false;
                        continue;
                    }
                    if (inTag) continue;
                }

                if (ch == ' ' || ch == '\t')
                {
                    UICharInfo info = chars[i];
                    if (info.charWidth > 0f)
                    {
                        spaceSplitXs.Add((info.cursorPos.x + info.charWidth * 0.5f) / ppu);
                    }
                }
            }
        }

        private void BuildWordSpans()
        {
            wordSpans.Clear();
            int splitIdx = 0;
            int spanStart = 0;
            float spanMaxX = GetQuadMaxX(quadOrder[0]);

            for (int i = 0; i < quadOrder.Count; i++)
            {
                int q = quadOrder[i];
                float qMidX = (GetQuadMinX(q) + GetQuadMaxX(q)) * 0.5f;
                bool crossedSpace = false;

                while (splitIdx < spaceSplitXs.Count && spaceSplitXs[splitIdx] < qMidX)
                {
                    splitIdx++;
                    crossedSpace = true;
                }

                if (crossedSpace && i > spanStart)
                {
                    wordSpans.Add(new WordSpan
                    {
                        orderStart = spanStart,
                        orderEnd = i - 1,
                        maxX = spanMaxX
                    });
                    spanStart = i;
                    spanMaxX = GetQuadMaxX(q);
                }
                else
                {
                    float qMax = GetQuadMaxX(q);
                    if (qMax > spanMaxX) spanMaxX = qMax;
                }
            }

            if (quadOrder.Count > spanStart)
            {
                wordSpans.Add(new WordSpan
                {
                    orderStart = spanStart,
                    orderEnd = quadOrder.Count - 1,
                    maxX = spanMaxX
                });
            }
        }

        private float GetQuadMinX(int quadIdx)
        {
            int baseIdx = quadIdx * 6;
            float minX = vertices[baseIdx].position.x;
            for (int k = 1; k < 6; k++)
            {
                float x = vertices[baseIdx + k].position.x;
                if (x < minX) minX = x;
            }
            return minX;
        }

        private float GetQuadMaxX(int quadIdx)
        {
            int baseIdx = quadIdx * 6;
            float maxX = vertices[baseIdx].position.x;
            for (int k = 1; k < 6; k++)
            {
                float x = vertices[baseIdx + k].position.x;
                if (x > maxX) maxX = x;
            }
            return maxX;
        }

        private void ShiftQuadX(int quadIdx, float dx)
        {
            int baseIdx = quadIdx * 6;
            for (int k = 0; k < 6; k++)
            {
                UIVertex v = vertices[baseIdx + k];
                v.position.x += dx;
                vertices[baseIdx + k] = v;
            }
        }
    }
}
