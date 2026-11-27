using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>
    /// Moves the camera: pans in its view plane and zooms toward a screen point.
    /// The camera never rotates. Turning the model is ModelRotator's job.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraRig : MonoBehaviour
    {
        [Header("Zoom")]
        [SerializeField, Range(0.01f, 0.5f)] private float _zoomStep = 0.15f;  // fraction of distance per notch
        [SerializeField] private float _minDistance = 0.05f;                   // metres to the zoom target
        [SerializeField] private float _maxDistance = 30f;

        [Header("Raycasts")]
        [SerializeField] private LayerMask _modelLayers = ~0;
        [SerializeField] private float _maxRayDistance = 1000f;

        private Camera _camera;
        private Vector3 _initialPosition;
        private Quaternion _initialRotation;

        public Camera Camera => _camera ? _camera : (_camera = GetComponent<Camera>());
        public LayerMask ModelLayers => _modelLayers;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            CaptureInitialPose();
        }

        /// <summary>
        /// Stores the current pose as the one ResetPose returns to.
        /// </summary>
        public void CaptureInitialPose()
        {
            _initialPosition = transform.position;
            _initialRotation = transform.rotation;
        }

        /// <summary>
        /// Moves the camera so the point at the pivot's depth follows the cursor exactly.
        /// </summary>
        public void Pan(Vector2 deltaPixels, Vector3 pivot)
        {
            float worldPerPixel = WorldUnitsPerPixel(DepthOf(pivot));
            Vector3 move = (transform.right * deltaPixels.x + transform.up * deltaPixels.y) * worldPerPixel;
            transform.position -= move;  // camera goes opposite, so the model follows the mouse
        }

        /// <summary>
        /// Moves the camera along the ray through the cursor, so the point under the cursor stays put.
        /// direction > 0 zooms in, < 0 zooms out.
        /// </summary>
        public void Zoom(float direction, Vector2 screenPosition, Vector3 pivot)
        {
            if (Mathf.Approximately(direction, 0f)) return;

            Vector3 target = ZoomTarget(screenPosition, pivot);
            Vector3 fromTarget = transform.position - target;
            float distance = fromTarget.magnitude;
            if (distance < Mathf.Epsilon) return;

            bool zoomIn = direction > 0f;
            float scale = zoomIn ? 1f - _zoomStep : 1f / (1f - _zoomStep);
            float newDistance = Mathf.Clamp(distance * scale, _minDistance, _maxDistance);
            if (zoomIn ? newDistance >= distance : newDistance <= distance) return;

            Vector3 next = target + fromTarget / distance * newDistance;
            if (zoomIn) next = StopBeforeSurface(transform.position, next);

            transform.position = next;
        }

        public void ResetPose()
        {
            transform.SetPositionAndRotation(_initialPosition, _initialRotation);
        }

        private Vector3 ZoomTarget(Vector2 screenPosition, Vector3 pivot)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);

            if (Physics.Raycast(ray, out RaycastHit hit, _maxRayDistance, _modelLayers))
            {
                //Debug.Log($"Zoom target: {hit.collider.name}");
                return hit.point;
            }

            //Debug.Log("Zoom target: MISS (fallback)");
            // Off the model: use the point on this ray at the same depth as the pivot.
            // GetPoint takes distance ALONG the ray, so convert depth -> ray length.
            float cosAngle = Vector3.Dot(ray.direction, transform.forward);
            return ray.GetPoint(DepthOf(pivot) / cosAngle);
        }

        /// <summary>
        /// Distance from the camera to a point, measured along the view direction.
        /// </summary>
        private float DepthOf(Vector3 worldPoint)
        {
            return Mathf.Max(Vector3.Dot(worldPoint - transform.position, transform.forward), _minDistance);
        }

        /// <summary>
        /// Slides the camera in its view plane so worldPoint is on the screen centre.
        /// </summary>
        public void CenterOn(Vector3 worldPoint)
        {
            Vector3 offset = worldPoint - transform.position;
            Vector3 sideways = offset - transform.forward * Vector3.Dot(offset, transform.forward);
            transform.position += sideways;
        }

        private float WorldUnitsPerPixel(float depth)
        {
            float halfFovRad = _camera.fieldOfView * 0.5f * Mathf.Deg2Rad;
            return 2f * depth * Mathf.Tan(halfFovRad) / _camera.pixelHeight;
        }

        /// <summary>
        /// Shortens a move so the camera stops _minDistance in front of any model surface on the way.
        /// </summary>
        private Vector3 StopBeforeSurface(Vector3 from, Vector3 to)
        {
            Vector3 move = to - from;
            float length = move.magnitude;
            if (length < Mathf.Epsilon) return to;

            Vector3 dir = move / length;
            if (Physics.Raycast(from, dir, out RaycastHit hit, length + _minDistance, _modelLayers))
            {
                float allowed = Mathf.Max(0f, hit.distance - _minDistance);
                return from + dir * Mathf.Min(length, allowed);
            }
            return to;
        }
    }
}