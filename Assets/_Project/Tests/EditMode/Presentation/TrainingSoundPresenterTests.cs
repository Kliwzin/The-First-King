using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Presentation.Audio;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class TrainingSoundPresenterTests
    {
        private TestSounds _sounds;
        private FakeAudioCatalog _catalog;
        private FakeSfxPlayer _sfx;
        private TrainingQueue _queue;
        private FakeUnitDefinition _archer;
        private UnitSounds _archerSounds;
        private TrainingSoundPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
            _catalog = new FakeAudioCatalog(_sounds);
            _sfx = new FakeSfxPlayer();
            _queue = new TrainingQueue();
            _archer = TestBattle.Archer();
            _archerSounds = _catalog.WithUnit(_archer, "arqueiro");
            _presenter = new TrainingSoundPresenter(_queue, _catalog, _sfx);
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
            Assert.Throws<ArgumentNullException>(() => new TrainingSoundPresenter(null, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new TrainingSoundPresenter(_queue, null, _sfx));
            Assert.Throws<ArgumentNullException>(() => new TrainingSoundPresenter(_queue, _catalog, null));
        }

        [Test]
        public void Enqueue_PlaysTheSelectOfTheTrainedTroop()
        {
            _queue.Enqueue(_archer);

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _archerSounds.Select }));
        }

        [Test]
        public void Enqueue_TroopWithoutItsOwnSound_PlaysTheDefaultSelect()
        {
            _queue.Enqueue(new FakeUnitDefinition());

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.DefaultSelect }));
        }

        [Test]
        public void Dequeue_WhenTheDayPasses_IsSilent()
        {
            _queue.Enqueue(_archer);
            _queue.Enqueue(_archer);
            _sfx.Clear();

            _queue.DequeueUpTo(1);

            Assert.That(_sfx.Played, Is.Empty);
        }

        [Test]
        public void Enqueue_AfterADequeue_PlaysAgain()
        {
            _queue.Enqueue(_archer);
            _queue.DequeueUpTo(1);
            _sfx.Clear();

            _queue.Enqueue(_archer);

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _archerSounds.Select }));
        }

        [Test]
        public void Dispose_EnqueueAfterwards_PlaysNothing()
        {
            _presenter.Dispose();

            _queue.Enqueue(_archer);

            Assert.That(_sfx.Played, Is.Empty);
        }
    }
}
