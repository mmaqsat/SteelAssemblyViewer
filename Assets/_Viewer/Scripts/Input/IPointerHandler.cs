using UnityEngine;

namespace Viewer.Input
{
    public enum PointerButton { Primary, AltRotate, AltPan }

    public readonly struct PointerData
    {
        public readonly Vector2 Position;
        public readonly Vector2 Delta;
        public readonly PointerButton Button;

        public PointerData(Vector2 position, Vector2 delta, PointerButton button)
        {
            Position = position;
            Delta = delta;
            Button = button;
        }
    }

    public interface IPointerHandler
    {
        bool TryBeginDrag(in PointerData p);
        void Drag(in PointerData p);
        void EndDrag(in PointerData p);
        void CancelDrag();
    }
}
