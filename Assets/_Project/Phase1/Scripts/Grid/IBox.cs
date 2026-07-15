using UnityEngine;

namespace Level1.Phase1
{
    /// <summary>
    /// A box view the GridController commands. Abstracts the orchestrator from the
    /// UGUI/RectTransform view layer, so the controller compiles and is testable
    /// independently of it (drive with a test double). Implemented by Box.
    /// </summary>
    public interface IBox
    {
        BoxId Id { get; }
        string TextId { get; }

        /// <summary>Set the panel text once at startup.</summary>
        void SetText(string text);

        /// <summary>Lay the box out to a normalized rect ([0,1], bottom-left origin).</summary>
        void ApplyRect(Rect normalized);
    }
}
