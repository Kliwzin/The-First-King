using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// A real deploy for the presenter tests: a reserve with 4 Espadachins and 2 Arqueiros (no Lanceiro),
    /// the catalog of the player's troops in that order (Espadachim 0, Arqueiro 1, Lanceiro 2)
    /// and two Moorish Infantes on (7, 2) and (7, 3) of a 10×6 grid.
    /// </summary>
    internal sealed class TestDeploy
    {
        public const int SwordsmanIndex = 0;
        public const int ArcherIndex = 1;
        public const int LancerIndex = 2;

        public TestDeploy()
        {
            Swordsman = TestBattle.Swordsman();
            Archer = TestBattle.Archer();
            Lancer = new FakeUnitDefinition();
            Infantryman = TestBattle.Infantryman();

            Reserve = new Reserve();
            Reserve.Add(Swordsman, 4);
            Reserve.Add(Archer, 2);

            PlayerUnits = new FakeUnitCatalog()
                .Add(Swordsman, "Espadachim")
                .Add(Archer, "Arqueiro")
                .Add(Lancer, "Lanceiro");

            var garrison = new[]
            {
                new UnitPlacement(Infantryman, new GridPosition(7, 2)),
                new UnitPlacement(Infantryman, new GridPosition(7, 3))
            };
            Deployment = new BattleDeployment(new FakeBattleSettings(), Reserve, garrison);
        }

        public FakeUnitDefinition Swordsman { get; }

        public FakeUnitDefinition Archer { get; }

        public FakeUnitDefinition Lancer { get; }

        public FakeUnitDefinition Infantryman { get; }

        public Reserve Reserve { get; }

        public FakeUnitCatalog PlayerUnits { get; }

        public BattleDeployment Deployment { get; }
    }
}
