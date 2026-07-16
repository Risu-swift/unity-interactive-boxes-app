// Interruptible sine-ease grid split animation (LitMotion).
using System;
using LitMotion;

namespace Level1.Phase1
{
    /// <summary>
    /// Animates the two grid splits with a 1s sine ease-out, interruptibly.
    /// The graded requirement — "interrupt mid-animation, continue from where it is"
    /// — is handled by cancel-then-recreate FROM THE CURRENT VALUE (never Restart,
    /// which would snap back to the original start). Fire-and-forget: input is never
    /// locked. LitMotion drives its own updates, so nothing has to tick this.
    /// </summary>
    public sealed class SplitAnimator
    {
        public float ColSplit { get; private set; }
        public float RowSplit { get; private set; }

        /// <summary>True while either split is still tweening.</summary>
        public bool IsAnimating => _colHandle.IsActive() || _rowHandle.IsActive();

        readonly float _duration;
        readonly float _focusFraction;
        MotionHandle _colHandle;
        MotionHandle _rowHandle;

        public SplitAnimator(float duration = 1f, float focusFraction = GridLayout.DefaultFocusFraction)
        {
            _duration = duration;
            _focusFraction = focusFraction;
            ColSplit = 0.5f; // start as even quarters, matching the video's opening frame
            RowSplit = 0.5f;
        }

        public void Focus(BoxId box)
        {
            var (col, row) = GridLayout.TargetSplits(box, _focusFraction);
            _colHandle = Retarget(_colHandle, ColSplit, col, v => ColSplit = v);
            _rowHandle = Retarget(_rowHandle, RowSplit, row, v => RowSplit = v);
        }

        MotionHandle Retarget(MotionHandle handle, float from, float to, Action<float> setter)
        {
            if (handle.IsActive()) handle.Cancel(); // freeze the value where it is now
            return LMotion.Create(from, to, _duration) // from = current → smooth continuation
                .WithEase(Ease.OutSine)
                .Bind(setter);
        }

        public void Dispose()
        {
            if (_colHandle.IsActive()) _colHandle.Cancel();
            if (_rowHandle.IsActive()) _rowHandle.Cancel();
        }
    }
}
