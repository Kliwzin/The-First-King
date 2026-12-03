using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Plays a battle in real time: receives the seconds that passed and runs one tick of the simulation
    /// for each full tick interval (0.5 s at normal speed, 0.25 s at 2x), reporting the events of each tick and,
    /// once, the outcome.
    /// </summary>
    /// <remarks>
    /// Pure C#, so the timing is testable without Unity; <see cref="BattleRunner"/> only feeds it
    /// <c>Time.deltaTime</c>. The speed changes the interval between ticks, never <c>Time.timeScale</c> (doc 02 §5):
    /// the rest of the game (animations, UI) keeps running in real time.
    /// The first tick happens one interval after the start, so the player sees the formation before it moves.
    /// </remarks>
    public sealed class BattlePlayback
    {
        /// <summary>
        /// The speed multiplier of a new playback: one tick per tick interval of the config.
        /// </summary>
        public const int NormalSpeed = 1;

        private readonly BattleSimulation _simulation;
        private readonly float _tickSeconds;
        private float _secondsSinceLastTick;

        /// <param name="simulation">A battle that has not ended.</param>
        /// <param name="tickSeconds">Real seconds per tick at normal speed. Must be greater than zero.</param>
        public BattlePlayback(BattleSimulation simulation, float tickSeconds)
        {
            _simulation = simulation ?? throw new ArgumentNullException(nameof(simulation));

            if (tickSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(tickSeconds), tickSeconds, "A tick must last more than zero seconds.");
            }

            if (simulation.IsOver)
            {
                throw new ArgumentException("The battle has already ended.", nameof(simulation));
            }

            _tickSeconds = tickSeconds;
        }

        /// <summary>
        /// Raised after each tick with what happened in it, in order.
        /// </summary>
        public event Action<IReadOnlyList<BattleEvent>> Ticked;

        /// <summary>
        /// Raised once, right after the tick that ended the battle.
        /// </summary>
        public event Action<BattleOutcome> Finished;

        /// <summary>
        /// The battle being played, so its result can be applied when it ends.
        /// </summary>
        public BattleSimulation Simulation => _simulation;

        public bool IsFinished => _simulation.IsOver;

        /// <summary>
        /// How many times faster than normal the battle plays (1 = normal, 2 = twice as fast).
        /// </summary>
        public int SpeedMultiplier { get; private set; } = NormalSpeed;

        /// <summary>
        /// Real seconds between two ticks at the current speed.
        /// </summary>
        public float TickIntervalSeconds => _tickSeconds / SpeedMultiplier;

        /// <summary>
        /// Changes the speed of the battle. The tick in progress keeps how far it got:
        /// half a tick at 1x is still half a tick at 2x.
        /// </summary>
        /// <param name="multiplier">1 = normal speed, 2 = twice as fast. Must be 1 or more.</param>
        public void SetSpeedMultiplier(int multiplier)
        {
            if (multiplier < NormalSpeed)
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier), multiplier, "The battle speed must be 1 or more.");
            }

            _secondsSinceLastTick = _secondsSinceLastTick * SpeedMultiplier / multiplier;
            SpeedMultiplier = multiplier;
        }

        /// <summary>
        /// Lets time pass. Runs as many ticks as fit in the time accumulated so far (none after the end).
        /// </summary>
        /// <param name="deltaSeconds">Seconds since the last call. Must be zero or greater.</param>
        public void Advance(float deltaSeconds)
        {
            if (deltaSeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds), deltaSeconds, "Time cannot go backwards.");
            }

            if (IsFinished)
            {
                return;
            }

            float interval = TickIntervalSeconds;
            _secondsSinceLastTick += deltaSeconds;
            while (_secondsSinceLastTick >= interval)
            {
                _secondsSinceLastTick -= interval;
                IReadOnlyList<BattleEvent> events = _simulation.Tick();
                Ticked?.Invoke(events);

                if (_simulation.IsOver)
                {
                    Finished?.Invoke(_simulation.Outcome);
                    return;
                }
            }
        }
    }
}
