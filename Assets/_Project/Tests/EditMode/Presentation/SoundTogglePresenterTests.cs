using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Audio;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class SoundTogglePresenterTests
    {
        private FakeSoundOutput _output;
        private FakeSoundToggleView _view;
        private SoundTogglePresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _output = new FakeSoundOutput();
            _view = new FakeSoundToggleView();
            _presenter = new SoundTogglePresenter(_output, _view);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new SoundTogglePresenter(null, _view));
            Assert.Throws<ArgumentNullException>(() => new SoundTogglePresenter(_output, null));
        }

        [Test]
        public void Constructor_SoundOn_SaysItIsOn()
        {
            Assert.That(_view.Label, Is.EqualTo(UiText.SoundToggle(true)));
        }

        [Test]
        public void Constructor_AlreadyMuted_SaysItIsOff()
        {
            _presenter.Dispose();
            var muted = new FakeSoundOutput(isMuted: true);

            _presenter = new SoundTogglePresenter(muted, _view);

            Assert.That(_view.Label, Is.EqualTo(UiText.SoundToggle(false)));
        }

        [Test]
        public void Click_SoundOn_MutesAndSaysOff()
        {
            _view.Click();

            Assert.That(_output.IsMuted, Is.True);
            Assert.That(_view.Label, Is.EqualTo(UiText.SoundToggle(false)));
        }

        [Test]
        public void Click_Twice_SoundBackOn()
        {
            _view.Click();
            _view.Click();

            Assert.That(_output.IsMuted, Is.False);
            Assert.That(_view.Label, Is.EqualTo(UiText.SoundToggle(true)));
        }

        [Test]
        public void Dispose_ClickAfterwards_ChangesNothing()
        {
            _presenter.Dispose();

            _view.Click();

            Assert.That(_output.IsMuted, Is.False);
        }

        [Test]
        public void UiText_SoundToggle_OnAndOffAreDifferent()
        {
            Assert.That(UiText.SoundToggle(true), Is.EqualTo("Som: ligado"));
            Assert.That(UiText.SoundToggle(false), Is.EqualTo("Som: desligado"));
        }
    }
}
