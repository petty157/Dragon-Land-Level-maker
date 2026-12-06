using System;
using System.Text.RegularExpressions;

namespace DragonLand.LevelMaker
{
    internal enum LevelMode
    {
        QuickPlay = 0,
        Campaign = 1,
        Multiplayer = 2
    }

    // Naming follows native Dragon Land conventions. Full GameData JSON / nodemap are NOT the
    // long-term Level Maker source of truth — mode + scene name are baked into the project.
    internal static class LevelModes
    {
        internal static readonly string[] Labels = { "Quick Play (chg_...)", "Campaign (epX_adv_...)", "Multiplayer (mp_...)" };

        internal static string Prefix(LevelMode mode, int episode)
        {
            switch (mode)
            {
                case LevelMode.Campaign:
                    if (episode < 1) episode = 1;
                    if (episode > 12) episode = 12;
                    return "ep" + episode + "_adv_";
                case LevelMode.Multiplayer:
                    return "mp_";
                default:
                    return "chg_";
            }
        }

        internal static string SuggestName(LevelMode mode, int episode, string slug)
        {
            string clean = SanitizeSlug(slug);
            if (String.IsNullOrEmpty(clean)) clean = "my_level";
            return Prefix(mode, episode) + clean;
        }

        internal static string SanitizeSlug(string slug)
        {
            if (String.IsNullOrEmpty(slug)) return "";
            slug = slug.Trim().ToLowerInvariant().Replace(' ', '_');
            slug = Regex.Replace(slug, @"[^a-z0-9_]", "");
            slug = Regex.Replace(slug, @"_+", "_").Trim('_');
            // Strip accidental mode prefixes from the free-text slug.
            slug = Regex.Replace(slug, @"^(chg_|mp_|ep\d+_adv_|ep\d+_)", "");
            return slug;
        }

        internal static string NameError(LevelMode mode, string fullName)
        {
            string baseErr = Paths.NameError(fullName);
            if (baseErr != null) return baseErr;
            switch (mode)
            {
                case LevelMode.QuickPlay:
                    if (!fullName.StartsWith("chg_", StringComparison.Ordinal))
                        return "Quick Play levels must start with chg_";
                    break;
                case LevelMode.Campaign:
                    if (!Regex.IsMatch(fullName, @"^ep\d+_adv_"))
                        return "Campaign levels must look like ep3_adv_my_level";
                    break;
                case LevelMode.Multiplayer:
                    if (!fullName.StartsWith("mp_", StringComparison.Ordinal))
                        return "Multiplayer levels must start with mp_";
                    break;
            }
            return null;
        }

        internal static string Help(LevelMode mode)
        {
            switch (mode)
            {
                case LevelMode.Campaign:
                    return "Campaign scenes use ep{N}_adv_{name} (adventure nodes). Nodemap wiring is out of scope for Level Maker — gameplay scene only.";
                case LevelMode.Multiplayer:
                    return "Multiplayer scenes use mp_{name}. Full lobby/matchmaking is out of scope for now — focus is playable geometry.";
                default:
                    return "Quick Play / micro-challenge scenes use chg_{name} (same family as chg_adv_toboggan).";
            }
        }
    }
}
