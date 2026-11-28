using UnityEngine;
using UnityEngine.InputSystem;
using Viewer.Input;
using Viewer.Navigation;
using Viewer.UI.Overlay;
using Viewer.Measure;
using Viewer.Tools;
using Viewer.UI.Views;

namespace Viewer
{
    /// <summary>Composition root: creates the services and wires them together.</summary>
    public sealed class ViewerBootstrap : MonoBehaviour
    {
        [SerializeField] private CameraRig _cameraRig;
        [SerializeField] private ModelRotator _modelRotator;
        [SerializeField] private PointerRouter _pointerRouter;
        [SerializeField] private PivotMarkerView _pivotMarker;

        [Header("UI")]
        [SerializeField] private HeaderView _header;
        [SerializeField] private BottomBarView _bottomBar;
        [SerializeField] private ToolRailView _toolRail;
        [SerializeField] private MeasurePanelView _measurePanel;
        [SerializeField] private PlaceholderPanelView _placeholderPanel;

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

            _pointerRouter.Initialize(_navigation, _tools);
            _pivotMarker.Initialize(_navigation, _cameraRig.Camera);
            _header.Initialize(_navigation);
            _bottomBar.Initialize(_navigation);
            _toolRail.Initialize(_tools);
            _measurePanel.Initialize(_tools);
            _placeholderPanel.Initialize(_tools);
        }
    }
}