using TMPro;
using UnityEngine;

namespace Viewer.UI.Overlay
{
    /// <summary>One dimension on screen: a line between two endpoints and a label at the midpoint.</summary>
    public sealed class MeasurementGraphic : MonoBehaviour
    {
        [SerializeField] private RectTransform _line;
        [SerializeField] private RectTransform _endA;
        [SerializeField] private RectTransform _endB;
        [SerializeField] private RectTransform _label;
        [SerializeField] private TMP_Text _labelText;
        [SerializeField] private float _lineThickness = 5f;

        public void ShowPoint(Vector2 a)
        {
            gameObject.SetActive(true);
            Place(_endA, a);
            _endB.gameObject.SetActive(false);
            _line.gameObject.SetActive(false);
            _label.gameObject.SetActive(false);
        }

        /// <param name="canvasScale">Canvas.scaleFactor: positions are screen pixels, sizes are canvas units.</param>
        public void ShowSegment(Vector2 a, Vector2 b, string text, float canvasScale)
        {
            gameObject.SetActive(true);
            Place(_endA, a);
            Place(_endB, b);

            Vector2 delta = b - a;
            Vector2 middle = (a + b) * 0.5f;

            _line.gameObject.SetActive(true);
            _line.position = middle;
            _line.sizeDelta = new Vector2(delta.magnitude / canvasScale, _lineThickness);
            _line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);

            _label.gameObject.SetActive(true);
            _label.position = middle;
            _labelText.text = text;
        }

        public void Hide() => gameObject.SetActive(false);

        private static void Place(RectTransform target, Vector2 screenPoint)
        {
            target.gameObject.SetActive(true);
            target.position = screenPoint;
        }
    }
}