using System;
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
    }
}
