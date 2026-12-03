using System;
using System.Collections.Generic;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The speed the battles play at, chosen with the speed button (GDD §4: 1x/2x). It lives for the whole
    /// campaign, so the speed chosen in one battle is kept in the next.
    /// </summary>
    /// <remarks>
    /// The speeds come from the balance config (doc 00, rule 4): the button cycles through them in order.
    /// The first one is the speed of the first battle.
    /// </remarks>
    public sealed class BattleSpeed
    {
        private readonly int[] _multipliers;
        private int _index;

        /// <param name="multipliers">At least one; each 1 or more (1 = normal, 2 = twice as fast).</param>
        public BattleSpeed(IReadOnlyList<int> multipliers)
        {
            if (multipliers == null)
            {
                throw new ArgumentNullException(nameof(multipliers));
            }

            if (multipliers.Count == 0)
            {
                throw new ArgumentException("At least one battle speed is needed.", nameof(multipliers));
            }

            _multipliers = new int[multipliers.Count];
            for (int i = 0; i < multipliers.Count; i++)
            {
                if (multipliers[i] < BattlePlayback.NormalSpeed)
                {
                    throw new ArgumentException($"Battle speed {i} is {multipliers[i]}; the minimum is {BattlePlayback.NormalSpeed}.", nameof(multipliers));
                }

                _multipliers[i] = multipliers[i];
            }

            Multipliers = Array.AsReadOnly(_multipliers);
        }

        /// <summary>
        /// Every speed, in the order the button goes through them.
        /// </summary>
        public IReadOnlyList<int> Multipliers { get; }

        /// <summary>
        /// The speed chosen now.
        /// </summary>
        public int Multiplier => _multipliers[_index];

        /// <summary>
        /// <c>false</c> when there is a single speed: there is nothing to choose.
        /// </summary>
        public bool CanChange => _multipliers.Length > 1;

        /// <summary>
        /// Goes to the next speed; after the last one, back to the first.
        /// </summary>
        public void Next()
        {
            _index = (_index + 1) % _multipliers.Length;
        }
    }
}
