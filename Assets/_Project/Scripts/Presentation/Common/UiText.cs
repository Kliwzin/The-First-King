using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Every player-facing text built in code lives here, so the Portuguese copy
    /// can be reviewed and changed in a single place.
    /// </summary>
    public static class UiText
    {
        private const string DayFormat = "Dia {0}/{1}";
        private const string ResourceFormat = "{0}: {1}";
        private const string AmountFormat = "{0} {1}";
        private const string ListSeparator = ", ";
        private const string LineSeparator = "\n";
        private const string NameAndCostFormat = "{0}\n{1}";
        private const string AlreadyBuiltFormat = "{0}\n(já existe)";
        private const string MarkerReadyFormat = "{0}\nNv {1}";
        private const string MarkerUnderConstructionFormat = "{0}\nEm obra";
        private const string MarkerUpgradingFormat = "{0}\nMelhorando";
        private const string BuildingTitleFormat = "{0} (Nível {1})";
        private const string UpgradeWorkFormat = "Melhorando para o nível {0}: fica pronta amanhã.";
        private const string DailyProductionFormat = "Produz por dia: {0}";
        private const string DailyTrainingFormat = "Treina por dia: {0} tropas";
        private const string UpgradeFormat = "Melhorar: {0}";
        private const string UnitCountFormat = "{0} ×{1}";
        private const string TrainingQueueFormat = "Na fila: {0}";
        private const string ReserveFormat = "Reserva: {0}";
        private const string BattleVictory = "Vitória!";
        private const string BattleDefeat = "Derrota!";
        private const string OwnedRegionTitleFormat = "{0} (sua)";
        private const string AttackRegionTitleFormat = "Tentar conquistar {0}?";
        private const string LockedRegionTitleFormat = "{0} (bloqueada)";
        private const string RegionRewardFormat = "Recompensa: {0}";
        private const string GarrisonFormat = "Guarnição: {0}";
        private const string RegionConqueredFormat = "{0} agora é sua!";
        private const string RegionHeldFormat = "{0} resistiu ao ataque.";
        private const string SurvivorsFormat = "Voltaram à reserva: {0}";
        private const string LossesFormat = "Perdas: {0}";

        // A battle tile is 32 px wide: only the first letters of a troop's name fit on its placeholder.
        private const int BattleUnitLabelLength = 3;

        public static string FreeOfCharge => "Grátis";

        public static string ConstructionWork => "Em obra: fica pronta amanhã.";

        public static string NoDailyOutput => "Não produz nada.";

        public static string MaxLevelReached => "Nível máximo";

        public static string UpgradeBlockedByWork => "Em obra";

        public static string EmptyTrainingQueue => "Na fila: nenhuma tropa";

        public static string EmptyReserve => "Reserva: vazia";

        public static string NoRegionReward => "Recompensa: nenhuma";

        public static string EmptyGarrison => "Guarnição: ninguém";

        public static string LockedRegionDetails => "Conquiste uma região vizinha para poder atacar esta.";

        public static string NoTroopsToAttack => "Sem tropas na reserva: treine no Quartel.";

        public static string NoSurvivors => "Voltaram à reserva: ninguém";

        public static string NoLosses => "Perdas: nenhuma";

        public static string Day(int day, int totalDays)
        {
            return string.Format(DayFormat, day, totalDays);
        }

        public static string Resource(ResourceType type, int amount)
        {
            return string.Format(ResourceFormat, ResourceName(type), amount);
        }

        public static string ResourceName(ResourceType type)
        {
            return type switch
            {
                ResourceType.Wood => "Madeira",
                ResourceType.Stone => "Pedra",
                ResourceType.Food => "Comida",
                ResourceType.Gold => "Ouro",
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Resource has no display name.")
            };
        }

        /// <summary>"40 Madeira, 20 Pedra", or "Grátis" for an empty cost.</summary>
        public static string Cost(ResourceCost cost)
        {
            if (cost == null)
            {
                throw new ArgumentNullException(nameof(cost));
            }

            return cost.Amounts.Count == 0 ? FreeOfCharge : Amounts(cost.Amounts);
        }

        /// <summary>"25 Comida, 10 Ouro".</summary>
        public static string Amounts(IReadOnlyList<ResourceAmount> amounts)
        {
            if (amounts == null)
            {
                throw new ArgumentNullException(nameof(amounts));
            }

            var parts = new string[amounts.Count];
            for (int i = 0; i < amounts.Count; i++)
            {
                parts[i] = string.Format(AmountFormat, amounts[i].Amount, ResourceName(amounts[i].Type));
            }

            return string.Join(ListSeparator, parts);
        }

        public static string BuildOption(string buildingName, ResourceCost cost)
        {
            return string.Format(NameAndCostFormat, buildingName, Cost(cost));
        }

        public static string BuildOptionAlreadyBuilt(string buildingName)
        {
            return string.Format(AlreadyBuiltFormat, buildingName);
        }

        /// <summary>The short label drawn over a building on the village grid.</summary>
        public static string BuildingMarker(string buildingName, int level, BuildingStatus status)
        {
            return status switch
            {
                BuildingStatus.Ready => string.Format(MarkerReadyFormat, buildingName, level),
                BuildingStatus.UnderConstruction => string.Format(MarkerUnderConstructionFormat, buildingName),
                BuildingStatus.Upgrading => string.Format(MarkerUpgradingFormat, buildingName),
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Building status has no label.")
            };
        }

        public static string BuildingTitle(string buildingName, int level)
        {
            return string.Format(BuildingTitleFormat, buildingName, level);
        }

        public static string UpgradeWork(int targetLevel)
        {
            return string.Format(UpgradeWorkFormat, targetLevel);
        }

        public static string DailyProduction(IReadOnlyList<ResourceAmount> amounts)
        {
            return string.Format(DailyProductionFormat, Amounts(amounts));
        }

        public static string DailyTraining(int capacity)
        {
            return string.Format(DailyTrainingFormat, capacity);
        }

        public static string Upgrade(ResourceCost cost)
        {
            return string.Format(UpgradeFormat, Cost(cost));
        }

        public static string TrainOption(string unitName, ResourceCost cost)
        {
            return string.Format(NameAndCostFormat, unitName, Cost(cost));
        }

        /// <summary>"Espadachim ×4".</summary>
        public static string UnitCount(string unitName, int count)
        {
            return string.Format(UnitCountFormat, unitName, count);
        }

        public static string TrainingQueue(IReadOnlyList<string> unitCounts)
        {
            return unitCounts.Count == 0 ? EmptyTrainingQueue : string.Format(TrainingQueueFormat, string.Join(ListSeparator, unitCounts));
        }

        public static string Reserve(IReadOnlyList<string> unitCounts)
        {
            return unitCounts.Count == 0 ? EmptyReserve : string.Format(ReserveFormat, string.Join(ListSeparator, unitCounts));
        }

        /// <summary>The title of the result panel (the player always attacks).</summary>
        public static string BattleResult(BattleOutcome outcome)
        {
            switch (outcome)
            {
                case BattleOutcome.AttackerVictory:
                    return BattleVictory;
                case BattleOutcome.DefenderVictory:
                    return BattleDefeat;
                default:
                    throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "The battle has not ended.");
            }
        }

        /// <summary>"Esp" for "Espadachim": the label of a troop's placeholder on the battle grid.</summary>
        public static string BattleUnitLabel(string unitName)
        {
            if (unitName == null)
            {
                throw new ArgumentNullException(nameof(unitName));
            }

            return unitName.Length <= BattleUnitLabelLength ? unitName : unitName.Substring(0, BattleUnitLabelLength);
        }

        /// <summary>The title of the panel of one of the player's regions: "Porto (sua)".</summary>
        public static string OwnedRegionTitle(string regionName)
        {
            return string.Format(OwnedRegionTitleFormat, regionName);
        }

        /// <summary>The title of the panel of a region that can be attacked (GDD §5): "Tentar conquistar Porto?".</summary>
        public static string AttackRegionTitle(string regionName)
        {
            return string.Format(AttackRegionTitleFormat, regionName);
        }

        public static string LockedRegionTitle(string regionName)
        {
            return string.Format(LockedRegionTitleFormat, regionName);
        }

        /// <summary>"Recompensa: +5 Ouro/dia", or "Recompensa: nenhuma" for an empty text.</summary>
        public static string RegionReward(string rewardText)
        {
            return string.IsNullOrEmpty(rewardText) ? NoRegionReward : string.Format(RegionRewardFormat, rewardText);
        }

        /// <summary>"Guarnição: Infante ×2, Arqueiro ×1": the estimated strength of a region.</summary>
        public static string Garrison(IReadOnlyList<string> unitCounts)
        {
            return unitCounts.Count == 0 ? EmptyGarrison : string.Format(GarrisonFormat, string.Join(ListSeparator, unitCounts));
        }

        /// <summary>"Porto agora é sua!": the first line of the result panel after a victory.</summary>
        public static string RegionConquered(string regionName)
        {
            return string.Format(RegionConqueredFormat, regionName);
        }

        /// <summary>"Porto resistiu ao ataque.": the first line of the result panel after a defeat.</summary>
        public static string RegionHeld(string regionName)
        {
            return string.Format(RegionHeldFormat, regionName);
        }

        /// <summary>"Voltaram à reserva: Espadachim ×3", or "ninguém".</summary>
        public static string Survivors(IReadOnlyList<string> unitCounts)
        {
            return unitCounts.Count == 0 ? NoSurvivors : string.Format(SurvivorsFormat, string.Join(ListSeparator, unitCounts));
        }

        /// <summary>"Perdas: Arqueiro ×1", or "nenhuma".</summary>
        public static string Losses(IReadOnlyList<string> unitCounts)
        {
            return unitCounts.Count == 0 ? NoLosses : string.Format(LossesFormat, string.Join(ListSeparator, unitCounts));
        }

        public static string Lines(IReadOnlyList<string> lines)
        {
            return string.Join(LineSeparator, lines);
        }
    }
}
