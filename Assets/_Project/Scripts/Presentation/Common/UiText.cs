using System;
using System.Collections.Generic;
using System.Globalization;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Game;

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
        private const string LevelTagFormat = "Nv {0}";
        private const string UnderConstructionTag = "Em obra";
        private const string UpgradingTag = "Melhorando";
        private const string BuildingTitleFormat = "{0} (Nível {1})";
        private const string UpgradeWorkFormat = "Melhorando para o nível {0}: fica pronta amanhã.";
        private const string DailyProductionFormat = "Produz por dia: {0}";
        private const string DailyTrainingFormat = "Treina por dia: {0} tropas";
        private const string UpgradeFormat = "Melhorar: {0}";
        private const string UnitCountFormat = "{0} ×{1}";
        private const string TrainingQueueFormat = "Na fila: {0}";
        private const string ReserveFormat = "Reserva: {0}";
        private const string SoundOnLabel = "Som: ligado";
        private const string SoundOffLabel = "Som: desligado";
        private const string BattleVictory = "Vitória!";
        private const string BattleDefeat = "Derrota!";
        private const string OwnedRegionTitleFormat = "{0} (sua)";
        private const string AttackRegionTitleFormat = "Tentar conquistar {0}?";
        private const string LockedRegionTitleFormat = "{0} (bloqueada)";
        private const string RegionRewardFormat = "Recompensa: {0}";
        private const string GarrisonFormat = "Guarnição: {0}";
        private const string StrongerGarrisonFormat = "Guarnição (+{0}%): {1}";
        private const string RegionConqueredFormat = "{0} agora é sua!";
        private const string RegionHeldFormat = "{0} resistiu ao ataque.";
        private const string SurvivorsFormat = "Voltaram à reserva: {0}";
        private const string LossesFormat = "Perdas: {0}";
        private const string DailyIncomeRewardFormat = "+{0} {1}/dia";
        private const string UnitUnlockRewardFormat = "Libera {0}";
        private const string EnemyBonusFormat = "Mouros +{0}%";
        private const string BattleSpeedFormat = "{0}x";
        private const string EnemyGrowthInDaysFormat = "{0} · mais fortes em {1} dias";
        private const string EnemyGrowthTomorrowFormat = "{0} · mais fortes amanhã";
        private const string EnemyGrowthFinalFormat = "{0} (força máxima)";
        private const string GameVictoryTitle = "Portugal é seu!";
        private const string GameDefeatTitle = "Derrota";
        private const string GameVictoryDetailsFormat =
            "Você conquistou as {0} regiões em {1} dias.\nAfonso Henriques é o primeiro rei de Portugal.";
        private const string GameDefeatDetailsFormat =
            "Os {2} dias acabaram com {0} de {1} regiões conquistadas.\nOs Mouros resistiram desta vez.";

        // Percentages are whole numbers (100 = the base strength of the Moors).
        private const int BaseStrengthPercent = 100;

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

        public static string EnemyName => "Mouros";

        public static string Day(int day, int totalDays)
        {
            return string.Format(DayFormat, day, totalDays);
        }

        public static string Resource(ResourceType type, int amount)
        {
            return string.Format(ResourceFormat, ResourceName(type), amount);
        }

        /// <summary>The amount alone, shown next to the resource's icon: "150".</summary>
        public static string ResourceAmount(int amount)
        {
            return amount.ToString(CultureInfo.InvariantCulture);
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

        /// <summary>
        /// The small tag under a building drawn with its sprite: the picture already says which building it is.
        /// </summary>
        public static string BuildingLevelTag(int level, BuildingStatus status)
        {
            return status switch
            {
                BuildingStatus.Ready => string.Format(LevelTagFormat, level),
                BuildingStatus.UnderConstruction => UnderConstructionTag,
                BuildingStatus.Upgrading => UpgradingTag,
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Building status has no tag.")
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

        /// <summary>"1x", "2x": the label of the speed button of a battle (GDD §4).</summary>
        public static string BattleSpeed(int multiplier)
        {
            return string.Format(BattleSpeedFormat, multiplier);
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

        /// <summary>"Guarnição: Infante ×2, Arqueiro ×1": the estimated strength of a region at the base strength.</summary>
        public static string Garrison(IReadOnlyList<string> unitCounts)
        {
            return Garrison(unitCounts, BaseStrengthPercent);
        }

        /// <summary>
        /// "Guarnição (+20%): Infante ×4, Arqueiro ×2": the estimated strength of a region with the strength of the day
        /// ("Guarnição: ..." at the base strength).
        /// </summary>
        public static string Garrison(IReadOnlyList<string> unitCounts, int strengthPercent)
        {
            if (unitCounts == null)
            {
                throw new ArgumentNullException(nameof(unitCounts));
            }

            if (unitCounts.Count == 0)
            {
                return EmptyGarrison;
            }

            string list = string.Join(ListSeparator, unitCounts);
            int bonus = strengthPercent - BaseStrengthPercent;
            return bonus > 0 ? string.Format(StrongerGarrisonFormat, bonus, list) : string.Format(GarrisonFormat, list);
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

        /// <summary>"Mouros" at the base strength, "Mouros +10%" after they grow.</summary>
        private static string EnemyStrength(int strengthPercent)
        {
            int bonus = strengthPercent - BaseStrengthPercent;
            return bonus > 0 ? string.Format(EnemyBonusFormat, bonus) : EnemyName;
        }

        /// <summary>"+10 Madeira/dia": a region reward that adds a resource to every day (GDD §5).</summary>
        public static string DailyIncomeReward(ResourceType type, int amount)
        {
            return string.Format(DailyIncomeRewardFormat, amount, ResourceName(type));
        }

        /// <summary>"Libera Machadeiro": a region reward that unlocks a troop in the barracks (GDD §5).</summary>
        public static string UnitUnlockReward(string unitName)
        {
            return string.Format(UnitUnlockRewardFormat, unitName);
        }

        /// <summary>"+5 Ouro/dia, Libera Cavaleiro": every reward of a region, or empty when it gives nothing.</summary>
        public static string RewardList(IReadOnlyList<string> rewards)
        {
            if (rewards == null)
            {
                throw new ArgumentNullException(nameof(rewards));
            }

            return string.Join(ListSeparator, rewards);
        }

        /// <summary>
        /// "Mouros · mais fortes em 10 dias", "Mouros +10% · mais fortes amanhã": the enemy growth countdown of the HUD.
        /// </summary>
        public static string EnemyGrowthCountdown(int strengthPercent, int daysLeft)
        {
            string strength = EnemyStrength(strengthPercent);
            return daysLeft == 1
                ? string.Format(EnemyGrowthTomorrowFormat, strength)
                : string.Format(EnemyGrowthInDaysFormat, strength, daysLeft);
        }

        /// <summary>
        /// "Mouros +50% (força máxima)": the Moors will not grow again in this campaign ("Mouros" when they never grew).
        /// </summary>
        public static string EnemyGrowthFinal(int strengthPercent)
        {
            return strengthPercent > BaseStrengthPercent
                ? string.Format(EnemyGrowthFinalFormat, EnemyStrength(strengthPercent))
                : EnemyName;
        }

        /// <summary>The title of the end of the game screen (GDD §12).</summary>
        public static string GameOverTitle(GameOutcome outcome)
        {
            switch (outcome)
            {
                case GameOutcome.Victory:
                    return GameVictoryTitle;
                case GameOutcome.Defeat:
                    return GameDefeatTitle;
                default:
                    throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "The campaign has not ended.");
            }
        }

        /// <summary>"Você conquistou as 11 regiões em 37 dias." plus the closing line.</summary>
        public static string GameOverVictoryDetails(int regionCount, int days)
        {
            return string.Format(GameVictoryDetailsFormat, regionCount, days);
        }

        /// <summary>"Os 60 dias acabaram com 7 de 11 regiões conquistadas." plus the closing line.</summary>
        public static string GameOverDefeatDetails(int ownedRegions, int regionCount, int totalDays)
        {
            return string.Format(GameDefeatDetailsFormat, ownedRegions, regionCount, totalDays);
        }

        public static string Lines(IReadOnlyList<string> lines)
        {
            return string.Join(LineSeparator, lines);
        }

        /// <summary>The label of the sound button: "Som: ligado" / "Som: desligado".</summary>
        public static string SoundToggle(bool isOn)
        {
            return isOn ? SoundOnLabel : SoundOffLabel;
        }
    }
}
