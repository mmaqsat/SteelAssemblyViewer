using UnityEngine;
using Viewer.Input;
using Viewer.Measure.Snapping;
using Viewer.Tools;

namespace Viewer.Measure
{
    /// <summary>
    /// Custom dimension: press on the model, drag to position, release to place.
    /// Two points make a measurement. Presses that miss the model go to navigation.
    /// </summary>
    public sealed class MeasureTool : ITool
    {
        private const float MinLengthMm = 0.5f;   // ignore accidental zero-length measurements

        private enum State { Idle, PlacingA, AwaitingB, PlacingB }

        public ToolId Id => ToolId.Measure;

        private readonly Snapper _snapper;
        private readonly Transform _modelRoot;
        private readonly MeasurementStore _store;

        private bool _isOpen;
        private State _state = State.Idle;
        private Vector3 _localA;
        private SnapKind _kindA;
        private SnapResult _cursor;
        private bool _hasCursor;

        public MeasureTool(Snapper snapper, Transform modelRoot, MeasurementStore store)
        {
            _snapper = snapper;
            _modelRoot = modelRoot;
            _store = store;
        }

        // ---------- Read by the overlay views ----------

        /// <summary>The first point of an unfinished measurement, if there is one.</summary>
        public bool TryGetPendingPoint(out Vector3 worldA)
        {
            bool hasA = _state == State.AwaitingB || _state == State.PlacingB;
            worldA = hasA ? _modelRoot.TransformPoint(_localA) : default;
            return hasA;
        }

        /// <summary>Where the next point would go: the drag candidate or the hover point.</summary>
        public bool TryGetCursor(out SnapResult cursor)
        {
            cursor = _cursor;
            return _isOpen && _hasCursor;
        }

        // ---------- ITool ----------

        public void Open()
        {
            _isOpen = true;
            ResetState();
        }

        public void Close()
        {
            ResetState();          // unfinished measurement is cancelled; finished ones stay in the store
            _isOpen = false;
        }

        public void CancelPending() => ResetState();

        public void Hover(Vector2 screenPosition, bool overUi)
        {
            _hasCursor = !overUi && _snapper.TrySnap(screenPosition, out _cursor);
        }

        public bool TryBeginDrag(in PointerData p)
        {
            if (!_snapper.TrySnap(p.Position, out SnapResult hit))
                return false;      // missed the model → the router gives the press to navigation

            _cursor = hit;
            _hasCursor = true;
            _state = _state == State.AwaitingB ? State.PlacingB : State.PlacingA;
            return true;
        }

        public void Drag(in PointerData p)
        {
            _hasCursor = _snapper.TrySnap(p.Position, out _cursor);
        }

        public void EndDrag(in PointerData p)
        {
            Drag(p);
            if (!_hasCursor)
            {
                CancelDrag();      // released off the model: drop only this point
                return;
            }

            Vector3 local = _modelRoot.InverseTransformPoint(_cursor.Point);

            if (_state == State.PlacingA)
            {
                _localA = local;
                _kindA = _cursor.Kind;
                _state = State.AwaitingB;
            }
            else if (_state == State.PlacingB)
            {
                var measurement = new Measurement(_localA, _kindA, local, _cursor.Kind);
                if (measurement.DistanceMm >= MinLengthMm)
                    _store.Add(measurement);
                _state = State.Idle;
            }
        }

        public void CancelDrag()
        {
            if (_state == State.PlacingA) _state = State.Idle;
            else if (_state == State.PlacingB) _state = State.AwaitingB;
        }

        private void ResetState()
        {
            _state = State.Idle;
            _hasCursor = false;
        }
    }
}