using System;
using UnityEngine;
using Viewer.Input;

namespace Viewer.Navigation
{
    public enum NavigationMode { Move, Rotate }

    /// <summary>
    /// Owns the navigation mode and the pivot, and turns pointer drags into
    /// camera pans or model rotations. No MonoBehaviour: created and wired by ViewerBootstrap.
    /// </summary>
    public sealed class NavigationController : IPointerHandler
    {
        public event Action<NavigationMode> ModeChanged;
        public event Action<bool> RotatingChanged;   // PivotMarkerView shows the marker while true

        public NavigationMode Mode { get; private set; } = NavigationMode.Rotate;
        public Vector3 Pivot { get; private set; }
        public bool IsRotating => _drag == DragAction.Rotate;

        private enum DragAction { None, Pan, Rotate }

        private readonly CameraRig _cameraRig;
        private readonly ModelRotator _modelRotator;
        private readonly Vector3 _initialPivot;
        private DragAction _drag = DragAction.None;

        private readonly PivotSolver _pivotSolver;
        private bool _pivotStale;   // true after the view moved (pan/zoom); pivot recomputed on next rotate

        public NavigationController(CameraRig cameraRig, ModelRotator modelRotator,
                            PivotSolver pivotSolver, Vector3 initialPivot)
        {
            _cameraRig = cameraRig ? cameraRig : throw new ArgumentNullException(nameof(cameraRig));
            _modelRotator = modelRotator ? modelRotator : throw new ArgumentNullException(nameof(modelRotator));
            _pivotSolver = pivotSolver ?? throw new ArgumentNullException(nameof(pivotSolver));
            _initialPivot = initialPivot;
            Pivot = initialPivot;
        }

        public void SetMode(NavigationMode mode)
        {
            if (mode == Mode) return;
            Mode = mode;
            ModeChanged?.Invoke(mode);
        }

        // ---------- IPointerHandler ----------

        public bool TryBeginDrag(in PointerData p)
        {
            _drag = ActionFor(p.Button);

            if (_drag == DragAction.Rotate)
            {
                if (_pivotStale)
                {
                    Pivot = _pivotSolver.Solve(Pivot);   // assigning a Vector3 moves nothing on screen
                    _pivotStale = false;
                }
                RotatingChanged?.Invoke(true);
            }
            return true;
        }

        public void Drag(in PointerData p)
        {
            switch (_drag)
            {
                case DragAction.Pan:
                    _cameraRig.Pan(p.Delta, Pivot);
                    _pivotStale = true;
                    break;
                case DragAction.Rotate:
                    _modelRotator.Rotate(Pivot, p.Delta, _cameraRig.Camera.transform);
                    break;
            }
        }

        public void EndDrag(in PointerData p) => StopDrag();
        public void CancelDrag() => StopDrag();

        // ---------- Other navigation ----------

        public void Zoom(float direction, Vector2 screenPosition)
        {
            _cameraRig.Zoom(direction, screenPosition, Pivot);
            _pivotStale = true;
        }

        public void ResetView()
        {
            StopDrag();
            _modelRotator.ResetPose();
            _cameraRig.ResetPose();
            Pivot = _initialPivot;
            _pivotStale = false;
        }

        // ---------- Helpers ----------

        private DragAction ActionFor(PointerButton button) => button switch
        {
            PointerButton.AltRotate => DragAction.Rotate,
            PointerButton.AltPan => DragAction.Pan,
            _ => Mode == NavigationMode.Rotate ? DragAction.Rotate : DragAction.Pan
        };

        private void StopDrag()
        {
            bool wasRotating = _drag == DragAction.Rotate;
            _drag = DragAction.None;
            if (wasRotating) RotatingChanged?.Invoke(false);
        }
    }
}