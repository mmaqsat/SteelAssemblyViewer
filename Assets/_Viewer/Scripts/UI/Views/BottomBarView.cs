using UnityEngine;
using Viewer.Navigation;
using Viewer.UI.Widgets;

namespace Viewer.UI.Views
{
    /// <summary>Move/Rotate tabs. The 90°/180° buttons are disabled in the Inspector.</summary>
    public sealed class BottomBarView : MonoBehaviour
    {
        [SerializeField] private IconButton _move;
        [SerializeField] private IconButton _rotate;

        private NavigationController _navigation;

        public void Initialize(NavigationController navigation)
        {
            _navigation = navigation;
            _move.Clicked += OnMoveClicked;
            _rotate.Clicked += OnRotateClicked;
            _navigation.ModeChanged += Show;
            Show(_navigation.Mode);
        }

        private void OnDestroy()
        {
            if (_move != null) _move.Clicked -= OnMoveClicked;
            if (_rotate != null) _rotate.Clicked -= OnRotateClicked;
            if (_navigation != null) _navigation.ModeChanged -= Show;
        }

        private void OnMoveClicked() => _navigation.SetMode(NavigationMode.Move);
        private void OnRotateClicked() => _navigation.SetMode(NavigationMode.Rotate);

        private void Show(NavigationMode mode)
        {
            _move.SetSelected(mode == NavigationMode.Move);
            _rotate.SetSelected(mode == NavigationMode.Rotate);
        }
    }
}