using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class BattleReportTests
    {
        private FakeRegionDefinition _region;
        private FakeUnitDefinition _unit;

        [SetUp]
        public void SetUp()
        {
            _region = new FakeRegionDefinition();
            _unit = new FakeUnitDefinition();
        }

        [Test]
        public void Constructor_NullRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new BattleReport(null, BattleOutcome.AttackerVictory, Array.Empty<UnitCount>(), Array.Empty<UnitCount>()));
        }

        [Test]
        public void Constructor_NullSurvivors_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new BattleReport(_region, BattleOutcome.AttackerVictory, null, Array.Empty<UnitCount>()));
        }

        [Test]
        public void Constructor_NullLosses_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new BattleReport(_region, BattleOutcome.AttackerVictory, Array.Empty<UnitCount>(), null));
        }

        [Test]
        public void Constructor_BattleInProgress_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() =>
                new BattleReport(_region, BattleOutcome.InProgress, Array.Empty<UnitCount>(), Array.Empty<UnitCount>()));
        }

        [TestCase(BattleOutcome.AttackerVictory, true)]
        [TestCase(BattleOutcome.DefenderVictory, false)]
        public void IsVictory_FollowsTheOutcome(BattleOutcome outcome, bool expected)
        {
            var report = new BattleReport(_region, outcome, Array.Empty<UnitCount>(), Array.Empty<UnitCount>());

            Assert.That(report.IsVictory, Is.EqualTo(expected));
            Assert.That(report.Outcome, Is.EqualTo(outcome));
            Assert.That(report.Region, Is.SameAs(_region));
        }

        [Test]
        public void Constructor_ListsChangeLater_ReportKeepsItsCopy()
        {
            var survivors = new List<UnitCount> { new UnitCount(_unit, 2) };
            var losses = new List<UnitCount> { new UnitCount(_unit, 1) };
            var report = new BattleReport(_region, BattleOutcome.AttackerVictory, survivors, losses);

            survivors.Clear();
            losses.Add(new UnitCount(_unit, 5));

            Assert.That(report.Survivors, Is.EqualTo(new[] { new UnitCount(_unit, 2) }));
            Assert.That(report.Losses, Is.EqualTo(new[] { new UnitCount(_unit, 1) }));
        }
    }
}
