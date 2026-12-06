using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace DragonLand.LevelMaker
{
    // Protect source dependencies as well as scene files. UserAssets stays writable.
    internal static class SourceAssetProtection
    {
        static readonly string[] Roots = { "Assets/LevelMaker/ConvertedAssets", "Assets/LevelMaker/ConvertedLevels", "Assets/LevelMaker/RecoveredOriginal", "Assets/LevelMaker/Templates" };
        internal static bool IsProtected(string path)
        {
            if (String.IsNullOrEmpty(path)) return false; path = path.Replace('\\', '/').TrimEnd('/');
            foreach (string root in Roots) if (path == root || path.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase)) return true;
            const string supplements="Assets/LevelMaker/EnvironmentLibrary/";
            if(path.StartsWith(supplements,StringComparison.OrdinalIgnoreCase))
            {
                string generation=path.Substring(supplements.Length).Split('/')[0];
                if(File.Exists(Path.Combine(Paths.Work,"Reports/ProtectedSupplements/"+generation+".txt")))return true;
            }
            return path.StartsWith(ObjectLibrary.Root + "/", StringComparison.OrdinalIgnoreCase) &&
                path != ObjectLibrary.CatalogPath && path != ObjectLibrary.CatalogPath + ".meta" &&
                File.Exists(Path.Combine(Paths.Work, "Reports/object-library-protected.txt"));
        }
        internal static bool ProtectsLocation(string path)
        {
            if (IsProtected(path)) return true;
            path = path.Replace('\\', '/').TrimEnd('/');
            foreach (string root in Roots) if (root.StartsWith(path + "/", StringComparison.OrdinalIgnoreCase)) return true;
            return ObjectLibrary.Root.StartsWith(path + "/", StringComparison.OrdinalIgnoreCase) || "Assets/LevelMaker/EnvironmentLibrary".StartsWith(path + "/", StringComparison.OrdinalIgnoreCase);
        }
    }
    internal sealed class PreserveSourceAssets : AssetModificationProcessor
    {
        static string[] OnWillSaveAssets(string[] paths)
        {
            var accepted = new System.Collections.Generic.List<string>();
            foreach (string path in paths)
                if (SourceAssetProtection.IsProtected(path) && File.Exists(Paths.Full(path))) Debug.LogWarning("Source asset preserved. Change an owned copy in UserAssets: " + path);
                else accepted.Add(path);
            return accepted.ToArray();
        }
        static AssetDeleteResult OnWillDeleteAsset(string path, RemoveAssetOptions options)
        { if (!SourceAssetProtection.ProtectsLocation(path)) return AssetDeleteResult.DidNotDelete; Debug.LogWarning("Source asset preserved: " + path); return AssetDeleteResult.FailedDelete; }
        static AssetMoveResult OnWillMoveAsset(string source, string destination)
        { if (!SourceAssetProtection.ProtectsLocation(source) && !SourceAssetProtection.ProtectsLocation(destination)) return AssetMoveResult.DidNotMove; Debug.LogWarning("Source asset preserved: " + source); return AssetMoveResult.FailedMove; }
    }
}
