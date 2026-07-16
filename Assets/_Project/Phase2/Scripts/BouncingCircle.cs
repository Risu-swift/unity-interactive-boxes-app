using UnityEngine;

namespace Level1.Phase2
{
    /// <summary>
    /// Moves this transform as a circle bouncing inside the orthographic camera's
    /// view. Bounds are recomputed each frame (survives resolution/aspect changes),
    /// and BounceMath keeps the circle's edge flush to the screen edge with no gaps.
    /// </summary>
    public sealed class BouncingCircle : MonoBehaviour
    {
        [SerializeField] Camera _camera;
        [Tooltip("World radius of the circle — set to half its visible diameter.")]
        [SerializeField] float _radius = 1f;
        [SerializeField] Vector2 _velocity = new Vector2(3f, 2f);

        Vector2 _pos;

        void Start()
        {
            if (_camera == null) _camera = Camera.main;
            _pos = transform.position;
        }

        void Update()
        {
            GetViewBounds(out Vector2 min, out Vector2 max);
            BounceMath.Step(ref _pos, ref _velocity, Time.deltaTime, min, max, _radius);
            transform.position = new Vector3(_pos.x, _pos.y, transform.position.z);
        }

        void GetViewBounds(out Vector2 min, out Vector2 max)
        {
            float halfH = _camera.orthographicSize;
            float halfW = halfH * _camera.aspect;
            Vector3 c = _camera.transform.position;
            min = new Vector2(c.x - halfW, c.y - halfH);
            max = new Vector2(c.x + halfW, c.y + halfH);
        }
    }
}
