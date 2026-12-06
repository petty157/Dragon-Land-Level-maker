using System;
using System.Collections.Generic;
using UnityEngine;

// PC compatibility only. Original scene, material and texture values remain authoritative.
public static class DL_RuntimeVisualFix
{
    private static readonly Dictionary<string, string> s_MaterialToShader = new Dictionary<string, string>(StringComparer.Ordinal);
    private static readonly Dictionary<string, string> s_ShaderAliases = new Dictionary<string, string>(StringComparer.Ordinal);
    private static readonly Dictionary<string, Shader> s_ShaderCache = new Dictionary<string, Shader>(StringComparer.Ordinal);
    private static readonly HashSet<string> s_ReportedMissing = new HashSet<string>();
    private static DL_OriginalShaderLibrary s_ShaderLibrary;
    private static bool s_LoadedMap;

    public static void LoadMapping()
    {
        if (s_LoadedMap) return;
        s_LoadedMap = true;
        ReadMap("material_shader_map", s_MaterialToShader);
        ReadMap("original_material_shader_map", s_MaterialToShader);
        ReadMap("original_shader_alias_map", s_ShaderAliases);
        s_ShaderLibrary = Resources.Load<DL_OriginalShaderLibrary>("DL_OriginalShaderLibrary");
        if (s_ShaderLibrary != null && s_ShaderLibrary.Shaders != null)
        {
            foreach (Shader shader in s_ShaderLibrary.Shaders)
                if (shader != null && shader.isSupported) s_ShaderCache[shader.name] = shader;
        }
    }

    private static void ReadMap(string resource, Dictionary<string, string> destination)
    {
        TextAsset source = Resources.Load<TextAsset>(resource);
        if (source == null) return;
        foreach (string entry in source.text.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string line = entry.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            int separator = line.IndexOf('=');
            if (separator <= 0) continue;
            string key = line.Substring(0, separator).Trim();
            string value = line.Substring(separator + 1).Trim();
            if (value.Length > 0) destination[key] = value;
        }
    }

    public static Shader GetShader(string shaderName)
    {
        if (string.IsNullOrEmpty(shaderName)) return null;
        LoadMapping();
        string canonical;
        if (!s_ShaderAliases.TryGetValue(shaderName, out canonical)) canonical = shaderName;
        Shader shader;
        if (s_ShaderCache.TryGetValue(canonical, out shader) && shader != null && shader.isSupported) return shader;
        shader = Shader.Find(canonical);
        // A short asset name is allowed only when the originals establish its identity.
        if ((shader == null || !shader.isSupported) && canonical != shaderName) shader = Shader.Find(shaderName);
        if (shader == null || !shader.isSupported) return null;
        s_ShaderCache[canonical] = shader;
        return shader;
    }

    public static void FixAfterLevelLoad(string levelName)
    {
        FixAll();
#if UNITY_EDITOR
        if (DL_LevelMakerNativeSession.Active)
            DL_LevelMakerPlayVisuals.FixActiveScenes();
#endif
        LogWallLightmapProbe(levelName);
    }

    public static void FixAll()
    {
        LoadMapping();
        int changed = FixRenderers();
        if (changed > 0) Debug.Log("[DL_RuntimeVisualFix] Restored original shader bindings: " + changed);
    }

