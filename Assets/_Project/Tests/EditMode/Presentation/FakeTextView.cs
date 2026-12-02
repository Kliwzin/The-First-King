using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records the last text shown.
    /// </summary>
    internal sealed class FakeTextView : ITextView
    {
        public string Text { get; private set; }

        public void SetText(string text)
        {
            Text = text;
        }
    }
}
