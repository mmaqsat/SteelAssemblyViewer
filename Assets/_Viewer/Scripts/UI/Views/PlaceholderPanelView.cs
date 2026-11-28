using TMPro;
using UnityEngine;
using Viewer.Tools;

namespace Viewer.UI.Views
{
    /// <summary>Mock UI for tools outside the test's scope: shows the tool's title and message.</summary>
    public sealed class PlaceholderPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _message;

        private ToolController _tools;

        public void Initialize(ToolController tools)
        {
            _tools = tools;
            _tools.ToolChanged += Show;
            Show(_tools.ActiveTool);
        }

        private void OnDestroy()
        {
            if (_tools != null) _tools.ToolChanged -= Show;
        }

        private void Show(ITool active)
        {
            if (active is PlaceholderTool placeholder)
            {
                _title.text = placeholder.Title;
                _message.text = placeholder.Message;
                _panel.SetActive(true);
            }
            else
            {
                _panel.SetActive(false);
            }
        }
    }
}