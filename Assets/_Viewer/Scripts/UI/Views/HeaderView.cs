using UnityEngine;
using Viewer.Navigation;
using Viewer.UI.Widgets;

namespace Viewer.UI.Views
{
    /// <summary>Header bar. Only Reset works; everything else is disabled in the Inspector.</summary>
    public sealed class HeaderView : MonoBehaviour
    {
        [SerializeField] private IconButton _reset;

        private NavigationController _navigation;

        public void Initialize(NavigationController navigation)
        {
            _navigation = navigation;
            _reset.Clicked += OnResetClicked;
        }

        private void OnDestroy()
        {
            if (_reset != null) _reset.Clicked -= OnResetClicked;
        }

        private void OnResetClicked() => _navigation.ResetView();
    }
}