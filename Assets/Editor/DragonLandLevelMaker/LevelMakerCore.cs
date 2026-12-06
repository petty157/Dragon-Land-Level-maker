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
    internal static class Paths
    {
        internal const string Reference = "Assets/LevelMaker/RecoveredOriginal/Scenes/Episodes/Challenges/chg_adv_toboggan.unity";
        internal const string Template = "Assets/LevelMaker/Templates/chg_template_toboggan.unity";
        internal const string UserLevels = "Assets/LevelMaker/UserLevels";
        internal const string EditorRoot = "Assets/Editor/DragonLandLevelMaker";
        static readonly string project=Directory.GetParent(Application.dataPath).FullName;
        internal static string Project { get { return project; } }
        internal static string Work { get { return Path.Combine(Project, "LevelMakerWork"); } }
        internal static string Exports { get { return Path.Combine(Work, "Exports"); } }
        internal static string Full(string path) { return Path.GetFullPath(Path.Combine(Project, path)); }
        internal static void AssertProject()
        {
            string marker = Full(EditorRoot + "/ProjectIdentity.txt");
            if (!File.Exists(marker) || File.ReadAllText(marker).Trim() != DL_LevelMakerReleaseSafety.ProjectIdentity)
                throw new InvalidOperationException("This folder is not an offline Dragon Land Level Maker project. Restore ProjectIdentity.txt from the release package.");
            NoLinks(Project);
        }
        internal static bool Inside(string path, string root)
        {
            return Path.GetFullPath(path).StartsWith(Path.GetFullPath(root).TrimEnd('\\', '/') + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }
        internal static void NoLinks(string path)
        {
            string current = Path.GetFullPath(path);
            while (!String.IsNullOrEmpty(current))
            {
                if ((Directory.Exists(current) || File.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Linked paths are not allowed for writes: " + current);
                current = Path.GetDirectoryName(current);
            }
        }
        internal static string AssetPath(string full)
        {
            if (!Inside(full, Application.dataPath)) throw new IOException("Choose a native scene inside this project's Assets folder.");
            return "Assets/" + Path.GetFullPath(full).Substring(Path.GetFullPath(Application.dataPath).Length + 1).Replace('\\', '/');
        }
        internal static bool UserScene(string path) { return path.StartsWith(UserLevels + "/", StringComparison.Ordinal); }
        internal static string NameError(string name)
        {
            if (!Regex.IsMatch(name, "^[a-z][a-z0-9_]{2,63}$")) return "Use 3-64 lowercase letters, digits or underscores, starting with a letter.";
            if (Regex.IsMatch(name, "^(con|prn|aux|nul|com[0-9]|lpt[0-9])$")) return "Reserved filesystem name.";
            return null;
        }
        internal static void Backup(string assetPath)
        {
            AssertProject(); string full = Full(assetPath);
            if (!Inside(full, Application.dataPath)) throw new IOException("Backup source is outside Assets.");
            if (!File.Exists(full)) return;
            string folder = Path.Combine(Work, "Backups/EditorSaves/" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff"));
            // Mono 2.0 on Windows cannot mirror deep native paths under a dated backup.
            // Keep the original basename and record its full restore path separately.
            string dest = Path.Combine(folder, Path.GetFileName(assetPath)); NoLinks(dest);
            Directory.CreateDirectory(Path.GetDirectoryName(dest)); File.Copy(full, dest, false);
            if (File.Exists(full + ".meta")) File.Copy(full + ".meta", dest + ".meta", false);
            File.WriteAllText(Path.Combine(folder,"source-path.txt"),assetPath);
        }
        internal static void WriteNew(string full, string data)
        {
            AssertProject(); if (!Inside(full, Project) && !Inside(full, Work)) throw new IOException("Write outside Level Maker workspace.");
            NoLinks(full); Directory.CreateDirectory(Path.GetDirectoryName(full));
            using (StreamWriter writer = new StreamWriter(new FileStream(full, FileMode.CreateNew, FileAccess.Write))) writer.Write(data);
        }
        internal static string NewMeta(string path)
        {
            string guid = Guid.NewGuid().ToString("N");
            WriteNew(Full(path + ".meta"), "fileFormatVersion: 2\nguid: " + guid + "\nNativeFormatImporter:\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n");
            return guid;
        }
    }

    internal static class Scenes
    {
        internal static bool BeforeLeaving()
        {
            ObjectLibraryBuilder.Pause();
            if (ObjectLibraryBuilder.Busy) throw new InvalidOperationException("Object preparation is pausing. Try again in a moment.");
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode before editing scenes.");
            if (SceneManager.sceneCount > 1) throw new InvalidOperationException("Close additional scenes before using Level Maker scene operations; save any changes first.");
            Scene active = SceneManager.GetActiveScene();
            if (active.isDirty) EditorOperation.BeforeDialog();
            if (active.isDirty && !Paths.UserScene(active.path))
            {
                int choice = EditorUtility.DisplayDialogComplex("Unsaved reference changes", "Save a separate user copy, discard the current changes, or cancel.", "Save As", "Cancel", "Discard");
                if (choice == 1) return false;
                if (choice == 0) return SaveAs();
                return true;
            }
            return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        }
        internal static string Reserve(string name)
        {
            Paths.AssertProject(); string error = Paths.NameError(name); if (error != null) throw new ArgumentException(error);
            foreach (string file in Directory.GetFiles(Application.dataPath, "*.unity", SearchOption.AllDirectories))
                if (String.Equals(Path.GetFileNameWithoutExtension(file), name, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("A scene with this name already exists. Choose a unique runtime entry point: " + name);
            string folder = Paths.UserLevels + "/" + name;
            if (Directory.Exists(Paths.Full(folder))) throw new IOException("Destination folder already exists: " + folder);
            Paths.NoLinks(Paths.Full(folder)); return folder + "/" + name + ".unity";
        }
        // A copied scene needs its own lighting container. Renderer IDs and lightmaps remain unchanged.
        internal static void CloneLighting(string destination)
        {
            string text = File.ReadAllText(Paths.Full(destination));
            Match m = Regex.Match(text, @"m_LightingDataAsset: \{fileID: (-?\d+), guid: ([a-f0-9]{32}), type: \d+\}");
            if (!m.Success) return;
            string source = AssetDatabase.GUIDToAssetPath(m.Groups[2].Value);
            if (String.IsNullOrEmpty(source) || !File.Exists(Paths.Full(source))) throw new IOException("Missing native LightingDataAsset: " + m.Groups[2].Value);
            string newPath = Path.GetDirectoryName(destination).Replace('\\', '/') + "/LightingData.asset";
            Paths.WriteNew(Paths.Full(newPath), File.ReadAllText(Paths.Full(source))); string newGuid = Paths.NewMeta(newPath);
            Paths.Backup(destination); File.WriteAllText(Paths.Full(destination), text.Replace(m.Groups[2].Value, newGuid));
        }
        internal static void New(string name)
        {
            Paths.AssertProject(); string destination = Reserve(name);
            if (!BeforeLeaving()) return;
            Paths.WriteNew(Paths.Full(destination), File.ReadAllText(Paths.Full(Paths.Template))); Paths.NewMeta(destination);
            CloneLighting(destination); AssetDatabase.Refresh(); EditorSceneManager.OpenScene(destination, OpenSceneMode.Single);
            PrepareForAuthoring();
        }
        internal static void OpenToboggan()
        {
            string path = Paths.UserLevels + "/chg_toboggan_edit/chg_toboggan_edit.unity";
            if (File.Exists(Paths.Full(path))) Open(path);
            else New("chg_toboggan_edit");
            // Open/New already call PrepareForAuthoring (wake Root/GAMEPLAY, hide pink skydome, Unlit mats).
        }

        // Wake Root/GAMEPLAY/sky + spawn markers, and rebind pink compiled .asset shaders
        // to live PC .shader sources. Do NOT swap materials to BSP_VC (that went white).
        internal static void PrepareForAuthoring()
        {
            PrepareForAuthoring(true);
        }

        internal static void PrepareForAuthoring(bool showDialog)
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()) return;

            int woken = 0;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    if (t == null) continue;
                    string n = t.name;

                    if (IsAuthoringSkyNoise(n) ||
                        String.Equals(n, "Root", StringComparison.Ordinal) ||
                        String.Equals(n, "GAMEPLAY", StringComparison.Ordinal) ||
                        IsGameplayMarker(t.gameObject) ||
                        n.StartsWith("toboggan_", StringComparison.Ordinal))
                    {
                        woken += ActivateWithAncestors(t.gameObject);
                    }
                }
            }

            int repaired = RepairSceneShaders();
            EditorSceneManager.MarkSceneDirty(scene);
            LevelMakerSceneGizmos.ApplyMarkerIcons();
            FrameAuthoringView();

            string msg = string.Format(
                "Authoring ready:\n• Activated Root/GAMEPLAY/sky/markers: {0}\n• Rebound broken shaders: {1}\n• Spawn/end Label Icons applied.",
                woken, repaired);
            Debug.Log("[Level Maker] " + msg.Replace("\n", " "));
            if (showDialog) EditorUtility.DisplayDialog("Level Maker", msg, "OK");
        }

        internal static bool IsGameplayMarker(GameObject go)
        {
            if (go == null) return false;
            string n = go.name;
            return n == "SpawnPlayer" || n == "SpawnEndLevel" || go.GetComponent<SpawnPlayer>() != null;
        }

        static bool IsAuthoringSkyNoise(string name)
        {
            if (String.IsNullOrEmpty(name)) return false;
            string n = name.ToLowerInvariant();
            return n == "iceworld_skydome" || n == "background" || n == "ice_sun" ||
                   n.Contains("skydome") || n.Contains("skybox");
        }

        static int ActivateWithAncestors(GameObject go)
        {
            int n = 0;
            Transform t = go.transform;
            while (t != null)
            {
                if (!t.gameObject.activeSelf)
                {
                    Undo.RecordObject(t.gameObject, "Level Maker authoring activate");
                    t.gameObject.SetActive(true);
                    EditorUtility.SetDirty(t.gameObject);
                    n++;
                }
                t = t.parent;
            }
            return n;
        }

        // Restore RecoveredOriginal materials + force Shader.Find to PC .shader sources
        // (baked GLES .asset shaders were removed from RecoveredOriginal/Shader).
        static int BindClientLookMaterials()
        {
            Dictionary<string, Material> catalog = BuildRecoveredMaterialCatalog();
            int changed = 0;
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (renderer == null) continue;
                    Material[] shared = renderer.sharedMaterials;
                    if (shared == null || shared.Length == 0) continue;
                    Material[] next = new Material[shared.Length];
                    bool dirty = false;
                    for (int i = 0; i < shared.Length; i++)
                    {
                        Material src = shared[i];
                        Material bound = BindOneClientMaterial(src, renderer.gameObject.name, catalog);
                        next[i] = bound != null ? bound : src;
                        if (bound != null && bound != src)
                        {
                            dirty = true;
                            changed++;
                        }
                    }
                    if (dirty)
                    {
                        Undo.RecordObject(renderer, "Level Maker client shaders");
                        renderer.sharedMaterials = next;
                        EditorUtility.SetDirty(renderer);
                    }
                }
            }
            return changed;
        }

        static Dictionary<string, Material> BuildRecoveredMaterialCatalog()
        {
            var map = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);
            string root = "Assets/LevelMaker/RecoveredOriginal/Material";
            if (!AssetDatabase.IsValidFolder(root)) return map;
            string[] guids = AssetDatabase.FindAssets("t:Material", new[] { root });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null) continue;
                string key = CleanMaterialName(mat.name);
                if (!map.ContainsKey(key)) map.Add(key, mat);
            }
            return map;
        }

        static string CleanMaterialName(string name)
        {
            if (String.IsNullOrEmpty(name)) return "";
            name = name.Replace(" (Instance)", "").Replace(" (Authoring)", "").Replace(" (LMPlay)", "");
            return name.Trim();
        }

        static Material BindOneClientMaterial(Material src, string goName, Dictionary<string, Material> catalog)
        {
            bool polluted = src == null || src.shader == null ||
                            src.name.IndexOf("(Authoring)", StringComparison.Ordinal) >= 0 ||
                            src.name.IndexOf("(LMPlay)", StringComparison.Ordinal) >= 0 ||
                            (src.shader != null && (src.shader.name == "Hidden/InternalErrorShader" ||
                             src.shader.name.IndexOf("InternalError", StringComparison.Ordinal) >= 0 ||
                             src.shader.name == "Legacy Shaders/Diffuse" ||
                             src.shader.name == "Diffuse"));
            if (!polluted && src != null)
            {
                try { if (src.shader.isSupported) return null; } catch { polluted = true; }
            }
            if (!polluted) return null;

            // NEVER fall back to BSP_VC — that material has null _DF and renders pure white
            // under sCG_staticVC_NDIS_SOLID (shader default texture = white).
            string key = CleanMaterialName(src != null ? src.name : goName);
            Material recovered = null;
            if (!String.IsNullOrEmpty(key)) catalog.TryGetValue(key, out recovered);
            if (recovered == null) recovered = ResolveMaterialByObjectName(goName, catalog);
            if (recovered == null) return null;
            if (String.Equals(CleanMaterialName(recovered.name), "BSP_VC", StringComparison.OrdinalIgnoreCase))
                return null;

            // Assign the RecoveredOriginal asset reference — do not embed a stripped clone.
            return recovered;
        }

        static Material ResolveMaterialByObjectName(string goName, Dictionary<string, Material> catalog)
        {
            if (String.IsNullOrEmpty(goName) || catalog == null) return null;
            string n = goName.ToLowerInvariant();
            Material m;
            if (n.StartsWith("toboggan_ground") || n.Contains("iceberg"))
            {
                if (catalog.TryGetValue("ep8_adv_slippycorridors_Iceberg 1", out m)) return m;
            }
            if (n.StartsWith("toboggan_wall") || n.Contains("snow"))
            {
                if (catalog.TryGetValue("snow_0", out m)) return m;
                if (catalog.TryGetValue("snow", out m)) return m;
            }
            if (n.StartsWith("coin"))
            {
                if (catalog.TryGetValue("UV_Coin_Relieves", out m)) return m;
            }
            if (n.Contains("skydome") || n == "background")
            {
                if (catalog.TryGetValue("iceworld_skydome_day_03", out m)) return m;
                if (catalog.TryGetValue("ENV_BKG_CloudsBed_03", out m)) return m;
            }
            return null;
        }

        // Converted bundle materials often point at unusable compiled Shader.asset blobs
        // (pink InternalErrorShader). Rebind to live Assets/Shader sources by name.
        static int RepairSceneShaders()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded) return 0;
            int changed = 0;
            var replacements = new Dictionary<Material, Material>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    Material[] shared = renderer.sharedMaterials; bool assigned = false;
                    for (int i = 0; i < shared.Length; i++)
                    {
                        Material mat = shared[i]; if (mat == null) continue;
                        Material replacement;
                        if (replacements.TryGetValue(mat, out replacement)) { if (replacement != mat) { shared[i] = replacement; assigned = true; } continue; }
                        Shader live = ShaderReplacement(mat);
                        if (live == null) { replacements.Add(mat, mat); continue; }
                        if (EditorUtility.IsPersistent(mat) && SourceAssetProtection.IsProtected(AssetDatabase.GetAssetPath(mat)))
                        {
                            if (!Paths.UserScene(scene.path)) continue;
                            replacement = new Material(mat); replacement.shader = live;
                            string folder = ObjectLibrary.OwnedFolder() + "/ShaderRepairs"; Directory.CreateDirectory(Paths.Full(folder));
                            AssetDatabase.CreateAsset(replacement, AssetDatabase.GenerateUniqueAssetPath(folder + "/" + ObjectLibrary.Safe(mat.name) + ".mat"));
                            shared[i] = replacement; assigned = true;
                        }
                        else { replacement = mat; replacement.shader = live; EditorUtility.SetDirty(replacement); }
                        replacements.Add(mat, replacement); changed++;
                    }
                    if (assigned) { renderer.sharedMaterials = shared; EditorUtility.SetDirty(renderer); }
                }
            }
            return changed;
        }

        static Shader ShaderReplacement(Material mat)
        {
            if (mat == null) return null;
            string wanted = DL_LevelMakerPlayVisuals.OriginalShaderName(mat);
            Shader live = DL_RuntimeVisualFix.GetShader(wanted);
            if (live == null || !live.isSupported || mat.shader == live || !DL_LevelMakerPlayVisuals.HasOriginalProperties(mat, live)) return null;
            return live;
        }

        static string GuessShaderName(string assetStem, string materialName)
        {
            string stem = String.IsNullOrEmpty(assetStem) ? materialName : assetStem;
            if (String.IsNullOrEmpty(stem)) return null;
            if (stem.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
                stem = Path.GetFileNameWithoutExtension(stem);
            // Common converted blob stems → live shader names in Assets/Shader.
            if (String.Equals(stem, "AlphaTest-Diffuse", StringComparison.OrdinalIgnoreCase))
                return "Unlit/Transparent Cutout";
            if (String.Equals(stem, "Mobile-Lightmap-Unlit", StringComparison.OrdinalIgnoreCase))
                return "Mobile/Unlit (Supports Lightmap)";
            if (String.Equals(stem, "Unlit-Texture_NoFog", StringComparison.OrdinalIgnoreCase))
                return "Unlit/Texture";
            if (String.Equals(stem, "Unlit-Normal", StringComparison.OrdinalIgnoreCase))
                return "Unlit/Texture";
            if (String.Equals(stem, "Unlit-Alpha", StringComparison.OrdinalIgnoreCase))
                return "Unlit/Transparent";
            return stem;
        }

        // Restore stock dormant state before client Play so GUIMicroChallenge can activate/clone normally.
        internal static void PrepareForPlay()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded ||
                !(Paths.UserScene(scene.path) || scene.path.StartsWith("Assets/LevelMaker/PlayStaging/", StringComparison.Ordinal))) return;
            int slept = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    if (t == null) continue;
                    string n = t.name;
                    // Sky stays as authored (Diffuse+tex). Only Root/GAMEPLAY go dormant for stock bootstrap.
                    if (IsAuthoringSkyNoise(n))
                        continue;
                    if (!String.Equals(n, "Root", StringComparison.Ordinal) &&
                        !String.Equals(n, "GAMEPLAY", StringComparison.Ordinal))
                        continue;
                    if (!t.gameObject.activeSelf) continue;
                    Undo.RecordObject(t.gameObject, "Level Maker restore dormant for play");
                    t.gameObject.SetActive(false);
                    EditorUtility.SetDirty(t.gameObject);
                    slept++;
                }
            }
            if (slept > 0)
                Debug.Log("[Level Maker] PrepareForPlay: Root/GAMEPLAY off=" + slept + " (broken sky left hidden)");
            EditorSceneManager.MarkSceneDirty(scene);
        }

        // Re-wake Root/GAMEPLAY after SaveAsCopy staging for Direct Play (authoring visibility).
        internal static void WakeGameplayContainers()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()) return;
            int woken = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    if (t == null) continue;
                    string n = t.name;
                    if (String.Equals(n, "Root", StringComparison.Ordinal) ||
                        String.Equals(n, "GAMEPLAY", StringComparison.Ordinal) ||
                        IsAuthoringSkyNoise(n) ||
                        n.StartsWith("toboggan_", StringComparison.Ordinal))
                        woken += ActivateWithAncestors(t.gameObject);
                }
            }
            if (woken > 0) EditorSceneManager.MarkSceneDirty(scene);
        }

        internal static void FrameAuthoringView()
        {
            SceneView view=SceneView.lastActiveSceneView;
            if(view!=null)
            {
                // A camera framed around the entire level/sky can sit beyond the
                // native fog range. Keep this an editor-only presentation choice.
                SerializedObject display=new SerializedObject(view);SerializedProperty fog=display.FindProperty("m_SceneViewState.showFog");
                if(fog!=null){fog.boolValue=false;display.ApplyModifiedProperties();}
                view.in2DMode=false;view.orthographic=false;
                foreach(GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    SpawnPlayer spawn=root.GetComponentInChildren<SpawnPlayer>(true);if(spawn==null)continue;
                    view.rotation=Quaternion.Euler(35,45,0);view.pivot=spawn.transform.position+Vector3.up*2;view.size=25;view.Repaint();return;
                }
            }
            try
            {
                GameObject ground = GameObject.Find("toboggan_ground_01");
                if (ground != null)
                {
                    Selection.activeGameObject = ground;
                    if (SceneView.lastActiveSceneView != null)
                        SceneView.lastActiveSceneView.FrameSelected();
                    return;
                }
                GameObject gp = GameObject.Find("GAMEPLAY");
                if (gp != null)
                {
                    Selection.activeGameObject = gp;
                    if (SceneView.lastActiveSceneView != null)
                        SceneView.lastActiveSceneView.FrameSelected();
                }
            }
            catch { /* framing is best-effort */ }
        }
        internal static void MakeCurrentEditable()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (Paths.UserScene(scene.path)) return;
            if(ConvertedLevelCatalog.Find(scene.path)!=null) { ConvertedLevelCatalog.CreateEditableCopy(scene.path); return; }
            if (!scene.path.StartsWith("Assets/LevelMaker/", StringComparison.Ordinal))
            { OpenToboggan(); return; }
            string destination = Reserve("chg_edit_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(destination)));
            if (!EditorSceneManager.SaveScene(scene, destination, true)) throw new IOException("Could not create your editable level.");
            CloneLighting(destination); AssetDatabase.Refresh(); EditorSceneManager.OpenScene(destination);
        }
        internal static void Open(string assetPath)
        {
            Paths.AssertProject(); Paths.AssetPath(Paths.Full(assetPath));
            if (!File.Exists(Paths.Full(assetPath)) || Path.GetExtension(assetPath) != ".unity") throw new IOException("Select an existing native .unity scene.");
            if (BeforeLeaving())
            {
                using (new EditorOperation("Opening level", "Preparing " + Path.GetFileNameWithoutExtension(assetPath) + "..."))
                {
                if (Paths.UserScene(assetPath) && ConvertedGeometryRepair.RepairFile(assetPath, ConvertedLevelCatalog.Find(assetPath)) > 0)
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                EditorOperation.Report("Loading the scene and its assets...", .3f);
                EditorSceneManager.OpenScene(assetPath, OpenSceneMode.Single);
                // Browsing originals always creates a separate copy before authoring.
                if (OriginalSceneProtection.IsOriginalScene(assetPath) && ConvertedLevelCatalog.Find(assetPath) != null)
                    ConvertedLevelCatalog.CreateEditableCopy(assetPath);
                // Wake + marker icons + shader repair for every Level Maker scene, not only UserLevels.
                if (assetPath.Replace('\\', '/').StartsWith("Assets/LevelMaker/", StringComparison.OrdinalIgnoreCase))
                {
                    EditorOperation.Report("Preparing materials and editing controls...", .85f);
                    PrepareForAuthoring(false);
                }
                }
            }
        }

        // After New() from template — also wake dormant containers for editing.
        internal static void AfterOpenNewUserLevel()
        {
            PrepareForAuthoring();
        }
        internal static bool Save()
        {
            using (new EditorOperation("Saving level", "Saving your level and recovery copy...")) { return SaveCore(); }
        }
        private static bool SaveCore()
        {
            Paths.AssertProject(); if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode before saving.");
            Scene scene = SceneManager.GetActiveScene();
            if (!Paths.UserScene(scene.path)) return SaveAs();
            Paths.NoLinks(Paths.Full(scene.path)); Paths.Backup(scene.path);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Unity did not save the scene.");
            return true;
        }
        internal static bool SaveAs()
        {
            Paths.AssertProject(); if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode before saving.");
            Scene scene = SceneManager.GetActiveScene();
            if(ConvertedLevelCatalog.Find(scene.path)!=null) { ConvertedLevelCatalog.CreateEditableCopy(scene.path); return true; }
            EditorOperation.BeforeDialog();
            string chosen = EditorUtility.SaveFilePanel("Save a separate native level", Paths.Full(Paths.UserLevels), "chg_custom_level", "unity");
            if (String.IsNullOrEmpty(chosen)) return false;
            if (!Paths.Inside(chosen, Paths.Full(Paths.UserLevels))) throw new IOException("Save user scenes under Assets/LevelMaker/UserLevels.");
            EditorOperation.Report("Saving your editable copy...", .3f);
            // One scene and one lighting container per level folder. The selected filename supplies the entry point.
            string destination = Reserve(Path.GetFileNameWithoutExtension(chosen));
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(destination)));
            if (!EditorSceneManager.SaveScene(scene, destination, true)) throw new IOException("Unity did not write the new scene.");
            CloneLighting(destination); AssetDatabase.Refresh(); EditorSceneManager.OpenScene(destination, OpenSceneMode.Single); return true;
        }
    }

    // Only authoring saves are intercepted; there is no startup, scene-opening, play or build hook.
    internal sealed class PreserveBaseline : UnityEditor.AssetModificationProcessor
    {
        static string[] OnWillSaveAssets(string[] paths)
        {
            var accepted = new List<string>(); var protectedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string list = Paths.Full(Paths.EditorRoot + "/ProtectedPaths.txt");
            if (File.Exists(list)) foreach (string p in File.ReadAllLines(list)) protectedPaths.Add(p.Trim());
            foreach (string path in paths)
            {
                if (OriginalSceneProtection.IsOriginalScene(path) || protectedPaths.Contains(path) || path.StartsWith("Assets/LevelMaker/Templates/", StringComparison.Ordinal))
                    Debug.LogWarning("Level Maker preserved baseline/template: " + path + ". Duplicate assets or use Level Maker > Save As.");
                else { if (Paths.Inside(Paths.Full(path), Application.dataPath) && File.Exists(Paths.Full(path))) Paths.Backup(path); accepted.Add(path); }
            }
            return accepted.ToArray();
        }
    }
}
