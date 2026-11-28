using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Viewer.Measure;
using Viewer.Measure.Snapping;

namespace Viewer.UI.Overlay
{
    /// <summary>
    /// Draws finished measurements and the one in progress. Recomputed every frame from
    /// model-local data, so lines follow the model through any rotation, pan or zoom.
    /// </summary>
    public sealed class MeasurementOverlay : MonoBehaviour
    {
        [SerializeField] private MeasurementGraphic _graphicPrefab;
        [SerializeField] private Canvas _canvas;

        private readonly List<MeasurementGraphic> _pool = new List<MeasurementGraphic>();
        private Camera _camera;
        private Transform _modelRoot;
        private MeasurementStore _store;
        private MeasureTool _tool;

        public void Initialize(Camera camera, Transform modelRoot, MeasurementStore store, MeasureTool tool)
        {
            _camera = camera;
            _modelRoot = modelRoot;
            _store = store;
            _tool = tool;
        }

        private void LateUpdate()
        {
            if (_store == null) return;

            float scale = _canvas.scaleFactor;
            int used = 0;

            foreach (Measurement m in _store.Items)
            {
                if (TryToScreen(_modelRoot.TransformPoint(m.LocalA), out Vector2 a) &&
                    TryToScreen(_modelRoot.TransformPoint(m.LocalB), out Vector2 b))
                {
                    Get(used++).ShowSegment(a, b, Format(m.DistanceMm), scale);
                }
            }

            if (_tool.TryGetPendingPoint(out Vector3 worldA) && TryToScreen(worldA, out Vector2 pendingA))
            {
                if (_tool.TryGetCursor(out SnapResult cursor) && TryToScreen(cursor.Point, out Vector2 pendingB))
                {
                    float mm = Vector3.Distance(worldA, cursor.Point) * Measurement.MetresToMm;
                    Get(used++).ShowSegment(pendingA, pendingB, Format(mm), scale);
                }
                else
                {
                    Get(used++).ShowPoint(pendingA);
                }
            }

            for (int i = used; i < _pool.Count; i++)
                _pool[i].Hide();
        }

        private MeasurementGraphic Get(int index)
        {
            if (index == _pool.Count)
                _pool.Add(Instantiate(_graphicPrefab, transform));
            return _pool[index];
        }

        private bool TryToScreen(Vector3 world, out Vector2 screen)
        {
            Vector3 s = _camera.WorldToScreenPoint(world);
            screen = new Vector2(s.x, s.y);
            return s.z > 0f;   // hide anything behind the camera
        }

        private static string Format(float mm) =>
            Mathf.RoundToInt(mm).ToString(CultureInfo.InvariantCulture) + " mm";
    }
}