using System;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>Hand-written fake: records the label and lets the test click the button.</summary>
    internal sealed class FakeSoundToggleView : ISoundToggleView
    {
        public event Action Clicked;

        public string Label { get; private set; }

        public void SetLabel(string text)
        {
            Label = text;
        }

        public void Click()
        {
            Clicked?.Invoke();
        }
    }
}
