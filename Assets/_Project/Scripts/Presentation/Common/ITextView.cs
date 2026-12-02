namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// A single line of text on the screen whose content the presenter decides (e.g. the enemy growth countdown).
    /// </summary>
    public interface ITextView
    {
        void SetText(string text);
    }
}
