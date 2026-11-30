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
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OptionListView : MonoBehaviour, IOptionListView
    {
        [Tooltip("Button prefab with a TextMeshPro label as a child. One copy is created per option.")]
        [SerializeField] private Button _optionPrefab;

        private readonly List<Button> _buttons = new List<Button>();
        private readonly List<TMP_Text> _labels = new List<TMP_Text>();

        public event Action<int> OptionClicked;

        public void SetOptionCount(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "The number of options cannot be negative.");
            }

            if (_buttons.Count > 0)
            {
                throw new InvalidOperationException($"{name}: the options were already created.");
            }

            if (_optionPrefab == null)
            {
                throw new InvalidOperationException($"{name}: field '{nameof(_optionPrefab)}' is not assigned in the Inspector.");
            }

            for (int i = 0; i < count; i++)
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
                _buttons.Add(button);
                _labels.Add(label);
            }
        }

        public void SetOption(int index, string label, bool interactable)
        {
            _labels[index].text = label;
            _buttons[index].interactable = interactable;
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
