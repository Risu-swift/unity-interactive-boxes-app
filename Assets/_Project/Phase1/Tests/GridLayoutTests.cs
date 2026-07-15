using NUnit.Framework;
using UnityEngine;

namespace Level1.Phase1.Tests
{
    public class GridLayoutTests
    {
        [Test]
        public void TargetSplits_FocusedBoxIsLargest()
        {
            foreach (BoxId id in System.Enum.GetValues(typeof(BoxId)))
            {
                var (col, row) = GridLayout.TargetSplits(id);
                var focused = GridLayout.NormalizedRect(id, col, row);
                foreach (BoxId other in System.Enum.GetValues(typeof(BoxId)))
                {
                    if (other == id) continue;
                    var r = GridLayout.NormalizedRect(other, col, row);
                    Assert.Greater(focused.width * focused.height, r.width * r.height,
                        $"{id} should be larger than {other}");
                }
            }
        }

        [Test]
        public void Rects_TileUnitSquare_NoGaps(
            [Values(0.2f, 0.5f, 0.72f, 0.9f)] float col,
            [Values(0.2f, 0.5f, 0.72f, 0.9f)] float row)
        {
            float area = 0f;
            foreach (BoxId id in System.Enum.GetValues(typeof(BoxId)))
            {
                var r = GridLayout.NormalizedRect(id, col, row);
                area += r.width * r.height;
            }
            Assert.AreEqual(1f, area, 1e-4f, "four boxes must exactly tile the unit square");
        }

        [Test]
        public void Rects_ShareEdges()
        {
            const float col = 0.72f, row = 0.28f;
            var red = GridLayout.NormalizedRect(BoxId.Red, col, row);
            var green = GridLayout.NormalizedRect(BoxId.Green, col, row);
            var blue = GridLayout.NormalizedRect(BoxId.Blue, col, row);
            Assert.AreEqual(red.xMax, green.xMin, 1e-5f); // vertical divider shared
            Assert.AreEqual(blue.yMax, red.yMin, 1e-5f);  // horizontal divider shared
        }
    }
}
