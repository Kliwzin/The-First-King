using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class ConquestServiceTests
    {
        private TestMap _map;
        private ConquestService _conquest;
        private List<IRegionDefinition> _conquered;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
            _conquest = _map.CreateConquest();

            _conquered = new List<IRegionDefinition>();
            _conquest.RegionConquered += region => _conquered.Add(region);
        }

        [Test]
        public void Constructor_NullGraph_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ConquestService(null, _map.Guimaraes));
        }

        [Test]
        public void Constructor_NullStartingRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ConquestService(_map.Graph, null));
        }

        [Test]
        public void Constructor_StartingRegionNotOnMap_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new ConquestService(_map.Graph, new FakeRegionDefinition()));
        }

        [Test]
        public void Constructor_NewCampaign_OwnsOnlyTheStartingRegion()
        {
            Assert.That(_conquest.OwnedRegions, Is.EqualTo(new[] { _map.Guimaraes }));
            Assert.That(_conquest.IsOwned(_map.Guimaraes), Is.True);
            Assert.That(_conquest.IsOwned(_map.Porto), Is.False);
            Assert.That(_conquest.AreAllOwned, Is.False);
        }

        [Test]
        public void Constructor_SingleRegionMap_IsAlreadyAllOwned()
        {
            var region = new FakeRegionDefinition();
            var conquest = new ConquestService(new RegionGraph(new IRegionDefinition[] { region }), region);

            Assert.That(conquest.AreAllOwned, Is.True);
        }

        [Test]
        public void Regions_AreTheMapRegionsInOrder()
        {
            Assert.That(_conquest.Regions, Is.EqualTo(_map.Regions));
        }

        // GDD §5: from Guimarães, only Bragança and Porto can be attacked.
        [TestCase(TestMap.GuimaraesName, RegionStatus.Owned)]
        [TestCase(TestMap.BragancaName, RegionStatus.Attackable)]
        [TestCase(TestMap.PortoName, RegionStatus.Attackable)]
        [TestCase(TestMap.ViseuName, RegionStatus.Locked)]
        [TestCase(TestMap.CoimbraName, RegionStatus.Locked)]
        [TestCase(TestMap.LeiriaName, RegionStatus.Locked)]
        [TestCase(TestMap.SantaremName, RegionStatus.Locked)]
        [TestCase(TestMap.LisboaName, RegionStatus.Locked)]
        [TestCase(TestMap.EvoraName, RegionStatus.Locked)]
        [TestCase(TestMap.AlcacerDoSalName, RegionStatus.Locked)]
        [TestCase(TestMap.BejaName, RegionStatus.Locked)]
        public void GetStatus_NewCampaign_MatchesTheGddNeighbours(string regionName, RegionStatus expected)
        {
            Assert.That(_conquest.GetStatus(_map.Get(regionName)), Is.EqualTo(expected));
        }

        [Test]
        public void CanAttack_NeighbourOfAnOwnedRegion_ReturnsTrue()
        {
            Assert.That(_conquest.CanAttack(_map.Porto), Is.True);
        }

        [Test]
        public void CanAttack_OwnedRegion_ReturnsFalse()
        {
            Assert.That(_conquest.CanAttack(_map.Guimaraes), Is.False);
        }

        [Test]
        public void CanAttack_LockedRegion_ReturnsFalse()
        {
            Assert.That(_conquest.CanAttack(_map.Coimbra), Is.False);
        }

        [Test]
        public void IsOwned_NullRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _conquest.IsOwned(null));
        }

        [Test]
        public void IsOwned_RegionNotOnMap_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => _conquest.IsOwned(new FakeRegionDefinition()));
        }

        [Test]
        public void GetStatus_RegionNotOnMap_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => _conquest.GetStatus(new FakeRegionDefinition()));
        }

        [Test]
        public void CanAttack_NullRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _conquest.CanAttack(null));
        }

        [Test]
        public void Conquer_AttackableRegion_BecomesOwnedAndRaisesEventOnce()
        {
            _conquest.Conquer(_map.Porto);

            Assert.That(_conquest.IsOwned(_map.Porto), Is.True);
            Assert.That(_conquest.GetStatus(_map.Porto), Is.EqualTo(RegionStatus.Owned));
            Assert.That(_conquered, Is.EqualTo(new[] { _map.Porto }));
        }

        [Test]
        public void Conquer_AttackableRegion_UnlocksItsNeighbours()
        {
            _conquest.Conquer(_map.Porto);

            Assert.That(_conquest.GetStatus(_map.Viseu), Is.EqualTo(RegionStatus.Attackable));
            Assert.That(_conquest.GetStatus(_map.Coimbra), Is.EqualTo(RegionStatus.Attackable));
            Assert.That(_conquest.GetStatus(_map.Braganca), Is.EqualTo(RegionStatus.Attackable));
            Assert.That(_conquest.GetStatus(_map.Leiria), Is.EqualTo(RegionStatus.Locked));
        }

        [Test]
        public void Conquer_SeveralRegions_KeepsTheConquestOrder()
        {
            _conquest.Conquer(_map.Porto);
            _conquest.Conquer(_map.Coimbra);
            _conquest.Conquer(_map.Braganca);

            Assert.That(_conquest.OwnedRegions, Is.EqualTo(new[] { _map.Guimaraes, _map.Porto, _map.Coimbra, _map.Braganca }));
        }

        [Test]
        public void Conquer_EventHandler_AlreadySeesTheRegionOwned()
        {
            bool ownedDuringEvent = false;
            _conquest.RegionConquered += region => ownedDuringEvent = _conquest.IsOwned(region);

            _conquest.Conquer(_map.Braganca);

            Assert.That(ownedDuringEvent, Is.True);
        }

        [Test]
        public void Conquer_LockedRegion_ThrowsInvalidOperationAndChangesNothing()
        {
            Assert.Throws<InvalidOperationException>(() => _conquest.Conquer(_map.Coimbra));

            Assert.That(_conquest.IsOwned(_map.Coimbra), Is.False);
            Assert.That(_conquest.OwnedRegions.Count, Is.EqualTo(1));
            Assert.That(_conquered, Is.Empty);
        }

        [Test]
        public void Conquer_OwnedRegion_ThrowsInvalidOperation()
        {
            _conquest.Conquer(_map.Porto);

            Assert.Throws<InvalidOperationException>(() => _conquest.Conquer(_map.Porto));
            Assert.Throws<InvalidOperationException>(() => _conquest.Conquer(_map.Guimaraes));
            Assert.That(_conquered.Count, Is.EqualTo(1));
        }

        [Test]
        public void Conquer_NullRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _conquest.Conquer(null));
        }

        [Test]
        public void Conquer_RegionNotOnMap_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => _conquest.Conquer(new FakeRegionDefinition()));
        }

        [Test]
        public void GetStatus_Beja_UnlocksOnlyAfterEvoraOrAlcacerDoSal()
        {
            ConquerInOrder(_map.Porto, _map.Coimbra, _map.Leiria, _map.Santarem, _map.Lisboa);
            Assert.That(_conquest.GetStatus(_map.Beja), Is.EqualTo(RegionStatus.Locked));

            _conquest.Conquer(_map.AlcacerDoSal);

            Assert.That(_conquest.GetStatus(_map.Beja), Is.EqualTo(RegionStatus.Attackable));
        }

        [Test]
        public void AreAllOwned_AfterConqueringTheWholeMap_IsTrue()
        {
            ConquerInOrder(
                _map.Braganca, _map.Porto, _map.Viseu, _map.Coimbra, _map.Leiria,
                _map.Santarem, _map.Lisboa, _map.Evora, _map.AlcacerDoSal);
            Assert.That(_conquest.AreAllOwned, Is.False);

            _conquest.Conquer(_map.Beja);

            Assert.That(_conquest.AreAllOwned, Is.True);
            Assert.That(_conquest.OwnedRegions.Count, Is.EqualTo(11));
        }

        private void ConquerInOrder(params IRegionDefinition[] regions)
        {
            foreach (IRegionDefinition region in regions)
            {
                _conquest.Conquer(region);
            }
        }
    }
}
