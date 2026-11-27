using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Viewer.Navigation;
using Viewer.Tools;

namespace Viewer.Input
{
    /// <summary>
    /// Reads pointer input and decides who owns each press:
    /// UI first, then the active tool, then navigation. The owner keeps the drag until release.
    /// It never moves the camera or the model itself.
    /// </summary>
    public sealed class PointerRouter : MonoBehaviour
    {
        private static readonly PointerButton[] Buttons =
            { PointerButton.Primary, PointerButton.AltRotate, PointerButton.AltPan };

        private ViewerControls _controls;
        private InputAction[] _buttonActions;          // same order as Buttons
        private NavigationController _navigation;
        private ToolController _tools;

        private IPointerHandler _owner;                // who owns the current drag, or null
        private InputAction _ownerAction;              // the button that started it
        private PointerButton _ownerButton;
        private Vector2 _lastPosition;

        private bool OwnerIsTool => _owner != null && _owner != _navigation;

        public void Initialize(NavigationController navigation, ToolController tools)
        {
            _navigation = navigation;
            _tools = tools;
            _tools.ToolChanged += OnToolChanged;
        }

        // ---------- Lifecycle ----------

        private void Awake()
        {
            _controls = new ViewerControls();
            ViewerControls.ViewerActions map = _controls.Viewer;
            _buttonActions = new[] { map.Primary, map.AltRotate, map.AltPan };
        }

        private void OnEnable()
        {
            _controls.Viewer.Enable();
            _lastPosition = Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;
        }

        private void OnDisable()
        {
            CancelCurrentDrag();
            _controls.Viewer.Disable();
        }

        private void OnDestroy()
        {
            if (_tools != null) _tools.ToolChanged -= OnToolChanged;
            _controls.Dispose();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) CancelCurrentDrag();
        }

        // ---------- Per frame ----------

        private void Update()
        {
            if (_navigation == null) return;

            ViewerControls.ViewerActions input = _controls.Viewer;
            Vector2 position = input.Point.ReadValue<Vector2>();
            Vector2 delta = position - _lastPosition;
            _lastPosition = position;

            if (_owner != null)
                UpdateOwnedDrag(position, delta);
            else
                TryStartDrag(position);

            if (_owner == null) 
                _tools.ActiveTool?.Hover(position, IsPointerOverUi());

            HandleZoom(input.Zoom.ReadValue<float>(), position);

            if (input.Cancel.WasPressedThisFrame())
                HandleCancel();
        }

        private void TryStartDrag(Vector2 position)
        {
            for (int i = 0; i < _buttonActions.Length; i++)
            {
                if (!_buttonActions[i].WasPressedThisFrame()) continue;

                // The UI check happens only on the press frame; a running drag may pass over panels.
                if (IsPointerOverUi()) return;

                var press = new PointerData(position, Vector2.zero, Buttons[i]);
                IPointerHandler owner = FindOwner(press);
                if (owner != null)
                {
                    _owner = owner;
                    _ownerAction = _buttonActions[i];
                    _ownerButton = Buttons[i];
                }
                return;   // one new drag per frame at most
            }
        }

        private void UpdateOwnedDrag(Vector2 position, Vector2 delta)
        {
            var data = new PointerData(position, delta, _ownerButton);

            // IsPressed (not WasReleasedThisFrame) also catches a press+release inside a single frame.
            if (!_ownerAction.IsPressed())
            {
                IPointerHandler owner = _owner;
                ClearOwner();               // clear first, so the handler can't re-enter a stale state
                owner.EndDrag(data);
                return;
            }

            if (delta != Vector2.zero)
                _owner.Drag(data);
            // Other buttons pressed during a drag are ignored on purpose.
        }

        private IPointerHandler FindOwner(in PointerData press)
        {
            ITool tool = _tools.ActiveTool;
            if (press.Button == PointerButton.Primary && tool != null && tool.TryBeginDrag(press))
                return tool;

            return _navigation.TryBeginDrag(press) ? _navigation : null;
        }

        private void HandleZoom(float scroll, Vector2 position)
        {
            if (Mathf.Approximately(scroll, 0f)) return;
            if (OwnerIsTool) return;            // the model must not move while a point is being placed
            if (IsPointerOverUi()) return;

            _navigation.Zoom(Mathf.Sign(scroll), position);   // ±120 per notch on Windows → ±1
        }

        private void HandleCancel()
        {
            if (OwnerIsTool) CancelCurrentDrag();
            _tools.ActiveTool?.CancelPending();
        }

        // ---------- Helpers ----------

        private void CancelCurrentDrag()
        {
            if (_owner == null) return;
            IPointerHandler owner = _owner;
            ClearOwner();
            owner.CancelDrag();
        }

        // If the tool that owned the drag was closed, it has already cancelled itself; just let go of it.
        private void OnToolChanged(ITool _)
        {
            if (OwnerIsTool && _owner != _tools.ActiveTool)
                ClearOwner();
        }

        private void ClearOwner()
        {
            _owner = null;
            _ownerAction = null;
        }

        private static bool IsPointerOverUi()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}