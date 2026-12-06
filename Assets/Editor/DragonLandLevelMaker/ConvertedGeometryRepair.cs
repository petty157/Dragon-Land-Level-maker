using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    internal static class ConvertedGeometryRepair
    {
        static readonly Regex Documents = new Regex(@"(?ms)^--- !u!(\d+) &(-?\d+)[^\r\n]*\r?\n.*?(?=^--- !u!|\z)");
        static readonly Regex Owner = new Regex(@"m_GameObject: \{fileID: (-?\d+)\}");
        static readonly Regex MeshReference = new Regex(@"m_Mesh: (\{[^\r\n]+\})");
        static readonly Regex Subsets = new Regex(@"(?m)^  m_SubsetIndices: ([0-9a-fA-F]+)[ \t]*\r?\n");
        static readonly Regex Batch = new Regex(@"(?m)^  m_StaticBatchInfo:\r?\n    firstSubMesh: (\d+)\r?\n    subMeshCount: (\d+)[ \t]*\r?\n");
        sealed class Range { internal long owner; internal string mesh; internal int first, count; }

        static string Source(ConvertedLevelCatalog.Entry provenance)
        {
            if (provenance == null) return null;
            foreach (ConvertedLevelCatalog.Entry entry in ConvertedLevelCatalog.Entries())
                if (OriginalSceneProtection.IsOriginalScene(entry.assetPath) && entry.sourceContentSha256 == provenance.sourceContentSha256 && entry.originalFilename == provenance.originalFilename)
                {
                    if (Export.Hash(Paths.Full(entry.assetPath)) != entry.sceneSha256) throw new IOException("Protected source differs from its conversion record: " + entry.assetPath);
                    return entry.assetPath;
                }
            return null;
        }
        static Dictionary<long, string> Meshes(string text)
        {
            var meshes = new Dictionary<long, string>();
            foreach (Match doc in Documents.Matches(text))
                if (doc.Groups[1].Value == "33")
                {
                    Match owner = Owner.Match(doc.Value), mesh = MeshReference.Match(doc.Value);
                    if (owner.Success && mesh.Success) meshes[long.Parse(owner.Groups[1].Value)] = mesh.Groups[1].Value;
                }
            return meshes;
        }
        static Dictionary<long, Range> Ranges(string text)
        {
            var ranges = new Dictionary<long, Range>(); var meshes = Meshes(text);
            foreach (Match doc in Documents.Matches(text))
            {
                if (doc.Groups[1].Value != "23") continue;
                Match subsets = Subsets.Match(doc.Value), owner = Owner.Match(doc.Value);
                if (!subsets.Success || !owner.Success) continue;
                string hex = subsets.Groups[1].Value;
                if (hex.Length % 8 != 0) throw new IOException("Invalid original mesh section list.");
                int count = hex.Length / 8, first = -1;
                for (int i = 0; i < count; i++)
                {
                    byte[] bytes = new byte[4]; for (int j = 0; j < 4; j++) bytes[j] = Convert.ToByte(hex.Substring(i * 8 + j * 2, 2), 16);
                    int index = BitConverter.ToInt32(bytes, 0);
                    if (i == 0) first = index;
                    if (index != first + i || index < 0 || index > 65535) throw new IOException("Original mesh sections cannot be represented as one range.");
                }
                long id = long.Parse(owner.Groups[1].Value); string mesh;
                if (!meshes.TryGetValue(id, out mesh)) throw new IOException("Batched source renderer has no mesh filter.");
                ranges.Add(long.Parse(doc.Groups[2].Value), new Range { owner = id, mesh = mesh, first = first, count = count });
            }
            return ranges;
        }
        // Unity 5.6 drops the old m_SubsetIndices list. Restore its exact range
        // in editing copies only; match serialized renderer/owner IDs and mesh.
        internal static int RepairFile(string target, ConvertedLevelCatalog.Entry provenance)
        {
            Paths.AssertProject();
            if (!Paths.UserScene(target)) throw new IOException("Geometry repair is restricted to editing copies.");
            Paths.NoLinks(Paths.Full(target));
            string current=File.ReadAllText(Paths.Full(target)),bound=NativePrefabScriptReferences.Repair(current);int scriptRepair=current==bound?0:1;
            if(scriptRepair!=0){Paths.Backup(target);File.WriteAllText(Paths.Full(target),bound);}
            string source = Source(provenance); if (source == null) return scriptRepair;
            var ranges = Ranges(File.ReadAllText(Paths.Full(source))); if (ranges.Count == 0) return scriptRepair;
            string text = File.ReadAllText(Paths.Full(target)); var meshes = Meshes(text); int changed = 0;
            string repaired = Documents.Replace(text, delegate(Match doc)
            {
                Range range;
                if (doc.Groups[1].Value != "23" || !ranges.TryGetValue(long.Parse(doc.Groups[2].Value), out range)) return doc.Value;
                Match owner = Owner.Match(doc.Value); string mesh;
                if (!owner.Success || long.Parse(owner.Groups[1].Value) != range.owner || !meshes.TryGetValue(range.owner, out mesh) || mesh != range.mesh) return doc.Value;
                Match batch = Batch.Match(doc.Value), subsets = Subsets.Match(doc.Value);
                // A user-assigned nonzero range is already valid authoring data.
                if (batch.Success && int.Parse(batch.Groups[2].Value) != 0) return doc.Value;
                if (!batch.Success && !subsets.Success) return doc.Value;
                string replacement = "  m_StaticBatchInfo:\n    firstSubMesh: " + range.first + "\n    subMeshCount: " + range.count + "\n";
                changed++;
                return batch.Success ? Batch.Replace(doc.Value, replacement, 1) : Subsets.Replace(doc.Value, replacement, 1);
            });
            if (changed == 0) return scriptRepair;
            Paths.Backup(target); File.WriteAllText(Paths.Full(target), repaired);
            Debug.Log("[Level Maker] Restored " + changed + " original mesh section ranges in editing copy: " + target);
            return changed+scriptRepair;
        }
        internal static void EnsureCurrentCopy()
        {
            Scene scene = SceneManager.GetActiveScene(); if (!Paths.UserScene(scene.path)) return;
            ConvertedLevelCatalog.Entry provenance = ConvertedLevelCatalog.Find(scene.path);
            if (provenance != null && provenance.geometryVersion >= 1) return;
            string source = Source(provenance);
            if (source == null) return;
            var sourceMeshes = new HashSet<string>();
            foreach (Range range in Ranges(File.ReadAllText(Paths.Full(source))).Values) sourceMeshes.Add(range.mesh);
            if (sourceMeshes.Count == 0) return;
            foreach (GameObject root in scene.GetRootGameObjects()) foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                MeshFilter filter = renderer.GetComponent<MeshFilter>(); if (filter == null || filter.sharedMesh == null) continue;
                string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(filter.sharedMesh)); bool matched = false;
                foreach (string mesh in sourceMeshes) if (mesh.Contains("guid: " + guid + ",")) { matched = true; break; }
                if (!matched) continue;
                SerializedObject data = new SerializedObject(renderer); SerializedProperty batch = data.FindProperty("m_StaticBatchInfo");
                if (batch == null || batch.FindPropertyRelative("subMeshCount").intValue != 0) continue;
                // SaveAsCopy keeps unsaved edits and leaves the old user file intact.
                ConvertedLevelCatalog.CreateEditableCopy(scene.path); return;
            }
        }
        [MenuItem("Level Maker/Repair converted geometry")]
        static void RepairCurrent() { EnsureCurrentCopy(); }
    }
}
