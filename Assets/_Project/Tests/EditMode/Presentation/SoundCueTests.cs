using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Audio;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class SoundCueTests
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

        [Test]
        public void Constructor_Clips_KeepsThemInOrderWithVolumeAndPitch()
        {
            AudioClip first = _sounds.Clip("a");
            AudioClip second = _sounds.Clip("b");

            var cue = new SoundCue(new[] { first, second }, 0.8f, 0.05f);

            Assert.That(cue.Clips.Count, Is.EqualTo(2));
            Assert.That(cue.Clips[0], Is.SameAs(first));
            Assert.That(cue.Clips[1], Is.SameAs(second));
            Assert.That(cue.Volume, Is.EqualTo(0.8f));
            Assert.That(cue.PitchVariation, Is.EqualTo(0.05f));
            Assert.That(cue.IsEmpty, Is.False);
        }

        [Test]
        public void None_HasNoClip()
        {
            Assert.That(SoundCue.None.IsEmpty, Is.True);
            Assert.That(SoundCue.None.Clips, Is.Empty);
        }

        [Test]
        public void Constructor_CopiesTheList_LaterChangesDoNotLeakIn()
        {
            var clips = new[] { _sounds.Clip("a") };

            var cue = new SoundCue(clips, 1f, 0f);
            clips[0] = _sounds.Clip("b");

            Assert.That(cue.Clips[0].name, Is.EqualTo("a"));
        }

        [Test]
        public void Constructor_NullList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new SoundCue(null, 1f, 0f));
        }

        [Test]
        public void Constructor_NullClip_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new SoundCue(new AudioClip[] { null }, 1f, 0f));
        }

        [TestCase(-0.1f)]
        [TestCase(1.1f)]
        public void Constructor_VolumeOutOfRange_Throws(float volume)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SoundCue(new[] { _sounds.Clip("a") }, volume, 0f));
        }

        [TestCase(-0.01f)]
        [TestCase(0.51f)]
        public void Constructor_PitchVariationOutOfRange_Throws(float pitchVariation)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SoundCue(new[] { _sounds.Clip("a") }, 1f, pitchVariation));
        }
    }
}
