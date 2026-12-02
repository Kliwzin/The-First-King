using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    /// <summary>
    /// Test helper: the headers of the three content tables and rows from doc 03, as text, to build small tables.
    /// </summary>
    internal static class TestTables
    {
        public const string UnitsHeader =
            "Asset;Folder;DisplayName;Class;MaxHealth;Damage;AttackRange;MinAttackRange;AreaRadius;IsStationary;" +
            "MoveTicks;AttackTicks;ChargeDamagePercent;Wood;Stone;Food;Gold;" +
            "VsLightInfantry;VsHeavyInfantry;VsRanged;VsCavalry;VsSiege";

        // Doc 03: Cavaleiro (charge ×2, ×1,5 vs Atirador, 40 C + 40 O).
        public const string CavaleiroRow = "Cavaleiro;;Cavaleiro;Cavalry;150;16;1;1;0;0;1;2;200;;;40;40;;;150;;";

        // Doc 03: Infante mouro, no cost, no counter; the empty cells at the end are left out, as a text editor may do.
        public const string InfanteMouroRow = "InfanteMouro;Mouros;Infante;LightInfantry;80;9;1;1;0;0;2;2;100";

        // Doc 03: Arqueiro mouro, ranged (4), ×1,5 vs Inf. Leve.
        public const string ArqueiroMouroRow = "ArqueiroMouro;Mouros;Arqueiro;Ranged;50;8;4;1;0;0;2;2;100;;;;;150";

        // Doc 03: Manganela (area 3×3, range 2–6, stationary, 20 M + 30 C + 50 O).
        public const string ManganelaRow = "Manganela;;Manganela;Siege;50;25;6;2;1;1;1;5;100;20;;30;50";

        public const string GarrisonsHeader = "Region;InfanteMouro;ArqueiroMouro";

        public const string RewardsHeader = "Region;Wood;Stone;Food;Gold;UnlockedUnits";

        public static CsvTable Units(params string[] rows)
        {
            return Table("Units.csv", UnitsHeader, rows);
        }

        public static CsvTable Garrisons(params string[] rows)
        {
            return Table("Garrisons.csv", GarrisonsHeader, rows);
        }

        public static CsvTable Rewards(params string[] rows)
        {
            return Table("Rewards.csv", RewardsHeader, rows);
        }

        public static CsvTable Table(string name, string header, params string[] rows)
        {
            return CsvTable.Parse(name, header + "\n" + string.Join("\n", rows));
        }
    }
}
