using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Level1.Phase1
{
    /// <summary>
    /// Thin wrapper over the UGUI text panel. Sizing does not live here — the
    /// PanelGreen 9-slice Image, a ContentSizeFitter (vertical) and a RectMask2D
    /// on the box handle width-follow, grow-down, and masking in the editor.
    /// This only pushes text in and forces an immediate rebuild so the panel
    /// height is correct on the first frame.
    /// </summary>
    public sealed class TextPanel : MonoBehaviour
    {
        [SerializeField] TMP_Text _text;
        [SerializeField] RectTransform _layoutRoot; // panel root driven by ContentSizeFitter

        public void SetText(string text)
        {
            _text.text = text;
            var target = _layoutRoot != null ? _layoutRoot : _text.rectTransform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(target);
        }
    }
}
