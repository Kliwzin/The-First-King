using System;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Which frame of a sprite animation is on the screen after some time: a loop (a troop or a building standing
    /// still) or an animation played once (a building collecting). Screen time only, so it uses seconds as
    /// <c>float</c>; the boards count the seconds and ask this class which frame to draw.
    /// </summary>
    public static class FrameTimeline
    {
        // Fractional part of the golden ratio: stepping by it spreads any number of starts evenly over the loop,
        // so neighbours on the board never move in step.
        private const double GoldenRatioFraction = 0.6180339887498949;

        /// <summary>
        /// The frame of a loop after <paramref name="elapsedSeconds"/>: frame 0 first, back to 0 after the last.
        /// </summary>
        /// <param name="elapsedSeconds">Time since the loop started (0 or more).</param>
        /// <param name="frameSeconds">How long each frame stays on the screen (more than 0).</param>
        /// <param name="frameCount">Number of frames (1 or more; 1 = always frame 0).</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when an argument is out of its range.</exception>
        public static int LoopFrame(float elapsedSeconds, float frameSeconds, int frameCount)
        {
            int step = StepsElapsed(elapsedSeconds, frameSeconds, frameCount);
            return step % frameCount;
        }

        /// <summary>
        /// The frame of an animation played once, after <paramref name="elapsedSeconds"/>.
        /// </summary>
        /// <param name="elapsedSeconds">Time since the animation started (0 or more).</param>
        /// <param name="frameSeconds">How long each frame stays on the screen (more than 0).</param>
        /// <param name="frameCount">Number of frames (1 or more).</param>
        /// <param name="frame">The frame to draw; 0 when the animation is over.</param>
        /// <returns><c>false</c> once every frame has had its time: the animation is over.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when an argument is out of its range.</exception>
        public static bool TryGetOnceFrame(float elapsedSeconds, float frameSeconds, int frameCount, out int frame)
        {
            int step = StepsElapsed(elapsedSeconds, frameSeconds, frameCount);
            if (step >= frameCount)
            {
                frame = 0;
                return false;
            }

            frame = step;
            return true;
        }

        /// <summary>
        /// Where in its loop the marker number <paramref name="index"/> starts, in seconds from 0 up to (not including)
        /// one whole loop. Marker 0 starts at 0; the others are spread over the loop, always the same for the same index.
        /// </summary>
        /// <param name="index">The marker's index on its board (0 or more).</param>
        /// <param name="frameSeconds">How long each frame stays on the screen (more than 0).</param>
        /// <param name="frameCount">Number of frames (1 or more).</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when an argument is out of its range.</exception>
        public static float LoopStartSeconds(int index, float frameSeconds, int frameCount)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "The index cannot be negative.");
            }

            CheckFrames(frameSeconds, frameCount);
            double fraction = (index * GoldenRatioFraction) % 1.0;
            float start = (float)(fraction * frameSeconds * frameCount);

            // Rounding to float can land exactly on the loop's length; that is the start of the loop again.
            return start < frameSeconds * frameCount ? start : 0f;
        }

        private static int StepsElapsed(float elapsedSeconds, float frameSeconds, int frameCount)
        {
            if (elapsedSeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(elapsedSeconds), elapsedSeconds, "The time cannot be negative.");
            }

            CheckFrames(frameSeconds, frameCount);
            return (int)Math.Floor(elapsedSeconds / frameSeconds);
        }

        private static void CheckFrames(float frameSeconds, int frameCount)
        {
            if (frameSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(frameSeconds), frameSeconds, "Each frame needs some time on the screen.");
            }

            if (frameCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(frameCount), frameCount, "An animation has at least one frame.");
            }
        }
    }
}
