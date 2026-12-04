namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Source of random numbers, injected so the rules that use it can be tested with fixed values (doc 02 §5).
    /// Only the screen uses randomness (which sound variation plays); the game rules never do.
    /// </summary>
    public interface IRandomProvider
    {
        /// <summary>A whole number from 0 to <paramref name="maxExclusive"/> − 1.</summary>
        int Next(int maxExclusive);

        /// <summary>A number from 0 (included) to 1 (excluded).</summary>
        float NextFloat();
    }
}
