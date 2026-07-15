using UnityEngine.InputSystem;

namespace Level1.Phase1
{
    /// <summary>
    /// Reads R/G/B/Y from the keyboard via the Input System package.
    /// Plain class (not a MonoBehaviour) — the orchestrator polls it each frame.
    /// </summary>
    public sealed class UnityFocusInput : IFocusInput
    {
        public bool TryGetFocus(out BoxId box)
        {
            box = default;
            var kb = Keyboard.current;
            if (kb == null) return false; // no keyboard / old input backend active

            if (kb.rKey.wasPressedThisFrame) { box = BoxId.Red;    return true; }
            if (kb.gKey.wasPressedThisFrame) { box = BoxId.Green;  return true; }
            if (kb.bKey.wasPressedThisFrame) { box = BoxId.Blue;   return true; }
            if (kb.yKey.wasPressedThisFrame) { box = BoxId.Yellow; return true; }
            return false;
        }
    }
}
