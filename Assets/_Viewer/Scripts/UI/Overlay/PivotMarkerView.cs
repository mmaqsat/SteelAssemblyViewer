using UnityEngine;
using Viewer.Navigation;

namespace Viewer.UI.Overlay
{
    /// <summary>Shows the pivot as a screen-space marker while the user rotates.</summary>
    public sealed class PivotMarkerView : MonoBehaviour
    {
        [SerializeField] private RectTransform _marker;

        private NavigationController _navigation;
        private Camera _camera;

        public void Initialize(NavigationController navigation, Camera camera)
        {
            _navigation = navigation;
            _camera = camera;
            _navigation.RotatingChanged += OnRotatingChanged;
            _marker.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_navigation != null)
                _navigation.RotatingChanged -= OnRotatingChanged;
        }

        private void OnRotatingChanged(bool rotating)
        {
            _marker.gameObject.SetActive(rotating);
            if (rotating) UpdatePosition();
        }

        private void LateUpdate()
        {
            if (_marker.gameObject.activeSelf) UpdatePosition();
        }

        private void UpdatePosition()
        {
            Vector3 screen = _camera.WorldToScreenPoint(_navigation.Pivot);
            if (screen.z <= 0f) return;                       // behind the camera
            _marker.position = new Vector3(screen.x, screen.y, 0f);   // overlay canvas: world == screen pixels
        }
    }
}