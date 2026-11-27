using UnityEngine;
using UnityEngine.InputSystem;
using Viewer.Input;
using Viewer.Navigation;
using Viewer.UI.Overlay;

namespace Viewer
{
    /// <summary>Composition root: creates the services and wires them together.</summary>
    public sealed class ViewerBootstrap : MonoBehaviour
    {
        [SerializeField] private CameraRig _cameraRig;
        [SerializeField] private ModelRotator _modelRotator;
        [SerializeField] private PointerRouter _pointerRouter;
        [SerializeField] private PivotMarkerView _pivotMarker;

        private NavigationController _navigation;

        private void Awake()
        {
            Bounds modelBounds = _modelRotator.CalculateWorldBounds();

            _cameraRig.CenterOn(modelBounds.center);
            _cameraRig.CaptureInitialPose();

            var pivotSolver = new PivotSolver(_cameraRig.Camera, _cameraRig.ModelLayers);
            _navigation = new NavigationController(_cameraRig, _modelRotator, pivotSolver, modelBounds.center);

            _pointerRouter.Initialize(_navigation);
            _pivotMarker.Initialize(_navigation, _cameraRig.Camera);
        }

        // TEMP: replaced by the Reset button and the Move/Rotate tabs in Session 2.
        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.rKey.wasPressedThisFrame)
                _navigation.ResetView();

            if (keyboard.mKey.wasPressedThisFrame)
                _navigation.SetMode(_navigation.Mode == NavigationMode.Move
                    ? NavigationMode.Rotate
                    : NavigationMode.Move);
        }
    }
}