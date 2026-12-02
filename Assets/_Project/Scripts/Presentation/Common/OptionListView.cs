using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Passive view: creates one button per option as children of this object
    /// (give the object a Layout Group to arrange them) and reports clicks by index.
    /// When <c>Draggable</c> is on, it also reports options dragged out of the list.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OptionListView : MonoBehaviour, IOptionListView, IOptionDragSource
    {
        [Tooltip("Button prefab with a TextMeshPro label as a child. One copy is created per option.")]
        [SerializeField] private Button _optionPrefab;

        [Tooltip("On: the options can be dragged (reserve of the battle). Off: click only (build menu, barracks), " +
                 "so a small mouse movement never cancels a click.")]
        [SerializeField] private bool _draggable;

        private readonly List<Button> _buttons = new List<Button>();
        private readonly List<TMP_Text> _labels = new List<TMP_Text>();

        public event Action<int> OptionClicked;

        public event Action<int> OptionDragStarted;

        public event Action<Vector2> OptionDragged;

        public event Action<Vector2> OptionDragEnded;

        public void SetOptionCount(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "The number of options cannot be negative.");
            }

            if (_optionPrefab == null)
            {
                throw new InvalidOperationException($"{name}: field '{nameof(_optionPrefab)}' is not assigned in the Inspector.");
            }

            // Fewer options: the last buttons go. Their listeners were added here, so they go with them.
            while (_buttons.Count > count)
            {
                int last = _buttons.Count - 1;
                _buttons[last].onClick.RemoveAllListeners();
                Destroy(_buttons[last].gameObject);
                _buttons.RemoveAt(last);
                _labels.RemoveAt(last);
            }

            // More options: new buttons at the end; the ones already there keep their index.
            for (int i = _buttons.Count; i < count; i++)
            {
                Button button = Instantiate(_optionPrefab, transform);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
                if (label == null)
                {
                    throw new InvalidOperationException($"{name}: the option prefab needs a TextMeshPro label as a child.");
                }

                // Each button reports its own index; the presenter maps it back to the option.
                int index = i;
                button.onClick.AddListener(() => OptionClicked?.Invoke(index));
                if (_draggable)
                {
                    AddDragRelay(button, index);
                }

                _buttons.Add(button);
                _labels.Add(label);
            }
        }

        public void SetOption(int index, string label, bool interactable)
        {
            _labels[index].text = label;
            _buttons[index].interactable = interactable;
        }

        private void AddDragRelay(Button button, int index)
        {
            DragRelay relay = button.gameObject.AddComponent<DragRelay>();

            // The relays live and die with the buttons created here, so these subscriptions never outlive them.
            relay.DragStarted += () => OptionDragStarted?.Invoke(index);
            relay.Dragged += position => OptionDragged?.Invoke(position);
            relay.DragEnded += position => OptionDragEnded?.Invoke(position);
        }

        private void OnDestroy()
        {
            // These buttons were created here, so all their listeners are ours.
            foreach (Button button in _buttons)
            {
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                }
            }
        }
    }
}
