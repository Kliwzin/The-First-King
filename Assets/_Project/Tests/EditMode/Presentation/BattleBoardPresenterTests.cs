using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BattleBoardPresenterTests
    {
        private Reserve _reserve;
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _archer;
        private FakeUnitDefinition _infantryman;
        private FakeUnitCatalog _catalog;
        private BattleDeployment _deployment;
        private FakeBattleBoardView _view;
        private BattleBoardPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _swordsman = TestBattle.Swordsman();
            _archer = TestBattle.Archer();
            _infantryman = TestBattle.Infantryman();

            _reserve = new Reserve();
            _reserve.Add(_swordsman, 4);
            _reserve.Add(_archer, 2);

            _catalog = new FakeUnitCatalog()
                .Add(_swordsman, "Espadachim")
                .Add(_archer, "Arqueiro")
                .Add(_infantryman, "Infante");

            var garrison = new[]
            {
                new UnitPlacement(_infantryman, new GridPosition(7, 2)),
                new UnitPlacement(_infantryman, new GridPosition(7, 3))
            };
            _deployment = new BattleDeployment(new FakeBattleSettings(), _reserve, garrison);

            _view = new FakeBattleBoardView();
            _presenter = new BattleBoardPresenter(_deployment, _catalog, _view);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullDeployment_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleBoardPresenter(null, _catalog, _view));
        }

        [Test]
        public void Constructor_NullCatalog_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleBoardPresenter(_deployment, null, _view));
        }

        [Test]
        public void Constructor_NullView_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleBoardPresenter(_deployment, _catalog, null));
        }

        [Test]
        public void Constructor_ShowsGridOfTheDeployment()
        {
            Assert.That(_view.GridWidth, Is.EqualTo(10));
            Assert.That(_view.GridHeight, Is.EqualTo(6));
            Assert.That(_view.Tiles.Count, Is.EqualTo(60));
        }

        [TestCase(0, 0, BattleTileKind.AttackerZone)]
        [TestCase(2, 5, BattleTileKind.AttackerZone)]
        [TestCase(3, 0, BattleTileKind.Field)]
        [TestCase(6, 5, BattleTileKind.Field)]
        [TestCase(7, 0, BattleTileKind.DefenderZone)]
        [TestCase(9, 5, BattleTileKind.DefenderZone)]
        public void Constructor_PaintsEachTileByZone(int x, int y, BattleTileKind expected)
        {
            Assert.That(_view.Tiles[new GridPosition(x, y)], Is.EqualTo(expected));
        }

        [Test]
        public void Constructor_ShowsGarrisonWithShortNames()
        {
            Assert.That(_view.Units, Is.EqualTo(new[]
            {
                new UnitMarker(new GridPosition(7, 2), BattleSide.Defender, UiText.BattleUnitLabel("Infante")),
                new UnitMarker(new GridPosition(7, 3), BattleSide.Defender, UiText.BattleUnitLabel("Infante"))
            }));
        }

        [Test]
        public void DeploymentChanged_TroopDeployed_ShowsPlayerTroopsFirstThenGarrison()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 4));
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            Assert.That(_view.Units, Is.EqualTo(new[]
            {
                new UnitMarker(new GridPosition(0, 4), BattleSide.Attacker, UiText.BattleUnitLabel("Arqueiro")),
                new UnitMarker(new GridPosition(2, 1), BattleSide.Attacker, UiText.BattleUnitLabel("Espadachim")),
                new UnitMarker(new GridPosition(7, 2), BattleSide.Defender, UiText.BattleUnitLabel("Infante")),
                new UnitMarker(new GridPosition(7, 3), BattleSide.Defender, UiText.BattleUnitLabel("Infante"))
            }));
        }

        [Test]
        public void DeploymentChanged_TroopMoved_ShowsNewTile()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.Move(new GridPosition(2, 1), new GridPosition(1, 5));

            Assert.That(_view.Units[0].Position, Is.EqualTo(new GridPosition(1, 5)));
        }

        [Test]
        public void DeploymentChanged_TroopReturned_HidesIt()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.ReturnToReserve(new GridPosition(2, 1));

            Assert.That(_view.Units.Count, Is.EqualTo(2));
            Assert.That(_view.Units[0].Side, Is.EqualTo(BattleSide.Defender));
        }

        [Test]
        public void Dispose_StopsRedrawingTroops()
        {
            int callsBefore = _view.ShowUnitsCallCount;

            _presenter.Dispose();
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            Assert.That(_view.ShowUnitsCallCount, Is.EqualTo(callsBefore));
        }
    }
}
