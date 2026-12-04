using System.Collections.Generic;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: returns the numbers the test queued, in order (0 when the queue is empty),
    /// and records the ranges it was asked for.
    /// </summary>
    internal sealed class FakeRandomProvider : IRandomProvider
    {
        private readonly Queue<int> _ints = new Queue<int>();
        private readonly Queue<float> _floats = new Queue<float>();

        public List<int> AskedRanges { get; } = new List<int>();

        public FakeRandomProvider WithInts(params int[] values)
        {
            foreach (int value in values)
            {
                _ints.Enqueue(value);
            }

            return this;
        }

        public FakeRandomProvider WithFloats(params float[] values)
        {
            foreach (float value in values)
            {
                _floats.Enqueue(value);
            }

            return this;
        }

        public int Next(int maxExclusive)
        {
            AskedRanges.Add(maxExclusive);
            return _ints.Count > 0 ? _ints.Dequeue() : 0;
        }

        public float NextFloat()
        {
            return _floats.Count > 0 ? _floats.Dequeue() : 0f;
        }
    }
}
