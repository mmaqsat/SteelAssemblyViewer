using UnityEngine;

namespace Viewer.Measure.Snapping
{
    public enum SnapKind { Surface, Edge, Corner }

    public readonly struct SnapResult
    {
        public readonly Vector3 Point;   // world space
        public readonly SnapKind Kind;

        public SnapResult(Vector3 point, SnapKind kind)
        {
            Point = point;
            Kind = kind;
        }
    }
}