using UnityEngine;

namespace Level1.Phase1
{
    /// <summary>
    /// Pure layout math for the 2x2 focus grid — no components, no state, unit-testable.
    /// The entire grid derives from two normalized splits (origin bottom-left, range [0,1]):
    ///   colSplit = x of the vertical divider   → left column width
    ///   rowSplit = y of the horizontal divider → bottom row height
    /// Adjacent boxes read the SAME split, so their edges are shared by construction —
    /// gaps between boxes are impossible.
    /// </summary>
    public static class GridLayout
    {
        /// <summary>Share of each axis the focused box takes (0.5..1). Tune to match the video.</summary>
        public const float DefaultFocusFraction = 0.72f;

        /// <summary>Target (colSplit, rowSplit) that makes <paramref name="focused"/> the large box.</summary>
        public static (float col, float row) TargetSplits(BoxId focused, float focusFraction = DefaultFocusFraction)
        {
            float big = focusFraction;
            float small = 1f - focusFraction;
            switch (focused)
            {
                case BoxId.Red:    return (big,   small); // left column, top row
                case BoxId.Green:  return (small, small); // right column, top row
                case BoxId.Blue:   return (big,   big);   // left column, bottom row
                case BoxId.Yellow: return (small, big);   // right column, bottom row
                default: throw new System.ArgumentOutOfRangeException(nameof(focused));
            }
        }

        /// <summary>Normalized rect (bottom-left origin) for a box at the current splits.</summary>
        public static Rect NormalizedRect(BoxId box, float colSplit, float rowSplit)
        {
            switch (box)
            {
                case BoxId.Red:    return new Rect(0f,       rowSplit, colSplit,      1f - rowSplit);
                case BoxId.Green:  return new Rect(colSplit, rowSplit, 1f - colSplit, 1f - rowSplit);
                case BoxId.Blue:   return new Rect(0f,       0f,       colSplit,      rowSplit);
                case BoxId.Yellow: return new Rect(colSplit, 0f,       1f - colSplit, rowSplit);
                default: throw new System.ArgumentOutOfRangeException(nameof(box));
            }
        }
    }
}
