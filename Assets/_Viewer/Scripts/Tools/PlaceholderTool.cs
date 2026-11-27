using UnityEngine;
using Viewer.Input;

namespace Viewer.Tools
{
    /// <summary>
    /// Stand-in for tools outside this test's scope. It holds the message to show;
    /// PlaceholderPanelView displays it. Never captures the pointer, so navigation keeps working.
    /// </summary>
    public sealed class PlaceholderTool : ITool
    {
        public ToolId Id { get; }
        public string Title { get; }
        public string Message { get; }

        public PlaceholderTool(ToolId id, string title, string message)
        {
            Id = id;
            Title = title;
            Message = message;
        }

        public void Open() { }
        public void Close() { }
        public void Hover(Vector2 screenPosition, bool overUi) { }
        public void CancelPending() { }

        public bool TryBeginDrag(in PointerData p) => false;
        public void Drag(in PointerData p) { }
        public void EndDrag(in PointerData p) { }
        public void CancelDrag() { }
    }
}