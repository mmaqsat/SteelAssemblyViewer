using UnityEngine;
using Viewer.Tools;

namespace Viewer.UI.Views
{
    /// <summary>
    /// Right-hand Measure modes and the footer (Hide All, Undo), visible while Measure is open.
    /// Only Custom works; the other modes and the footer buttons are disabled in the Inspector.
    /// </summary>
    public sealed class MeasurePanelView : MonoBehaviour
    {
        [SerializeField] private GameObject _modesPanel;
        [SerializeField] private GameObject _footer;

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
            bool visible = active != null && active.Id == ToolId.Measure;
            _modesPanel.SetActive(visible);
            _footer.SetActive(visible);
        }
    }
}