using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>
    /// Turns the model around a world-space pivot. Rotation moves the model, never the camera.
    /// </summary>
    public sealed class ModelRotator : MonoBehaviour
    {
        [SerializeField] private float _degreesPerScreenHeight = 180f;

        private Vector3 _initialPosition;
        private Quaternion _initialRotation;

        private void Awake()
        {
            _initialPosition = transform.position;
            _initialRotation = transform.rotation;
        }

        /// <summary>
        /// Drag rotation around the view's fixed axes: horizontal drag turns around view.up,
        /// vertical drag around view.right. Signs make the near surface follow the mouse.
        /// </summary>
        public void Rotate(Vector3 pivot, Vector2 deltaPixels, Transform view)
        {
            float degreesPerPixel = _degreesPerScreenHeight / Screen.height;
            transform.RotateAround(pivot, view.up, -deltaPixels.x * degreesPerPixel);
            transform.RotateAround(pivot, view.right, deltaPixels.y * degreesPerPixel);
        }

        /// <summary>Fixed-angle rotation, e.g. the 90°/180° buttons or view presets.</summary>
        public void RotateBy(Vector3 pivot, Vector3 axis, float degrees)
        {
            transform.RotateAround(pivot, axis, degrees);
        }

        public void ResetPose()
        {
            transform.SetPositionAndRotation(_initialPosition, _initialRotation);
        }

        /// <summary>World-space bounds of all renderers under the model root.</summary>
        public Bounds CalculateWorldBounds()
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(transform.position, Vector3.zero);

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }
    }
}