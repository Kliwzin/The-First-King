using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Menu <c>The First King → Content</c>: runs the <see cref="ContentImporter"/> and shows what it did.
    /// </summary>
    internal static class ContentMenu
    {
        private const string MenuFolder = "The First King/Content/";
        private const string ImportItem = MenuFolder + "Import Content Tables";
        private const string RelayoutItem = MenuFolder + "Re-layout All Garrisons";
        private const string DialogTitle = "The First King — Content";

        [MenuItem(ImportItem)]
        private static void Import()
        {
            Run(relayoutAllGarrisons: false);
        }

        [MenuItem(RelayoutItem)]
        private static void RelayoutAll()
        {
            bool confirmed = EditorUtility.DisplayDialog(
                DialogTitle,
                "Import the tables and lay out EVERY garrison again by the rule, even those whose troops did not change.\n\n" +
                "Tiles moved by hand in the Inspector will be lost.",
                "Re-layout all",
                "Cancel");
            if (confirmed)
            {
                Run(relayoutAllGarrisons: true);
            }
        }

        // Assets must not change while the game runs: both items are greyed out in Play Mode.
        [MenuItem(ImportItem, true)]
        [MenuItem(RelayoutItem, true)]
        private static bool CanRun()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        private static void Run(bool relayoutAllGarrisons)
        {
            try
            {
                string report = ContentImporter.Import(relayoutAllGarrisons);
                Debug.Log($"Content imported.\n{report}");
                EditorUtility.DisplayDialog(DialogTitle, $"Content imported.\n\n{report}", "OK");
            }
            catch (FormatException exception)
            {
                Fail($"{exception.Message}\n\nNothing was changed. Fix the table and run it again.");
            }
            catch (IOException exception)
            {
                // Typically the table is open in Excel, which locks the file.
                Fail($"{exception.Message}\n\nIs the table open in Excel? Close it and run again. Nothing was changed.");
            }
        }

        private static void Fail(string message)
        {
            Debug.LogError($"Content not imported. {message}");
            EditorUtility.DisplayDialog(DialogTitle, $"Content not imported.\n\n{message}", "OK");
        }
    }
}
