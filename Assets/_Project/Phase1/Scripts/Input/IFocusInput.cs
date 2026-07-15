namespace Level1.Phase1
{
    /// <summary>
    /// Source of focus requests. Polled once per frame by the orchestrator.
    /// Abstracts the concrete input backend (keyboard, gamepad, test double).
    /// </summary>
    public interface IFocusInput
    {
        /// <summary>True on the frame a focus key is pressed; outputs which box.</summary>
        bool TryGetFocus(out BoxId box);
    }
}
