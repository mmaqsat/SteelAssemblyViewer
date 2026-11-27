using UnityEngine;
using Viewer.Input;

namespace Viewer.Tools
{
    /// <summary>
    /// A tool opened from the tool rail. Only one is open at a time.
    /// Inherits IPointerHandler so the router can offer it presses.
    /// </summary>
    public interface ITool : IPointerHandler
    {
        ToolId Id { get; }

        void Open();

        /// <summary>Closes the tool and cancels any unfinished state. Finished results are kept.</summary>
        void Close();

        /// <summary>Pointer moved with no button held. overUi = the pointer is over a panel.</summary>
        void Hover(Vector2 screenPosition, bool overUi);

        /// <summary>Esc: drop unfinished work but stay open.</summary>
        void CancelPending();
    }
}