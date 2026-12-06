using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    internal enum Purpose { Authoring, NativePlay, BundleExport }
    internal sealed class Finding
    {
        internal bool error; internal string text; internal UnityEngine.Object context;
        internal Finding(bool isError, string message, UnityEngine.Object obj) { error = isError; text = message; context = obj; }
    }
    internal sealed class Report
    {
        internal readonly List<Finding> findings = new List<Finding>();
        internal int Errors { get { return findings.FindAll(delegate(Finding f) { return f.error; }).Count; } }
        internal void Add(bool error, string text, UnityEngine.Object context) { findings.Add(new Finding(error, text, context)); }
        internal string Text()
        {
            StringBuilder b = new StringBuilder("Static checks for the selected scene. This report does not test rendering, gameplay or client compatibility.\n");
            foreach (Finding f in findings) b.Append(f.error ? "ERROR: " : "NOTE: ").Append(f.text).Append('\n');
            return b.ToString();
        }
    }
    internal static class Validation
    {
        internal static Component[] AllComponents(Scene scene)
        {
            List<Component> all = new List<Component>();
            foreach (GameObject root in scene.GetRootGameObjects()) all.AddRange(root.GetComponentsInChildren<Component>(true));
            return all.ToArray();
        }
        internal static List<Component> Components(Scene scene, string type)
        {
            List<Component> result = new List<Component>();
            foreach (Component c in AllComponents(scene)) if (c != null && c.GetType().Name == type) result.Add(c);
            return result;
        }
        static void CheckReferences(UnityEngine.Object obj, Report report)
        {
            if (obj == null || obj is Texture || obj is Mesh || obj is Shader) return;
            try
            {
                SerializedObject so = new SerializedObject(obj); SerializedProperty p = so.GetIterator();
                while (p.Next(true))
                    if (p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue == null && p.objectReferenceInstanceIDValue != 0)
                        report.Add(true, obj.name + ": missing reference at " + p.propertyPath, obj);
            }
            catch (Exception ex) { report.Add(true, "Could not inspect serialized references for " + obj.name + ": " + ex.Message, obj); }
        }
        internal static Report Run(Purpose purpose, BuildTarget target)
        {
            Paths.AssertProject(); Report r = new Report(); Scene scene = SceneManager.GetActiveScene();
            if (Application.unityVersion != "5.6.7f1") r.Add(true, "Use Unity 5.6.7f1. Detected " + Application.unityVersion, null);
            if (!scene.IsValid() || !scene.isLoaded || String.IsNullOrEmpty(scene.path)) { r.Add(true, "Open and save a loaded native level scene before validation.", null); return r; }
            ConvertedLevelCatalog.Entry converted = ConvertedLevelCatalog.Find(scene.path);
            DL_LevelMakerLevel free = FreeLevelAuthoring.Settings(scene);
            string context = free != null ? free.contextSceneName : converted != null ? Path.GetFileNameWithoutExtension(converted.originalFilename) : Path.GetFileNameWithoutExtension(scene.path);
            bool campaign = DL_LevelMakerCampaignSession.HasCampaignContext(context);
            if (SceneManager.sceneCount != 1) r.Add(true, "Open exactly one level scene; additional scenes are not part of the supported template.", null);
            string name = Path.GetFileNameWithoutExtension(scene.path); string err = converted != null ? null : Paths.NameError(name);
            if (err != null) r.Add(true, "Invalid scene/bundle name. " + err, null);
            if (converted != null)
            {
                if (Path.GetFileName(scene.path) != converted.originalFilename.Substring(0, converted.originalFilename.Length - 12) + ".unity") r.Add(true, "Scene basename differs from the original bundle filename.", null);
                r.Add(false, ConvertedLevelCatalog.Status(converted) + ". Structural validation does not establish gameplay or visual parity.", null);
                if (!converted.dependenciesResolved) r.Add(true, "Conversion dependency closure is unresolved.", null);
                if (purpose == Purpose.NativePlay && !campaign && Components(scene, "GameModeMicro").Count != 1) r.Add(true, "Authentic Direct Play for this native game mode is not yet implemented. Opening, editing and exporting remain available.", null);
            }
            else if (!campaign && !name.StartsWith("chg_", StringComparison.Ordinal)) r.Add(false, "This template is a micro challenge. Use a chg_ name and register its micro-challenge data separately.", null);
            if (scene.isDirty && purpose == Purpose.BundleExport) r.Add(true, "Save your editing copy before exporting.", null);
            if (converted == null || purpose == Purpose.NativePlay)
            {
            foreach (string t in campaign ? new string[] { "GameController", "CameraController", "SpawnPlayer" } : new string[] { "GameController", "GameModeMicro", "EventController", "CameraController", "SpawnPlayer" })
            {
                List<Component> found = Components(scene, t);
                if (found.Count != 1) r.Add(true, "Expected exactly one " + t + "; found " + found.Count + ".", null);
                else if (!found[0].gameObject.activeSelf || (found[0] is Behaviour && !((Behaviour)found[0]).enabled))
                    r.Add(true, t + " is disabled on its own object.", found[0]);
            }
            if (!campaign) r.Add(false, "Original micro-challenge Root and GAMEPLAY containers are intentionally inactive until the authentic GUIMicroChallenge bootstrap activates/clones them. Use palette inactive-geometry outlines for authoring; ancestor inactivity alone is not treated as corruption.", null);
            List<Component> modes = Components(scene, "GameModeMicro");
            if (modes.Count == 1)
            {
                SerializedProperty area = new SerializedObject(modes[0]).FindProperty("GameplayArea");
                if (area == null || area.objectReferenceValue == null) r.Add(true, "GameModeMicro.GameplayArea must point to the native GAMEPLAY object.", modes[0]);
            }
            }
            if (Components(scene, "Camera").Count == 0) r.Add(true, "Missing native camera.", null);
            bool endAnchor = false;
            foreach (Component c in AllComponents(scene))
            {
                if (c == null) { r.Add(true, "Missing script in the scene hierarchy. Inspect objects with Missing (Mono Script).", null); continue; }
                if (c.name == "SpawnEndLevel") endAnchor = true;
                CheckReferences(c, r);
                Renderer renderer = c as Renderer;
                if (renderer != null) foreach (Material mat in renderer.sharedMaterials)
                    if (mat == null || mat.shader == null) r.Add(true, "Missing material/shader on " + c.name, c);
                    else if (mat.shader.name == "Hidden/InternalErrorShader") r.Add(true, "Error shader assigned to " + mat.name, mat);
                    else if (!mat.shader.isSupported) r.Add(true, "Shader is unsupported by this editor renderer: " + mat.shader.name, mat);
                MeshFilter filter = c as MeshFilter;
                if (filter != null && filter.sharedMesh == null) r.Add(true, "Missing native mesh on " + c.name, c);
            }
            if (!endAnchor && (converted == null || purpose == Purpose.NativePlay)) r.Add(true, "Missing native SpawnEndLevel anchor used by level completion.", null);
            HashSet<string> visited = new HashSet<string>(); Queue<string> pending = new Queue<string>();
            pending.Enqueue(scene.path);
            foreach (string dep in AssetDatabase.GetDependencies(new string[] { scene.path })) pending.Enqueue(dep);
            while (pending.Count > 0)
            {
                string path = pending.Dequeue(); if (!visited.Add(path)) continue;
                if (!path.StartsWith("Assets/", StringComparison.Ordinal)) continue;
                string full = Paths.Full(path); if (!File.Exists(full)) { r.Add(true, "Missing native dependency: " + path, null); continue; }
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext == ".assetbundle" || ext == ".unity3d") { r.Add(true, "Prebuilt bundles cannot be build inputs: " + path, null); continue; }
                if (ext == ".dll" || ext == ".cs" || ext == ".png" || ext == ".ogg" || ext == ".wav") continue;
                string text;
                using (StreamReader reader = new StreamReader(full))
                {
                    string first = reader.ReadLine(); if (first == null || !first.StartsWith("%YAML")) continue;
                    text = first + "\n" + reader.ReadToEnd();
                }
                if (Regex.IsMatch(text, @"(?m)^--- !u!48 ")) r.Add(purpose == Purpose.BundleExport, "Compiled Android shader has no verified editable cross-platform source: " + path, AssetDatabase.LoadMainAssetAtPath(path));
                if (Regex.IsMatch(text, @"(?im):\s*(NaN|[-+]?Infinity|\.nan|[-+]?\.inf)\s*$")) r.Add(purpose == Purpose.BundleExport, "Original non-finite serialized lighting value requires investigation: " + path, AssetDatabase.LoadMainAssetAtPath(path));
                foreach (Match m in Regex.Matches(text, @"guid: ([a-f0-9]{32})"))
                {
                    string guid = m.Groups[1].Value;
                    if (guid == "00000000000000000000000000000000" || guid == "0000000000000000e000000000000000" || guid == "0000000000000000f000000000000000") continue;
                    string dependency = AssetDatabase.GUIDToAssetPath(guid);
                    if (String.IsNullOrEmpty(dependency)) r.Add(true, "Unresolved GUID " + guid + " in " + path, AssetDatabase.LoadMainAssetAtPath(path));
                    else pending.Enqueue(dependency);
                }
                if (ext != ".unity") foreach (UnityEngine.Object obj in AssetDatabase.LoadAllAssetsAtPath(path)) CheckReferences(obj, r);
            }
            if (purpose == Purpose.NativePlay) NativePlay.AddBlockers(r);
            if (purpose == Purpose.BundleExport)
            {
                string module = Export.Module(target);
                if (module == null || !Directory.Exists(Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines/" + module)))
                    r.Add(true, "Missing Unity 5.6.7f1 build support for " + target + ".", null);
                if (EditorUserBuildSettings.activeBuildTarget != target)
                    r.Add(true, "Switch the active platform in File > Build Settings to " + target + ", wait for reimport, then validate again.", null);
                r.Add(false, "A successful build does not register the level or prove compatibility. Perform the documented same-client A/B test.", null);
            }
            r.Add(false, "Static inspection covers references and structure. It cannot prove gameplay, lighting parity, script import, or dynamically loaded resource completeness.", null);
            return r;
        }
    }
    internal static class NativePlay
    {
        internal static void AddBlockers(Report r)
        {
            r.Add(false, "Direct Play uses the native offline startup for the selected game mode. Static checks do not test gameplay.", null);
        }
        internal static Report Start()
        {
            Report report = Validation.Run(Purpose.NativePlay, EditorUserBuildSettings.activeBuildTarget);
            if (report.Errors == 0) ClientNativePlay.Start();
            return report;
        }
    }
}
