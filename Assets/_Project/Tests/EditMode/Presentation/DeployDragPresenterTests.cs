using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Combat;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class DeployDragPresenterTests
    {
        private static readonly Vector2 OutsideGrid = new Vector2(-3f, -3f);

        private TestDeploy _deploy;
        private BattleDeployment _deployment;
        private FakeOptionDragSource _reserveList;
        private FakeBattleBoardPointer _board;
        private DeployDragPresenter _presenter;
        private List<IUnitDefinition> _removed;
        private List<IUnitDefinition> _moved;

        [SetUp]
        public void SetUp()
        {
            _deploy = new TestDeploy();
            _deployment = _deploy.Deployment;
            _reserveList = new FakeOptionDragSource();
            _board = new FakeBattleBoardPointer(_deployment.Width, _deployment.Height);
            _presenter = new DeployDragPresenter(_deployment, _deploy.Reserve, _deploy.PlayerUnits, _reserveList, _board);
            _removed = new List<IUnitDefinition>();
            _moved = new List<IUnitDefinition>();
            _presenter.TroopRemoved += _removed.Add;
            _presenter.TroopMoved += _moved.Add;
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullDeployment_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new DeployDragPresenter(null, _deploy.Reserve, _deploy.PlayerUnits, _reserveList, _board));
        }

        [Test]
        public void Constructor_NullReserve_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new DeployDragPresenter(_deployment, null, _deploy.PlayerUnits, _reserveList, _board));
        }

        [Test]
        public void Constructor_NullCatalog_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new DeployDragPresenter(_deployment, _deploy.Reserve, null, _reserveList, _board));
        }

        [Test]
        public void Constructor_NullReserveList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new DeployDragPresenter(_deployment, _deploy.Reserve, _deploy.PlayerUnits, null, _board));
        }

        [Test]
        public void Constructor_NullBoard_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new DeployDragPresenter(_deployment, _deploy.Reserve, _deploy.PlayerUnits, _reserveList, null));
        }

        [Test]
        public void ReserveDrop_FreeTileOfPlayerZone_DeploysThatTroop()
        {
            DragFromReserve(TestDeploy.ArcherIndex, FakeBattleBoardPointer.ScreenOf(1, 4));

            Assert.That(_deployment.Attackers, Is.EqualTo(new[] { new UnitPlacement(_deploy.Archer, new GridPosition(1, 4)) }));
            Assert.That(_deploy.Reserve.GetCount(_deploy.Archer), Is.EqualTo(1));
        }

        [TestCase(3, 0)]
        [TestCase(8, 1)]
        public void ReserveDrop_OutsidePlayerZone_DoesNothing(int x, int y)
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(x, y));

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_deploy.Reserve.GetCount(_deploy.Swordsman), Is.EqualTo(4));
        }

        [Test]
        public void ReserveDrop_TakenTile_DoesNothing()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            DragFromReserve(TestDeploy.ArcherIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            Assert.That(_deployment.Attackers.Count, Is.EqualTo(1));
            Assert.That(_deploy.Reserve.GetCount(_deploy.Archer), Is.EqualTo(2));
        }

        [Test]
        public void ReserveDrop_OutsideGrid_DoesNothing()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, OutsideGrid);

            Assert.That(_deployment.Attackers, Is.Empty);
        }

        [Test]
        public void ReserveDrag_KindWithNoTroopLeft_IsIgnored()
        {
            DragFromReserve(TestDeploy.LancerIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_board.IsDropTargetVisible, Is.False);
        }

        [Test]
        public void ReserveDrag_OverFreeTileOfPlayerZone_ShowsValidTarget()
        {
            _reserveList.StartDrag(TestDeploy.SwordsmanIndex);

            _reserveList.DragTo(FakeBattleBoardPointer.ScreenOf(2, 3));

            Assert.That(_board.IsDropTargetVisible, Is.True);
            Assert.That(_board.DropTargetCell, Is.EqualTo(new GridPosition(2, 3)));
            Assert.That(_board.IsDropTargetValid, Is.True);
        }

        [Test]
        public void ReserveDrag_OverTileOutsidePlayerZone_ShowsInvalidTarget()
        {
            _reserveList.StartDrag(TestDeploy.SwordsmanIndex);

            _reserveList.DragTo(FakeBattleBoardPointer.ScreenOf(5, 3));

            Assert.That(_board.IsDropTargetVisible, Is.True);
            Assert.That(_board.IsDropTargetValid, Is.False);
        }

        [Test]
        public void ReserveDrag_OffTheGrid_HidesTarget()
        {
            _reserveList.StartDrag(TestDeploy.SwordsmanIndex);
            _reserveList.DragTo(FakeBattleBoardPointer.ScreenOf(2, 3));

            _reserveList.DragTo(OutsideGrid);

            Assert.That(_board.IsDropTargetVisible, Is.False);
        }

        [Test]
        public void ReserveDrop_AnyTile_HidesTarget()
        {
            _reserveList.StartDrag(TestDeploy.SwordsmanIndex);
            _reserveList.DragTo(FakeBattleBoardPointer.ScreenOf(2, 3));

            _reserveList.EndDrag(FakeBattleBoardPointer.ScreenOf(2, 3));

            Assert.That(_board.IsDropTargetVisible, Is.False);
        }

        [Test]
        public void BoardDrop_DeployedTroopOnFreeTile_MovesIt()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            DragOnBoard(new GridPosition(0, 0), FakeBattleBoardPointer.ScreenOf(2, 5));

            Assert.That(_deployment.Attackers[0].Position, Is.EqualTo(new GridPosition(2, 5)));
        }

        [Test]
        public void BoardDrag_OverItsOwnTile_ShowsValidTarget()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));
            _board.StartDrag(new GridPosition(0, 0));

            _board.DragTo(FakeBattleBoardPointer.ScreenOf(0, 0));

            Assert.That(_board.IsDropTargetValid, Is.True);
        }

        [Test]
        public void BoardDrop_OnItsOwnTile_KeepsTroopInPlace()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            DragOnBoard(new GridPosition(0, 0), FakeBattleBoardPointer.ScreenOf(0, 0));

            Assert.That(_deployment.Attackers[0].Position, Is.EqualTo(new GridPosition(0, 0)));
        }

        [Test]
        public void BoardDrop_OnAnotherTroop_KeepsBothInPlace()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));
            DragFromReserve(TestDeploy.ArcherIndex, FakeBattleBoardPointer.ScreenOf(1, 0));

            DragOnBoard(new GridPosition(0, 0), FakeBattleBoardPointer.ScreenOf(1, 0));

            Assert.That(_deployment.Attackers[0].Position, Is.EqualTo(new GridPosition(0, 0)));
            Assert.That(_deployment.Attackers[1].Position, Is.EqualTo(new GridPosition(1, 0)));
        }

        [Test]
        public void BoardDrop_OutsidePlayerZone_KeepsTroopInPlace()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            DragOnBoard(new GridPosition(0, 0), FakeBattleBoardPointer.ScreenOf(4, 0));

            Assert.That(_deployment.Attackers[0].Position, Is.EqualTo(new GridPosition(0, 0)));
        }

        [Test]
        public void BoardDrop_OffTheGrid_ReturnsTroopToReserve()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            DragOnBoard(new GridPosition(0, 0), OutsideGrid);

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_deploy.Reserve.GetCount(_deploy.Swordsman), Is.EqualTo(4));
        }

        [Test]
        public void BoardDrag_StartingOnEmptyTile_IsIgnored()
        {
            _board.StartDrag(new GridPosition(0, 0));

            _board.DragTo(FakeBattleBoardPointer.ScreenOf(1, 1));

            Assert.That(_board.IsDropTargetVisible, Is.False);
        }

        [Test]
        public void BoardDrag_StartingOnMoorishSoldier_IsIgnored()
        {
            DragOnBoard(new GridPosition(7, 2), OutsideGrid);

            Assert.That(_deployment.Defenders.Count, Is.EqualTo(2));
            Assert.That(_board.IsDropTargetVisible, Is.False);
        }

        [Test]
        public void RightClick_DeployedTroop_ReturnsItToReserve()
        {
            DragFromReserve(TestDeploy.ArcherIndex, FakeBattleBoardPointer.ScreenOf(2, 2));

            _board.RightClick(new GridPosition(2, 2));

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_deploy.Reserve.GetCount(_deploy.Archer), Is.EqualTo(2));
        }

        [Test]
        public void RightClick_EmptyTileOrMoorishSoldier_DoesNothing()
        {
            _board.RightClick(new GridPosition(1, 1));
            _board.RightClick(new GridPosition(7, 2));

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_deployment.Defenders.Count, Is.EqualTo(2));
        }

        [Test]
        public void Drag_AfterConfirm_IsIgnored()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));
            _deployment.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));

            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(1, 1));
            DragOnBoard(new GridPosition(0, 0), OutsideGrid);
            _board.RightClick(new GridPosition(0, 0));

            Assert.That(_deployment.Attackers.Count, Is.EqualTo(1));
            Assert.That(_board.IsDropTargetVisible, Is.False);
        }

        [Test]
        public void DragMoves_WithoutDragStart_AreIgnored()
        {
            _board.DragTo(FakeBattleBoardPointer.ScreenOf(1, 1));
            _board.EndDrag(FakeBattleBoardPointer.ScreenOf(1, 1));

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_board.IsDropTargetVisible, Is.False);
        }

        [Test]
        public void Dispose_StopsListeningToDrags()
        {
            _presenter.Dispose();

            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            Assert.That(_deployment.Attackers, Is.Empty);
        }

        [Test]
        public void BoardDrop_DeployedTroopOnFreeTile_ReportsTheMove()
        {
            DragFromReserve(TestDeploy.ArcherIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            DragOnBoard(new GridPosition(0, 0), FakeBattleBoardPointer.ScreenOf(2, 5));

            Assert.That(_moved, Is.EqualTo(new IUnitDefinition[] { _deploy.Archer }));
            Assert.That(_removed, Is.Empty);
        }

        [Test]
        public void BoardDrop_OnItsOwnTileOrAnotherTroopOrOutsideTheZone_ReportsNothing()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));
            DragFromReserve(TestDeploy.ArcherIndex, FakeBattleBoardPointer.ScreenOf(1, 0));

            DragOnBoard(new GridPosition(0, 0), FakeBattleBoardPointer.ScreenOf(0, 0));
            DragOnBoard(new GridPosition(0, 0), FakeBattleBoardPointer.ScreenOf(1, 0));
            DragOnBoard(new GridPosition(0, 0), FakeBattleBoardPointer.ScreenOf(4, 0));

            Assert.That(_moved, Is.Empty);
            Assert.That(_removed, Is.Empty);
        }

        [Test]
        public void BoardDrop_OffTheGrid_ReportsTheRemoval()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));

            DragOnBoard(new GridPosition(0, 0), OutsideGrid);

            Assert.That(_removed, Is.EqualTo(new IUnitDefinition[] { _deploy.Swordsman }));
            Assert.That(_moved, Is.Empty);
        }

        [Test]
        public void RightClick_DeployedTroop_ReportsTheRemoval()
        {
            DragFromReserve(TestDeploy.ArcherIndex, FakeBattleBoardPointer.ScreenOf(2, 2));

            _board.RightClick(new GridPosition(2, 2));

            Assert.That(_removed, Is.EqualTo(new IUnitDefinition[] { _deploy.Archer }));
        }

        [Test]
        public void ReserveDropAndReturnAll_ReportNothing()
        {
            DragFromReserve(TestDeploy.SwordsmanIndex, FakeBattleBoardPointer.ScreenOf(0, 0));
            _deployment.ReturnAllToReserve();

            Assert.That(_moved, Is.Empty);
            Assert.That(_removed, Is.Empty);
        }

        [Test]
        public void RightClick_EmptyTile_ReportsNothing()
        {
            _board.RightClick(new GridPosition(1, 1));

            Assert.That(_removed, Is.Empty);
        }

        private void DragFromReserve(int index, Vector2 dropPosition)
        {
            _reserveList.StartDrag(index);
            _reserveList.DragTo(dropPosition);
            _reserveList.EndDrag(dropPosition);
        }

        private void DragOnBoard(GridPosition from, Vector2 dropPosition)
        {
            _board.StartDrag(from);
            _board.DragTo(dropPosition);
            _board.EndDrag(dropPosition);
        }
    }
}
