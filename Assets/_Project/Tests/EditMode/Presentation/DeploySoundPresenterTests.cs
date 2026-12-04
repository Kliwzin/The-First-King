using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class DeploySoundPresenterTests
    {
        private TestSounds _sounds;
        private FakeAudioCatalog _catalog;
        private FakeSfxPlayer _sfx;
        private TestDeploy _deploy;
        private FakeDeployFeedback _feedback;
        private UnitSounds _swordsman;
        private UnitSounds _archer;
        private DeploySoundPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
            _catalog = new FakeAudioCatalog(_sounds);
            _sfx = new FakeSfxPlayer();
            _deploy = new TestDeploy();
            _feedback = new FakeDeployFeedback();
            _swordsman = _catalog.WithUnit(_deploy.Swordsman, "espadachim");
            _archer = _catalog.WithUnit(_deploy.Archer, "arqueiro");
            _presenter = new DeploySoundPresenter(_deploy.Deployment, _feedback, _catalog, _catalog, _sfx);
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
            Assert.Throws<ArgumentNullException>(() => new DeploySoundPresenter(null, _feedback, _catalog, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new DeploySoundPresenter(_deploy.Deployment, null, _catalog, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new DeploySoundPresenter(_deploy.Deployment, _feedback, null, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new DeploySoundPresenter(_deploy.Deployment, _feedback, _catalog, null, _sfx));
            Assert.Throws<ArgumentNullException>(() => new DeploySoundPresenter(_deploy.Deployment, _feedback, _catalog, _catalog, null));
        }

        [Test]
        public void Deploy_PlaysTheSelectOfThatTroop()
        {
            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));
            _deploy.Deployment.TryDeploy(_deploy.Archer, new GridPosition(1, 0));

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _swordsman.Select, _archer.Select }));
        }

        [Test]
        public void MoveOrReturnWithoutAGesture_IsSilent()
        {
            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));
            _sfx.Clear();

            _deploy.Deployment.Move(new GridPosition(0, 0), new GridPosition(1, 1));
            _deploy.Deployment.ReturnToReserve(new GridPosition(1, 1));

            Assert.That(_sfx.Played, Is.Empty);
        }

        [Test]
        public void DeployAfterAReturn_PlaysAgain()
        {
            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));
            _deploy.Deployment.ReturnToReserve(new GridPosition(0, 0));
            _sfx.Clear();

            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 1));

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _swordsman.Select }));
        }

        [Test]
        public void Confirm_IsSilent()
        {
            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));
            _sfx.Clear();

            _deploy.Deployment.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));

            Assert.That(_sfx.Played, Is.Empty);
        }

        [Test]
        public void TroopMoved_PlaysTheSelectOfThatTroop()
        {
            _feedback.Move(_deploy.Archer);

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _archer.Select }));
        }

        [Test]
        public void TroopRemoved_PlaysTheClick()
        {
            _feedback.Remove(_deploy.Swordsman);

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.Click }));
        }

        [Test]
        public void ReturnAll_IsSilent()
        {
            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));
            _deploy.Deployment.TryDeploy(_deploy.Archer, new GridPosition(1, 0));
            _sfx.Clear();

            _deploy.Deployment.ReturnAllToReserve();

            Assert.That(_sfx.Played, Is.Empty);
        }

        [Test]
        public void Dispose_GesturesAfterwards_PlayNothing()
        {
            _presenter.Dispose();

            _feedback.Move(_deploy.Archer);
            _feedback.Remove(_deploy.Archer);

            Assert.That(_sfx.Played, Is.Empty);
        }

        [Test]
        public void Dispose_DeployAfterwards_PlaysNothing()
        {
            _presenter.Dispose();

            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            Assert.That(_sfx.Played, Is.Empty);
        }
    }
}
