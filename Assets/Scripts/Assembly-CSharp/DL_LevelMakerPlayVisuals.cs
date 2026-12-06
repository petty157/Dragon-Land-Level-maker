#if UNITY_EDITOR
using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Level Maker Play: only fix TRUE missing shaders. Client PC .shader sources are authoritative
// after RecoveredOriginal baked GLES assets were removed. Do NOT wipe socialPointCG to Diffuse.
public static class DL_LevelMakerPlayVisuals
{
    public static void FixLoadedLevel(Scene scene)
    {
        if (!DL_LevelMakerNativeSession.Active) return;
        if (!scene.IsValid() || !scene.isLoaded) return;

        int rebound = 0;
        int missing = 0;
        GameObject[] roots = scene.GetRootGameObjects();
        for (int r = 0; r < roots.Length; r++)
        {
            Renderer[] renderers = roots[r].GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null) continue;
                if (renderer.GetComponent<UIWidget>() != null || renderer.GetComponent<UIDrawCall>() != null) continue;

                Material[] shared = renderer.sharedMaterials;
                if (shared == null || shared.Length == 0) continue;
                bool dirty = false;
                for (int m = 0; m < shared.Length; m++)
                {
                    Material mat = shared[m];
                    if (mat == null) continue;
                    string wanted = OriginalShaderName(mat);
                    Shader live = DL_RuntimeVisualFix.GetShader(wanted);
                    if (live != null && live.isSupported && mat.shader != live && HasOriginalProperties(mat, live))
                    {
                        // Play must not rewrite persistent authoring materials.
                        Material replacement = new Material(mat);
                        replacement.name = mat.name + " (LMPlay)";
                        int queue = mat.renderQueue;
                        string[] keywords = mat.shaderKeywords;
                        replacement.shader = live;
                        replacement.renderQueue = queue;
                        replacement.shaderKeywords = keywords;
                        shared[m] = replacement;
                        dirty = true;
                        rebound++;
                    }
                    else if (mat.shader == null || !mat.shader.isSupported || mat.shader.name.IndexOf("InternalError", StringComparison.Ordinal) >= 0)
                    {
                        missing++;
                        if (s_ReportedMissing.Add(mat.name + "|" + wanted))
                            Debug.LogWarning("[Level Maker] Original PC shader unavailable for " + mat.name + ": " + (wanted ?? "identity unresolved"));
                    }
                }
                if (dirty) renderer.sharedMaterials = shared;
            }
        }
        if (rebound > 0 || missing > 0)
            Debug.Log("[Level Maker] Play visuals: restored=" + rebound + " unresolved=" + missing);
    }

    public static void FixActiveScenes()
    {
        if (!DL_LevelMakerNativeSession.Active) return;
        for (int i = 0; i < SceneManager.sceneCount; i++)
            FixLoadedLevel(SceneManager.GetSceneAt(i));
    }

    static readonly System.Collections.Generic.HashSet<string> s_ReportedMissing = new System.Collections.Generic.HashSet<string>();

    public static bool HasOriginalProperties(Material mat, Shader live)
    {
        if (mat == null || live == null) return false;
        string path = OriginalShaderPath(mat);
        if (String.IsNullOrEmpty(path) || !File.Exists(path))
            return mat.shader != null && mat.shader.isSupported && mat.shader.name == live.name;
        System.Collections.Generic.HashSet<string> supported = new System.Collections.Generic.HashSet<string>();
        for (int i = 0; i < ShaderUtil.GetPropertyCount(live); i++)
            supported.Add(ShaderUtil.GetPropertyName(live, i));
        // ShaderLab may be embedded in the serialized YAML string with escaped
        // quotes. Names alone are insufficient: different original shader
        // variants can share a name while using different texture properties.
        MatchCollection properties = Regex.Matches(File.ReadAllText(path), @"\b(_\w+)\s*\(\s*\\?""[^""]*\\?""\s*,");
        foreach (Match property in properties)
            if (!supported.Contains(property.Groups[1].Value)) return false;
        return properties.Count > 0;
    }

    public static string OriginalShaderName(Material mat)
    {
        if (mat == null) return null;
        if (mat.shader != null && mat.shader.name.IndexOf("InternalError", StringComparison.Ordinal) < 0)
            return mat.shader.name;
        string path = OriginalShaderPath(mat);
        if (String.IsNullOrEmpty(path) || !File.Exists(path)) return null;
        string source = File.ReadAllText(path);
        Match declared = Regex.Match(source, "\\bShader\\s+\"([^\"]+)\"");
        if (declared.Success) return declared.Groups[1].Value;
        Match serialized = Regex.Match(source, @"(?m)^  m_Name:\s*([^\r\n]+)");
        return serialized.Success ? serialized.Groups[1].Value.Trim().Trim('"') : null;
    }

    static string OriginalShaderPath(Material mat)
    {
        // Unity returns its library error shader when a serialized pointer fails.
        // Its library path is not the original identity; read the material's GUID.
        bool error = mat.shader == null || mat.shader.name.IndexOf("InternalError", StringComparison.Ordinal) >= 0;
        string path = error ? null : AssetDatabase.GetAssetPath(mat.shader);
        if (String.IsNullOrEmpty(path) || !File.Exists(path))
        {
            string materialPath = AssetDatabase.GetAssetPath(mat);
            if (!String.IsNullOrEmpty(materialPath) && File.Exists(materialPath))
            {
                Match reference = Regex.Match(File.ReadAllText(materialPath), @"m_Shader:\s*\{fileID:\s*-?\d+,\s*guid:\s*([a-fA-F0-9]{32})");
                if (reference.Success) path = AssetDatabase.GUIDToAssetPath(reference.Groups[1].Value);
            }
        }
        return path;
    }
}
#endif
