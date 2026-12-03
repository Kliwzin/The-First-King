using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class FrameTimelineTests
    {
        [TestCase(0f, 0)]
        [TestCase(0.25f, 0)]
        [TestCase(0.5f, 1)]
        [TestCase(0.75f, 1)]
        [TestCase(1f, 0)]
        [TestCase(1.5f, 1)]
        public void LoopFrame_TwoFramesOfHalfASecond_AlternatesEveryHalfSecond(float elapsed, int expected)
        {
            Assert.That(FrameTimeline.LoopFrame(elapsed, 0.5f, 2), Is.EqualTo(expected));
        }

        [Test]
        public void LoopFrame_OneFrame_AlwaysShowsIt()
        {
            Assert.That(FrameTimeline.LoopFrame(12.75f, 0.5f, 1), Is.EqualTo(0));
        }

        [TestCase(0f, 0)]
        [TestCase(0.25f, 1)]
        [TestCase(0.5f, 2)]
        [TestCase(0.75f, 0)]
        public void LoopFrame_ThreeFrames_GoesBackToTheFirstAfterTheLast(float elapsed, int expected)
        {
            Assert.That(FrameTimeline.LoopFrame(elapsed, 0.25f, 3), Is.EqualTo(expected));
        }

        [TestCase(0f, 0)]
        [TestCase(0.25f, 1)]
        [TestCase(0.5f, 2)]
        public void TryGetOnceFrame_DuringTheAnimation_GivesEachFrameInOrder(float elapsed, int expected)
        {
            bool playing = FrameTimeline.TryGetOnceFrame(elapsed, 0.25f, 3, out int frame);

            Assert.That(playing, Is.True);
            Assert.That(frame, Is.EqualTo(expected));
        }

        [TestCase(0.75f)]
        [TestCase(10f)]
        public void TryGetOnceFrame_AfterTheLastFrame_IsOverAndGivesFrameZero(float elapsed)
        {
            bool playing = FrameTimeline.TryGetOnceFrame(elapsed, 0.25f, 3, out int frame);

            Assert.That(playing, Is.False);
            Assert.That(frame, Is.EqualTo(0));
        }

        [Test]
        public void LoopStartSeconds_FirstMarker_StartsAtZero()
        {
            Assert.That(FrameTimeline.LoopStartSeconds(0, 0.5f, 2), Is.EqualTo(0f));
        }

        [Test]
        public void LoopStartSeconds_ManyMarkers_StayInsideOneLoop()
        {
            for (int index = 0; index < 40; index++)
            {
                float start = FrameTimeline.LoopStartSeconds(index, 0.5f, 2);

                Assert.That(start >= 0f && start < 1f, Is.True, $"marker {index} starts at {start}");
            }
        }

        [Test]
        public void LoopStartSeconds_NeighbourMarkers_StartAtDifferentPoints()
        {
            float first = FrameTimeline.LoopStartSeconds(1, 0.5f, 2);
            float second = FrameTimeline.LoopStartSeconds(2, 0.5f, 2);

            Assert.That(first, Is.Not.EqualTo(second));
        }

        [Test]
        public void LoopStartSeconds_SameIndex_IsAlwaysTheSame()
        {
            Assert.That(FrameTimeline.LoopStartSeconds(7, 0.5f, 2), Is.EqualTo(FrameTimeline.LoopStartSeconds(7, 0.5f, 2)));
        }

        [Test]
        public void LoopFrame_NegativeTime_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => FrameTimeline.LoopFrame(-0.1f, 0.5f, 2));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void LoopFrame_FrameWithoutTime_ThrowsArgumentOutOfRange(float frameSeconds)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => FrameTimeline.LoopFrame(1f, frameSeconds, 2));
        }

        [Test]
        public void TryGetOnceFrame_NoFrames_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => FrameTimeline.TryGetOnceFrame(0f, 0.25f, 0, out _));
        }

        [Test]
        public void LoopStartSeconds_NegativeIndex_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => FrameTimeline.LoopStartSeconds(-1, 0.5f, 2));
        }
    }
}
