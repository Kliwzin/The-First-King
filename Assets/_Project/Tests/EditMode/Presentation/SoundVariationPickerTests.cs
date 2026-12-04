using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class SoundVariationPickerTests
    {
        private TestSounds _sounds;
        private FakeRandomProvider _random;
        private SoundVariationPicker _picker;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
            _random = new FakeRandomProvider();
            _picker = new SoundVariationPicker(_random);
        }

        [TearDown]
        public void TearDown()
        {
            _sounds.DestroyAll();
        }

        [Test]
        public void Constructor_NullRandom_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new SoundVariationPicker(null));
        }

        [Test]
        public void PickClip_OneClip_AlwaysTheFirstWithoutDrawing()
        {
            SoundCue cue = _sounds.Cue("hit");

            Assert.That(_picker.PickClip(cue), Is.EqualTo(0));
            Assert.That(_picker.PickClip(cue), Is.EqualTo(0));
            Assert.That(_random.AskedRanges, Is.Empty);
        }

        [Test]
        public void PickClip_FirstTime_DrawsAmongAllClips()
        {
            SoundCue cue = _sounds.Cue("arrow", 3);
            _random.WithInts(2);

            Assert.That(_picker.PickClip(cue), Is.EqualTo(2));
            Assert.That(_random.AskedRanges, Is.EqualTo(new[] { 3 }));
        }

        [TestCase(0, 0, 1)]
        [TestCase(0, 1, 2)]
        [TestCase(1, 0, 0)]
        [TestCase(1, 1, 2)]
        [TestCase(2, 0, 0)]
        [TestCase(2, 1, 1)]
        public void PickClip_AgainWithThreeClips_NeverRepeatsTheLastOne(int first, int draw, int expected)
        {
            SoundCue cue = _sounds.Cue("arrow", 3);
            _random.WithInts(first, draw);
            _picker.PickClip(cue);

            Assert.That(_picker.PickClip(cue), Is.EqualTo(expected));
            Assert.That(_random.AskedRanges, Is.EqualTo(new[] { 3, 2 }));
        }

        [Test]
        public void PickClip_TwoClips_Alternates()
        {
            SoundCue cue = _sounds.Cue("flecha", 2);
            _random.WithInts(1, 0, 0);

            Assert.That(_picker.PickClip(cue), Is.EqualTo(1));
            Assert.That(_picker.PickClip(cue), Is.EqualTo(0));
            Assert.That(_picker.PickClip(cue), Is.EqualTo(1));
        }

        [Test]
        public void PickClip_TwoSounds_RememberTheirLastClipApart()
        {
            SoundCue arrow = _sounds.Cue("arrow", 2);
            SoundCue sword = _sounds.Cue("sword", 2);
            _random.WithInts(1, 1, 0);

            _picker.PickClip(arrow);
            _picker.PickClip(sword);

            // The arrow's last clip is 1, whatever the sword did: the only other clip is 0.
            Assert.That(_picker.PickClip(arrow), Is.EqualTo(0));
        }

        [Test]
        public void PickClip_EmptySound_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => _picker.PickClip(SoundCue.None));
        }

        [Test]
        public void PickClip_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _picker.PickClip(null));
        }

        [Test]
        public void PickPitch_NoVariation_IsOneWithoutDrawing()
        {
            _random.WithFloats(0.9f);

            Assert.That(_picker.PickPitch(_sounds.Cue("hit")), Is.EqualTo(1f));
        }

        [TestCase(0f, 0.9f)]
        [TestCase(0.5f, 1f)]
        [TestCase(0.75f, 1.05f)]
        public void PickPitch_TenPercentVariation_MapsTheDrawToOnePlusOrMinusTenPercent(float draw, float expected)
        {
            SoundCue cue = _sounds.Cue("sword", 1, 1f, 0.1f);
            _random.WithFloats(draw);

            Assert.That(Math.Abs(_picker.PickPitch(cue) - expected), Is.LessThan(0.0001f));
        }

        [Test]
        public void PickPitch_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _picker.PickPitch(null));
        }
    }
}
