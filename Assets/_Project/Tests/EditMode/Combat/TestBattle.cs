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
    /// <remarks>
    /// <see cref="Unit"/> uses the base damage (no counters), so tests about movement and timing keep
    /// round numbers; <see cref="CounterUnit"/> uses the counters, as the game does.
    /// </remarks>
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
        /// A unit with the real behaviours and the counters of doc 03 (<see cref="CounterDamageCalculator"/>), as in the game.
        /// </summary>
        public static BattleUnit CounterUnit(BattleSide side, int x, int y, IUnitDefinition definition)
        {
            var factory = new BattleUnitFactory(new CounterDamageCalculator());
            return factory.Create(definition, side, new GridPosition(x, y));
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

        // Espadachim from doc 03: heavy infantry, 120 health, 12 damage, melee, walks and attacks every 2 ticks; ×1,25 vs light infantry.
        public static FakeUnitDefinition Swordsman()
        {
            return new FakeUnitDefinition()
                .WithCombatStats(UnitClass.HeavyInfantry, maxHealth: 120, damage: 12, attackRange: 1, moveTicks: 2, attackTicks: 2)
                .WithDamageModifiers(new DamageModifier(UnitClass.LightInfantry, 125));
        }

        // Arqueiro from doc 03: ranged, 60 health, 8 damage, range 4; ×1,5 vs light infantry.
        public static FakeUnitDefinition Archer()
        {
            return new FakeUnitDefinition()
                .WithCombatStats(UnitClass.Ranged, maxHealth: 60, damage: 8, attackRange: 4, moveTicks: 2, attackTicks: 2)
                .WithDamageModifiers(new DamageModifier(UnitClass.LightInfantry, 150));
        }

        // Lanceiro from doc 03: light infantry, 100 health, 10 damage, melee; ×2 vs cavalry.
        public static FakeUnitDefinition Lancer()
        {
            return new FakeUnitDefinition()
                .WithCombatStats(UnitClass.LightInfantry, maxHealth: 100, damage: 10, attackRange: 1, moveTicks: 2, attackTicks: 2)
                .WithDamageModifiers(new DamageModifier(UnitClass.Cavalry, 200));
        }

        // Cavaleiro from doc 03: cavalry, 150 health, 16 damage, melee, walks every tick; first attack ×2 (charge); ×1,5 vs ranged.
        public static FakeUnitDefinition Knight()
        {
            return new FakeUnitDefinition()
                .WithCombatStats(UnitClass.Cavalry, maxHealth: 150, damage: 16, attackRange: 1, moveTicks: 1, attackTicks: 2)
                .WithChargeDamagePercent(200)
                .WithDamageModifiers(new DamageModifier(UnitClass.Ranged, 150));
        }

        // Besteiro from doc 03: ranged, 70 health, 16 damage, range 3, attacks every 3 ticks; ×1,5 vs heavy infantry and cavalry.
        public static FakeUnitDefinition Crossbowman()
        {
            return new FakeUnitDefinition()
                .WithCombatStats(UnitClass.Ranged, maxHealth: 70, damage: 16, attackRange: 3, moveTicks: 2, attackTicks: 3)
                .WithDamageModifiers(new DamageModifier(UnitClass.HeavyInfantry, 150), new DamageModifier(UnitClass.Cavalry, 150));
        }

        // Manganela from doc 03: siege, 50 health, 25 damage on a 3×3 area, range 6 (minimum 2), attacks every 5 ticks, never walks.
        public static FakeUnitDefinition Mangonel()
        {
            return new FakeUnitDefinition()
                .WithCombatStats(UnitClass.Siege, maxHealth: 50, damage: 25, attackRange: 6, moveTicks: 1, attackTicks: 5)
                .WithMinAttackRange(2)
                .WithAreaRadius(1)
                .WithStationary();
        }

        // Infante (Mouros) from doc 03: light infantry, 80 health, 9 damage, melee.
        public static FakeUnitDefinition Infantryman()
        {
            return new FakeUnitDefinition().WithCombatStats(UnitClass.LightInfantry, maxHealth: 80, damage: 9, attackRange: 1, moveTicks: 2, attackTicks: 2);
        }
    }
}
