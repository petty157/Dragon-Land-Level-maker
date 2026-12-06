using System;
using UnityEditor;
namespace DragonLand.LevelMaker
{
    // Keep the private name index across Play reloads. Imported source changes still
    // invalidate it; owned level/library/staging assets are intentionally not indexed.
    internal sealed class DirectAssetIndexInvalidation : AssetPostprocessor
    {
        static bool Relevant(string path)
        {
            if (!path.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase)) return false;
            if (path.StartsWith("Assets/LevelMaker/", StringComparison.OrdinalIgnoreCase) || path.StartsWith("Assets/Plugins/", StringComparison.OrdinalIgnoreCase)) return false;
            string extension = System.IO.Path.GetExtension(path).ToLowerInvariant();
            if (extension == ".cs" || extension == ".js" || extension == ".dll" || extension == ".boo" || extension == ".meta") return false;
            Type type = AssetDatabase.GetMainAssetTypeAtPath(path);
            // Preferences and other ScriptableObjects are not members of the index.
            return type == null || typeof(UnityEngine.GameObject).IsAssignableFrom(type) || typeof(UnityEngine.Texture).IsAssignableFrom(type) || typeof(UnityEngine.Material).IsAssignableFrom(type) || typeof(UnityEngine.TextAsset).IsAssignableFrom(type);
        }
        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            foreach (string[] paths in new string[][] { imported, deleted, moved, movedFrom })
                foreach (string path in paths) if (Relevant(path) && (paths != imported || !DL_EditorDirectAssetLoader.IndexContainsAssetPath(path))) { string locator = System.IO.Path.Combine(Paths.Work, "Reports/object-editor-current.txt");
                    if (System.IO.File.Exists(locator)) System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.File.ReadAllText(locator).Trim(), "direct-index-invalidations.txt"), DateTime.UtcNow.ToString("o") + " " + path + "\n");
                    DL_EditorDirectAssetLoader.InvalidateIndex(); return; }
        }
    }
}
