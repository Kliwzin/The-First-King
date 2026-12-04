using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class GameMusicTests
    {
        private TestSounds _sounds;
        private FakeAudioCatalog _catalog;
        private FakeMusicPlayer _player;
        private GameMusic _music;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
            _catalog = new FakeAudioCatalog(_sounds);
            _player = new FakeMusicPlayer();
            _music = new GameMusic(_player, _catalog);
        }

        [TearDown]
        public void TearDown()
        {
            _sounds.DestroyAll();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new GameMusic(null, _catalog));
            Assert.Throws<ArgumentNullException>(() => new GameMusic(_player, null));
        }

        [Test]
        public void PlayCampaign_PlaysTheCampaignMusic()
        {
            _music.PlayCampaign();

            Assert.That(_player.Playing, Is.SameAs(_catalog.CampaignMusic));
        }

        [Test]
        public void PlayBattle_PlaysTheBattleMusic()
        {
            _music.PlayCampaign();

            _music.PlayBattle();

            Assert.That(_player.Playing, Is.SameAs(_catalog.BattleMusic));
        }

        [Test]
        public void Stop_StopsThePlayer()
        {
            _music.PlayBattle();

            _music.Stop();

            Assert.That(_player.Playing, Is.Null);
            Assert.That(_player.StopCount, Is.EqualTo(1));
        }
    }
}
