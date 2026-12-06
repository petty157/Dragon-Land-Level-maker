using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Development workflow direct-asset provider.
/// Allows direct editing and immediate Play Mode testing of Unity prefabs, materials, and assets
/// without requiring AssetBundle rebuilds.
/// </summary>
public static class DL_EditorDirectAssetLoader
{
    private const string PREF_KEY = "DL_LevelMaker_DirectEditorAssetLoading_Enabled";
    private static bool? s_Enabled = null;

    private static Dictionary<string, string> s_AssetPathIndex = null;

    public static bool IsEnabled
    {
        get
        {
#if UNITY_EDITOR
            if (!s_Enabled.HasValue)
            {
                s_Enabled = EditorPrefs.GetBool(PREF_KEY, false);
            }
            return s_Enabled.Value;
#else
            return false;
#endif
        }
        set
        {
#if UNITY_EDITOR
            s_Enabled = value;
            EditorPrefs.SetBool(PREF_KEY, value);
            Debug.Log("[DL_EditorDirectAssetLoader] Direct Editor Asset Loading set to: " + value);
#endif
        }
    }

#if UNITY_EDITOR
    [Serializable] class IndexRow { public string name, path; }
    [Serializable] class IndexCache { public string project; public int version; public List<IndexRow> rows = new List<IndexRow>(); }
    static string IndexPath { get { return Path.Combine(Path.GetDirectoryName(Application.dataPath), "LevelMakerWork/Cache/direct-asset-index.json"); } }
    public static void InvalidateIndex()
    {
        s_AssetPathIndex = null;
        if (!File.Exists(IndexPath)) return;
        string backup = Path.Combine(Path.GetDirectoryName(Application.dataPath), "LevelMakerWork/Backups/DirectAssetIndex/" + Guid.NewGuid().ToString("N") + ".json");
        Directory.CreateDirectory(Path.GetDirectoryName(backup)); File.Move(IndexPath, backup);
    }
    static bool ReadIndex()
    {
        if (!File.Exists(IndexPath)) return false;
        IndexCache cache = JsonUtility.FromJson<IndexCache>(File.ReadAllText(IndexPath));
        if (cache == null || cache.version != 1 || cache.project != Application.dataPath) return false;
        s_AssetPathIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (IndexRow row in cache.rows) s_AssetPathIndex[row.name] = row.path;
        return true;
    }
    public static bool IndexContainsAssetPath(string path)
    {
        if (s_AssetPathIndex == null && !ReadIndex()) return false;
        foreach (string indexed in s_AssetPathIndex.Values) if (String.Equals(indexed, path, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }
    static void SaveIndex()
    {
        IndexCache cache = new IndexCache { project = Application.dataPath, version = 1 };
        foreach (KeyValuePair<string, string> row in s_AssetPathIndex) cache.rows.Add(new IndexRow { name = row.Key, path = row.Value });
        if (File.Exists(IndexPath))
        {
            string backup = Path.Combine(Path.GetDirectoryName(Application.dataPath), "LevelMakerWork/Backups/DirectAssetIndex/" + Guid.NewGuid().ToString("N") + ".json");
            Directory.CreateDirectory(Path.GetDirectoryName(backup)); File.Copy(IndexPath, backup, false);
        }
        Directory.CreateDirectory(Path.GetDirectoryName(IndexPath)); File.WriteAllText(IndexPath, JsonUtility.ToJson(cache));
    }

    [MenuItem("Tools/Dragon Land Developer/Workflow/Toggle Direct Editor Asset Loading", false, 10)]
    public static void ToggleDirectLoading()
    {
        IsEnabled = !IsEnabled;
        Debug.Log(string.Format("[DL_EditorDirectAssetLoader] Direct Asset Loading is now {0}.", IsEnabled ? "ENABLED (Live Assets)" : "DISABLED (AssetBundles only)"));
    }

    [MenuItem("Tools/Dragon Land Developer/Workflow/Rebuild Direct Asset Index", false, 11)]
    public static void RebuildIndex()
    {
        s_AssetPathIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // Unity 5.3 does not reliably apply a combined multi-type query.
        // Query types separately; never let a MonoScript satisfy a runtime asset name.
        HashSet<string> found = new HashSet<string>();
        foreach (string filter in new string[] { "t:Prefab", "t:TextAsset", "t:Texture", "t:Material" })
            foreach (string guid in AssetDatabase.FindAssets(filter)) found.Add(guid);
        List<string> guids = new List<string>(found);
        guids.Sort(StringComparer.Ordinal);
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path)) continue;
            if (path.StartsWith("Assets/Plugins/", StringComparison.OrdinalIgnoreCase)) continue;
            if (path.StartsWith("Assets/LevelMaker/", StringComparison.OrdinalIgnoreCase)) continue;

            string extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension == ".cs" || extension == ".js" || extension == ".dll" || extension == ".boo") continue;
            string fileName = Path.GetFileNameWithoutExtension(path);
            if (!s_AssetPathIndex.ContainsKey(fileName))
            {
                s_AssetPathIndex[fileName] = path;
            }

            string relativeFromAssets = path.Substring("Assets/".Length);
            if (!s_AssetPathIndex.ContainsKey(relativeFromAssets))
            {
                s_AssetPathIndex[relativeFromAssets] = path;
            }
        }

        SaveIndex();
        Debug.Log(string.Format("[DL_EditorDirectAssetLoader] Indexed {0} editable project assets for instant Play Mode testing.", s_AssetPathIndex.Count));
    }
#endif

    public static UnityEngine.Object TryLoadDirectAsset(string assetNameOrUrl)
    {
#if UNITY_EDITOR
        if (!IsEnabled || string.IsNullOrEmpty(assetNameOrUrl)) return null;

        if (s_AssetPathIndex == null && !ReadIndex())
        {
            RebuildIndex();
        }

        string cleanName = Path.GetFileNameWithoutExtension(assetNameOrUrl);
        if (string.Equals(cleanName, "ButtonsJoystick", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        string assetPath = null;
        if (!s_AssetPathIndex.TryGetValue(cleanName, out assetPath))
        {
            s_AssetPathIndex.TryGetValue(assetNameOrUrl, out assetPath);
        }

        if (!string.IsNullOrEmpty(assetPath))
        {
            UnityEngine.Object loaded = AssetDatabase.LoadAssetAtPath(assetPath, typeof(UnityEngine.Object));
            if (loaded != null)
            {
                Debug.Log(string.Format("[DL_EditorDirectAssetLoader] Direct loaded '{0}' from live project asset: {1}", cleanName, assetPath));
                return loaded;
            }
        }

        // Direct search fallback
        string candidate = "Assets/GameObject/" + cleanName + ".prefab";
        if (File.Exists(candidate))
        {
            UnityEngine.Object obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(candidate);
            if (obj != null) return obj;
        }

        candidate = "Assets/Resources/" + cleanName + ".prefab";
        if (File.Exists(candidate))
        {
            UnityEngine.Object obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(candidate);
            if (obj != null) return obj;
        }
#endif
        return null;
    }
}

