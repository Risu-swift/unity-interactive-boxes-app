using UnityEngine;

namespace Level1.Phase1
{
    /// <summary>
    /// Keeps a 3D character pinned to the bottom-center of its box and uniformly
    /// scaled to the box height — so it grows/shrinks with the box without any
    /// distortion (uniform scale). Reads the box's world corners each frame, so it
    /// works regardless of camera framing. Sits slightly toward the camera so it
    /// occludes the world-space panel (which depth-tests against it).
    /// </summary>
    public sealed class CharacterFitter : MonoBehaviour
    {
        [SerializeField] Transform _model;
        [SerializeField, Range(0.1f, 1f)] float _heightFraction = 0.75f;
        [SerializeField] float _cameraDepthOffset = 0.5f;
        [Tooltip("Leave 0 to auto-measure from renderer bounds.")]
        [SerializeField] float _modelHeightOverride = 0f;

        float _modelHeight;
        readonly Vector3[] _corners = new Vector3[4];

        void Reset() => _model = transform;
        void Awake() => EnsureMeasured();

        public void FitTo(RectTransform box)
        {
            EnsureMeasured();

            box.GetWorldCorners(_corners); // 0=BL, 1=TL, 2=TR, 3=BR
            Vector3 bottomCenter = (_corners[0] + _corners[3]) * 0.5f;
            float worldHeight = Vector3.Distance(_corners[0], _corners[1]);

            // Compensate for parent scale (the world-space canvas is scaled ~0.01),
            // so localScale still yields the intended WORLD height. Works parented
            // under the scaled canvas or as a standalone scene object alike.
            float parentScale = _model.parent != null ? _model.parent.lossyScale.y : 1f;
            if (Mathf.Abs(parentScale) < 1e-6f) parentScale = 1f;
            _model.localScale = Vector3.one * (worldHeight * _heightFraction / (_modelHeight * parentScale));

            Vector3 pos = bottomCenter;
            pos.z -= _cameraDepthOffset; // nudge toward the ortho camera to occlude the panel
            _model.position = pos;
        }

        void EnsureMeasured()
        {
            if (_modelHeight > 0f) return;
            _modelHeight = _modelHeightOverride > 0f ? _modelHeightOverride : MeasureHeight();
            if (_modelHeight <= 0f) _modelHeight = 1f; // guard: never divide by zero
        }

        float MeasureHeight()
        {
            var renderers = _model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return 0f;

            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b.size.y / Mathf.Max(0.0001f, _model.lossyScale.y); // world → local height
        }
    }
}
