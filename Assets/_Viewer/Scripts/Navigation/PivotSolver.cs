using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>
    /// Chooses the rotation pivot. It is always on the ray through the centre of the view;
    /// only its depth varies, taken from the geometry the user is looking at.
    /// </summary>
    public sealed class PivotSolver
    {
        private const float MinDepth = 0.01f;

        private readonly Camera _camera;
        private readonly LayerMask _layers;
        private readonly float _ringRadiusFraction;   // of screen height
        private readonly int _ringSamples;
        private readonly float _maxRayDistance;

        public PivotSolver(Camera camera, LayerMask layers,
                           float ringRadiusFraction = 0.03f, int ringSamples = 8, float maxRayDistance = 1000f)
        {
            _camera = camera;
            _layers = layers;
            _ringRadiusFraction = ringRadiusFraction;
            _ringSamples = ringSamples;
            _maxRayDistance = maxRayDistance;
        }

        /// <param name="fallback">Used for its depth when nothing is hit (normally the current pivot).</param>
        public Vector3 Solve(Vector3 fallback)
        {
            Vector2 centre = new Vector2(_camera.pixelWidth * 0.5f, _camera.pixelHeight * 0.5f);

            if (TryDepthAt(centre, out float depth) || TryNearestRingDepth(centre, out depth))
                return PointOnCentreRay(depth);

            return PointOnCentreRay(Mathf.Max(DepthOf(fallback), MinDepth));
        }

        private bool TryDepthAt(Vector2 screenPoint, out float depth)
        {
            Ray ray = _camera.ScreenPointToRay(screenPoint);
            if (Physics.Raycast(ray, out RaycastHit hit, _maxRayDistance, _layers))
            {
                depth = DepthOf(hit.point);
                return true;
            }
            depth = 0f;
            return false;
        }

        private bool TryNearestRingDepth(Vector2 centre, out float nearest)
        {
            float radius = _camera.pixelHeight * _ringRadiusFraction;
            nearest = float.MaxValue;

            for (int i = 0; i < _ringSamples; i++)
            {
                float angle = i * Mathf.PI * 2f / _ringSamples;
                Vector2 sample = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                if (TryDepthAt(sample, out float d) && d < nearest)
                    nearest = d;
            }
            return nearest < float.MaxValue;
        }

        private float DepthOf(Vector3 worldPoint)
        {
            Transform t = _camera.transform;
            return Vector3.Dot(worldPoint - t.position, t.forward);
        }

        // For a perspective camera, the ray through the screen centre is exactly camera.forward.
        private Vector3 PointOnCentreRay(float depth)
        {
            Transform t = _camera.transform;
            return t.position + t.forward * depth;
        }
    }
}