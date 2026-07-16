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
        bool _wasAnimating;

        public void Construct(IFocusInput input, ITextProvider text, IReadOnlyList<IBox> boxes)
        {
            _input = input;
            _boxes = boxes;
            _animator = new SplitAnimator(_animationDuration, _focusFraction);

            for (int i = 0; i < _boxes.Count; i++)
                _boxes[i].SetText(text.Get(_boxes[i].TextId));

            ApplyLayout(); // even quarters before the first input
            _ready = true;
        }

        void Update()
        {
            if (!_ready) return;

            if (_input.TryGetFocus(out var box))
                _animator.Focus(box);

            // Only touch the layout while a split is moving (plus one settle frame
            // after it stops) — no per-frame canvas rebuilds when the grid is idle.
            bool animating = _animator.IsAnimating;
            if (animating || _wasAnimating) ApplyLayout();
            _wasAnimating = animating;
        }

        void ApplyLayout()
        {
            // Indexed loop, not foreach: avoids boxing the IReadOnlyList enumerator each frame.
            for (int i = 0; i < _boxes.Count; i++)
            {
                IBox box = _boxes[i];
                box.ApplyRect(GridLayout.NormalizedRect(box.Id, _animator.ColSplit, _animator.RowSplit));
            }
        }

        void OnDestroy() => _animator?.Dispose();
    }
}
