using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class SoundVoiceLimiterTests
    {
        private TestSounds _sounds;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
        }

        [TearDown]
        public void TearDown()
        {
            _sounds.DestroyAll();
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_LimitBelowOne_Throws(int limit)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SoundVoiceLimiter(limit));
        }

        [Test]
        public void TryAcquire_UpToTheLimit_AllowsThenRefuses()
        {
            var limiter = new SoundVoiceLimiter(2);
            SoundCue hit = _sounds.Cue("hit");

            Assert.That(limiter.TryAcquire(hit), Is.True);
            Assert.That(limiter.TryAcquire(hit), Is.True);
            Assert.That(limiter.TryAcquire(hit), Is.False);
        }

        [Test]
        public void TryAcquire_DifferentSounds_EachHasItsOwnLimit()
        {
            var limiter = new SoundVoiceLimiter(1);
            SoundCue hit = _sounds.Cue("hit");
            SoundCue death = _sounds.Cue("death");

            Assert.That(limiter.TryAcquire(hit), Is.True);
            Assert.That(limiter.TryAcquire(death), Is.True);
            Assert.That(limiter.TryAcquire(hit), Is.False);
        }

        [Test]
        public void StartBatch_AfterTheLimit_AllowsAgain()
        {
            var limiter = new SoundVoiceLimiter(1);
            SoundCue hit = _sounds.Cue("hit");
            limiter.TryAcquire(hit);

            limiter.StartBatch();

            Assert.That(limiter.TryAcquire(hit), Is.True);
        }

        [Test]
        public void TryAcquire_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new SoundVoiceLimiter(2).TryAcquire(null));
        }
    }
}
