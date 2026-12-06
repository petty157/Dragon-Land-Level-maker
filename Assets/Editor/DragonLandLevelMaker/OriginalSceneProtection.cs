using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    // Source scenes remain reference data. Editable scenes live in UserLevels.
    internal static class OriginalSceneProtection
    {
        static readonly string[] Roots = {
            "Assets/LevelMaker/ConvertedLevels",
            "Assets/LevelMaker/RecoveredOriginal/Scenes",
            "Assets/LevelMaker/Templates"
        };

        internal static bool IsOriginalScene(string path)
        {
            if (String.IsNullOrEmpty(path)) return false;
            path = path.Replace('\\', '/');
            if (!path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".unity.meta", StringComparison.OrdinalIgnoreCase)) return false;
            foreach (string root in Roots)
                if (path.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        internal static bool ProtectsLocation(string path)
        {
            if (String.IsNullOrEmpty(path)) return false;
            path = path.Replace('\\', '/').TrimEnd('/');
            if (IsOriginalScene(path)) return true;
            foreach (string root in Roots)
                if (String.Equals(path, root, StringComparison.OrdinalIgnoreCase) ||
                    root.StartsWith(path + "/", StringComparison.OrdinalIgnoreCase)) return true;
            // Moving/deleting a source subdirectory would also move/delete its scenes.
            foreach (string root in Roots)
                if (path.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase) &&
                    Directory.Exists(Paths.Full(path))) return true;
            return false;
        }

        internal static void LockImportedScene(string path)
        {
            if (!IsOriginalScene(path) || !path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase)) return;
            Paths.AssertProject();
            string full = Paths.Full(path);
            Paths.NoLinks(full);
            if (!Paths.Inside(full, Application.dataPath)) throw new IOException("Original scene is outside this project's Assets.");
            if (!File.Exists(full)) return;
            FileAttributes attributes = File.GetAttributes(full);
            if ((attributes & FileAttributes.ReadOnly) == 0)
                File.SetAttributes(full, attributes | FileAttributes.ReadOnly);
        }
    }

    internal sealed class PreserveOriginalSceneLocations : UnityEditor.AssetModificationProcessor
    {
        static AssetDeleteResult OnWillDeleteAsset(string path, RemoveAssetOptions options)
        {
            if (!OriginalSceneProtection.ProtectsLocation(path)) return AssetDeleteResult.DidNotDelete;
            Debug.LogWarning("Original level preserved. Delete an editable copy under UserLevels instead: " + path);
            return AssetDeleteResult.FailedDelete;
        }

        static AssetMoveResult OnWillMoveAsset(string source, string destination)
        {
            if (!OriginalSceneProtection.ProtectsLocation(source) && !OriginalSceneProtection.ProtectsLocation(destination))
                return AssetMoveResult.DidNotMove;
            Debug.LogWarning("Original level preserved. Move or rename an editable copy under UserLevels instead: " + source);
            return AssetMoveResult.FailedMove;
        }
    }

    internal sealed class LockNewOriginalScenes : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            foreach (string path in imported) OriginalSceneProtection.LockImportedScene(path);
        }
    }
}
