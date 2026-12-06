using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
namespace DragonLand.LevelMaker
{
    [Serializable] internal class ObjectAddress { public string name; public int occurrence; }
    [Serializable] internal class ObjectCandidate { public int sourceObject; public string label, category; public ObjectAddress[] address; public string[] types; public int[] externalReferences; }
    [Serializable] internal class ObjectSource { public string scene, originalFilename, sourceContentSha256; public int episode, order; public ObjectCandidate[] items; public bool supplement; }
    [Serializable] internal class ObjectSourcePlan { public bool complete; public ObjectSource[] scenes; }
    [InitializeOnLoad] internal static class ObjectLibraryBuilder
    {
        static ObjectSourcePlan plan;
        static ObjectCatalog catalog;
        static int sceneIndex, itemIndex;
        static Scene working;
        static Scene user;
        static string staging, report;
        sealed class MeshArrays
        {
            internal Vector3[] vertices, normals; internal Vector4[] tangents; internal Color32[] colors;
            internal Vector2[] uv, uv2, uv3, uv4; internal BoneWeight[] weights; internal Matrix4x4[] poses;
        }
        static readonly Dictionary<Mesh, MeshArrays> meshArrays = new Dictionary<Mesh, MeshArrays>();
        static MeshArrays ReadMesh(Mesh mesh)
        {
            MeshArrays data;
            if (!meshArrays.TryGetValue(mesh, out data))
            {
                data = new MeshArrays { vertices = mesh.vertices, normals = mesh.normals, tangents = mesh.tangents, colors = mesh.colors32, uv = mesh.uv, uv2 = mesh.uv2, uv3 = mesh.uv3, uv4 = mesh.uv4, weights = mesh.boneWeights, poses = mesh.bindposes };
                meshArrays.Add(mesh, data);
            }
            return data;
        }
        static readonly Dictionary<string, GameObject> hierarchy = new Dictionary<string, GameObject>();
        static string AddressKey(ObjectAddress[] address)
        {
            StringBuilder key = new StringBuilder(); foreach (ObjectAddress step in address) key.Append(step.name.Length).Append(':').Append(step.name).Append(':').Append(step.occurrence).Append('/'); return key.ToString();
        }
        static void IndexChildren(Transform parent, string prefix)
        {
            var counts = new Dictionary<string, int>();
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i); int occurrence; counts.TryGetValue(child.name, out occurrence); counts[child.name] = occurrence + 1;
                string key = prefix + child.name.Length + ":" + child.name + ":" + occurrence + "/"; hierarchy[key] = child.gameObject; IndexChildren(child, key);
            }
        }
        static void IndexWorking()
        {
            hierarchy.Clear(); var counts = new Dictionary<string, int>();
            foreach (GameObject root in working.GetRootGameObjects())
            {
                int occurrence; counts.TryGetValue(root.name, out occurrence); counts[root.name] = occurrence + 1;
                string key = root.name.Length + ":" + root.name + ":" + occurrence + "/"; hierarchy[key] = root; IndexChildren(root.transform, key);
            }
        }
        static bool busy;
        internal static bool Busy { get { return busy; } }
        static bool paused;
        static double nextIdleCheck;
        internal static bool Paused { get { return plan != null && paused; } }
        internal static void Resume() { if (plan != null) File.WriteAllText(Path.Combine(report, "resume-library-request.txt"), "resume"); }
        [Serializable] class BuildState { public int scene, item; public bool paused; public string generation; }
        static readonly HashSet<int> groundEpisodes = new HashSet<int>();
        static readonly HashSet<int> waterEpisodes = new HashSet<int>();
        static readonly Dictionary<string, ObjectEntry> geometry = new Dictionary<string, ObjectEntry>();
        static readonly HashSet<string> appearances = new HashSet<string>();
        internal static bool Running { get { return plan != null && !paused; } }
        internal static string Progress { get { return plan == null ? "" : catalog.processedScenes >= catalog.totalScenes ? "Completing remaining objects" : "Preparing objects: " + catalog.processedScenes + " / " + catalog.totalScenes + " levels"; } }
        static ObjectLibraryBuilder()
        {
            EditorApplication.update += Tick;
            EditorApplication.delayCall += ResumeBuild;
        }
        static void ResumeBuild()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            string locator = Path.Combine(Paths.Work, "Reports/object-editor-current.txt"); if (!File.Exists(locator)) return;
            report = File.ReadAllText(locator).Trim(); string statePath = Path.Combine(report, "library-state.json");
            if (!File.Exists(statePath)) return;
            BuildState state = JsonUtility.FromJson<BuildState>(File.ReadAllText(statePath)); catalog = ObjectLibrary.Read();
            if (catalog == null || catalog.generation != state.generation) return;
            string completed=Path.Combine(report,"object-library-result.json");
            string sourcePlan=Path.Combine(report,"object-source-plan.json");
            if(state.scene>=catalog.totalScenes && catalog.processedScenes>=catalog.totalScenes && File.Exists(completed) && File.GetLastWriteTimeUtc(completed)>=File.GetLastWriteTimeUtc(statePath) && File.GetLastWriteTimeUtc(completed)>=File.GetLastWriteTimeUtc(sourcePlan))return;
            plan = JsonUtility.FromJson<ObjectSourcePlan>(File.ReadAllText(sourcePlan));
            if (state.scene >= plan.scenes.Length) { plan = null; return; }
            sceneIndex = state.scene; itemIndex = state.item; paused = true;
            user = SceneManager.GetActiveScene();
            // A compilation can interrupt a disposable additive extraction scene.
            // Restore the user scene before closing only our staging copies.
            for (int i = 0; i < SceneManager.sceneCount; i++) { Scene scene = SceneManager.GetSceneAt(i); if (!scene.path.StartsWith(Paths.UserLevels + "/LibraryBuildStaging/", StringComparison.Ordinal) && scene.isLoaded) { user = scene; break; } }
            if (user.IsValid() && user.isLoaded) SceneManager.SetActiveScene(user);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--) { Scene scene = SceneManager.GetSceneAt(i); if (scene.path.StartsWith(Paths.UserLevels + "/LibraryBuildStaging/", StringComparison.Ordinal)) EditorSceneManager.CloseScene(scene, true); }
            if (catalog.signatureVersion < 3)
            {
                foreach (ObjectEntry incomplete in catalog.objects) if (incomplete.appearances.Count == 0) catalog.blocked.Add("Incomplete previous extraction | " + incomplete.label + " | No exported prefab");
                catalog.objects.RemoveAll(e => e.appearances.Count == 0);
                // Preserve every existing ID/prefab used by editing copies. Only upgrade
                // catalogue fingerprints; identical legacy rows are hidden in the chooser.
                foreach (ObjectEntry entry in catalog.objects)
                {
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(entry.appearances[0].prefab);
                    entry.signature = Signature(prefab, false); entry.aliasOf = "";
                    foreach (ObjectAppearance appearance in entry.appearances)
                        appearance.signature = Signature(AssetDatabase.LoadAssetAtPath<GameObject>(appearance.prefab), true);
                    ObjectEntry first;
                    if (geometry.TryGetValue(entry.signature, out first)) entry.aliasOf = first.id;
                    else geometry.Add(entry.signature, entry);
                }
                catalog.signatureVersion = 3; SaveCatalog();
            }
            if (catalog.signatureVersion < 4)
            {
                foreach (ObjectEntry alias in catalog.objects) if (!String.IsNullOrEmpty(alias.aliasOf))
                {
                    ObjectEntry canonical = catalog.objects.Find(e => e.id == alias.aliasOf);
                    if (canonical == null) continue;
                    foreach (ObjectAppearance appearance in alias.appearances)
                        if (!canonical.appearances.Exists(a => a.signature == appearance.signature)) canonical.appearances.Add(appearance);
                }
                catalog.signatureVersion = 4; SaveCatalog();
            }
            foreach (ObjectEntry entry in catalog.objects) { if (String.IsNullOrEmpty(entry.aliasOf)) geometry[entry.signature] = entry; foreach (ObjectAppearance appearance in entry.appearances) appearances.Add(entry.id + ":" + appearance.signature); }
            foreach (ObjectAppearance appearance in catalog.surfaces) groundEpisodes.Add(appearance.episode);
            foreach (ObjectAppearance appearance in catalog.water) waterEpisodes.Add(appearance.episode);
        }
        internal static void Pause()
        {
            if (plan == null || (paused && (!working.IsValid() || !working.isLoaded))) return;
            paused = true;
            if (busy) return;
            CloseWorking();
        }
        static void CloseWorking()
        {
            if (user.IsValid() && user.isLoaded) SceneManager.SetActiveScene(user);
            if (working.IsValid() && working.isLoaded) EditorSceneManager.CloseScene(working, true);
            working = new Scene(); hierarchy.Clear(); meshArrays.Clear(); meshDescriptions.Clear(); materialDescriptions.Clear(); SaveCatalog(); SaveState();
        }
        static void SaveState()
        { File.WriteAllText(Path.Combine(report, "library-state.json"), JsonUtility.ToJson(new BuildState { scene = sceneIndex, item = itemIndex, paused = paused, generation = catalog.generation }, true)); }
        internal static void Begin()
        {
            Paths.AssertProject();
            if (plan != null || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Wait for the current operation to finish.");
            report = File.ReadAllText(Path.Combine(Paths.Work, "Reports/object-editor-current.txt")).Trim();
            plan = JsonUtility.FromJson<ObjectSourcePlan>(File.ReadAllText(Path.Combine(report, "object-source-plan.json")));
            if (!plan.complete) { plan = null; throw new InvalidOperationException("Source inventory is still being generated."); }
            user = SceneManager.GetActiveScene();
            catalog = new ObjectCatalog { generation = "g" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss"), totalScenes = Array.FindAll(plan.scenes, x => !x.supplement).Length, signatureVersion = 4 };
            sceneIndex = itemIndex = 0; paused = false; geometry.Clear(); appearances.Clear(); groundEpisodes.Clear(); waterEpisodes.Clear();
            Directory.CreateDirectory(Paths.Full(ObjectLibrary.Root + "/" + catalog.generation));
            Debug.Log("[Level Maker] Building the first-appearance object library from protected source scenes.");
        }
        static void Tick()
        {
            // Idle extraction must not read locator/request files every frame.
            // Active extraction retains its existing bounded work slices.
            if(plan==null || paused)
            {
                if(EditorApplication.timeSinceStartup<nextIdleCheck)return;
                nextIdleCheck=EditorApplication.timeSinceStartup+2;
            }
            if (busy || Path.GetFileName(Paths.Project) != "DragonLandLevelMaker" || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (plan != null && File.Exists(Path.Combine(report, "restart-library-request.txt")) && SceneManager.sceneCount == 1)
            {
                File.Move(Path.Combine(report, "restart-library-request.txt"), Path.Combine(report, "restart-library-started-" + Guid.NewGuid().ToString("N") + ".txt"));
                Pause(); plan = JsonUtility.FromJson<ObjectSourcePlan>(File.ReadAllText(Path.Combine(report, "object-source-plan.json")));
                sceneIndex = itemIndex = catalog.processedScenes = 0; user = SceneManager.GetActiveScene(); paused = false; SaveState(); SaveCatalog();
            }
            if (paused && plan != null)
            {
                string resume = Path.Combine(report, "resume-library-request.txt");
                if (!File.Exists(resume) || SceneManager.sceneCount != 1) return;
                File.Move(resume, Path.Combine(report, "resume-started-" + Guid.NewGuid().ToString("N") + ".txt"));
                user = SceneManager.GetActiveScene(); if (SceneManager.sceneCount != 1) return;
                paused = false; SaveState();
            }
            if (plan == null)
            {
                string locator = Path.Combine(Paths.Work, "Reports/object-editor-current.txt"); if (!File.Exists(locator)) return;
                string request = Path.Combine(File.ReadAllText(locator).Trim(), "build-library-request.txt");
                if (!File.Exists(request)) return;
                File.Move(request, request + ".started");
                try { Begin(); } catch (Exception e) { Debug.LogException(e); }
                return;
            }
            busy = true;
            try
            {
                if (sceneIndex == plan.scenes.Length)
                {
                    if (String.IsNullOrEmpty(catalog.template)) catalog.template = FreeLevelAuthoring.BuildTemplate(catalog);
                    SaveCatalog(); File.WriteAllText(Path.Combine(report, "object-library-result.json"), JsonUtility.ToJson(catalog, true));
                    Debug.Log("[Level Maker] Library built: " + catalog.objects.Count + " distinct objects; " + catalog.blocked.Count + " unresolved source candidates recorded.");
                    plan = null; return;
                }
                ObjectSource source = plan.scenes[sceneIndex];
                if (!working.IsValid() || !working.isLoaded)
                {
                    staging = Paths.UserLevels + "/LibraryBuildStaging/" + Guid.NewGuid().ToString("N").Substring(0, 12) + "/" + Path.GetFileName(source.scene);
                    Paths.WriteNew(Paths.Full(staging), File.ReadAllText(Paths.Full(source.scene)));
                    ConvertedGeometryRepair.RepairFile(staging, ConvertedLevelCatalog.Find(source.scene));
                    AssetDatabase.ImportAsset(staging, ImportAssetOptions.ForceSynchronousImport);
                    working = EditorSceneManager.OpenScene(staging, OpenSceneMode.Additive);
                    meshArrays.Clear(); meshDescriptions.Clear(); materialDescriptions.Clear(); IndexWorking();
                    foreach (GameObject root in working.GetRootGameObjects()) root.SetActive(false);
                    CaptureSurfaces(source);
                    SceneManager.SetActiveScene(user);
                    return;
                }
                // Work in bounded slices so the existing Editor remains responsive.
                SceneManager.SetActiveScene(working);
                double deadline = EditorApplication.timeSinceStartup + .12;
                // Do not hold the global asset-import lock. Unity 5.6 can reenter
                // editor callbacks from an import; all work is guarded by busy.
                do
                {
                    if (itemIndex >= source.items.Length) break;
                    ObjectCandidate candidate = source.items[itemIndex++];
                    GameObject original = Find(working, candidate.address);
                    if (original == null) { Block(source, candidate, "Source hierarchy address did not resolve"); continue; }
                    try { Extract(original, source, candidate); }
                    catch (InvalidOperationException e) { Block(source, candidate, e.Message); }
                }
                while (!paused && itemIndex < source.items.Length && EditorApplication.timeSinceStartup < deadline);
                SceneManager.SetActiveScene(user);
                if (itemIndex < source.items.Length) return;
                SceneManager.SetActiveScene(user); EditorSceneManager.CloseScene(working, true); working = new Scene(); hierarchy.Clear(); meshArrays.Clear(); meshDescriptions.Clear(); materialDescriptions.Clear();
                // Only our fresh disposable scene is removed. Sources are never opened for saving.
                AssetDatabase.DeleteAsset(staging); sceneIndex++; itemIndex = 0; if (!source.supplement) catalog.processedScenes++;
                if (sceneIndex >= 1 && String.IsNullOrEmpty(catalog.template) && catalog.surfaces.Exists(a => a.episode == 1) && catalog.water.Exists(a => a.episode == 1))
                    try { catalog.template = FreeLevelAuthoring.BuildTemplate(catalog); } catch (Exception e) { File.WriteAllText(Path.Combine(report, "template-pending.txt"), e.ToString()); }
                SaveCatalog();
                SaveState();
                File.WriteAllText(Path.Combine(report, "library-progress.json"), JsonUtility.ToJson(catalog, true));
            }
            catch (Exception e)
            {
                if (user.IsValid() && user.isLoaded) SceneManager.SetActiveScene(user);
                if (working.IsValid() && working.isLoaded) EditorSceneManager.CloseScene(working, true);
                File.WriteAllText(Path.Combine(report, "library-failed.txt"), e.ToString()); Debug.LogException(e); plan = null;
            }
            finally { busy = false; if (paused && plan != null) CloseWorking(); }
        }
        internal static bool IsWaterSurface(MeshRenderer renderer)
        {
            string name = renderer.name.ToLowerInvariant();
            if (name.Contains("rock") || name.Contains("foam") || name.Contains("waterfall") || name.Contains("trigger") || name.Contains("collision")) return false;
            Vector3 dimensions = renderer.bounds.size;
            bool horizontal = dimensions.x > 5 && dimensions.z > 5 && dimensions.y < Mathf.Max(dimensions.x, dimensions.z) * .1f;
            if (!horizontal) return false;
            if (System.Text.RegularExpressions.Regex.IsMatch(name, @"^(sea(?:vc)?|asian_sea|iceworld_sea|env_legendarysea)(?:_\d+)?(?: \(\d+\))?$") || name.Replace("_", "").Contains("waterplane")) return true;
            for (Transform parent=renderer.transform.parent;parent!=null;parent=parent.parent)
                if(parent.name.Equals("ENV_LegendarySea_01",StringComparison.OrdinalIgnoreCase))return true;
            Material material = renderer.sharedMaterial; if (material == null || material.shader == null) return false;
            string shader = material.shader.name.ToLowerInvariant(); Vector3 size = renderer.bounds.size;
            return (shader.Contains("ocean") || shader.Contains("seavc") || shader.Contains("water")) && size.y < Mathf.Max(size.x, size.z) * .1f;
        }
        static void CaptureSurfaces(ObjectSource source)
        {
            if (source.episode > 12) return;
            foreach (GameObject root in working.GetRootGameObjects()) foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string name = renderer.name.ToLowerInvariant();
                if (!groundEpisodes.Contains(source.episode) && name.Contains("ground") && !name.Contains("collision"))
                {
                    Material material = renderer.sharedMaterial;
                    if (material != null && material.shader != null && material.shader.isSupported && !material.shader.name.Contains("InternalError"))
                    {
                        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube); block.name = "Ground block";
                        try
                        {
                            Mesh mesh = Object.Instantiate(block.GetComponent<MeshFilter>().sharedMesh); mesh.name = "Ground block mesh";
                            Color32 color = new Color32(255, 255, 255, 255); Mesh original = renderer.GetComponent<MeshFilter>().sharedMesh;
                            if (original != null && original.colors32.Length > 0)
                            {
                                int sub = renderer.isPartOfStaticBatch ? new SerializedObject(renderer).FindProperty("m_StaticBatchInfo").FindPropertyRelative("firstSubMesh").intValue : 0;
                                int[] indices = original.GetIndices(sub); if (indices.Length > 0) color = original.colors32[indices[0]];
                            }
                            Color32[] colors = new Color32[mesh.vertexCount]; for (int i = 0; i < colors.Length; i++) colors[i] = color; mesh.colors32 = colors;
                            block.GetComponent<MeshFilter>().sharedMesh = mesh; block.GetComponent<MeshRenderer>().sharedMaterial = material;
                            block.transform.localScale = new Vector3(6, 1, 6);
                            string folder = ObjectLibrary.Root + "/" + catalog.generation + "/surfaces/episode_" + source.episode; Directory.CreateDirectory(Paths.Full(folder));
                            PersistAssets(block, folder); string prefab = folder + "/Ground.prefab"; PrefabUtility.CreatePrefab(prefab, block);
                            catalog.surfaces.Add(new ObjectAppearance { id = "ground_ep" + source.episode, label = "Episode " + source.episode, episode = source.episode, prefab = prefab, sourceScene = source.scene, sourceBundle = source.originalFilename, sourceSha256 = source.sourceContentSha256 }); groundEpisodes.Add(source.episode);
                            Object.DestroyImmediate(mesh);
                        }
                        finally { Object.DestroyImmediate(block); }
                    }
                }
                if (!waterEpisodes.Contains(source.episode) && IsWaterSurface(renderer))
                {
                    Material material = renderer.sharedMaterial;
                    if (material == null || material.shader == null || !material.shader.isSupported || material.shader.name.Contains("InternalError")) continue;
                    GameObject water = Object.Instantiate(renderer.gameObject); water.name = "Water"; water.transform.SetParent(null, true);
                    try
                    {
                        foreach (Component component in water.GetComponentsInChildren<Component>(true)) if (component == null) throw new InvalidOperationException("Missing water component");
                        MeshFilter filter = water.GetComponent<MeshFilter>(); if (filter == null || filter.sharedMesh == null) continue;
                        Mesh mesh = renderer.isPartOfStaticBatch ? ExtractBatch(renderer) : Object.Instantiate(filter.sharedMesh); filter.sharedMesh = mesh;
                        SerializedObject data = new SerializedObject(water.GetComponent<MeshRenderer>()); SerializedProperty batch = data.FindProperty("m_StaticBatchInfo"); batch.FindPropertyRelative("firstSubMesh").intValue = batch.FindPropertyRelative("subMeshCount").intValue = 0; data.ApplyModifiedProperties();
                        // Keep original UVs/colors/animation; only normalize its authoring position.
                        water.transform.position = Vector3.zero; water.SetActive(true);
                        string folder = ObjectLibrary.Root + "/" + catalog.generation + "/water/episode_" + source.episode; Directory.CreateDirectory(Paths.Full(folder));
                        PersistAssets(water, folder); string prefab = folder + "/Water.prefab"; PrefabUtility.CreatePrefab(prefab, water);
                        catalog.water.Add(new ObjectAppearance { id = "water_ep" + source.episode, label = "Episode " + source.episode, episode = source.episode, prefab = prefab, sourceScene = source.scene, sourceBundle = source.originalFilename, sourceSha256 = source.sourceContentSha256 }); waterEpisodes.Add(source.episode);
                        Object.DestroyImmediate(mesh);
                    }
                    catch (InvalidOperationException e) { catalog.blocked.Add(source.originalFilename + " | Water | " + e.Message); }
                    finally { Object.DestroyImmediate(water); }
                }
            }
        }
        static void Block(ObjectSource source, ObjectCandidate item, string reason)
        { catalog.blocked.Add(source.originalFilename + " | " + item.label + " | " + reason); }
        static void SaveCatalog()
        {
            // The earliest source appearance is the default, even when a previous
            // partial pass reached a later episode first. IDs and native assets stay fixed.
            foreach (ObjectEntry entry in catalog.objects) entry.appearances.Sort(delegate(ObjectAppearance a, ObjectAppearance b) {
                int episode = a.episode.CompareTo(b.episode); if (episode != 0) return episode;
                ObjectSource left = Array.Find(plan.scenes, x => x.scene == a.sourceScene), right = Array.Find(plan.scenes, x => x.scene == b.sourceScene);
                int order = (left == null ? 10000 : left.order).CompareTo(right == null ? 10000 : right.order);
                return order != 0 ? order : String.CompareOrdinal(a.sourceBundle, b.sourceBundle);
            });
            string path = Paths.Full(ObjectLibrary.CatalogPath); if (File.Exists(path)) Paths.Backup(ObjectLibrary.CatalogPath);
            File.WriteAllText(path, JsonUtility.ToJson(catalog, true));
            ObjectLibrary.Invalidate();
        }
        static GameObject Find(Scene scene, ObjectAddress[] address)
        {
            if (scene == working && hierarchy.Count > 0) { GameObject indexed; return hierarchy.TryGetValue(AddressKey(address), out indexed) ? indexed : null; }
            Transform current = null;
            foreach (ObjectAddress step in address)
            {
                int found = 0; Transform next = null;
                if (current == null) { foreach (GameObject root in scene.GetRootGameObjects()) if (root.name == step.name && found++ == step.occurrence) { next = root.transform; break; } }
                else for (int i = 0; i < current.childCount; i++) { Transform child = current.GetChild(i); if (child.name == step.name && found++ == step.occurrence) { next = child; break; } }
                if (next == null) return null; current = next;
            }
            return current == null ? null : current.gameObject;
        }
        static bool Inside(Object obj, Transform root)
        {
            GameObject go = obj as GameObject; Component component = obj as Component;
            if (go == null && component != null) go = component.gameObject;
            return go == null || go.transform == root || go.transform.IsChildOf(root);
        }
        static bool PureWaypoints(Transform root)
        {
            Transform[] points = root.GetComponentsInChildren<Transform>(true);
            if (points.Length > 128) return false;
            foreach (Transform point in points) if (point.GetComponents<Component>().Length != 1) return false;
            return true;
        }
        static bool Forbidden(Component component)
        {
            string name = component.GetType().Name;
            return name.Contains("GameController") || name.Contains("GameMode") || name.Contains("CameraController") || name.Contains("Tutorial") || component is Camera || component is AudioListener;
        }
        static void Extract(GameObject original, ObjectSource source, ObjectCandidate item)
        {
            // Missing components are not silently stripped or advertised as ready.
            foreach (Component component in original.GetComponentsInChildren<Component>(true)) if (component == null) throw new InvalidOperationException("Missing source component");
            GameObject clone = Object.Instantiate(original); clone.name = item.label; clone.transform.SetParent(null, true);
            var transient = new List<Object>();
            try
            {
                // External waypoint transforms become local points. Other scene-owned
                // component references require a complete assembly and are held back.
                var points = new Dictionary<Transform, Transform>();
                foreach (Component component in clone.GetComponentsInChildren<Component>(true))
                {
                    if (Forbidden(component)) throw new InvalidOperationException("Scene bootstrap component belongs outside the object library");
                    SerializedObject data = new SerializedObject(component); SerializedProperty p = data.GetIterator();
                    while (p.Next(true))
                    {
                        if (p.propertyType != SerializedPropertyType.ObjectReference || p.objectReferenceValue == null || Inside(p.objectReferenceValue, clone.transform) || EditorUtility.IsPersistent(p.objectReferenceValue)) continue;
                        Transform waypoint = p.objectReferenceValue as Transform;
                        GameObject waypointObject = p.objectReferenceValue as GameObject;
                        if (waypoint == null && waypointObject != null) waypoint = waypointObject.transform;
                        if (waypoint == null || !PureWaypoints(waypoint)) throw new InvalidOperationException("External scene reference at " + component.GetType().Name + "." + p.propertyPath);
                        Transform owned;
                        if (!points.TryGetValue(waypoint, out owned))
                        {
                            GameObject point = Object.Instantiate(waypoint.gameObject); point.name = waypoint.name; point.transform.SetParent(clone.transform, true); point.transform.position = waypoint.position; point.transform.rotation = waypoint.rotation; owned = point.transform; points.Add(waypoint, owned);
                        }
                        p.objectReferenceValue = waypointObject == null ? (Object)owned : owned.gameObject;
                    }
                    data.ApplyModifiedProperties();
                }
                Renderer[] originals = original.GetComponentsInChildren<Renderer>(true), renderers = clone.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < renderers.Length; i++)
                {
                    Renderer renderer = renderers[i];
                    MeshFilter rendererGeometry = renderer.GetComponent<MeshFilter>(); SkinnedMeshRenderer skinned = renderer as SkinnedMeshRenderer;
                    if (renderer.enabled && ((renderer is MeshRenderer && (rendererGeometry == null || rendererGeometry.sharedMesh == null)) || (skinned != null && skinned.sharedMesh == null))) throw new InvalidOperationException("Enabled source renderer has no native mesh");
                    if (renderer.enabled) foreach (Material material in renderer.sharedMaterials)
                        if (material == null || material.shader == null || !material.shader.isSupported || material.shader.name.Contains("InternalError")) throw new InvalidOperationException("Unresolved source material or shader");
                    MeshRenderer meshRenderer = originals[i] as MeshRenderer;
                    if (meshRenderer != null && meshRenderer.isPartOfStaticBatch)
                    {
                        MeshFilter filter = renderer.GetComponent<MeshFilter>(); Mesh mesh = ExtractBatch(meshRenderer); transient.Add(mesh); filter.sharedMesh = mesh;
                        SerializedObject state = new SerializedObject(renderer); SerializedProperty batch = state.FindProperty("m_StaticBatchInfo");
                        batch.FindPropertyRelative("firstSubMesh").intValue = batch.FindPropertyRelative("subMeshCount").intValue = 0;
                        state.FindProperty("m_StaticBatchRoot").objectReferenceValue = null; state.ApplyModifiedProperties();
                    }
                    renderer.lightmapIndex = -1; renderer.lightmapScaleOffset = new Vector4(1, 1, 0, 0);
                }
                clone.transform.position = Vector3.zero; clone.transform.rotation = Quaternion.identity; clone.SetActive(true);
                string shape = Signature(clone, false), style = Signature(clone, true); ObjectEntry entry;
                bool newEntry = !geometry.TryGetValue(shape, out entry);
                bool boss=false;foreach(IEnemy enemy in original.GetComponentsInChildren<IEnemy>(true))if(enemy.Tier==IEnemy.EnemyTier.TBOSS)boss=true;
                if (newEntry) entry = new ObjectEntry { id = shape.Substring(0, 20), signature = shape, label = Nice(item.label), category = boss ? "Bosses" : item.category };
                if (appearances.Contains(entry.id + ":" + style)) return;
                string folder = ObjectLibrary.Root + "/" + catalog.generation + "/" + entry.id + "/" + style.Substring(0, 16);
                if (Directory.Exists(Paths.Full(folder))) folder += "/" + Guid.NewGuid().ToString("N").Substring(0, 12);
                Directory.CreateDirectory(Paths.Full(folder));
                PersistAssets(clone, folder);
                DL_LevelMakerElement identity = clone.AddComponent<DL_LevelMakerElement>(); identity.elementId = entry.id; identity.appearanceId = style.Substring(0, 16);
                string prefab = folder + "/" + ObjectLibrary.Safe(item.label) + ".prefab";
                PrefabUtility.CreatePrefab(prefab, clone, ReplacePrefabOptions.Default);
                if (newEntry) { geometry.Add(shape, entry); catalog.objects.Add(entry); }
                appearances.Add(entry.id + ":" + style);
                entry.appearances.Add(new ObjectAppearance { id = identity.appearanceId, signature = style, episode = source.episode, label = source.episode == 99 ? "Challenge appearance" : "Episode " + source.episode, prefab = prefab, sourceScene = source.scene, sourceBundle = source.originalFilename, sourceSha256 = source.sourceContentSha256, hasDefaultRotation = true, defaultRotation = original.transform.rotation });
            }
            finally { Object.DestroyImmediate(clone); foreach (Object obj in transient) if (obj != null && !EditorUtility.IsPersistent(obj)) { Mesh transientMesh = obj as Mesh; if (transientMesh != null) { meshArrays.Remove(transientMesh); meshDescriptions.Remove(transientMesh); } Object.DestroyImmediate(obj); } }
        }
        internal static Mesh ExtractBatch(MeshRenderer renderer)
        {
            Mesh input = renderer.GetComponent<MeshFilter>().sharedMesh; SerializedObject state = new SerializedObject(renderer); SerializedProperty batch = state.FindProperty("m_StaticBatchInfo");
            int first = batch.FindPropertyRelative("firstSubMesh").intValue, count = batch.FindPropertyRelative("subMeshCount").intValue;
            Transform root = state.FindProperty("m_StaticBatchRoot").objectReferenceValue as Transform;
            Matrix4x4 local = renderer.transform.worldToLocalMatrix * (root == null ? Matrix4x4.identity : root.localToWorldMatrix);
            Matrix4x4 normalMatrix = local.inverse.transpose;
            var map = new Dictionary<int, int>(); var ids = new List<int>(); var triangles = new List<int[]>();
            for (int sub = first; sub < first + count; sub++)
            {
                int[] indices = input.GetIndices(sub);
                for (int i = 0; i < indices.Length; i++) { int next; if (!map.TryGetValue(indices[i], out next)) { next = ids.Count; map.Add(indices[i], next); ids.Add(indices[i]); } indices[i] = next; }
                triangles.Add(indices);
            }
            Mesh mesh = new Mesh(); mesh.name = renderer.name + " mesh";
            MeshArrays sourceData = ReadMesh(input);
            Vector3[] vertices = sourceData.vertices, normals = sourceData.normals; Vector4[] tangents = sourceData.tangents; Color32[] colors = sourceData.colors;
            Vector2[] uv = sourceData.uv, uv2 = sourceData.uv2, uv3 = sourceData.uv3, uv4 = sourceData.uv4;
            var v = new Vector3[ids.Count]; var n = normals.Length == vertices.Length ? new Vector3[ids.Count] : null;
            var t = tangents.Length == vertices.Length ? new Vector4[ids.Count] : null; var c = colors.Length == vertices.Length ? new Color32[ids.Count] : null;
            var a = uv.Length == vertices.Length ? new Vector2[ids.Count] : null; var b = uv2.Length == vertices.Length ? new Vector2[ids.Count] : null;
            var d = uv3.Length == vertices.Length ? new Vector2[ids.Count] : null; var e = uv4.Length == vertices.Length ? new Vector2[ids.Count] : null;
            for (int i = 0; i < ids.Count; i++)
            {
                int index = ids[i]; v[i] = local.MultiplyPoint3x4(vertices[index]);
                if (n != null) n[i] = normalMatrix.MultiplyVector(normals[index]).normalized;
                if (t != null) { Vector3 direction = local.MultiplyVector(new Vector3(tangents[index].x, tangents[index].y, tangents[index].z)).normalized; t[i] = new Vector4(direction.x, direction.y, direction.z, tangents[index].w * (local.determinant < 0 ? -1 : 1)); }
                if (c != null) c[i] = colors[index]; if (a != null) a[i] = uv[index]; if (b != null) b[i] = uv2[index]; if (d != null) d[i] = uv3[index]; if (e != null) e[i] = uv4[index];
            }
            mesh.vertices = v; if (n != null) mesh.normals = n; if (t != null) mesh.tangents = t; if (c != null) mesh.colors32 = c;
            if (a != null) mesh.uv = a; if (b != null) mesh.uv2 = b; if (d != null) mesh.uv3 = d; if (e != null) mesh.uv4 = e;
            mesh.subMeshCount = count; for (int i = 0; i < count; i++) mesh.SetIndices(triangles[i], input.GetTopology(first + i), i);
            mesh.RecalculateBounds(); return mesh;
        }
        static string Signature(GameObject root, bool style)
        {
            StringBuilder text = new StringBuilder();
            foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
            {
                text.Append(transform == root.transform ? "Root" : transform.name).Append('|').Append(transform.gameObject.activeSelf).Append('|').Append(transform.gameObject.layer).Append('|').Append(transform.gameObject.tag).Append(transform.localPosition.ToString("F3")).Append(transform.localRotation.ToString("F3")).Append(transform == root.transform ? "model scale" : transform.localScale.ToString("F3"));
                foreach (Component component in transform.GetComponents<Component>())
                {
                    if (component is Transform || component is DL_LevelMakerElement) continue;
                    text.Append(component.GetType().FullName);
                    MeshFilter filter = component as MeshFilter; SkinnedMeshRenderer skin = component as SkinnedMeshRenderer; MeshCollider collider = component as MeshCollider;
                    Mesh mesh = filter != null ? filter.sharedMesh : skin != null ? skin.sharedMesh : collider != null ? collider.sharedMesh : null;
                    if (mesh != null)
                    {
                        MeshArrays meshData = ReadMesh(mesh);
                        text.Append(DescribeMesh(mesh, meshData));
                        if (style) foreach (Color32 color in meshData.colors) text.Append(color.r).Append(':').Append(color.g).Append(':').Append(color.b).Append(':').Append(color.a).Append(';');
                    }
                    Renderer renderer = component as Renderer;
                    if (renderer != null)
                    {
                        text.Append("slots:").Append(renderer.sharedMaterials.Length);
                        if (style) foreach (Material material in renderer.sharedMaterials) text.Append(MaterialSignature(material));
                    }
                    SerializedObject data = new SerializedObject(component); SerializedProperty p = data.GetIterator();
                    while (p.NextVisible(true))
                    {
                        if (p.propertyPath == "m_ObjectHideFlags" || p.propertyPath == "m_PrefabParentObject" || p.propertyPath == "m_PrefabInternal" || p.propertyPath == "m_GameObject" || p.propertyPath == "m_Script" || p.propertyPath.StartsWith("m_Materials", StringComparison.Ordinal) || p.propertyPath.StartsWith("m_StaticBatch", StringComparison.Ordinal) || p.propertyPath.Contains("Lightmap") || p.propertyType == SerializedPropertyType.Generic) continue;
                        if (p.propertyType == SerializedPropertyType.ObjectReference)
                        {
                            if (p.objectReferenceValue is Mesh) continue;
                            Transform reference = p.objectReferenceValue as Transform;
                            Component referencedComponent = p.objectReferenceValue as Component;
                            GameObject referencedObject = p.objectReferenceValue as GameObject;
                            if (reference == null && referencedObject != null) reference = referencedObject.transform;
                            if (reference == null && referencedComponent != null && !EditorUtility.IsPersistent(referencedComponent)) reference = referencedComponent.transform;
                            if (reference != null) text.Append(p.propertyPath).Append('=').Append(Relative(root.transform, reference)).Append(':').Append(p.objectReferenceValue.GetType().FullName);
                            else if (p.objectReferenceValue != null) text.Append(p.propertyPath).Append('=').Append(AssetDatabase.GetAssetPath(p.objectReferenceValue));
                            continue;
                        }
                        text.Append(p.propertyPath).Append('=');
                        switch (p.propertyType) { case SerializedPropertyType.Boolean: text.Append(p.boolValue); break; case SerializedPropertyType.Integer: case SerializedPropertyType.Enum: text.Append(p.intValue); break; case SerializedPropertyType.Float: text.Append(p.floatValue.ToString("R", System.Globalization.CultureInfo.InvariantCulture)); break; case SerializedPropertyType.String: text.Append(p.stringValue); break; case SerializedPropertyType.Vector3: text.Append(p.vector3Value.ToString("F3")); break; }
                    }
                }
            }
            using (SHA256 sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString()))).Replace("-", "").ToLowerInvariant();
        }
        static readonly Dictionary<Mesh, string> meshDescriptions = new Dictionary<Mesh, string>();
        static readonly Dictionary<Material, string> materialDescriptions = new Dictionary<Material, string>();
        static string DescribeMesh(Mesh mesh, MeshArrays meshData)
        {
            string description; if (meshDescriptions.TryGetValue(mesh, out description)) return description;
            StringBuilder text = new StringBuilder();
                        foreach (Vector3 vertex in meshData.vertices) text.Append(vertex.ToString("F3"));
                        foreach (Vector2 coordinate in meshData.uv) text.Append(coordinate.ToString("F4"));
                        text.Append("submeshes:").Append(mesh.subMeshCount);
                        for (int sub = 0; sub < mesh.subMeshCount; sub++) { text.Append("sub:").Append(sub).Append(':').Append(mesh.GetTopology(sub)); foreach (int index in mesh.GetIndices(sub)) text.Append(index).Append(','); }
                        foreach (Vector3 normal in meshData.normals) text.Append(normal.ToString("F6"));
                        foreach (Vector4 tangent in meshData.tangents) text.Append(tangent.ToString("F6"));
                        foreach (Vector2 coordinate in meshData.uv2) text.Append(coordinate.ToString("F6"));
                        foreach (Vector2 coordinate in meshData.uv3) text.Append(coordinate.ToString("F6"));
                        foreach (Vector2 coordinate in meshData.uv4) text.Append(coordinate.ToString("F6"));
                        foreach (BoneWeight weight in meshData.weights) text.Append(weight.boneIndex0).Append(',').Append(weight.boneIndex1).Append(',').Append(weight.boneIndex2).Append(',').Append(weight.boneIndex3).Append(':').Append(weight.weight0.ToString("R")).Append(',').Append(weight.weight1.ToString("R")).Append(',').Append(weight.weight2.ToString("R")).Append(',').Append(weight.weight3.ToString("R"));
                        foreach (Matrix4x4 pose in meshData.poses) text.Append(pose.ToString("F6"));
            description = text.ToString(); meshDescriptions.Add(mesh, description); return description;
        }
        internal static bool SignatureCacheMatches(GameObject root)
        { return Signature(root, false) == SignatureReference(root, false) && Signature(root, true) == SignatureReference(root, true); }
        static string SignatureReference(GameObject root, bool style)
        {
            StringBuilder text = new StringBuilder();
            foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
            {
                text.Append(transform == root.transform ? "Root" : transform.name).Append('|').Append(transform.gameObject.activeSelf).Append('|').Append(transform.gameObject.layer).Append('|').Append(transform.gameObject.tag).Append(transform.localPosition.ToString("F3")).Append(transform.localRotation.ToString("F3")).Append(transform == root.transform ? "model scale" : transform.localScale.ToString("F3"));
                foreach (Component component in transform.GetComponents<Component>())
                {
                    if (component is Transform || component is DL_LevelMakerElement) continue;
                    text.Append(component.GetType().FullName);
                    MeshFilter filter = component as MeshFilter; SkinnedMeshRenderer skin = component as SkinnedMeshRenderer; MeshCollider collider = component as MeshCollider;
                    Mesh mesh = filter != null ? filter.sharedMesh : skin != null ? skin.sharedMesh : collider != null ? collider.sharedMesh : null;
                    if (mesh != null)
                    {
                        MeshArrays meshData = ReadMesh(mesh);
                        foreach (Vector3 vertex in meshData.vertices) text.Append(vertex.ToString("F3"));
                        foreach (Vector2 coordinate in meshData.uv) text.Append(coordinate.ToString("F4"));
                        text.Append("submeshes:").Append(mesh.subMeshCount);
                        for (int sub = 0; sub < mesh.subMeshCount; sub++) { text.Append("sub:").Append(sub).Append(':').Append(mesh.GetTopology(sub)); foreach (int index in mesh.GetIndices(sub)) text.Append(index).Append(','); }
                        foreach (Vector3 normal in meshData.normals) text.Append(normal.ToString("F6"));
                        foreach (Vector4 tangent in meshData.tangents) text.Append(tangent.ToString("F6"));
                        foreach (Vector2 coordinate in meshData.uv2) text.Append(coordinate.ToString("F6"));
                        foreach (Vector2 coordinate in meshData.uv3) text.Append(coordinate.ToString("F6"));
                        foreach (Vector2 coordinate in meshData.uv4) text.Append(coordinate.ToString("F6"));
                        foreach (BoneWeight weight in meshData.weights) text.Append(weight.boneIndex0).Append(',').Append(weight.boneIndex1).Append(',').Append(weight.boneIndex2).Append(',').Append(weight.boneIndex3).Append(':').Append(weight.weight0.ToString("R")).Append(',').Append(weight.weight1.ToString("R")).Append(',').Append(weight.weight2.ToString("R")).Append(',').Append(weight.weight3.ToString("R"));
                        foreach (Matrix4x4 pose in meshData.poses) text.Append(pose.ToString("F6"));
                        if (style) foreach (Color32 color in meshData.colors) text.Append(color.r).Append(':').Append(color.g).Append(':').Append(color.b).Append(':').Append(color.a).Append(';');
                    }
                    Renderer renderer = component as Renderer;
                    if (renderer != null)
                    {
                        text.Append("slots:").Append(renderer.sharedMaterials.Length);
                        if (style) foreach (Material material in renderer.sharedMaterials) text.Append(MaterialSignature(material));
                    }
                    SerializedObject data = new SerializedObject(component); SerializedProperty p = data.GetIterator();
                    while (p.NextVisible(true))
                    {
                        if (p.propertyPath == "m_ObjectHideFlags" || p.propertyPath == "m_PrefabParentObject" || p.propertyPath == "m_PrefabInternal" || p.propertyPath == "m_GameObject" || p.propertyPath == "m_Script" || p.propertyPath.StartsWith("m_Materials", StringComparison.Ordinal) || p.propertyPath.StartsWith("m_StaticBatch", StringComparison.Ordinal) || p.propertyPath.Contains("Lightmap") || p.propertyType == SerializedPropertyType.Generic) continue;
                        if (p.propertyType == SerializedPropertyType.ObjectReference)
                        {
                            if (p.objectReferenceValue is Mesh) continue;
                            Transform reference = p.objectReferenceValue as Transform;
                            Component referencedComponent = p.objectReferenceValue as Component;
                            GameObject referencedObject = p.objectReferenceValue as GameObject;
                            if (reference == null && referencedObject != null) reference = referencedObject.transform;
                            if (reference == null && referencedComponent != null && !EditorUtility.IsPersistent(referencedComponent)) reference = referencedComponent.transform;
                            if (reference != null) text.Append(p.propertyPath).Append('=').Append(Relative(root.transform, reference)).Append(':').Append(p.objectReferenceValue.GetType().FullName);
                            else if (p.objectReferenceValue != null) text.Append(p.propertyPath).Append('=').Append(AssetDatabase.GetAssetPath(p.objectReferenceValue));
                            continue;
                        }
                        text.Append(p.propertyPath).Append('=');
                        switch (p.propertyType) { case SerializedPropertyType.Boolean: text.Append(p.boolValue); break; case SerializedPropertyType.Integer: case SerializedPropertyType.Enum: text.Append(p.intValue); break; case SerializedPropertyType.Float: text.Append(p.floatValue.ToString("R", System.Globalization.CultureInfo.InvariantCulture)); break; case SerializedPropertyType.String: text.Append(p.stringValue); break; case SerializedPropertyType.Vector3: text.Append(p.vector3Value.ToString("F3")); break; }
                    }
                }
            }
            using (SHA256 sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString()))).Replace("-", "").ToLowerInvariant();
        }
        static readonly Dictionary<string, string> textureHashes = new Dictionary<string, string>();
        static string MaterialSignature(Material material)
        {
            if (material == null || material.shader == null) return "null";
            string shader = material.shader.name;
            if (shader.StartsWith("LevelMaker/Editable/", StringComparison.Ordinal)) shader = shader.Substring("LevelMaker/Editable/".Length);
            string cached; if (materialDescriptions.TryGetValue(material, out cached)) return cached;
            StringBuilder signature = new StringBuilder(shader + "|queue:" + material.renderQueue);
            string[] keywords = material.shaderKeywords; Array.Sort(keywords); signature.Append(String.Join(",", keywords));
            for (int i = 0; i < ShaderUtil.GetPropertyCount(material.shader); i++)
            {
                string name = ShaderUtil.GetPropertyName(material.shader, i); signature.Append('|').Append(name).Append('=');
                switch (ShaderUtil.GetPropertyType(material.shader, i))
                {
                    case ShaderUtil.ShaderPropertyType.Color: signature.Append(material.GetColor(name).ToString("F6")); break;
                    case ShaderUtil.ShaderPropertyType.Vector: signature.Append(material.GetVector(name).ToString("F6")); break;
                    case ShaderUtil.ShaderPropertyType.Float: case ShaderUtil.ShaderPropertyType.Range: signature.Append(material.GetFloat(name).ToString("R", System.Globalization.CultureInfo.InvariantCulture)); break;
                    case ShaderUtil.ShaderPropertyType.TexEnv:
                        Texture texture = material.GetTexture(name); string path = texture == null ? "" : AssetDatabase.GetAssetPath(texture), hash;
                        if (!textureHashes.TryGetValue(path, out hash)) { hash = File.Exists(Paths.Full(path)) ? Export.Hash(Paths.Full(path)) : path; textureHashes[path] = hash; }
                        signature.Append(hash).Append(material.GetTextureScale(name).ToString("F6")).Append(material.GetTextureOffset(name).ToString("F6")); break;
                }
            }
            cached = signature.ToString(); materialDescriptions.Add(material, cached); return cached;
        }
        static string Relative(Transform root, Transform child)
        {
            string result = "";
            while (child != null && child != root) { result = "/" + child.name + ":" + child.GetSiblingIndex() + result; child = child.parent; }
            return result;
        }
        internal static void PersistAssets(GameObject root, string folder)
        {
            var meshes = new Dictionary<Mesh, Mesh>(); var materials = new Dictionary<Material, Material>();
            // Keep one native asset file per object instead of importing a file for
            // every material and mesh. Only Unity Mesh/Material subassets are stored.
            string pack = folder + "/native.asset"; bool created = false;
            Action<Object> persist = delegate(Object asset) {
                if (!created) { AssetDatabase.CreateAsset(asset, pack); created = true; }
                else AssetDatabase.AddObjectToAsset(asset, pack);
            };
            foreach (Component component in root.GetComponentsInChildren<Component>(true))
            {
                MeshFilter filter = component as MeshFilter; MeshCollider collider = component as MeshCollider; SkinnedMeshRenderer skin = component as SkinnedMeshRenderer;
                Mesh source = filter != null ? filter.sharedMesh : collider != null ? collider.sharedMesh : skin != null ? skin.sharedMesh : null;
                if (source != null)
                {
                    Mesh own; if (!meshes.TryGetValue(source, out own)) { own = Object.Instantiate(source); own.name = source.name; persist(own); meshes.Add(source, own); }
                    if (filter != null) filter.sharedMesh = own; if (collider != null) collider.sharedMesh = own; if (skin != null) skin.sharedMesh = own;
                }
                Renderer renderer = component as Renderer;
                if (renderer == null) continue; Material[] next = renderer.sharedMaterials;
                for (int i = 0; i < next.Length; i++)
                {
                    Material own, material = next[i]; if (material == null) continue;
                    if (!materials.TryGetValue(material, out own)) { own = new Material(material); own.name = material.name; ObjectLibrary.PortableMaterial(own); persist(own); materials.Add(material, own); }
                    next[i] = own;
                }
                renderer.sharedMaterials = next;
            }
            if (created)
            {
                AssetDatabase.ImportAsset(pack, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                if (AssetDatabase.LoadAllAssetsAtPath(pack).Length < meshes.Count + materials.Count) throw new InvalidOperationException("Native mesh/material pack did not import completely");
            }
        }
        static string Nice(string label)
        {
            string text = System.Text.RegularExpressions.Regex.Replace(label, @"^(PRP_|ENV_|VEG_|PLT_|CHR_|EN_)", "");
            return text.Replace('_', ' ');
        }
    }
}
