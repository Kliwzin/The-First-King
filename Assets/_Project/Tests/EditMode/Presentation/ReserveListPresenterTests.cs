using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class ReserveListPresenterTests
    {
        private TestDeploy _deploy;
        private FakeOptionListView _view;
        private ReserveListPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _deploy = new TestDeploy();
            _view = new FakeOptionListView();
            _presenter = new ReserveListPresenter(_deploy.Reserve, _deploy.Deployment, _deploy.PlayerUnits, _view);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullReserve_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ReserveListPresenter(null, _deploy.Deployment, _deploy.PlayerUnits, _view));
        }

        [Test]
        public void Constructor_NullDeployment_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ReserveListPresenter(_deploy.Reserve, null, _deploy.PlayerUnits, _view));
        }

        [Test]
        public void Constructor_NullCatalog_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ReserveListPresenter(_deploy.Reserve, _deploy.Deployment, null, _view));
        }

        [Test]
        public void Constructor_NullView_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ReserveListPresenter(_deploy.Reserve, _deploy.Deployment, _deploy.PlayerUnits, null));
        }

        [Test]
        public void Constructor_CreatesOneEntryPerPlayerTroop()
        {
            Assert.That(_view.OptionCount, Is.EqualTo(3));
        }

        [Test]
        public void Constructor_ShowsNameAndCountOfEachTroop()
        {
            Assert.That(_view.LabelOf(TestDeploy.SwordsmanIndex), Is.EqualTo(UiText.UnitCount("Espadachim", 4)));
            Assert.That(_view.LabelOf(TestDeploy.ArcherIndex), Is.EqualTo(UiText.UnitCount("Arqueiro", 2)));
            Assert.That(_view.LabelOf(TestDeploy.LancerIndex), Is.EqualTo(UiText.UnitCount("Lanceiro", 0)));
        }

        [Test]
        public void Constructor_TroopsInReserve_AreEnabled()
        {
            Assert.That(_view.IsInteractable(TestDeploy.SwordsmanIndex), Is.True);
            Assert.That(_view.IsInteractable(TestDeploy.ArcherIndex), Is.True);
        }

        [Test]
        public void Constructor_NoTroopOfAKind_EntryIsDisabled()
        {
            Assert.That(_view.IsInteractable(TestDeploy.LancerIndex), Is.False);
        }

        [Test]
        public void TroopDeployed_UpdatesItsCount()
        {
            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            Assert.That(_view.LabelOf(TestDeploy.SwordsmanIndex), Is.EqualTo(UiText.UnitCount("Espadachim", 3)));
        }

        [Test]
        public void LastTroopOfAKindDeployed_DisablesItsEntry()
        {
            _deploy.Deployment.TryDeploy(_deploy.Archer, new GridPosition(0, 0));
            _deploy.Deployment.TryDeploy(_deploy.Archer, new GridPosition(0, 1));

            Assert.That(_view.IsInteractable(TestDeploy.ArcherIndex), Is.False);
        }

        [Test]
        public void TroopReturned_EnablesItsEntryAgain()
        {
            _deploy.Deployment.TryDeploy(_deploy.Archer, new GridPosition(0, 0));
            _deploy.Deployment.TryDeploy(_deploy.Archer, new GridPosition(0, 1));

            _deploy.Deployment.ReturnToReserve(new GridPosition(0, 1));

            Assert.That(_view.IsInteractable(TestDeploy.ArcherIndex), Is.True);
            Assert.That(_view.LabelOf(TestDeploy.ArcherIndex), Is.EqualTo(UiText.UnitCount("Arqueiro", 1)));
        }

        [Test]
        public void DeployConfirmed_DisablesEveryEntry()
        {
            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _deploy.Deployment.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));

            Assert.That(_view.IsInteractable(TestDeploy.SwordsmanIndex), Is.False);
            Assert.That(_view.IsInteractable(TestDeploy.ArcherIndex), Is.False);
        }

        [Test]
        public void Dispose_StopsUpdatingEntries()
        {
            int callsBefore = _view.SetOptionCallCount;

            _presenter.Dispose();
            _deploy.Deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            Assert.That(_view.SetOptionCallCount, Is.EqualTo(callsBefore));
        }
    }
}
