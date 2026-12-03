using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Menu <c>The First King → Art</c>: runs the <see cref="ArtImporter"/> and shows what it did.
    /// </summary>
    internal static class ArtMenu
    {
        private const string ImportItem = "The First King/Art/Import Art Tables";
        private const string DialogTitle = "The First King — Art";

        [MenuItem(ImportItem)]
        private static void Import()
        {
            try
            {
                string report = ArtImporter.Import();
                Debug.Log($"Art imported.\n{report}");
                EditorUtility.DisplayDialog(DialogTitle, $"Art imported.\n\n{report}", "OK");
            }
            catch (FormatException exception)
            {
                Fail($"{exception.Message}\n\nNothing was changed. Fix it and run again.");
            }
            catch (IOException exception)
            {
                // Typically the table is open in Excel, which locks the file.
                Fail($"{exception.Message}\n\nIs the table open in Excel? Close it and run again. Nothing was changed.");
            }
        }

        // Assets must not change while the game runs: the item is greyed out in Play Mode.
        [MenuItem(ImportItem, true)]
        private static bool CanImport()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        private static void Fail(string message)
        {
            Debug.LogError($"Art not imported. {message}");
            EditorUtility.DisplayDialog(DialogTitle, $"Art not imported.\n\n{message}", "OK");
        }
    }
}
