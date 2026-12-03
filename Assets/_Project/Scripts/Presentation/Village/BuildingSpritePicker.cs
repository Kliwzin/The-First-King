using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Which picture a building shows on the village grid, by level and status (Arte, bloco 1):
    /// a new copy being built shows the construction picture; otherwise the picture of its level, or of the
    /// nearest level below that has one (a level without its own art keeps the look of the level before).
    /// No picture = the placeholder. An upgrade shows the current level, faded by the board.
    /// </summary>
    /// <remarks>
    /// Generic so the rule is tested without Unity sprites; the game uses it with <c>Sprite</c>.
    /// A null element means "no picture".
    /// </remarks>
    public static class BuildingSpritePicker
    {
        /// <param name="levelPictures">One element per level, element 0 = level 1; an element may be null.</param>
        /// <param name="underConstructionPicture">The picture of a copy being built; may be null.</param>
        /// <param name="level">The building's current level (1 or more).</param>
        /// <param name="status">The building's status.</param>
        /// <returns>The picture to show, or null for the placeholder.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="levelPictures"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="level"/> is below 1.</exception>
        public static T Pick<T>(IReadOnlyList<T> levelPictures, T underConstructionPicture, int level, BuildingStatus status)
            where T : class
        {
            if (levelPictures == null)
            {
                throw new ArgumentNullException(nameof(levelPictures));
            }

            if (level < Building.FirstLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level, "Levels start at 1.");
            }

            if (status == BuildingStatus.UnderConstruction)
            {
                return underConstructionPicture;
            }

            for (int candidate = Math.Min(level, levelPictures.Count); candidate >= Building.FirstLevel; candidate--)
            {
                T picture = levelPictures[candidate - Building.FirstLevel];
                if (picture != null)
                {
                    return picture;
                }
            }

            return null;
        }
    }
}
