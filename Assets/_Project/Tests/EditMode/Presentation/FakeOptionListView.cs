using System;
using System.Collections.Generic;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records what the presenter shows and lets the test click an option.
    /// </summary>
    internal sealed class FakeOptionListView : IOptionListView
    {
        private readonly List<string> _labels = new List<string>();
        private readonly List<bool> _interactable = new List<bool>();

        public event Action<int> OptionClicked;

        public int OptionCount => _labels.Count;

        public int SetOptionCallCount { get; private set; }

        public int SetOptionCountCallCount { get; private set; }

        public void SetOptionCount(int count)
        {
            // Like the real list: the options already there are kept; missing ones are added and extra ones removed at the end.
            SetOptionCountCallCount++;
            while (_labels.Count > count)
            {
                _labels.RemoveAt(_labels.Count - 1);
                _interactable.RemoveAt(_interactable.Count - 1);
            }

            while (_labels.Count < count)
            {
                _labels.Add(null);
                _interactable.Add(false);
            }
        }

        public void SetOption(int index, string label, bool interactable)
        {
            _labels[index] = label;
            _interactable[index] = interactable;
            SetOptionCallCount++;
        }

        public string LabelOf(int index)
        {
            return _labels[index];
        }

        public bool IsInteractable(int index)
        {
            return _interactable[index];
        }

        public void Click(int index)
        {
            OptionClicked?.Invoke(index);
        }
    }
}
