using System;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// <see cref="IRandomProvider"/> on top of <see cref="System.Random"/>, with the seed given by the Composition Root.
    /// </summary>
    public sealed class SystemRandomProvider : IRandomProvider
    {
        private readonly Random _random;

        public SystemRandomProvider(int seed)
        {
            _random = new Random(seed);
        }

        public int Next(int maxExclusive)
        {
            if (maxExclusive < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive, "Must be at least 1.");
            }

            return _random.Next(maxExclusive);
        }

        public float NextFloat()
        {
            return (float)_random.NextDouble();
        }
    }
}
