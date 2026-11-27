using System;
using System.Collections.Generic;

namespace Viewer.Tools
{
    /// <summary>
    /// Owns which tool is open. Opening a tool closes the current one first,
    /// which cancels its unfinished state.
    /// </summary>
    public sealed class ToolController
    {
        /// <summary>Raised after every change. The argument is the new active tool, or null when none is open.</summary>
        public event Action<ITool> ToolChanged;

        public ITool ActiveTool { get; private set; }

        private readonly Dictionary<ToolId, ITool> _tools = new Dictionary<ToolId, ITool>();

        public ToolController(IEnumerable<ITool> tools)
        {
            foreach (ITool tool in tools)
            {
                if (_tools.ContainsKey(tool.Id))
                    throw new ArgumentException($"Duplicate tool id: {tool.Id}");
                _tools.Add(tool.Id, tool);
            }
        }

        public ITool Get(ToolId id) => _tools[id];

        /// <summary>Rail behaviour: clicking the open tool closes it, any other opens it.</summary>
        public void Toggle(ToolId id)
        {
            if (ActiveTool != null && ActiveTool.Id == id)
                CloseActive();
            else
                Open(id);
        }

        public void Open(ToolId id)
        {
            if (!_tools.TryGetValue(id, out ITool next))
                throw new ArgumentException($"Unknown tool: {id}");
            if (ActiveTool == next) return;

            ActiveTool?.Close();
            ActiveTool = next;
            next.Open();
            ToolChanged?.Invoke(next);
        }

        public void CloseActive()
        {
            if (ActiveTool == null) return;

            ITool closing = ActiveTool;
            ActiveTool = null;      // clear first, so listeners already see "no tool"
            closing.Close();
            ToolChanged?.Invoke(null);
        }
    }
}