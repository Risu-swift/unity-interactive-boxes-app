using UnityEngine;

namespace Level1.Phase2
{
    /// <summary>
    /// Pure bounce step for a circle inside axis-aligned bounds — no components,
    /// unit-testable. Reflects on the circle's EDGE (center ± radius), so it kisses
    /// the boundary with no gap and no overlap. Clamps the center back to the
    /// boundary and flips the velocity AWAY from the wall (abs/-abs, not negate) so
    /// it can never stick or tunnel at low framerate / high speed.
    /// </summary>
    public static class BounceMath
    {
        public static void Step(ref Vector2 pos, ref Vector2 vel, float dt,
                                Vector2 min, Vector2 max, float radius)
        {
            pos += vel * dt;

            if (pos.x - radius < min.x) { pos.x = min.x + radius; vel.x = Mathf.Abs(vel.x); }
            else if (pos.x + radius > max.x) { pos.x = max.x - radius; vel.x = -Mathf.Abs(vel.x); }

            if (pos.y - radius < min.y) { pos.y = min.y + radius; vel.y = Mathf.Abs(vel.y); }
            else if (pos.y + radius > max.y) { pos.y = max.y - radius; vel.y = -Mathf.Abs(vel.y); }
        }
    }
}
