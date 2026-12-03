using System;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Where the art lives and how the art tables point to it: a path relative to <see cref="ArtFolder"/>,
    /// written with '/' (e.g. <c>Units/Player/portugues_soldado.png</c>).
    /// </summary>
    public static class ArtPaths
    {
        /// <summary>The project's art folder (GDD §13, doc 02 §3); the PixelArtSprite preset applies here.</summary>
        public const string ArtFolder = "Assets/_Project/Art";

        private const string PngExtension = ".png";
        private const string ParentFolder = "..";

        /// <summary>
        /// Turns a path written in an art table into the asset path of the image.
        /// </summary>
        /// <param name="relativePath">Path from <see cref="ArtFolder"/>; '\' is accepted and turned into '/'.</param>
        /// <returns>The asset path, e.g. <c>Assets/_Project/Art/Units/Player/portugues_soldado.png</c>.</returns>
        /// <exception cref="ArgumentException">Thrown when the path is not valid (see <see cref="TryToAssetPath"/>).</exception>
        public static string ToAssetPath(string relativePath)
        {
            if (!TryToAssetPath(relativePath, out string assetPath, out string problem))
            {
                throw new ArgumentException(problem, nameof(relativePath));
            }

            return assetPath;
        }

        /// <summary>
        /// Like <see cref="ToAssetPath"/>, but says what is wrong instead of throwing: the path is empty, starts at a
        /// drive or at the root, has an empty folder name or a "..", or is not a PNG.
        /// </summary>
        public static bool TryToAssetPath(string relativePath, out string assetPath, out string problem)
        {
            assetPath = null;
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                problem = "the path is empty.";
                return false;
            }

            string path = relativePath.Trim().Replace('\\', '/');
            if (path.StartsWith("/", StringComparison.Ordinal) || path.Contains(":"))
            {
                problem = $"'{relativePath}' must be written from {ArtFolder} (e.g. Units/Player/portugues_soldado.png).";
                return false;
            }

            foreach (string part in path.Split('/'))
            {
                if (part.Length == 0 || part == ParentFolder)
                {
                    problem = $"'{relativePath}' has an empty folder name or a '..'; write it from {ArtFolder}.";
                    return false;
                }
            }

            if (!path.EndsWith(PngExtension, StringComparison.OrdinalIgnoreCase))
            {
                problem = $"'{relativePath}' is not a .png file.";
                return false;
            }

            assetPath = $"{ArtFolder}/{path}";
            problem = null;
            return true;
        }
    }
}
