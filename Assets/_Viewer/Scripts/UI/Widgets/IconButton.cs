using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Viewer.UI.Widgets
{
    /// <summary>
    /// Icon (+ optional label) button styled from UiTheme. One white sprite serves every state:
    /// the icon is tinted, and the selected state shows the rounded background.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class IconButton : MonoBehaviour
    {
        [SerializeField] private UiTheme _theme;
        [SerializeField] private Image _background;          // ui_rounded, Sliced; also the raycast target
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _label;            // optional
        [SerializeField] private bool _interactable = true;  // untick for controls the brief doesn't name
        [SerializeField] private bool _selected;

        public event Action Clicked;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.transition = Selectable.Transition.None;   // visuals come from Refresh, not the Button
            _button.onClick.AddListener(HandleClick);
            Refresh();
        }

        private void OnDestroy()
        {
            if (_button != null) _button.onClick.RemoveListener(HandleClick);
        }

        private void OnValidate() => Refresh();   // live preview in the editor

        public void SetSelected(bool selected)
        {
            _selected = selected;
            Refresh();
        }

        public void SetInteractable(bool interactable)
        {
            _interactable = interactable;
            Refresh();
        }

        private void HandleClick()
        {
            if (_interactable) Clicked?.Invoke();
        }

        private void Refresh()
        {
            if (_theme == null) return;

            Button button = _button != null ? _button : GetComponent<Button>();
            if (button != null) button.interactable = _interactable;

            // Selected-but-disabled (header centre group) keeps the selected look from the designs.
            Color foreground = _interactable || _selected ? _theme.Foreground : _theme.Disabled;
            if (_icon != null) _icon.color = foreground;
            if (_label != null) _label.color = foreground;
            if (_background != null) _background.color = _selected ? _theme.SelectedBackground : Color.clear;
        }
    }
}