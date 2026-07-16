using UnityEngine;

namespace Level1.Phase1
{
    /// <summary>
    /// Keeps a 3D character pinned to the bottom-center of its box and uniformly
    /// scaled to FIT the box — constrained by both height and width, whichever is
    /// tighter, so it never overflows a narrow column. Uniform scale means no
    /// distortion. Reads the box's world corners each frame, so it works regardless
    /// of camera framing. Sits slightly toward the camera so it occludes the
    /// world-space panel (which depth-tests against it).
    /// </summary>
    public sealed class CharacterFitter : MonoBehaviour
    {
        [SerializeField] Transform _model;
        [SerializeField, Range(0.1f, 1f)] float _heightFraction = 0.75f;
        [SerializeField, Range(0.1f, 1f)] float _widthFraction = 0.9f;
        [SerializeField] float _cameraDepthOffset = 0.5f;
        [Tooltip("Leave 0 to auto-measure from renderer bounds.")]
        [SerializeField] float _modelHeightOverride = 0f;

        float _modelHeight;
        float _modelWidth;
        readonly Vector3[] _corners = new Vector3[4];

        void Reset() => _model = transform;
        void Awake() => EnsureMeasured();

        public void FitTo(RectTransform box)
        {
            EnsureMeasured();

            box.GetWorldCorners(_corners); // 0=BL, 1=TL, 2=TR, 3=BR
            Vector3 bottomCenter = (_corners[0] + _corners[3]) * 0.5f;
            float worldHeight = Vector3.Distance(_corners[0], _corners[1]);
            float worldWidth = Vector3.Distance(_corners[0], _corners[3]);

            // Compensate for parent scale (the world-space canvas is scaled ~0.01),
            // so localScale still yields the intended WORLD size.
            float parentScale = _model.parent != null ? _model.parent.lossyScale.y : 1f;
            if (Mathf.Abs(parentScale) < 1e-6f) parentScale = 1f;

            // Fit both axes; the tighter constraint wins so the model never overflows.
            float byHeight = worldHeight * _heightFraction / (_modelHeight * parentScale);
            float byWidth = worldWidth * _widthFraction / (_modelWidth * parentScale);
            _model.localScale = Vector3.one * Mathf.Min(byHeight, byWidth);

            Vector3 pos = bottomCenter;
            pos.z -= _cameraDepthOffset; // nudge toward the ortho camera to occlude the panel
            _model.position = pos;
        }

        void EnsureMeasured()
        {
            if (_modelHeight > 0f) return;

            Vector3 local = MeasureLocalSize();
            _modelHeight = _modelHeightOverride > 0f ? _modelHeightOverride : local.y;
            _modelWidth = local.x;
            if (_modelHeight <= 0f) _modelHeight = 1f; // guard: never divide by zero
            if (_modelWidth <= 0f) _modelWidth = 1f;
        }

        /// <summary>Model size in local units (world bounds normalized by current lossy scale).</summary>
        Vector3 MeasureLocalSize()
        {
            var renderers = _model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return Vector3.zero;

            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);

            float s = Mathf.Max(0.0001f, _model.lossyScale.y);
            return b.size / s;
        }
    }
}
