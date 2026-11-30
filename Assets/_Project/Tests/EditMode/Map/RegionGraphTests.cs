using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class RegionGraphTests
    {
        private TestMap _map;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
        }

        [Test]
        public void Constructor_NullRegions_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new RegionGraph(null));
        }

        [Test]
        public void Constructor_NullRegionInList_ThrowsArgumentNull()
        {
            var region = new FakeRegionDefinition();

            Assert.Throws<ArgumentNullException>(() => new RegionGraph(new IRegionDefinition[] { region, null }));
        }

        [Test]
        public void Constructor_NoRegions_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new RegionGraph(Array.Empty<IRegionDefinition>()));
        }

        [Test]
        public void Constructor_RegionTwice_ThrowsArgument()
        {
            var region = new FakeRegionDefinition();

            Assert.Throws<ArgumentException>(() => new RegionGraph(new IRegionDefinition[] { region, region }));
        }

        [Test]
        public void Constructor_NullNeighbourList_ThrowsArgument()
        {
            var region = new FakeRegionDefinition().WithoutNeighbourList();

            Assert.Throws<ArgumentException>(() => new RegionGraph(new IRegionDefinition[] { region }));
        }

        [Test]
        public void Constructor_NullNeighbour_ThrowsArgument()
        {
            var region = new FakeRegionDefinition().WithNeighbours((IRegionDefinition)null);

            Assert.Throws<ArgumentException>(() => new RegionGraph(new IRegionDefinition[] { region }));
        }

        [Test]
        public void Constructor_RegionIsItsOwnNeighbour_ThrowsArgument()
        {
            var region = new FakeRegionDefinition();
            region.WithNeighbours(region);

            Assert.Throws<ArgumentException>(() => new RegionGraph(new IRegionDefinition[] { region }));
        }

        [Test]
        public void Constructor_NeighbourNotOnMap_ThrowsArgument()
        {
            var first = new FakeRegionDefinition("First");
            var second = new FakeRegionDefinition("Second");
            FakeRegionDefinition.Link(first, second);

            Assert.Throws<ArgumentException>(() => new RegionGraph(new IRegionDefinition[] { first }));
        }

        [Test]
        public void Constructor_NeighbourListedTwice_ThrowsArgument()
        {
            var first = new FakeRegionDefinition("First");
            var second = new FakeRegionDefinition("Second");
            FakeRegionDefinition.Link(first, second);
            first.WithNeighbours(second);

            Assert.Throws<ArgumentException>(() => new RegionGraph(new IRegionDefinition[] { first, second }));
        }

        [Test]
        public void Constructor_BorderListedOnOneSideOnly_ThrowsArgument()
        {
            var first = new FakeRegionDefinition("First");
            var second = new FakeRegionDefinition("Second");
            first.WithNeighbours(second);

            Assert.Throws<ArgumentException>(() => new RegionGraph(new IRegionDefinition[] { first, second }));
        }

        [Test]
        public void Constructor_MapInTwoPieces_ThrowsArgument()
        {
            var first = new FakeRegionDefinition("First");
            var second = new FakeRegionDefinition("Second");
            var third = new FakeRegionDefinition("Third");
            var fourth = new FakeRegionDefinition("Fourth");
            FakeRegionDefinition.Link(first, second);
            FakeRegionDefinition.Link(third, fourth);

            Assert.Throws<ArgumentException>(() => new RegionGraph(new IRegionDefinition[] { first, second, third, fourth }));
        }

        [Test]
        public void Constructor_SingleRegionWithoutNeighbours_IsValid()
        {
            var region = new FakeRegionDefinition();

            var graph = new RegionGraph(new IRegionDefinition[] { region });

            Assert.That(graph.Regions, Is.EqualTo(new[] { region }));
            Assert.That(graph.GetNeighbours(region), Is.Empty);
        }

        [Test]
        public void Constructor_GddMap_HasTheElevenRegionsInOrder()
        {
            Assert.That(_map.Graph.Regions.Count, Is.EqualTo(11));
            Assert.That(_map.Graph.Regions, Is.EqualTo(_map.Regions));
        }

        [Test]
        public void Constructor_DefinitionChangesLater_GraphKeepsItsNeighbours()
        {
            var newRegion = new FakeRegionDefinition("New");
            _map.Guimaraes.WithNeighbours(newRegion);

            Assert.That(_map.Graph.GetNeighbours(_map.Guimaraes), Is.EqualTo(new[] { _map.Braganca, _map.Porto }));
        }

        [TestCase(TestMap.GuimaraesName, new[] { TestMap.BragancaName, TestMap.PortoName })]
        [TestCase(TestMap.BragancaName, new[] { TestMap.GuimaraesName, TestMap.ViseuName })]
        [TestCase(TestMap.PortoName, new[] { TestMap.GuimaraesName, TestMap.ViseuName, TestMap.CoimbraName })]
        [TestCase(TestMap.ViseuName, new[] { TestMap.BragancaName, TestMap.PortoName, TestMap.CoimbraName })]
        [TestCase(TestMap.CoimbraName, new[] { TestMap.PortoName, TestMap.ViseuName, TestMap.LeiriaName })]
        [TestCase(TestMap.LeiriaName, new[] { TestMap.CoimbraName, TestMap.SantaremName })]
        [TestCase(TestMap.SantaremName, new[] { TestMap.LeiriaName, TestMap.LisboaName, TestMap.EvoraName })]
        [TestCase(TestMap.LisboaName, new[] { TestMap.SantaremName, TestMap.AlcacerDoSalName })]
        [TestCase(TestMap.EvoraName, new[] { TestMap.SantaremName, TestMap.AlcacerDoSalName, TestMap.BejaName })]
        [TestCase(TestMap.AlcacerDoSalName, new[] { TestMap.LisboaName, TestMap.EvoraName, TestMap.BejaName })]
        [TestCase(TestMap.BejaName, new[] { TestMap.EvoraName, TestMap.AlcacerDoSalName })]
        public void GetNeighbours_GddRegion_MatchesTheTable(string regionName, string[] neighbourNames)
        {
            var expected = new List<IRegionDefinition>();
            foreach (string name in neighbourNames)
            {
                expected.Add(_map.Get(name));
            }

            Assert.That(_map.Graph.GetNeighbours(_map.Get(regionName)), Is.EqualTo(expected));
        }

        [Test]
        public void GetNeighbours_NullRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _map.Graph.GetNeighbours(null));
        }

        [Test]
        public void GetNeighbours_RegionNotOnMap_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => _map.Graph.GetNeighbours(new FakeRegionDefinition()));
        }

        [Test]
        public void AreNeighbours_BorderingRegions_ReturnsTrueBothWays()
        {
            Assert.That(_map.Graph.AreNeighbours(_map.Guimaraes, _map.Porto), Is.True);
            Assert.That(_map.Graph.AreNeighbours(_map.Porto, _map.Guimaraes), Is.True);
        }

        [Test]
        public void AreNeighbours_RegionsWithoutBorder_ReturnsFalse()
        {
            Assert.That(_map.Graph.AreNeighbours(_map.Guimaraes, _map.Coimbra), Is.False);
            Assert.That(_map.Graph.AreNeighbours(_map.Lisboa, _map.Evora), Is.False);
        }

        [Test]
        public void AreNeighbours_SameRegion_ReturnsFalse()
        {
            Assert.That(_map.Graph.AreNeighbours(_map.Porto, _map.Porto), Is.False);
        }

        [Test]
        public void AreNeighbours_NullRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _map.Graph.AreNeighbours(_map.Porto, null));
            Assert.Throws<ArgumentNullException>(() => _map.Graph.AreNeighbours(null, _map.Porto));
        }

        [Test]
        public void AreNeighbours_RegionNotOnMap_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => _map.Graph.AreNeighbours(_map.Porto, new FakeRegionDefinition()));
        }

        [Test]
        public void Contains_RegionOnMap_ReturnsTrue()
        {
            Assert.That(_map.Graph.Contains(_map.Beja), Is.True);
        }

        [Test]
        public void Contains_RegionNotOnMap_ReturnsFalse()
        {
            Assert.That(_map.Graph.Contains(new FakeRegionDefinition()), Is.False);
        }

        [Test]
        public void Contains_NullRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _map.Graph.Contains(null));
        }
    }
}
