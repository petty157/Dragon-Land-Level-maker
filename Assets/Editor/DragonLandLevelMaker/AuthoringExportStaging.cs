using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace DragonLand.LevelMaker
{
    internal static class AuthoringExportStaging
    {
        internal static string Prepare(Scene source, bool allowUnsavedSnapshot = false)
        {
            ObjectLibraryBuilder.Pause();
            if (ObjectLibraryBuilder.Busy || !Paths.UserScene(source.path) || (source.isDirty && !allowUnsavedSnapshot)) throw new InvalidOperationException("Save one editing copy before exporting.");
            string path = "Assets/LevelMaker/ExportStaging/" + Guid.NewGuid().ToString("N") + "/" + Path.GetFileName(source.path);
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(path)));
            if (!EditorSceneManager.SaveScene(source, path, true)) throw new IOException("Could not create the export snapshot.");
            string text = File.ReadAllText(Paths.Full(path)); var removed = new HashSet<string>();
            string level = AssetDatabase.AssetPathToGUID("Assets/Scripts/PrivateLevelMaker/DL_LevelMakerLevel.cs"), element = AssetDatabase.AssetPathToGUID("Assets/Scripts/PrivateLevelMaker/DL_LevelMakerElement.cs");
            text = Regex.Replace(text, @"(?ms)^--- !u!(\d+) &(-?\d+)[^\n]*\n.*?(?=^--- !u!|\z)", delegate(Match document)
            {
                if (document.Groups[1].Value == "114" && (document.Value.Contains("guid: " + level) || document.Value.Contains("guid: " + element))) { removed.Add(document.Groups[2].Value); return ""; }
                return document.Value;
            });
            text = Regex.Replace(text, @"(?m)^\s*- component: \{fileID: (-?\d+)\}\r?\n", delegate(Match component) { return removed.Contains(component.Groups[1].Value) ? "" : component.Value; });
            Paths.Backup(path); File.WriteAllText(Paths.Full(path), text);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            return path;
        }
    }
}
