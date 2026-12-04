using System;
using NUnit.Framework;
using TheFirstKing.Domain.Game;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class GameOverSoundPresenterTests
    {
        private TestSounds _sounds;
        private FakeAudioCatalog _catalog;
        private FakeMusicPlayer _musicPlayer;
        private GameMusic _music;
        private FakeSfxPlayer _sfx;
        private GameSession _session;
        private GameOverSoundPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
            _catalog = new FakeAudioCatalog(_sounds);
            _musicPlayer = new FakeMusicPlayer();
            _music = new GameMusic(_musicPlayer, _catalog);
            _music.PlayCampaign();
            _sfx = new FakeSfxPlayer();
            _session = new GameSession();
            _presenter = new GameOverSoundPresenter(_session, _music, _catalog, _sfx);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
            _sounds.DestroyAll();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new GameOverSoundPresenter(null, _music, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new GameOverSoundPresenter(_session, null, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new GameOverSoundPresenter(_session, _music, null, _sfx));
            Assert.Throws<ArgumentNullException>(() => new GameOverSoundPresenter(_session, _music, _catalog, null));
        }

        [Test]
        public void Ended_Defeat_StopsTheMusicAndPlaysDefeat()
        {
            _session.End(GameOutcome.Defeat);

            Assert.That(_musicPlayer.Playing, Is.Null);
            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.Defeat }));
        }

        [Test]
        public void Ended_Victory_LeavesItToTheLastBattle()
        {
            _session.End(GameOutcome.Victory);

            Assert.That(_musicPlayer.Playing, Is.SameAs(_catalog.CampaignMusic));
            Assert.That(_sfx.Played, Is.Empty);
        }

        [Test]
        public void Dispose_DefeatAfterwards_PlaysNothing()
        {
            _presenter.Dispose();

            _session.End(GameOutcome.Defeat);

            Assert.That(_sfx.Played, Is.Empty);
        }
    }
}
