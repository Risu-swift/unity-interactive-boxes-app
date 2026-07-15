using UnityEngine;

namespace Level1.Phase1
{
    /// <summary>
    /// A single colored box view. Its one job: lay itself, its panel, and its
    /// character out to a normalized rect handed down by the GridController.
    /// Text id defaults by convention (Red → "RedBoxText") but can be overridden.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class Box : MonoBehaviour, IBox
    {
        [SerializeField] BoxId _id;
        [SerializeField] string _textIdOverride;
        [SerializeField] RectTransform _rect;
        [SerializeField] TextPanel _panel;
        [SerializeField] CharacterFitter _character;

        public BoxId Id => _id;
        public string TextId => string.IsNullOrEmpty(_textIdOverride) ? $"{_id}BoxText" : _textIdOverride;

        void Reset() => _rect = (RectTransform)transform;

        public void SetText(string text) => _panel.SetText(text);

        public void ApplyRect(Rect n)
        {
            // Anchor the box to its fraction of the parent — changes size, not scale,
            // so a child 3D model isn't distorted; shared splits mean shared edges.
            _rect.anchorMin = new Vector2(n.xMin, n.yMin);
            _rect.anchorMax = new Vector2(n.xMax, n.yMax);
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;

            if (_character != null) _character.FitTo(_rect);
        }
    }
}
