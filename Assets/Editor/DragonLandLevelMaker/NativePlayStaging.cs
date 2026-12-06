using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
namespace DragonLand.LevelMaker
{
    internal static class NativePlayStaging
    {
        static readonly Regex Docs = new Regex(@"(?ms)^--- !u!(\d+) &(-?\d+)[^\r\n]*\r?\n.*?(?=^--- !u!|\z)");
        internal static string Prepare(string checkpoint, string destination, bool campaign)
        {
            if (!checkpoint.StartsWith("Assets/LevelMaker/SessionRecovery/", StringComparison.Ordinal) || !destination.StartsWith("Assets/LevelMaker/PlayStaging/", StringComparison.Ordinal)) throw new IOException("Invalid private staging paths.");
            string text = File.ReadAllText(Paths.Full(checkpoint));
            var names = new Dictionary<long, string>(); var parents = new Dictionary<long, long>(); var transformOwners = new Dictionary<long, long>();
            foreach (Match doc in Docs.Matches(text))
            {
                long id = long.Parse(doc.Groups[2].Value);
                if (doc.Groups[1].Value == "1") { Match name = Regex.Match(doc.Value, @"(?m)^  m_Name: ([^\r\n]*)"); if (name.Success) names[id] = name.Groups[1].Value; }
                else if (doc.Groups[1].Value == "4")
                {
                    Match owner = Regex.Match(doc.Value, @"m_GameObject: \{fileID: (-?\d+)\}"), parent = Regex.Match(doc.Value, @"m_Father: \{fileID: (-?\d+)\}");
                    if (owner.Success && parent.Success) { transformOwners[id] = long.Parse(owner.Groups[1].Value); parents[id] = long.Parse(parent.Groups[1].Value); }
                }
            }
            var states = new Dictionary<long, bool>();
            foreach (var pair in names)
            {
                string n = pair.Value, lower = n.ToLowerInvariant();
                bool container = n == "Root" || n == "GAMEPLAY";
                bool sky = lower == "iceworld_skydome" || lower == "background" || lower == "ice_sun" || lower.Contains("skydome") || lower.Contains("skybox");
                if (!container && !(campaign && (sky || n.StartsWith("toboggan_", StringComparison.Ordinal)))) continue;
                states[pair.Key] = campaign;
                if (!campaign) continue;
                foreach (var owner in transformOwners)
                    if (owner.Value == pair.Key)
                    {
                        long current = owner.Key;
                        while (parents.ContainsKey(current) && parents[current] != 0)
                        {
                            current = parents[current]; long ancestor;
                            if (transformOwners.TryGetValue(current, out ancestor)) states[ancestor] = true;
                        }
                        break;
                    }
            }
            string prepared = Docs.Replace(text, delegate(Match doc)
            {
                bool active;
                if (doc.Groups[1].Value != "1" || !states.TryGetValue(long.Parse(doc.Groups[2].Value), out active)) return doc.Value;
                return Regex.Replace(doc.Value, @"(?m)^  m_IsActive: [01](?=\r?$)", "  m_IsActive: " + (active ? "1" : "0"));
            });
            // The checkpoint is already a separate, imported native scene. If no
            // startup state needs changing, reuse it instead of importing another copy.
            if (prepared == text && !String.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(checkpoint))) return checkpoint;
            Paths.WriteNew(Paths.Full(destination), prepared);
            // Import the one new scene; do not rescan all project assets twice.
            AssetDatabase.ImportAsset(destination, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            return destination;
        }
    }
}
