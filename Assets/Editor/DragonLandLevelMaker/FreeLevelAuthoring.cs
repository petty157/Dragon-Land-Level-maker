using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
namespace DragonLand.LevelMaker
{
    [InitializeOnLoad] internal static class FreeLevelAuthoring
    {
        static double nextWaterCheck;
        static FreeLevelAuthoring() { EditorApplication.update += KeepWater; }
        internal static DL_LevelMakerLevel Settings(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded) return null;
            foreach (GameObject root in scene.GetRootGameObjects()) { DL_LevelMakerLevel level = root.GetComponent<DL_LevelMakerLevel>(); if (level != null) return level; }
            return null;
        }
        static void KeepWater()
        {
            if (EditorApplication.timeSinceStartup < nextWaterCheck || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || ObjectLibraryBuilder.Running) return;
            nextWaterCheck = EditorApplication.timeSinceStartup + 1;
            Scene scene = SceneManager.GetActiveScene(); if (!Paths.UserScene(scene.path)) return;
            DL_LevelMakerLevel settings = Settings(scene);
            if (settings != null && settings.water == null && settings.waterPrefab != null) RestoreWater(settings);
        }
        internal static void RestoreWater(DL_LevelMakerLevel settings)
        {
            GameObject water = Object.Instantiate(settings.waterPrefab); water.name = "Water";
            Undo.RegisterCreatedObjectUndo(water, "Restore water"); Undo.RecordObject(settings, "Restore water");
            water.transform.SetParent(settings.transform, false); water.transform.position = new Vector3(0, -3, 0);
            ObjectLibrary.OwnAssets(water);
            Renderer[] surface=water.GetComponentsInChildren<Renderer>(true);if(surface.Length==0)throw new IOException("Water surface has no renderer.");
            Bounds bounds=surface[0].bounds;foreach(Renderer renderer in surface)
            {
                bounds.Encapsulate(renderer.bounds);foreach(Material material in renderer.sharedMaterials)
                    if(material==null || material.shader==null || !material.shader.isSupported || material.shader.name.Contains("InternalError"))throw new IOException("Water appearance has an unresolved material.");
            }
            Transform ground=settings.transform.Find("Objects/Ground");Renderer groundRenderer=ground==null?null:ground.GetComponent<Renderer>();
            float extent=groundRenderer==null?200:Mathf.Max(200,Mathf.Max(groundRenderer.bounds.size.x,groundRenderer.bounds.size.z)*6);
            if(bounds.size.x<.001f || bounds.size.z<.001f)throw new IOException("Water surface has no horizontal coverage.");
            float expansion=Mathf.Max(1,extent/Mathf.Min(bounds.size.x,bounds.size.z));
            water.transform.localScale=Vector3.Scale(water.transform.localScale,new Vector3(expansion,1,expansion));settings.water = water.transform;
            BlankLevelSetup.EnsureWater(settings);
            EditorSceneManager.MarkSceneDirty(settings.gameObject.scene);
        }
        internal static void ChangeWater(DL_LevelMakerLevel settings,ObjectAppearance appearance)
        {
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(appearance.prefab);
            if(prefab==null || prefab.GetComponentsInChildren<Renderer>(true).Length==0)throw new IOException("Native water appearance is unavailable.");
            ObjectLibraryBuilder.Pause();if(ObjectLibraryBuilder.Busy)throw new InvalidOperationException("Wait for object preparation to pause.");
            Transform previous=settings.water;GameObject previousPrefab=settings.waterPrefab;string previousId=settings.waterAppearance;
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Change water appearance");
            try
            {
                Undo.RecordObject(settings,"Change water appearance");settings.waterPrefab=prefab;settings.waterAppearance=appearance.id;RestoreWater(settings);
                if(previous!=null)settings.water.position=previous.position;
                BlankLevelSetup.EnsureWater(settings);
                if(previous!=null)Undo.DestroyObjectImmediate(previous.gameObject);
                Undo.CollapseUndoOperations(group);
            }
            catch
            {
                Undo.RevertAllDownToGroup(group);settings.water=previous;settings.waterPrefab=previousPrefab;settings.waterAppearance=previousId;throw;
            }
        }
        internal static void New(string title)
        {
            using (new EditorOperation("Creating level", "Preparing ground, water and gameplay objects...")) { NewCore(title); }
        }
        private static void NewCore(string title)
        {
            ObjectCatalog catalog = ObjectLibrary.Read();
            if (catalog == null || String.IsNullOrEmpty(catalog.template) || !File.Exists(Paths.Full(catalog.template))) throw new InvalidOperationException("The blank template is still being prepared.");
            if (!Scenes.BeforeLeaving()) return;
            EditorOperation.Report("Creating your editable scene...", .25f);
            string name = ObjectLibrary.Safe(title.Trim().ToLowerInvariant()); if (name.Length == 0) name = "my_level";
            if (!Char.IsLetter(name[0])) name = "level_" + name;
            string path = Paths.UserLevels + "/MyLevels/" + Guid.NewGuid().ToString("N").Substring(0, 12) + "/" + name + ".unity";
            Paths.WriteNew(Paths.Full(path), File.ReadAllText(Paths.Full(catalog.template)));
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            EditorOperation.Report("Loading ground, water and gameplay objects...", .5f);
            Scene scene = EditorSceneManager.OpenScene(path);InitializeNew(scene,catalog,title);
            EditorOperation.Report("Preparing the Scene view...", .9f);
            Selection.activeGameObject = GameObject.Find("Ground"); if (SceneView.lastActiveSceneView != null) LevelMakerSceneNavigation.ResetPerspective();
        }
        internal static void InitializeNew(Scene scene,ObjectCatalog catalog,string title)
        {
            DL_LevelMakerLevel level = Settings(scene);if(level==null)throw new InvalidOperationException("Blank level settings are missing");level.title = title; level.levelId = Guid.NewGuid().ToString("N");
            BlankLevelSetup.Ensure(level,true);
            ObjectLibrary.OwnAssets(level.gameObject);
            ObjectAppearance groundStyle=catalog.surfaces.Find(a=>a.episode==1),waterStyle=catalog.water.Find(a=>a.episode==1);
            Transform ground=level.transform.Find("Objects/Ground");
            if(ground!=null && groundStyle!=null){NativeGroundAppearance.Apply(ground.gameObject,groundStyle);level.groundAppearance=groundStyle.id;}
            if(waterStyle!=null)ChangeWater(level,waterStyle);
            EditorSceneManager.MarkSceneDirty(scene); LevelMakerSceneGizmos.ApplyMarkerIcons();
        }
        internal static void Copy()
        {
            using (new EditorOperation("Copying level", "Preserving your level and its assets...")) { CopyCore(); }
        }
        private static void CopyCore()
        {
            ObjectLibraryBuilder.Pause(); if (ObjectLibraryBuilder.Busy || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Wait for the current operation to finish.");
            Scene source = SceneManager.GetActiveScene(); DL_LevelMakerLevel settings = Settings(source);
            if (settings == null || !Paths.UserScene(source.path) || SceneManager.sceneCount != 1) throw new InvalidOperationException("Open one editable level first.");
            string title = settings.title;
            string path = Paths.UserLevels + "/MyLevels/" + Guid.NewGuid().ToString("N").Substring(0, 12) + "/" + Path.GetFileName(source.path);
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(path)));
            if (!EditorSceneManager.SaveScene(source, path, true)) throw new IOException("Could not preserve the current edits in a new copy.");
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            Scene scene = EditorSceneManager.OpenScene(path); DL_LevelMakerLevel copy = Settings(scene); copy.levelId = Guid.NewGuid().ToString("N"); copy.title = title + " copy";
            ObjectLibrary.OwnAssets(copy.gameObject); EditorSceneManager.MarkSceneDirty(scene);
        }
        internal static string BuildTemplate(ObjectCatalog catalog)
        {
            ObjectAppearance surface = catalog.surfaces.Find(a => a.episode == 1), water = catalog.water.Find(a => a.episode == 1);
            if (surface == null || water == null) throw new InvalidOperationException("The authentic Episode 1 ground and water must be available before creating the template.");
            ConvertedLevelCatalog.Entry source = null;
            foreach (var entry in ConvertedLevelCatalog.Entries()) if (entry.originalFilename == "ep1_adventure_ibelieveicanfly.assetBundle") { source = entry; break; }
            if (source == null) throw new InvalidOperationException("Missing verified normal-adventure context.");
            Scene user = SceneManager.GetActiveScene(), original = new Scene(), blank = new Scene();
            try
            {
                original = EditorSceneManager.OpenScene(source.assetPath, OpenSceneMode.Additive);
                blank = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive); SceneManager.SetActiveScene(blank);
                GameObject root = new GameObject("Root"); DL_LevelMakerLevel settings = root.AddComponent<DL_LevelMakerLevel>(); settings.levelId = "blank_template"; settings.title = "My level";
                GameController controller = null; CameraController camera = null; Light sun = null;
                foreach (GameObject go in original.GetRootGameObjects())
                {
                    if (controller == null) controller = go.GetComponentInChildren<GameController>(true);
                    if (camera == null) camera = go.GetComponentInChildren<CameraController>(true);
                    foreach (Light light in go.GetComponentsInChildren<Light>(true)) if (light.type == LightType.Directional) { sun = light; break; }
                }
                if (controller == null || camera == null) throw new InvalidOperationException("Missing native adventure controller/camera.");
                GameObject support = Object.Instantiate(controller.gameObject); support.name = "GameController"; support.transform.SetParent(root.transform, false); support.transform.localPosition = Vector3.zero; support.transform.localRotation = Quaternion.identity; support.transform.localScale = Vector3.one; support.SetActive(true);
                List<GameObject> starts = new List<GameObject>(), ends = new List<GameObject>();
                foreach (Transform t in support.GetComponentsInChildren<Transform>(true)) { if (t.GetComponent<SpawnPlayer>() != null) starts.Add(t.gameObject); if (t.name == "SpawnEndLevel") ends.Add(t.gameObject); }
                if (starts.Count != 1 || ends.Count != 1) throw new InvalidOperationException("Template must keep exactly one native spawn and finish.");
                starts[0].transform.position = new Vector3(-10, 0, 0); ends[0].transform.position = new Vector3(10, 0, 0);
                Transform cameraRoot = camera.transform;
                while (cameraRoot.parent != null && cameraRoot.parent.name.IndexOf("cam", StringComparison.OrdinalIgnoreCase) >= 0) cameraRoot = cameraRoot.parent;
                GameObject cameras = Object.Instantiate(cameraRoot.gameObject); cameras.transform.SetParent(root.transform, true); cameras.SetActive(true);
                if (sun != null) { GameObject lighting = Object.Instantiate(sun.gameObject); lighting.transform.SetParent(root.transform, true); lighting.SetActive(true); }
                RenderSettings.ambientLight = Color.white; RenderSettings.ambientIntensity = 1; RenderSettings.fog = false;
                GameObject objects = new GameObject("Objects"); objects.transform.SetParent(root.transform, false);
                GameObject ground = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(surface.prefab)); ground.name = "Ground"; ground.transform.SetParent(objects.transform, false); ground.transform.position = new Vector3(0, -.5f, 0); ground.transform.localScale = new Vector3(30, 1, 20);
                GameObject sea = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(water.prefab)); sea.name = "Water"; sea.transform.SetParent(root.transform, false); sea.transform.position = new Vector3(0, -3, 0); settings.water = sea.transform; settings.waterPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(water.prefab); settings.waterAppearance = water.id;
                foreach (GameObject go in blank.GetRootGameObjects()) foreach (Component c in go.GetComponentsInChildren<Component>(true))
                {
                    if (c == null) throw new InvalidOperationException("A native support component is unresolved.");
                    SerializedObject data = new SerializedObject(c); SerializedProperty p = data.GetIterator();
                    while (p.Next(true))
                    {
                        Component target = p.propertyType == SerializedPropertyType.ObjectReference ? p.objectReferenceValue as Component : null;
                        GameObject targetGo = p.propertyType == SerializedPropertyType.ObjectReference ? p.objectReferenceValue as GameObject : null;
                        if ((target != null && target.gameObject.scene == original) || (targetGo != null && targetGo.scene == original)) throw new InvalidOperationException("Native template support retains an external scene reference: " + c.GetType().Name + "." + p.propertyPath);
                    }
                }
                string path = ObjectLibrary.Root + "/" + catalog.generation + "/Blank/Blank.unity";
                Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(path)));
                if (!EditorSceneManager.SaveScene(blank, path)) throw new IOException("Could not save the independent blank template.");
                return path;
            }
            finally
            {
                if (user.IsValid() && user.isLoaded) SceneManager.SetActiveScene(user);
                if (blank.IsValid() && blank.isLoaded) EditorSceneManager.CloseScene(blank, true);
                if (original.IsValid() && original.isLoaded) EditorSceneManager.CloseScene(original, true);
            }
        }
        internal static GameObject Place(ObjectEntry entry, ObjectAppearance appearance, Vector3 position)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play before placing objects.");
            ObjectLibraryBuilder.Pause();
            if (ObjectLibraryBuilder.Busy) throw new InvalidOperationException("Object preparation is pausing. Try again in a moment.");
            Scene scene = SceneManager.GetActiveScene(); if (!Paths.UserScene(scene.path) || SceneManager.sceneCount != 1) throw new InvalidOperationException("Open one editing copy first.");
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(appearance.prefab); if (prefab == null) throw new IOException("Object is not imported yet.");
            Undo.IncrementCurrentGroup(); Undo.SetCurrentGroupName("Add " + entry.label);
            GameObject placed = Object.Instantiate(prefab); placed.name = entry.label;
            GameObject parent = GameObject.Find("Objects"); if (parent == null) { parent = new GameObject("Objects"); Undo.RegisterCreatedObjectUndo(parent, "Create object group"); }
            placed.transform.SetParent(parent.transform, false); placed.transform.rotation = ObjectFacing.Forward(prefab,ObjectLibrary.NativeFacing(appearance)); placed.transform.position = position;
            DL_LevelMakerElement marker=placed.GetComponent<DL_LevelMakerElement>();if(marker!=null)marker.orientationVersion=3;
            Renderer[] visible = placed.GetComponentsInChildren<Renderer>(true);
            if (visible.Length > 0) { Bounds bounds = visible[0].bounds; foreach (Renderer renderer in visible) bounds.Encapsulate(renderer.bounds); placed.transform.position += Vector3.up * (position.y - bounds.min.y); }
            ObjectLibrary.OwnAssets(placed); Undo.RegisterCreatedObjectUndo(placed, "Add " + entry.label); Selection.activeGameObject = placed; EditorSceneManager.MarkSceneDirty(scene); return placed;
        }
        internal static void ApplyAppearance(DL_LevelMakerElement element, ObjectAppearance appearance)
        {
            ApplyRendererAppearance(element.gameObject, appearance);
            element.appearanceId = appearance.id;
        }
        internal static void ApplyRendererAppearance(GameObject root, ObjectAppearance appearance)
        {
            if (!Paths.UserScene(root.scene.path) || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Change appearances in an editing copy outside Play.");
            ObjectLibraryBuilder.Pause();
            if (ObjectLibraryBuilder.Busy) throw new InvalidOperationException("Object preparation is pausing. Try again in a moment.");
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(appearance.prefab); if (prefab == null) throw new IOException("Appearance is not imported.");
            Renderer[] source = prefab.GetComponentsInChildren<Renderer>(true), target = root.GetComponentsInChildren<Renderer>(true);
            if (source.Length != target.Length) throw new InvalidOperationException("This appearance has incompatible renderer slots.");
            for (int i = 0; i < target.Length; i++)
                if (source[i].GetType() != target[i].GetType() || source[i].sharedMaterials.Length != target[i].sharedMaterials.Length) throw new InvalidOperationException("This appearance has incompatible material slots.");
            Undo.IncrementCurrentGroup(); Undo.SetCurrentGroupName("Change appearance");
            Undo.RegisterFullObjectHierarchyUndo(root, "Change appearance");
            // Own the existing edited mesh before changing colors. Never replace its
            // vertices, UVs, collider, or transform with those from a preset.
            for (int i = 0; i < target.Length; i++) target[i].sharedMaterials = source[i].sharedMaterials;
            ObjectLibrary.OwnAssets(root,true);
            for (int i = 0; i < target.Length; i++)
            {
                MeshFilter a = source[i].GetComponent<MeshFilter>(), b = target[i].GetComponent<MeshFilter>();
                SkinnedMeshRenderer sa = source[i] as SkinnedMeshRenderer, sb = target[i] as SkinnedMeshRenderer;
                Mesh from = a != null ? a.sharedMesh : sa != null ? sa.sharedMesh : null;
                Mesh to = b != null ? b.sharedMesh : sb != null ? sb.sharedMesh : null;
                if (from != null && to != null && from.vertexCount == to.vertexCount && from.colors32.Length == to.vertexCount)
                { to.colors32 = from.colors32; EditorUtility.SetDirty(to); }
            }
            EditorSceneManager.MarkSceneDirty(root.scene);
        }
    }
}
