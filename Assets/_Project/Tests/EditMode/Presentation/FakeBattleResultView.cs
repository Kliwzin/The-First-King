using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: keeps the last result text.
    /// </summary>
    internal sealed class FakeBattleResultView : IBattleResultView
    {
        public string Text { get; private set; }

        public void ShowResult(string text)
        {
            Text = text;
        }
    }
}
