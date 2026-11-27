using UnityEngine;
using UnityEngine.InputSystem;
using Viewer.Input;
using Viewer.Navigation;
using Viewer.UI.Overlay;
using Viewer.Measure;
using Viewer.Tools;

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
        private ToolController _tools;

        private void Awake()
        {
            Bounds modelBounds = _modelRotator.CalculateWorldBounds();

            _cameraRig.CenterOn(modelBounds.center);
            _cameraRig.CaptureInitialPose();

            var pivotSolver = new PivotSolver(_cameraRig.Camera, _cameraRig.ModelLayers);
            _navigation = new NavigationController(_cameraRig, _modelRotator, pivotSolver, modelBounds.center);

            _tools = new ToolController(new ITool[]
            {
                new PlaceholderTool(ToolId.Camber,  "Camber",  "Camber isn't part of this build."),
                new PlaceholderTool(ToolId.Visuals, "Visuals", "Visuals isn't part of this build."),
                new MeasureTool(),
                new PlaceholderTool(ToolId.Capture, "Capture", "Capture isn't part of this build."),
            });

            _tools.ToolChanged += tool => Debug.Log($"Active tool: {(tool == null ? "none" : tool.Id.ToString())}"); // TEMP

            _pointerRouter.Initialize(_navigation, _tools);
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

            if (keyboard.digit1Key.wasPressedThisFrame) _tools.Toggle(ToolId.Camber);
            if (keyboard.digit2Key.wasPressedThisFrame) _tools.Toggle(ToolId.Visuals);
            if (keyboard.digit3Key.wasPressedThisFrame) _tools.Toggle(ToolId.Measure);
            if (keyboard.digit4Key.wasPressedThisFrame) _tools.Toggle(ToolId.Capture);
        }
    }
}