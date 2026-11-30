using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat
{
    /// <summary>
    /// Test helper: creates battle units with the real behaviours (through <see cref="BattleUnitFactory"/>)
    /// or with a fake movement that never walks. Numbers from doc 03 are used as examples.
    /// Also used by the Combat/Behaviours tests.
    /// </summary>
    internal static class TestBattle
    {
        // Battle grid and time limit from doc 03.
        public const int GridWidth = 10;
        public const int GridHeight = 6;
        public const int TickLimit = 120;

        // Deploy zones from doc 03: columns 0–2 for the player, 7–9 for the garrison.
        public const int DeployColumns = 3;

        public static BattleUnit Unit(BattleSide side, int x, int y, IUnitDefinition definition = null)
        {
            var factory = new BattleUnitFactory(new BaseDamageCalculator());
            return factory.Create(definition ?? new FakeUnitDefinition(), side, new GridPosition(x, y));
        }

        /// <summary>
        /// A unit with the real target selection and attack, but that never walks.
        /// </summary>
        public static BattleUnit StandingUnit(BattleSide side, int x, int y, IUnitDefinition definition = null)
        {
            BattleUnit template = Unit(side, x, y, definition);
            var behaviours = new UnitBehaviours(template.Behaviours.TargetSelector, new FakeMovementBehaviour(), template.Behaviours.Attack);
            return new BattleUnit(template.Definition, side, template.Position, behaviours);
        }

        public static BattleUnit UnitWithBehaviours(BattleSide side, int x, int y, UnitBehaviours behaviours, IUnitDefinition definition = null)
        {
            return new BattleUnit(definition ?? new FakeUnitDefinition(), side, new GridPosition(x, y), behaviours);
        }

        // Espadachim from doc 03: heavy infantry, 120 health, 12 damage, melee, walks and attacks every 2 ticks.
        public static FakeUnitDefinition Swordsman()
        {
            return new FakeUnitDefinition().WithCombatStats(UnitClass.HeavyInfantry, maxHealth: 120, damage: 12, attackRange: 1, moveTicks: 2, attackTicks: 2);
        }

        // Arqueiro from doc 03: ranged, 60 health, 8 damage, range 4.
        public static FakeUnitDefinition Archer()
        {
            return new FakeUnitDefinition().WithCombatStats(UnitClass.Ranged, maxHealth: 60, damage: 8, attackRange: 4, moveTicks: 2, attackTicks: 2);
        }

        // Infante (Mouros) from doc 03: light infantry, 80 health, 9 damage, melee.
        public static FakeUnitDefinition Infantryman()
        {
            return new FakeUnitDefinition().WithCombatStats(UnitClass.LightInfantry, maxHealth: 80, damage: 9, attackRange: 1, moveTicks: 2, attackTicks: 2);
        }
    }
}
