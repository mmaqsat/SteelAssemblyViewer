using UnityEngine;

namespace Viewer.Measure.Snapping
{
    /// <summary>Turns a screen position into a measurable point on the model.</summary>
    public sealed class Snapper
    {
        private readonly Camera _camera;
        private readonly LayerMask _layers;
        private readonly float _maxRayDistance;

        public Snapper(Camera camera, LayerMask layers, float maxRayDistance = 1000f)
        {
            _camera = camera;
            _layers = layers;
            _maxRayDistance = maxRayDistance;
        }

        public bool TrySnap(Vector2 screenPosition, out SnapResult result)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, _maxRayDistance, _layers))
            {
                result = default;
                return false;
            }

            // Next step: look for a corner, then an edge, near the cursor on hit.collider's part.
            result = new SnapResult(hit.point, SnapKind.Surface);
            return true;
        }
    }
}