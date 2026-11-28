using System;
using System.Collections.Generic;
using UnityEngine;
using Viewer.Tools;
using Viewer.UI.Widgets;

namespace Viewer.UI.Views
{
    /// <summary>Left tool rail: clicking toggles a tool; the highlight follows ToolController.</summary>
    public sealed class ToolRailView : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public ToolId Tool;
            public IconButton Button;
        }

        [SerializeField] private Entry[] _entries;

        private ToolController _tools;
        private readonly List<(IconButton button, Action handler)> _handlers = new List<(IconButton, Action)>();

        public void Initialize(ToolController tools)
        {
            _tools = tools;
            foreach (Entry entry in _entries)
            {
                ToolId id = entry.Tool;               // copy for the closure
                Action handler = () => _tools.Toggle(id);
                entry.Button.Clicked += handler;
                _handlers.Add((entry.Button, handler));
            }
            _tools.ToolChanged += Show;
            Show(_tools.ActiveTool);
        }

        private void OnDestroy()
        {
            foreach ((IconButton button, Action handler) in _handlers)
                if (button != null) button.Clicked -= handler;
            if (_tools != null) _tools.ToolChanged -= Show;
        }

        private void Show(ITool active)
        {
            foreach (Entry entry in _entries)
                entry.Button.SetSelected(active != null && active.Id == entry.Tool);
        }
    }
}