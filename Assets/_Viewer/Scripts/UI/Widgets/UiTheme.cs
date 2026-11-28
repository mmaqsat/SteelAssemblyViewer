using UnityEngine;

namespace Viewer.UI.Widgets
{
    /// <summary>All UI colours in one asset, sampled from the supplied designs.</summary>
    [CreateAssetMenu(fileName = "UiTheme", menuName = "Viewer/UI Theme")]
    public sealed class UiTheme : ScriptableObject
    {
        [SerializeField] private Color _foreground = new Color32(0x00, 0x37, 0x46, 0xFF);
        [SerializeField] private Color _disabled = new Color32(0x80, 0x85, 0x89, 0xFF);
        [SerializeField] private Color _selectedBackground = new Color32(0xC5, 0xD5, 0xE0, 0xFF);
        [SerializeField] private Color _panel = Color.white;
        [SerializeField] private Color _dimension = new Color32(0x7F, 0x16, 0x34, 0xFF);
        [SerializeField] private Color _labelBackground = new Color32(0xF4, 0xF6, 0xF9, 0xD9);

        public Color Foreground => _foreground;
        public Color Disabled => _disabled;
        public Color SelectedBackground => _selectedBackground;
        public Color Panel => _panel;
        public Color Dimension => _dimension;
        public Color LabelBackground => _labelBackground;
    }
}