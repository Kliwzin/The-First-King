using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Game;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Map;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Game;
using TheFirstKing.Tests.EditMode.Map;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class RegionPanelPresenterTests
    {
        private const string PortoReward = "+5 Ouro/dia";

        private TestMap _map;
        private ConquestService _conquest;
        private MapSelection _selection;
        private FakeRegionCatalog _regions;
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _infantryman;
        private FakeUnitDefinition _moorishArcher;
        private FakeUnitCatalog _garrisonUnits;
        private FakeUnitCatalog _playerUnits;
        private EnemyGrowthPhase _enemyGrowth;
        private Reserve _reserve;
        private FakeRegionPanelView _view;
        private RegionPanelPresenter _presenter;
        private List<IRegionDefinition> _attacks;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
            _conquest = _map.CreateConquest();
            _selection = new MapSelection();
            _regions = new FakeRegionCatalog().WithReward(_map.Porto, PortoReward);

            _swordsman = TestBattle.Swordsman();
            _infantryman = TestBattle.Infantryman();
            _moorishArcher = TestBattle.Archer();
            _playerUnits = new FakeUnitCatalog().Add(_swordsman, "Espadachim");
            _garrisonUnits = new FakeUnitCatalog().Add(_swordsman, "Espadachim").Add(_infantryman, "Infante").Add(_moorishArcher, "Arqueiro");

            // Porto: 2 Infantes and 1 Arqueiro, the garrison of the test battle.
            _map.Porto.WithGarrison(
                new UnitPlacement(_infantryman, new GridPosition(7, 2)),
                new UnitPlacement(_moorishArcher, new GridPosition(9, 2)),
                new UnitPlacement(_infantryman, new GridPosition(7, 3)));

            // Doc 03: +10% every 10 days, at most 5 times; the campaign starts at the base strength.
            _enemyGrowth = new EnemyGrowthPhase(new FakeEnemyGrowthSettings());

            _reserve = new Reserve();
            _reserve.Add(_swordsman, 4);
            _view = new FakeRegionPanelView();

            _presenter = new RegionPanelPresenter(_selection, _conquest, _regions, _garrisonUnits, _enemyGrowth, _reserve, _playerUnits, _view);
            _attacks = new List<IRegionDefinition>();
            _presenter.AttackRequested += region => _attacks.Add(region);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new RegionPanelPresenter(null, _conquest, _regions, _garrisonUnits, _enemyGrowth, _reserve, _playerUnits, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionPanelPresenter(_selection, null, _regions, _garrisonUnits, _enemyGrowth, _reserve, _playerUnits, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionPanelPresenter(_selection, _conquest, null, _garrisonUnits, _enemyGrowth, _reserve, _playerUnits, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionPanelPresenter(_selection, _conquest, _regions, null, _enemyGrowth, _reserve, _playerUnits, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionPanelPresenter(_selection, _conquest, _regions, _garrisonUnits, null, _reserve, _playerUnits, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionPanelPresenter(_selection, _conquest, _regions, _garrisonUnits, _enemyGrowth, null, _playerUnits, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionPanelPresenter(_selection, _conquest, _regions, _garrisonUnits, _enemyGrowth, _reserve, null, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionPanelPresenter(_selection, _conquest, _regions, _garrisonUnits, _enemyGrowth, _reserve, _playerUnits, null));
        }

        [Test]
        public void NothingSelected_PanelIsHidden()
        {
            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void SelectAttackableRegion_ShowsQuestionGarrisonRewardAndAttackButton()
        {
            _selection.Select(_map.Porto);

            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Title, Is.EqualTo(UiText.AttackRegionTitle(TestMap.PortoName)));
            string garrison = UiText.Garrison(new[] { UiText.UnitCount("Infante", 2), UiText.UnitCount("Arqueiro", 1) });
            Assert.That(_view.Details, Is.EqualTo(UiText.Lines(new[] { garrison, UiText.RegionReward(PortoReward) })));
            Assert.That(_view.IsAttackVisible, Is.True);
            Assert.That(_view.IsAttackInteractable, Is.True);
        }

        [Test]
        public void SelectAttackableRegion_EnemiesGrew_ShowsTheStrengthOfTheDayInTheGarrison()
        {
            // Day 21: two growths, +20%.
            _enemyGrowth.OnDayAdvanced(21);

            _selection.Select(_map.Porto);

            string garrison = UiText.Garrison(new[] { UiText.UnitCount("Infante", 2), UiText.UnitCount("Arqueiro", 1) }, 120);
            Assert.That(_view.Details, Is.EqualTo(UiText.Lines(new[] { garrison, UiText.RegionReward(PortoReward) })));
        }

        [Test]
        public void EnemiesGrowWhileOpen_UpdatesTheStrengthOfTheGarrison()
        {
            _selection.Select(_map.Porto);

            _enemyGrowth.OnDayAdvanced(11);

            string garrison = UiText.Garrison(new[] { UiText.UnitCount("Infante", 2), UiText.UnitCount("Arqueiro", 1) }, 110);
            Assert.That(_view.Details, Does.StartWith(garrison));
        }

        [Test]
        public void SelectAttackableRegion_EmptyReserve_TurnsAttackOffAndSaysWhy()
        {
            _reserve.TryRemove(_swordsman, 4);

            _selection.Select(_map.Porto);

            Assert.That(_view.IsAttackVisible, Is.True);
            Assert.That(_view.IsAttackInteractable, Is.False);
            Assert.That(_view.Details, Does.Contain(UiText.NoTroopsToAttack));
        }

        [Test]
        public void ReserveGetsTroopsWhileOpen_TurnsAttackOn()
        {
            _reserve.TryRemove(_swordsman, 4);
            _selection.Select(_map.Porto);

            _reserve.Add(_swordsman, 1);

            Assert.That(_view.IsAttackInteractable, Is.True);
            Assert.That(_view.Details, Does.Not.Contain(UiText.NoTroopsToAttack));
        }

        [Test]
        public void SelectLockedRegion_SaysWhyWithoutAttackButton()
        {
            _selection.Select(_map.Coimbra);

            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Title, Is.EqualTo(UiText.LockedRegionTitle(TestMap.CoimbraName)));
            Assert.That(_view.Details, Is.EqualTo(UiText.LockedRegionDetails));
            Assert.That(_view.IsAttackVisible, Is.False);
        }

        [Test]
        public void SelectOwnedRegion_ShowsItsRewardWithoutAttackButton()
        {
            _conquest.Conquer(_map.Porto);

            _selection.Select(_map.Porto);

            Assert.That(_view.Title, Is.EqualTo(UiText.OwnedRegionTitle(TestMap.PortoName)));
            Assert.That(_view.Details, Is.EqualTo(UiText.RegionReward(PortoReward)));
            Assert.That(_view.IsAttackVisible, Is.False);
        }

        [Test]
        public void RegionConqueredWhileOpen_ShowsItAsOwned()
        {
            _selection.Select(_map.Porto);

            _conquest.Conquer(_map.Porto);

            Assert.That(_view.Title, Is.EqualTo(UiText.OwnedRegionTitle(TestMap.PortoName)));
            Assert.That(_view.IsAttackVisible, Is.False);
        }

        [Test]
        public void ClickAttack_AttackableRegionWithTroops_RequestsTheAttackOnce()
        {
            _selection.Select(_map.Porto);

            _view.ClickAttack();

            Assert.That(_attacks, Is.EqualTo(new[] { _map.Porto }));
        }

        [Test]
        public void ClickAttack_EmptyReserve_DoesNothing()
        {
            _reserve.TryRemove(_swordsman, 4);
            _selection.Select(_map.Porto);

            _view.ClickAttack();

            Assert.That(_attacks, Is.Empty);
        }

        [Test]
        public void ClickAttack_LockedOrNoRegion_DoesNothing()
        {
            _view.ClickAttack();
            _selection.Select(_map.Coimbra);
            _view.ClickAttack();

            Assert.That(_attacks, Is.Empty);
        }

        [Test]
        public void ClickClose_ClearsTheSelectionAndHidesThePanel()
        {
            _selection.Select(_map.Porto);

            _view.ClickClose();

            Assert.That(_selection.HasSelection, Is.False);
            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();

            _selection.Select(_map.Porto);
            _enemyGrowth.OnDayAdvanced(11);
            _view.ClickAttack();

            Assert.That(_view.IsVisible, Is.False);
            Assert.That(_attacks, Is.Empty);
        }
    }
}
