using System.Collections.Generic;
using UnityEngine;

namespace Level1.Phase1
{
    /// <summary>
    /// Orchestrates the focus flow and nothing else (SRP): poll input → drive the
    /// split animation → each frame push the resulting rects to the boxes. Depends
    /// only on abstractions (IFocusInput, ITextProvider, IBox); GameBootstrap injects
    /// the concretes via Construct.
    /// </summary>
    public sealed class GridController : MonoBehaviour
    {
        [SerializeField] float _animationDuration = 1f;
        [SerializeField, Range(0.5f, 0.95f)] float _focusFraction = GridLayout.DefaultFocusFraction;

        IFocusInput _input;
        IReadOnlyList<IBox> _boxes;
        SplitAnimator _animator;
        bool _ready;

        public void Construct(IFocusInput input, ITextProvider text, IReadOnlyList<IBox> boxes)
        {
            _input = input;
            _boxes = boxes;
            _animator = new SplitAnimator(_animationDuration, _focusFraction);

            foreach (var box in _boxes)
                box.SetText(text.Get(box.TextId));

            ApplyLayout(); // even quarters before the first input
            _ready = true;
        }

        void Update()
        {
            if (!_ready) return;

            if (_input.TryGetFocus(out var box))
                _animator.Focus(box);

            // ponytail: apply every frame — 4 rects is nothing, and it tracks the
            // LitMotion-driven splits without change-detection bookkeeping.
            ApplyLayout();
        }

        void ApplyLayout()
        {
            foreach (var box in _boxes)
                box.ApplyRect(GridLayout.NormalizedRect(box.Id, _animator.ColSplit, _animator.RowSplit));
        }

        void OnDestroy() => _animator?.Dispose();
    }
}
