using UnityEngine;
using Viewer.Input;
using Viewer.Tools;

namespace Viewer.Measure
{
    /// <summary>Custom dimension tool. Session 3 fills this in; for now it only proves the wiring.</summary>
    public sealed class MeasureTool : ITool
    {
        public ToolId Id => ToolId.Measure;

        public void Open() => Debug.Log("Measure opened");
        public void Close() => Debug.Log("Measure closed (unfinished measurement cancelled)");
        public void Hover(Vector2 screenPosition, bool overUi) { }
        public void CancelPending() => Debug.Log("Measure: Esc");

        public bool TryBeginDrag(in PointerData p) => false;   // Session 3: true when the press hits the model
        public void Drag(in PointerData p) { }
        public void EndDrag(in PointerData p) { }
        public void CancelDrag() { }
    }
}