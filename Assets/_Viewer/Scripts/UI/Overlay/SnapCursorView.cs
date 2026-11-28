using UnityEngine;
using UnityEngine.UI;
using Viewer.Measure;
using Viewer.Measure.Snapping;

namespace Viewer.UI.Overlay
{
    /// <summary>Shows what the next point would snap to: surface, edge or corner.</summary>
    public sealed class SnapCursorView : MonoBehaviour
    {
        [SerializeField] private Image _glyph;
        [SerializeField] private Sprite _surface;
        [SerializeField] private Sprite _edge;
        [SerializeField] private Sprite _corner;

        private Camera _camera;
        private MeasureTool _tool;

        public void Initialize(Camera camera, MeasureTool tool)
        {
            _camera = camera;
            _tool = tool;
            _glyph.enabled = false;
        }

        private void LateUpdate()
        {
            if (_tool == null) return;

            bool visible = _tool.TryGetCursor(out SnapResult cursor);
            Vector3 screen = visible ? _camera.WorldToScreenPoint(cursor.Point) : default;
            visible &= screen.z > 0f;

            _glyph.enabled = visible;
            if (!visible) return;

            _glyph.sprite = cursor.Kind switch
            {
                SnapKind.Corner => _corner,
                SnapKind.Edge => _edge,
                _ => _surface
            };
            _glyph.rectTransform.position = new Vector3(screen.x, screen.y, 0f);
        }
    }
}