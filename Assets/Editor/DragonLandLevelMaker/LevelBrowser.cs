using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    internal enum LevelCategory
    {
        All = 0,
        Adventure = 1,
        Cave = 2,
        Race = 3,
        Boss = 4,
        Challenge = 5,
        User = 6,
        Other = 7
    }

    internal enum LevelSource
    {
        RecoveredOriginal,
        UserLevels,
        ConvertedWorkspace,
        Other
    }

    internal sealed class LevelEntry
    {
        internal string assetPath;
        internal string fileName;
        internal string displayName;
        internal LevelCategory category;
        internal LevelSource source;
        internal ConvertedLevelCatalog.Entry conversion;
        internal bool unavailable;
        internal string status, subtitle;
    }

    /// <summary>
    /// Uses installed native scenes and the receipt-checked conversion snapshot.
    /// External conversions stay visible with their actual recovery status.
    /// </summary>
    internal static class LevelBrowser
    {
        internal static readonly string[] CategoryLabels =
        {
            "All", "Adventure", "Cave", "Race", "Boss", "Challenge", "My scenes", "Other"
        };

        const string RecoveredScenes = "Assets/LevelMaker/RecoveredOriginal/Scenes";
        const string ConvertedScenes = "Assets/LevelMaker/ConvertedLevels";
        static readonly Regex EpisodeAdv = new Regex(@"^ep\d+_adv_", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex EpisodeBoss = new Regex(@"^ep\d+_boss_", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex EpisodeCave = new Regex(@"^ep\d+_cave_", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex EpisodeRace = new Regex(@"^ep\d+_race_", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        internal static List<LevelEntry> Discover()
        {
            List<LevelEntry> list = new List<LevelEntry>();
            string manifest = Path.Combine(Paths.Work,"ConvertedLevels/library.json");
            ConvertedLevelCatalog.Entry[] library = File.Exists(manifest) ?
                JsonUtility.FromJson<ConvertedLevelCatalog.Registry>(File.ReadAllText(manifest)).entries : ConvertedLevelCatalog.Entries();
            HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
            foreach (ConvertedLevelCatalog.Entry converted in library ?? new ConvertedLevelCatalog.Entry[0])
            {
                if (converted == null || String.IsNullOrEmpty(converted.originalFilename) || !names.Add(converted.originalFilename)) continue;
                bool installed = !String.IsNullOrEmpty(converted.assetPath) && File.Exists(Paths.Full(converted.assetPath));
                string fileName = Path.GetFileNameWithoutExtension(converted.originalFilename);
                list.Add(new LevelEntry
                {
                    assetPath = installed ? converted.assetPath : "pending:" + converted.originalFilename,
                    fileName = fileName, displayName = fileName, source = LevelSource.ConvertedWorkspace,
                    category = Category(converted.category), conversion = converted,
                    unavailable = !installed, status = installed ? "" : "Not ready"
                });
            }
            CollectFolder(list, Paths.Full(Paths.UserLevels), Paths.UserLevels, LevelSource.UserLevels);
            list.Sort(CompareEntries);
            return list;
        }

        static void CollectFolder(List<LevelEntry> list, string fullRoot, string assetRoot, LevelSource source)
        {
            if (!Directory.Exists(fullRoot)) return;
            string[] files = Directory.GetFiles(fullRoot, "*.unity", SearchOption.AllDirectories);
            for (int i = 0; i < files.Length; i++)
            {
                string full = Path.GetFullPath(files[i]);
                if (!Paths.Inside(full, Application.dataPath)) continue;
                string asset = Paths.AssetPath(full);
                if (asset.StartsWith(Paths.UserLevels + "/LibraryBuildStaging/", StringComparison.Ordinal)) continue;
                // Preserve exact original basename — never rename during discovery.
                string fileName = Path.GetFileNameWithoutExtension(asset);
                LevelCategory cat = Categorize(fileName, source);
                LevelEntry entry = new LevelEntry();
                entry.assetPath = asset.Replace('\\', '/');
                entry.fileName = fileName;
                entry.displayName = RelativeLabel(entry.assetPath, assetRoot);
                entry.category = cat;
                entry.source = source;
                entry.conversion=ConvertedLevelCatalog.Find(entry.assetPath);
                if(entry.conversion!=null) entry.category=Category(entry.conversion.category);
                list.Add(entry);
            }
        }

        internal static LevelCategory Categorize(string fileName, LevelSource source)
        {
            if (String.IsNullOrEmpty(fileName)) return LevelCategory.Other;
            string n = fileName.ToLowerInvariant();

            // Specific gameplay families first (covers both campaign and chg_ variants).
            if (n.Contains("_boss_") || EpisodeBoss.IsMatch(fileName) || n.EndsWith("_boss"))
                return LevelCategory.Boss;
            if (n.Contains("_race_") || EpisodeRace.IsMatch(fileName) || n.EndsWith("_race"))
                return LevelCategory.Race;
            if (n.Contains("_cave_") || EpisodeCave.IsMatch(fileName) || n.EndsWith("_cave"))
                return LevelCategory.Cave;

            // Micro-challenge family (chg_*) stays Challenge even when named chg_adv_*.
            if (n.StartsWith("chg_"))
                return LevelCategory.Challenge;

            if (n.Contains("_adv_") || n.Contains("_adventure_") || EpisodeAdv.IsMatch(fileName))
                return LevelCategory.Adventure;

            if (source == LevelSource.UserLevels)
                return LevelCategory.Other;

            return LevelCategory.Other;
        }

        internal static bool Matches(LevelEntry entry, LevelCategory filter, string query)
        {
            if (entry == null) return false;
            if (filter == LevelCategory.User)
            {
                if (entry.source != LevelSource.UserLevels) return false;
            }
            else if (entry.source == LevelSource.UserLevels) return false;
            else if (filter != LevelCategory.All && entry.category != filter)
            {
                return false;
            }

            if (String.IsNullOrEmpty(query)) return true;
            return entry.fileName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.displayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.assetPath.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || (entry.status ?? ConvertedLevelCatalog.Status(entry.conversion)).IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0;
        }

        static LevelCategory Category(string value)
        {
            switch(value) { case "adventure":return LevelCategory.Adventure; case "boss":return LevelCategory.Boss;
                case "race":return LevelCategory.Race; case "cave":return LevelCategory.Cave; case "challenge":return LevelCategory.Challenge; default:return LevelCategory.Other; }
        }

        static string RelativeLabel(string assetPath, string assetRoot)
        {
            string root = assetRoot.Replace('\\', '/').TrimEnd('/') + "/";
            string path = assetPath.Replace('\\', '/');
            if (path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                return path.Substring(root.Length);
            return Path.GetFileName(path);
        }

        static int CompareEntries(LevelEntry a, LevelEntry b)
        {
            int src = ((int)a.source).CompareTo((int)b.source);
            if (src != 0) return src;
            int cat = ((int)a.category).CompareTo((int)b.category);
            if (cat != 0) return cat;
            Match ae = Regex.Match(a.fileName, @"^ep(\d+)_", RegexOptions.IgnoreCase), be = Regex.Match(b.fileName, @"^ep(\d+)_", RegexOptions.IgnoreCase);
            if (ae.Success && be.Success) { int episode = Int32.Parse(ae.Groups[1].Value).CompareTo(Int32.Parse(be.Groups[1].Value)); if (episode != 0) return episode; }
            return String.Compare(a.fileName, b.fileName, StringComparison.OrdinalIgnoreCase);
        }

        internal static string CategoryName(LevelCategory cat)
        {
            int i = (int)cat;
            if (i >= 0 && i < CategoryLabels.Length) return CategoryLabels[i];
            return cat.ToString();
        }

        internal static string SourceLabel(LevelSource source)
        {
            switch (source)
            {
                case LevelSource.RecoveredOriginal: return "Recovered";
                case LevelSource.UserLevels: return "User";
                case LevelSource.ConvertedWorkspace: return "Converted";
                default: return "Other";
            }
        }
    }
}
