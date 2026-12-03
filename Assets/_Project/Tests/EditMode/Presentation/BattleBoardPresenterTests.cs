using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;
using UnityEngine;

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
        private TestSprites _sprites;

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
            _sprites = new TestSprites();
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
            _sprites.DestroyAll();
        }

        // The garrison is drawn by the constructor, so art given to its troops needs a new presenter.
        private void RecreatePresenter()
        {
            _presenter.Dispose();
            _presenter = new BattleBoardPresenter(_deployment, _catalog, _view);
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
        public void Constructor_PaintsTheGridOnce()
        {
            Assert.That(_view.ShowGridCallCount, Is.EqualTo(1));
        }

        [TestCase(0, 0)]
        [TestCase(2, 5)]
        [TestCase(5, 3)]
        [TestCase(7, 0)]
        [TestCase(9, 5)]
        public void DeploymentConfirmed_PaintsEveryTileAsField(int x, int y)
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));

            Assert.That(_view.Tiles.Count, Is.EqualTo(60));
            Assert.That(_view.Tiles[new GridPosition(x, y)], Is.EqualTo(BattleTileKind.Field));
        }

        [Test]
        public void DeploymentConfirmed_RedrawsTheGridOnceAndKeepsTheTroops()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));

            Assert.That(_view.ShowGridCallCount, Is.EqualTo(2));
            Assert.That(_view.Units.Count, Is.EqualTo(3));
            Assert.That(_view.Units[0].Position, Is.EqualTo(new GridPosition(2, 1)));
        }

        [Test]
        public void DeploymentChanged_BeforeConfirm_KeepsTheZones()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            Assert.That(_view.ShowGridCallCount, Is.EqualTo(1));
            Assert.That(_view.Tiles[new GridPosition(0, 0)], Is.EqualTo(BattleTileKind.AttackerZone));
            Assert.That(_view.Tiles[new GridPosition(9, 5)], Is.EqualTo(BattleTileKind.DefenderZone));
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
        public void Constructor_TroopsWithoutArt_AreNotFlippedAndHaveNoSprite()
        {
            Assert.That(_view.Units[0].HasSprite, Is.False);
            Assert.That(_view.Units[0].FlipX, Is.False);
        }

        [Test]
        public void DeploymentChanged_PlayerTroopWithArtLookingRight_PassesItsSpriteUnflipped()
        {
            Sprite sprite = _sprites.Create("portugues_soldado");
            _catalog.WithArt(_swordsman, sprite, facesLeft: false);

            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            Assert.That(_view.Units[0], Is.EqualTo(
                new UnitMarker(new GridPosition(2, 1), BattleSide.Attacker, UiText.BattleUnitLabel("Espadachim"), new[] { sprite }, false)));
        }

        [Test]
        public void DeploymentChanged_TroopWithStandingLoop_PassesEveryFrameInOrder()
        {
            Sprite first = _sprites.Create("portugues_soldado");
            Sprite second = _sprites.Create("portugues_soldado_2");
            _catalog.WithFrames(_swordsman, false, first, second);

            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            Assert.That(_view.Units[0].IdleFrames, Is.EqualTo(new[] { first, second }));
            Assert.That(_view.Units[0].Sprite, Is.SameAs(first));
        }

        [Test]
        public void Constructor_GarrisonWithStandingLoop_IsFlippedLikeOneFrame()
        {
            // The flip applies to every frame: the loop of a Moor drawn looking right faces left as a whole.
            _catalog.WithFrames(_infantryman, false, _sprites.Create("a"), _sprites.Create("b"));

            RecreatePresenter();

            Assert.That(_view.Units[0].FlipX, Is.True);
            Assert.That(_view.Units[0].IdleFrames.Count, Is.EqualTo(2));
        }

        [Test]
        public void DeploymentChanged_PlayerTroopDrawnLookingLeft_IsFlippedToFaceRight()
        {
            // The Manganela of the official art looks to the left.
            _catalog.WithArt(_archer, _sprites.Create("portugues_catapulta"), facesLeft: true);

            _deployment.TryDeploy(_archer, new GridPosition(0, 4));

            Assert.That(_view.Units[0].FlipX, Is.True);
        }

        [Test]
        public void Constructor_GarrisonDrawnLookingLeft_IsNotFlipped()
        {
            Sprite sprite = _sprites.Create("mouro_soldado");
            _catalog.WithArt(_infantryman, sprite, facesLeft: true);

            RecreatePresenter();

            Assert.That(_view.Units[0].Sprite, Is.SameAs(sprite));
            Assert.That(_view.Units[0].FlipX, Is.False);
            Assert.That(_view.Units[1].FlipX, Is.False);
        }

        [Test]
        public void Constructor_GarrisonDrawnLookingRight_IsFlippedToFaceLeft()
        {
            _catalog.WithArt(_infantryman, _sprites.Create("portugues_soldado"), facesLeft: false);

            RecreatePresenter();

            Assert.That(_view.Units[0].FlipX, Is.True);
        }

        [Test]
        public void DeploymentChanged_OnlySomeTroopsHaveArt_TheOthersKeepThePlaceholder()
        {
            _catalog.WithArt(_swordsman, _sprites.Create("portugues_soldado"), facesLeft: false);

            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));
            _deployment.TryDeploy(_archer, new GridPosition(0, 4));

            Assert.That(_view.Units[0].HasSprite, Is.True);
            Assert.That(_view.Units[1].HasSprite, Is.False);
            Assert.That(_view.Units[1].Label, Is.EqualTo(UiText.BattleUnitLabel("Arqueiro")));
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
