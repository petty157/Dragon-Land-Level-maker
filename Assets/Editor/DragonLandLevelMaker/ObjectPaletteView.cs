using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace DragonLand.LevelMaker
{
    internal sealed class ObjectDrag { internal ObjectEntry entry; internal ObjectAppearance appearance; }
    internal sealed class ObjectPaletteView
    {
        ObjectCatalog catalog;
        readonly List<ObjectFamily> filtered = new List<ObjectFamily>();
        List<ObjectFamily> families; ObjectFamily selectedFamily; int preset;
        readonly Dictionary<string, Texture2D> previews = new Dictionary<string, Texture2D>();
        readonly Dictionary<string, ObjectAppearance> appearances = new Dictionary<string, ObjectAppearance>();
        readonly Queue<string> pending = new Queue<string>();
        readonly HashSet<string> queued = new HashSet<string>();
        readonly Queue<string> previewOrder=new Queue<string>();
        string search = "";
        int category, page;
        Vector2 scroll;
        double nextCatalogCheck;
        ObjectEntry selected;
        int appearance;
        internal static readonly string[] Categories = { "All", "Platforms", "Ground", "Walls", "Collectables", "Enemies", "Bosses", "Hazards", "Moving objects", "Props", "Plants", "Water and sky", "Collision volumes" };
        internal void Reload() { ClearPreviews(true); catalog = ObjectLibrary.Read(); families=ObjectFamilies.Build(catalog);selectedFamily=null;selected=null;Refilter(); }
        void Refilter(bool resetPage = true)
        {
            filtered.Clear(); if (catalog == null) return;
            string[] terms=search.Trim().Replace('_',' ').Split(new char[]{' '},StringSplitOptions.RemoveEmptyEntries);
            foreach(ObjectFamily family in families)
            {
                if(category!=0 && family.category!=Categories[category])continue;
                bool matches=true;foreach(string term in terms)if(family.searchText.IndexOf(term,StringComparison.OrdinalIgnoreCase)<0){matches=false;break;}
                if(matches)filtered.Add(family);
            }
            page = resetPage ? 0 : Mathf.Clamp(page, 0, Math.Max(0, (filtered.Count - 1) / 24));
            ClearPreviews();
        }
        internal void ClearPreviews(bool release=false)
        {
            pending.Clear();queued.Clear();appearances.Clear();if(release){foreach(Texture2D texture in previews.Values)if(texture!=null)UnityEngine.Object.DestroyImmediate(texture);previews.Clear();previewOrder.Clear();}
        }
        internal bool PreviewTick()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || GUIUtility.hotControl!=0 || DragAndDrop.GetGenericData("DL.Object")!=null) return false;
            bool changed = false;
            if (EditorApplication.timeSinceStartup >= nextCatalogCheck)
            {
                nextCatalogCheck = EditorApplication.timeSinceStartup + 2;
                ObjectCatalog fresh = ObjectLibrary.Read();
                if(fresh!=catalog){Reload();changed=true;}
            }
            if (pending.Count == 0) return changed;
            double deadline=EditorApplication.timeSinceStartup+.012;int count=0;
            do
            {
                string path=pending.Dequeue();queued.Remove(path);ObjectAppearance previewAppearance;
                if(!appearances.TryGetValue(path,out previewAppearance))continue;
                // Cached pixels bypass prefab loading and skin baking after a Play reload.
                previews[path]=ObjectThumbnail.Cached(previewAppearance);
                previewOrder.Enqueue(path);changed=true;
                while(previews.Count>96){string oldest=previewOrder.Dequeue();Texture2D old;if(previews.TryGetValue(oldest,out old)){if(old!=null)UnityEngine.Object.DestroyImmediate(old);previews.Remove(oldest);}}
                count++;
            }while(pending.Count>0 && count<4 && EditorApplication.timeSinceStartup<deadline);
            return changed;
        }
        Texture2D Preview(ObjectAppearance appearance)
        {
            string path=appearance.prefab;
            Texture2D texture; if(previews.TryGetValue(path,out texture))return texture;
            appearances[path]=appearance;
            if(queued.Add(path))pending.Enqueue(path);return null;
        }
        internal void Draw(float width, Action<Action> run)
        {
            if (catalog == null) Reload();
            EditorGUILayout.BeginHorizontal();
            EditorGUI.BeginChangeCheck(); search = EditorGUILayout.TextField(search, GUI.skin.FindStyle("ToolbarSeachTextField") ?? EditorStyles.textField);
            category = EditorGUILayout.Popup(category, Categories, GUILayout.Width(170));
            if (EditorGUI.EndChangeCheck()) Refilter();
            if (GUILayout.Button("Refresh", GUILayout.Width(70))) Reload();
            EditorGUILayout.EndHorizontal();
            if (catalog == null || filtered.Count == 0) { EditorGUILayout.HelpBox(ObjectLibraryBuilder.Running ? ObjectLibraryBuilder.Progress : "No matching objects.", MessageType.Info); return; }
            int columns = Mathf.Max(2, Mathf.FloorToInt((width - 30) / 130)); const int perPage = 24;
            scroll = EditorGUILayout.BeginScrollView(scroll);
            for (int row = page * perPage; row < Math.Min(filtered.Count, (page + 1) * perPage); row += columns)
            {
                EditorGUILayout.BeginHorizontal();
                for (int i = row; i < Math.Min(Math.Min(filtered.Count, (page + 1) * perPage), row + columns); i++)
                {
                    ObjectFamily family=filtered[i];ObjectEntry entry=family.entries[0];ObjectAppearance first=family.choices[0][0];
                    Rect cell = GUILayoutUtility.GetRect(124, 120, GUILayout.Width(124), GUILayout.Height(120));
                    GUI.Box(cell, GUIContent.none, GUI.skin.box);
                    if (selectedFamily == family) EditorGUI.DrawRect(new Rect(cell.x, cell.y, cell.width, 3), new Color(.25f, .65f, 1f));
                    Texture2D texture = Preview(first);
                    if (texture != null) GUI.DrawTexture(new Rect(cell.x + 10, cell.y + 6, 104, 85), texture, ScaleMode.ScaleToFit);
                    else GUI.Label(new Rect(cell.x + 10, cell.y + 26, 104, 40), "Object", EditorStyles.centeredGreyMiniLabel);
                    GUI.Label(new Rect(cell.x + 5, cell.y + 92, 114, 25), family.label, EditorStyles.wordWrappedMiniLabel);
                    Event ev = Event.current;
                    if (cell.Contains(ev.mousePosition) && ev.type == EventType.MouseDown && ev.button == 0) { selectedFamily=family;preset=0;selected=entry;appearance=0;ev.Use(); }
                    if (cell.Contains(ev.mousePosition) && ev.type == EventType.MouseDrag && selectedFamily == family)
                    {
                        DragAndDrop.PrepareStartDrag(); DragAndDrop.objectReferences = new UnityEngine.Object[0]; DragAndDrop.SetGenericData("DL.Object", new ObjectDrag { entry = selected, appearance = selectedFamily.choices[preset][appearance] }); DragAndDrop.StartDrag(family.label); ev.Use();
                    }
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.BeginHorizontal(); bool enabled = GUI.enabled; GUI.enabled = enabled && page > 0; if (GUILayout.Button("Previous")) { page--; ClearPreviews(); } GUI.enabled = enabled;
            GUILayout.Label((page + 1) + " / " + Math.Max(1, (filtered.Count + perPage - 1) / perPage), GUILayout.Width(70));
            GUI.enabled = enabled && (page + 1) * perPage < filtered.Count; if (GUILayout.Button("Next")) { page++; ClearPreviews(); } GUI.enabled = enabled; EditorGUILayout.EndHorizontal();
            if (selected != null && selected.appearances.Exists(a => String.IsNullOrEmpty(a.unavailableReason)))
            {
                EditorGUILayout.LabelField(selectedFamily.label,EditorStyles.boldLabel);
                if(selectedFamily.entries.Count>1)
                {
                    int chosenPreset=EditorGUILayout.Popup("Preset",preset,selectedFamily.presetLabels);
                    if(chosenPreset!=preset){preset=chosenPreset;selected=selectedFamily.entries[preset];appearance=0;}
                }
                List<ObjectAppearance> choices=selectedFamily.choices[preset];appearance=DrawAppearance(appearance,choices);
                if (GUILayout.Button("Add at view center", GUILayout.Height(28))) run(delegate { FreeLevelAuthoring.Place(selected, choices[appearance], SceneView.lastActiveSceneView == null ? Vector3.zero : SceneView.lastActiveSceneView.pivot); });
            }
            EditorGUILayout.LabelField("Drag an object into the Scene. Select it to change its appearance.", EditorStyles.wordWrappedMiniLabel);
            DrawSelected(run);
        }
        internal static int DrawAppearance(int current, List<ObjectAppearance> choices)
        {
            string[] labels = new string[choices.Count]; var occurrences = new Dictionary<string, int>();
            for (int i = 0; i < choices.Count; i++) { int number; occurrences.TryGetValue(choices[i].label, out number); occurrences[choices[i].label] = number + 1; labels[i] = choices[i].label + (number == 0 ? "" : " / " + (number + 1)); }
            return EditorGUILayout.Popup("Appearance", Mathf.Clamp(current, 0, choices.Count - 1), labels);
        }
        internal static void DrawSelected(Action<Action> run)
        {
            GameObject go = Selection.activeGameObject; DL_LevelMakerElement element = go == null ? null : go.GetComponentInParent<DL_LevelMakerElement>();
            if (element == null || EditorUtility.IsPersistent(element)) return;
            ObjectEntry entry = ObjectLibrary.Find(element.elementId); if (entry == null) return;
            EditorGUILayout.Space(); EditorGUILayout.LabelField("Selected: " + entry.label, EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            if(GUILayout.Button("Face forward"))run(delegate{ObjectOrientationRepair.FaceForward(element);});
            if(GUILayout.Button("Restore source orientation"))run(delegate{ObjectOrientationRepair.Restore(element);});
            EditorGUILayout.EndHorizontal();
            ObjectAppearance current = ObjectLibrary.Appearance(entry, element.appearanceId);
            List<ObjectAppearance> choices = ObjectLibrary.UsableAppearances(entry);
            if (choices.Count == 0) { EditorGUILayout.HelpBox("This source object has missing geometry. Choose another object from the palette.", MessageType.Info); return; }
            int previous = choices.FindIndex(a => current != null && a.signature == current.signature);
            EditorGUI.BeginChangeCheck(); int chosen = DrawAppearance(Math.Max(0, previous), choices);
            if (EditorGUI.EndChangeCheck() && chosen != previous) run(delegate { FreeLevelAuthoring.ApplyAppearance(element, choices[chosen]); });
        }
        internal static void DragIntoScene(SceneView view)
        {
            ObjectDrag drag = DragAndDrop.GetGenericData("DL.Object") as ObjectDrag; Event ev = Event.current;
            if (drag == null || (ev.type != EventType.DragUpdated && ev.type != EventType.DragPerform)) return;
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            if (ev.type == EventType.DragPerform)
            {
                Ray ray = HandleUtility.GUIPointToWorldRay(ev.mousePosition); RaycastHit hit; Vector3 position = view.pivot;
                if (Physics.Raycast(ray, out hit)) position = hit.point;
                else { float distance; if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out distance)) position = ray.GetPoint(distance); }
                DragAndDrop.AcceptDrag(); DragAndDrop.SetGenericData("DL.Object", null);
                try { FreeLevelAuthoring.Place(drag.entry, drag.appearance, position); } catch (Exception error) { EditorUtility.DisplayDialog("Add object", error.Message, "OK"); Debug.LogException(error); }
            }
            ev.Use();
        }
    }
    [CustomEditor(typeof(DL_LevelMakerElement))] internal sealed class LevelMakerElementInspector : Editor
    {
        public override void OnInspectorGUI() { ObjectPaletteView.DrawSelected(action => action()); }
    }
}
