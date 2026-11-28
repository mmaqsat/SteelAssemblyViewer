using UnityEngine;
using Viewer.Measure.Snapping;

namespace Viewer.Measure
{
    /// <summary>
    /// A finished dimension. Points are stored in ModelRoot local space, so the
    /// measurement stays attached to the model whatever rotation happens later.
    /// </summary>
    public sealed class Measurement
    {
        /// <summary>B1007 is in metres, and ModelRoot is never scaled, so 1 local unit = 1 m.</summary>
        public const float MetresToMm = 1000f;

        public Vector3 LocalA { get; }
        public Vector3 LocalB { get; }
        public SnapKind KindA { get; }
        public SnapKind KindB { get; }
        public float DistanceMm { get; }

        public Measurement(Vector3 localA, SnapKind kindA, Vector3 localB, SnapKind kindB)
        {
            LocalA = localA;
            LocalB = localB;
            KindA = kindA;
            KindB = kindB;
            DistanceMm = Vector3.Distance(localA, localB) * MetresToMm;
        }
    }
}