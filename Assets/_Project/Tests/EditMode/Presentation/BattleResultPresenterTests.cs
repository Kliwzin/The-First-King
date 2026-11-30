using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Map;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BattleResultPresenterTests
    {
        private const float TickSeconds = 0.5f;
        private const string PortoReward = "+5 Ouro/dia";

        private TestMap _map;
        private ConquestService _conquest;
        private Reserve _reserve;
        private BattleResultService _results;
        private FakeRegionCatalog _regions;
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _fragile;
        private FakeUnitCatalog _units;
        private FakeBattleResultView _view;
        private BattleResultPresenter _presenter;
        private int _continuedCount;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
            _conquest = _map.CreateConquest();
            _reserve = new Reserve();
            _results = new BattleResultService(_reserve, _conquest);
            _regions = new FakeRegionCatalog().WithReward(_map.Porto, PortoReward);

            _swordsman = TestBattle.Swordsman();
            _fragile = new FakeUnitDefinition().WithCombatStats(maxHealth: 1);
            _units = new FakeUnitCatalog().Add(_swordsman, "Espadachim").Add(_fragile, "Recruta");
            _view = new FakeBattleResultView();

            // NUnit reuses this object for every test of the class: anything a test changes must start over here.
            _presenter = null;
            _continuedCount = 0;
        }

        [TearDown]
        public void TearDown()
        {
            _presenter?.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            BattlePlayback playback = Playback(_swordsman, _fragile);

            Assert.Throws<ArgumentNullException>(() => new BattleResultPresenter(null, playback, _results, _regions, _units, _view));
            Assert.Throws<ArgumentNullException>(() => new BattleResultPresenter(_map.Porto, null, _results, _regions, _units, _view));
            Assert.Throws<ArgumentNullException>(() => new BattleResultPresenter(_map.Porto, playback, null, _regions, _units, _view));
            Assert.Throws<ArgumentNullException>(() => new BattleResultPresenter(_map.Porto, playback, _results, null, _units, _view));
            Assert.Throws<ArgumentNullException>(() => new BattleResultPresenter(_map.Porto, playback, _results, _regions, null, _view));
            Assert.Throws<ArgumentNullException>(() => new BattleResultPresenter(_map.Porto, playback, _results, _regions, _units, null));
        }

        [Test]
        public void BattleInProgress_PanelHiddenAndNothingApplied()
        {
            BattlePlayback playback = Start(_swordsman, _fragile);

            Assert.That(_view.IsVisible, Is.False);
            Assert.That(_presenter.Report, Is.Null);
            Assert.That(_conquest.IsOwned(_map.Porto), Is.False);
        }

        [Test]
        public void ClickContinue_BeforeTheEnd_DoesNothing()
        {
            Start(_swordsman, _fragile);

            _view.ClickContinue();

            Assert.That(_continuedCount, Is.EqualTo(0));
        }

        [Test]
        public void Victory_AppliesTheResultAndShowsIt()
        {
            BattlePlayback playback = Start(_swordsman, _fragile);

            playback.Advance(TickSeconds);

            Assert.That(_conquest.IsOwned(_map.Porto), Is.True);
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(1));
            Assert.That(_presenter.Report.IsVictory, Is.True);
            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Title, Is.EqualTo(UiText.BattleResult(BattleOutcome.AttackerVictory)));
            Assert.That(_view.Details, Is.EqualTo(UiText.Lines(new[]
            {
                UiText.RegionConquered(TestMap.PortoName),
                UiText.RegionReward(PortoReward),
                UiText.Survivors(new[] { UiText.UnitCount("Espadachim", 1) }),
                UiText.Losses(Array.Empty<string>())
            })));
        }

        [Test]
        public void Defeat_KeepsTheOwnerAndShowsTheLosses()
        {
            BattlePlayback playback = Start(_fragile, _swordsman);

            playback.Advance(TickSeconds);

            Assert.That(_conquest.IsOwned(_map.Porto), Is.False);
            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Title, Is.EqualTo(UiText.BattleResult(BattleOutcome.DefenderVictory)));
            Assert.That(_view.Details, Is.EqualTo(UiText.Lines(new[]
            {
                UiText.RegionHeld(TestMap.PortoName),
                UiText.Survivors(Array.Empty<string>()),
                UiText.Losses(new[] { UiText.UnitCount("Recruta", 1) })
            })));
        }

        [Test]
        public void ClickContinue_AfterTheEnd_RaisesContinued()
        {
            BattlePlayback playback = Start(_swordsman, _fragile);
            playback.Advance(TickSeconds);

            _view.ClickContinue();

            Assert.That(_continuedCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            BattlePlayback playback = Start(_swordsman, _fragile);
            _presenter.Dispose();

            playback.Advance(TickSeconds);
            _view.ClickContinue();

            Assert.That(_conquest.IsOwned(_map.Porto), Is.False);
            Assert.That(_view.IsVisible, Is.False);
            Assert.That(_continuedCount, Is.EqualTo(0));
        }

        // An attacker next to a defender: whoever has 1 health falls on the first tick.
        private static BattlePlayback Playback(FakeUnitDefinition attacker, FakeUnitDefinition defender)
        {
            var simulation = new BattleSimulation(new FakeBattleSettings(), new[]
            {
                TestBattle.Unit(BattleSide.Attacker, 2, 2, attacker),
                TestBattle.Unit(BattleSide.Defender, 3, 2, defender)
            });
            return new BattlePlayback(simulation, TickSeconds);
        }

        private BattlePlayback Start(FakeUnitDefinition attacker, FakeUnitDefinition defender)
        {
            BattlePlayback playback = Playback(attacker, defender);
            _presenter = new BattleResultPresenter(_map.Porto, playback, _results, _regions, _units, _view);
            _presenter.Continued += () => _continuedCount++;
            return playback;
        }
    }
}
