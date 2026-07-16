using NUnit.Framework;
using UnityEngine;

namespace Level1.Phase2.Tests
{
    public class BounceMathTests
    {
        static readonly Vector2 Min = new Vector2(-10f, -5f);
        static readonly Vector2 Max = new Vector2(10f, 5f);
        const float R = 1f;

        [Test]
        public void MovesFreely_WhenInside()
        {
            Vector2 pos = Vector2.zero, vel = new Vector2(2f, 0f);
            BounceMath.Step(ref pos, ref vel, 1f, Min, Max, R);
            Assert.AreEqual(2f, pos.x, 1e-5f);
            Assert.AreEqual(2f, vel.x, 1e-5f); // unchanged
        }

        [Test]
        public void BouncesOffRight_EdgeFlushNoGap()
        {
            Vector2 pos = new Vector2(9f, 0f), vel = new Vector2(5f, 0f); // would overshoot to 14
            BounceMath.Step(ref pos, ref vel, 1f, Min, Max, R);
            Assert.AreEqual(Max.x - R, pos.x, 1e-5f); // edge kisses boundary
            Assert.Less(vel.x, 0f);                    // now moving left
        }

        [Test]
        public void BouncesOffLeft_AlwaysAwayFromWall()
        {
            Vector2 pos = new Vector2(-9.5f, 0f), vel = new Vector2(-5f, 0f);
            BounceMath.Step(ref pos, ref vel, 1f, Min, Max, R);
            Assert.AreEqual(Min.x + R, pos.x, 1e-5f);
            Assert.Greater(vel.x, 0f);
        }

        [Test]
        public void CornerHit_FlipsBothAxes()
        {
            Vector2 pos = new Vector2(9.5f, 4.5f), vel = new Vector2(5f, 5f);
            BounceMath.Step(ref pos, ref vel, 1f, Min, Max, R);
            Assert.AreEqual(Max.x - R, pos.x, 1e-5f);
            Assert.AreEqual(Max.y - R, pos.y, 1e-5f);
            Assert.Less(vel.x, 0f);
            Assert.Less(vel.y, 0f);
        }
    }
}