    /// <summary>
    /// Read-only Console diagnostic for Ep1/Ep8 wall lightmaps. Does not modify materials/shaders.
    /// Filter Console: [DL_WallProbe]
    /// Note: material.shaderKeywords are not proof of the GPU LightMode / LIGHTMAP_ON variant selected at draw time.
    /// </summary>
    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    [System.Diagnostics.Conditional("DL_PC_RESTORE")]
    private static void LogWallLightmapProbe(string levelName)
    {
        if (string.IsNullOrEmpty(levelName))
        {
            return;
        }
        string lower = levelName.ToLowerInvariant();
        bool ep1 = lower.Contains("ep1_adventure_wellcome");
        // Episode 8 Level 1 (node 1) — NOT the boss level ep8_boss_rodriguez.
        bool ep8l1 = lower.Contains("ep8_adv_introicecube");
        if (!ep1 && !ep8l1)
        {
            return;
        }
        LightmapData[] lightmaps = LightmapSettings.lightmaps;
        int lmCount = lightmaps != null ? lightmaps.Length : 0;
        Debug.Log(string.Format("[DL_WallProbe] level={0} LightmapSettings.count={1}", levelName, lmCount));
        if (lmCount > 0 && lightmaps[0] != null)
        {
            // Unity 5.x LightmapData API: lightmapFar (not lightmapColor).
            Texture2D lmColor = lightmaps[0].lightmapColor;
            if (lmColor == null)
            {
                Debug.Log("[DL_WallProbe] lightmaps[0].lightmapFar=null");
            }
            else
            {
                Debug.Log(string.Format(
                    "[DL_WallProbe] lightmaps[0].lightmapFar name={0} type={1} w={2} h={3}",
                    lmColor.name,
                    lmColor.GetType().Name,
                    lmColor.width,
                    lmColor.height));
            }
        }
        if (ep1 || ep8l1)
        {
            Debug.Log(string.Format(
                "[DL_WallProbe] ambient=({0:F3},{1:F3},{2:F3}) ambientIntensity={3:F3} fog={4} fogColor=({5:F3},{6:F3},{7:F3})",
                RenderSettings.ambientLight.r, RenderSettings.ambientLight.g, RenderSettings.ambientLight.b,
                RenderSettings.ambientIntensity,
                RenderSettings.fog,
                RenderSettings.fogColor.r, RenderSettings.fogColor.g, RenderSettings.fogColor.b));
        }
        // Ep1: stripe walls + textured rock control + wallgrass (all Mobile-Lightmap-Unlit family).
        string[] watch = ep1
            ? new string[] { "ep1_adventure_wellcome_v2_wall", "Rocks_Set_D2", "prp_env_wallgrass", "wallgrass_" }
            : new string[] { "introcube_wallsVC", "introcube_caveVC", "ep8_icecubeintro_wall" };
        foreach (Renderer renderer in Resources.FindObjectsOfTypeAll<Renderer>())
        {
            if (renderer == null || !renderer.gameObject.scene.IsValid())
            {
                continue;
            }
            Material mat = renderer.sharedMaterial;
            if (mat == null)
            {
                continue;
            }
            string matName = mat.name.Replace(" (Instance)", string.Empty);
            bool match = false;
            for (int i = 0; i < watch.Length; i++)
            {
                if (matName.IndexOf(watch[i], StringComparison.OrdinalIgnoreCase) >= 0 ||
                    renderer.gameObject.name.IndexOf(watch[i], StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    match = true;
                    break;
                }
            }
            if (!match)
            {
                continue;
            }
            Texture mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
            string mainTexInfo = "(null)";
            if (mainTex != null)
            {
                mainTexInfo = string.Format("{0} type={1} w={2} h={3}",
                    mainTex.name,
                    mainTex.GetType().Name,
                    mainTex.width,
                    mainTex.height);
            }
            string shaderName = mat.shader != null ? mat.shader.name : "(null)";
            string[] keywords = mat.shaderKeywords;
            string keywordStr = keywords != null && keywords.Length > 0
                ? string.Join(",", keywords)
                : "(none)";
            string colorInfo = "(n/a)";
            if (mat.HasProperty("_Color"))
            {
                Color c = mat.GetColor("_Color");
                colorInfo = string.Format("({0:F3},{1:F3},{2:F3},{3:F3})", c.r, c.g, c.b, c.a);
            }
            string overbrightInfo = "(n/a)";
            if (mat.HasProperty("_Overbright"))
            {
                overbrightInfo = mat.GetFloat("_Overbright").ToString("F3");
            }
            Debug.Log(string.Format(
                "[DL_WallProbe] go={0} enabled={1} mat={2} shader={3} lightmapIndex={4} scaleOffset={5} mainTex={6} _Color={7} _Overbright={8} matKeywords={9}",
                renderer.gameObject.name,
                renderer.enabled,
                matName,
                shaderName,
                renderer.lightmapIndex,
                renderer.lightmapScaleOffset,
                mainTexInfo,
                colorInfo,
                overbrightInfo,
                keywordStr));
        }
    }

    // Kept for callers compiled against the reconstruction helper. Original quality,
    // RenderData, FogParams and camera controllers already own these settings.
    public static void FixQualityAndCrispness() { }
    public static void FixLighting() { }
    public static void FixCameras() { }
    public static int FixUI() { return 0; }

    public static int FixRenderers()
    {
        LoadMapping();
        int changed = 0;
        Material[] materials = Resources.FindObjectsOfTypeAll<Material>();
        foreach (Material material in materials)
        {
            if (material == null) continue;
#if UNITY_EDITOR
            // Never change imported project assets during a runtime compatibility pass.
            if (UnityEditor.AssetDatabase.Contains(material)) continue;
#endif
            if (FixMaterial(material)) changed++;
        }
        // Imported shared materials are cloned for scene renderers, never edited in place.
        Dictionary<Material, Material> replacements = new Dictionary<Material, Material>();
        foreach (Renderer renderer in Resources.FindObjectsOfTypeAll<Renderer>())
        {
            if (renderer == null || !renderer.gameObject.scene.IsValid()) continue;
            if (renderer.GetComponent<UIWidget>() != null || renderer.GetComponent<UIDrawCall>() != null) continue;
            Material[] shared = renderer.sharedMaterials;
            bool rendererChanged = false;
            for (int i = 0; i < shared.Length; i++)
            {
                Material original = shared[i];
                if (original == null) continue;
#if UNITY_EDITOR
                if (!UnityEditor.AssetDatabase.Contains(original)) continue;
#endif
                Material replacement;
                if (!replacements.TryGetValue(original, out replacement))
                {
                    replacement = new Material(original);
                    replacement.name = original.name + " (Instance)";
                    string originalIdentity = null;
#if UNITY_EDITOR
                    if (DL_LevelMakerNativeSession.Active)
                    {
                        originalIdentity = DL_LevelMakerPlayVisuals.OriginalShaderName(original);
                        Shader pc = GetShader(originalIdentity);
                        if (pc != null && !DL_LevelMakerPlayVisuals.HasOriginalProperties(original, pc))
                        {
                            ReportMissing(original.name, originalIdentity + " (original property schema differs)");
                            if (Application.isPlaying) UnityEngine.Object.Destroy(replacement);
                            else UnityEngine.Object.DestroyImmediate(replacement);
                            replacements[original] = null;
                            continue;
                        }
                    }
#endif
                    if (!FixMaterial(replacement, originalIdentity))
                    {
                        if (Application.isPlaying) UnityEngine.Object.Destroy(replacement);
                        else UnityEngine.Object.DestroyImmediate(replacement);
                        replacements[original] = null;
                        continue;
                    }
                    replacements[original] = replacement;
                    changed++;
                }
                if (replacement == null) continue;
                shared[i] = replacement;
                rendererChanged = true;
            }
            if (rendererChanged) renderer.sharedMaterials = shared;
        }
        return changed;
    }

    private static bool FixMaterial(Material material, string originalIdentity = null)
    {
        if (material == null) return false;
        if (material.shader != null)
        {
            string currentShader = material.shader.name;
            if (currentShader.StartsWith("Hidden/", StringComparison.Ordinal) ||
                currentShader.StartsWith("Sprites/", StringComparison.Ordinal) ||
                currentShader.StartsWith("UI/", StringComparison.Ordinal))
            {
                return false;
            }
        }
        string name = material.name;
        const string instanceSuffix = " (Instance)";
        if (name.EndsWith(instanceSuffix, StringComparison.Ordinal)) name = name.Substring(0, name.Length - instanceSuffix.Length);
        string originalName;
        if (!string.IsNullOrEmpty(originalIdentity)) originalName = originalIdentity;
        else if (material.shader != null && material.shader.isSupported)
            originalName = material.shader.name;
        else if (!s_MaterialToShader.TryGetValue(name, out originalName))
        {
            if (material.shader == null) return false;
            originalName = material.shader.name;
        }
        if (originalName.StartsWith("Hidden/", StringComparison.Ordinal) ||
            originalName.StartsWith("Sprites/", StringComparison.Ordinal) ||
            originalName.StartsWith("UI/", StringComparison.Ordinal))
        {
            return false;
        }
        Shader original = GetShader(originalName);
        if (original == null || !original.isSupported)
        {
            return ReportMissing(name, originalName);
        }
        if (material.shader == original) return false;
        // Shader replacement retains saved properties, keywords and custom queue.
        int queue = material.renderQueue;
        if (material.shader != null && queue == material.shader.renderQueue) queue = -1;
        string[] keywords = material.shaderKeywords;
        material.shader = original;
        material.renderQueue = queue;
        material.shaderKeywords = keywords;
        return true;
    }

#if UNITY_EDITOR
    static bool ApplyLevelMakerDiffuseFallback(Material material, string wantedShader)
    {
        // Prefer real PC shader by short name after baked GLES assets were removed.
        if (!string.IsNullOrEmpty(wantedShader))
        {
            Shader live = Shader.Find(wantedShader);
            if (live == null && wantedShader.StartsWith("socialPointCG/", StringComparison.Ordinal))
                live = Shader.Find(wantedShader.Substring("socialPointCG/".Length));
            if (live != null && live.isSupported)
            {
                material.shader = live;
                return true;
            }
        }
        Shader diffuse = Shader.Find("Legacy Shaders/Diffuse");
        if (diffuse == null) diffuse = Shader.Find("Mobile/Diffuse");
        if (diffuse == null) diffuse = Shader.Find("Diffuse");
        if (diffuse == null) return ReportMissing(material.name, wantedShader);
        Texture keep = null;
        try { if (material.HasProperty("_MainTex")) keep = material.mainTexture; } catch { keep = null; }
        material.shader = diffuse;
        if (keep != null && material.HasProperty("_MainTex")) material.mainTexture = keep;
        if (material.HasProperty("_Color")) material.color = Color.white;
        Debug.LogWarning("[DL_RuntimeVisualFix] Level Maker last-resort Diffuse for " + material.name + " wanted=" + wantedShader);
        return true;
    }
#endif

    private static bool ReportMissing(string material, string shader)
    {
        string key = material + "=" + shader;
        if (s_ReportedMissing.Add(key)) Debug.LogWarning("[DL_RuntimeVisualFix] Original shader needs reconstruction: " + key);
        return false;
    }
}
