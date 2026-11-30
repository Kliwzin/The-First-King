using TheFirstKing.Domain.Combat;

namespace TheFirstKing.Tests.EditMode.Combat
{
    /// <summary>
    /// Hand-written fake: battle settings each test sets directly. Defaults are the doc 03 numbers.
    /// </summary>
    internal sealed class FakeBattleSettings : IBattleSettings
    {
        public FakeBattleSettings(
            int gridWidth = TestBattle.GridWidth,
            int gridHeight = TestBattle.GridHeight,
            int tickLimit = TestBattle.TickLimit,
            int attackerDeployColumns = TestBattle.DeployColumns,
            int defenderDeployColumns = TestBattle.DeployColumns)
        {
            BattleGridWidth = gridWidth;
            BattleGridHeight = gridHeight;
            BattleTickLimit = tickLimit;
            AttackerDeployColumns = attackerDeployColumns;
            DefenderDeployColumns = defenderDeployColumns;
        }

        public int BattleGridWidth { get; }

        public int BattleGridHeight { get; }

        public int BattleTickLimit { get; }

        public int AttackerDeployColumns { get; }

        public int DefenderDeployColumns { get; }
    }
}
