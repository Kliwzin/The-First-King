namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The simple victory or defeat text shown when the battle ends (the full result screen comes in Combat II).
    /// </summary>
    public interface IBattleResultView
    {
        void ShowResult(string text);
    }
}
