using System.Collections.Generic;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Tests.EditMode.Map
{
    /// <summary>
    /// Test helper: the 11 regions of GDD §5, each listing its neighbours exactly as the table does,
    /// and the graph built from them. Guimarães is the starting region.
    /// </summary>
    internal sealed class TestMap
    {
        public const string GuimaraesName = "Guimarães";
        public const string BragancaName = "Bragança";
        public const string PortoName = "Porto";
        public const string ViseuName = "Viseu";
        public const string CoimbraName = "Coimbra";
        public const string LeiriaName = "Leiria";
        public const string SantaremName = "Santarém";
        public const string LisboaName = "Lisboa";
        public const string EvoraName = "Évora";
        public const string AlcacerDoSalName = "Alcácer do Sal";
        public const string BejaName = "Beja";

        private readonly Dictionary<string, FakeRegionDefinition> _byName = new Dictionary<string, FakeRegionDefinition>();
        private readonly List<FakeRegionDefinition> _regions = new List<FakeRegionDefinition>();

        public TestMap()
        {
            // Map order: north to south, as in the GDD table.
            Guimaraes = Add(GuimaraesName);
            Braganca = Add(BragancaName);
            Porto = Add(PortoName);
            Viseu = Add(ViseuName);
            Coimbra = Add(CoimbraName);
            Leiria = Add(LeiriaName);
            Santarem = Add(SantaremName);
            Lisboa = Add(LisboaName);
            Evora = Add(EvoraName);
            AlcacerDoSal = Add(AlcacerDoSalName);
            Beja = Add(BejaName);

            // GDD §5, "Vizinhanças", one line per region.
            Guimaraes.WithNeighbours(Braganca, Porto);
            Braganca.WithNeighbours(Guimaraes, Viseu);
            Porto.WithNeighbours(Guimaraes, Viseu, Coimbra);
            Viseu.WithNeighbours(Braganca, Porto, Coimbra);
            Coimbra.WithNeighbours(Porto, Viseu, Leiria);
            Leiria.WithNeighbours(Coimbra, Santarem);
            Santarem.WithNeighbours(Leiria, Lisboa, Evora);
            Lisboa.WithNeighbours(Santarem, AlcacerDoSal);
            Evora.WithNeighbours(Santarem, AlcacerDoSal, Beja);
            AlcacerDoSal.WithNeighbours(Lisboa, Evora, Beja);
            Beja.WithNeighbours(Evora, AlcacerDoSal);

            Graph = new RegionGraph(_regions);
        }

        public FakeRegionDefinition Guimaraes { get; }

        public FakeRegionDefinition Braganca { get; }

        public FakeRegionDefinition Porto { get; }

        public FakeRegionDefinition Viseu { get; }

        public FakeRegionDefinition Coimbra { get; }

        public FakeRegionDefinition Leiria { get; }

        public FakeRegionDefinition Santarem { get; }

        public FakeRegionDefinition Lisboa { get; }

        public FakeRegionDefinition Evora { get; }

        public FakeRegionDefinition AlcacerDoSal { get; }

        public FakeRegionDefinition Beja { get; }

        public IReadOnlyList<FakeRegionDefinition> Regions => _regions;

        public RegionGraph Graph { get; }

        public FakeRegionDefinition Get(string name)
        {
            return _byName[name];
        }

        /// <summary>
        /// The conquest of a new campaign: the player owns Guimarães only.
        /// </summary>
        public ConquestService CreateConquest()
        {
            return new ConquestService(Graph, Guimaraes);
        }

        private FakeRegionDefinition Add(string name)
        {
            var region = new FakeRegionDefinition(name);
            _byName.Add(name, region);
            _regions.Add(region);
            return region;
        }
    }
}
