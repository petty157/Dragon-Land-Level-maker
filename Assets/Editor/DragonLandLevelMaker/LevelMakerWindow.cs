using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    public sealed class LevelMakerWindow : EditorWindow
    {
        bool advanced;
        int tab; int targetIndex;
        Vector2 scroll; Vector2 browserScroll;
        Report report;
        static readonly string[] tabs={ "Levels", "Objects", "Environment", "Export" };
        double nextPalettePreviewRefresh;
        readonly ObjectPaletteView objectPalette = new ObjectPaletteView();
        int libraryTab;
        List<LevelEntry> browserLevels; string browserQuery = ""; int browserCategory;
        string selectedBrowserPath = "";
        int browserPage;
        List<LevelEntry> browserFiltered = new List<LevelEntry>();
        static readonly string[] targetNames = { "Windows", "Windows64", "Android", "iOS" };
        static readonly BuildTarget[] targets = { BuildTarget.StandaloneWindows, BuildTarget.StandaloneWindows64, BuildTarget.Android, BuildTarget.iOS };
        [MenuItem("Level Maker/Open Level Maker")]
        public static void ShowMaker() { GetWindow<LevelMakerWindow>("Dragon Land Level Maker"); }
        void OnEnable()
        {
            minSize = new Vector2(620, 540);
            SceneView.onSceneGUIDelegate -= DrawSceneOverlay; SceneView.onSceneGUIDelegate += DrawSceneOverlay;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            RefreshBrowser();
            objectPalette.Reload();
            if(OriginalSceneProtection.IsOriginalScene(SceneManager.GetActiveScene().path))EditorApplication.delayCall+=OpenRestoredReference;
        }
        static void OpenRestoredReference()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(EditorApplication.isCompiling || EditorApplication.isUpdating){EditorApplication.delayCall+=OpenRestoredReference;return;}
            Scene scene=SceneManager.GetActiveScene();if(!scene.IsValid() || !scene.isLoaded || !OriginalSceneProtection.IsOriginalScene(scene.path))return;
            // Opening the project can bypass the chooser's normal copy/repair route.
            // Keep the restored original immutable and enter that same editing route.
            try
            {
                if(ConvertedLevelCatalog.Find(scene.path)!=null){Scenes.MakeCurrentEditable();Scenes.PrepareForAuthoring(false);}
                else Scenes.FrameAuthoringView();
            }
            catch(Exception error){Debug.LogException(error);}
        }
        void RefreshBrowser()
        {
            try
            {
                browserLevels = LevelBrowser.Discover();
                browserPage = 0;
                browserScroll = Vector2.zero;
                RebuildBrowserFilter();
            }
            catch (Exception ex)
            {
                browserLevels = new List<LevelEntry>();
                browserFiltered = new List<LevelEntry>();
                Debug.LogWarning("Level browser refresh failed: " + ex.Message);
            }
        }

        void RebuildBrowserFilter()
        {
            browserFiltered = new List<LevelEntry>();
            if (browserLevels == null) return;
            LevelCategory filter = (LevelCategory)browserCategory;
            for (int i = 0; i < browserLevels.Count; i++)
            {
                LevelEntry entry = browserLevels[i];
                if (LevelBrowser.Matches(entry, filter, browserQuery))
                    browserFiltered.Add(entry);
            }
        }
        void OnDisable() { objectPalette.ClearPreviews(true); SceneView.onSceneGUIDelegate -= DrawSceneOverlay; SceneView.RepaintAll(); }
        void DrawSceneOverlay(SceneView view)
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode)ObjectPaletteView.DragIntoScene(view);
        }
        void OnInspectorUpdate()
        {
            // Only repaint while Unity is still generating previews.
            if (tab != 1 || EditorWindow.focusedWindow!=this) return;
            if (EditorApplication.timeSinceStartup < nextPalettePreviewRefresh) return;
            nextPalettePreviewRefresh = EditorApplication.timeSinceStartup + 0.05;
            if (objectPalette.PreviewTick()) Repaint();
        }
        void SetError(Exception ex)
        {
            DL_LevelMakerStartupTrace.Finish("editor_action_failed");
            report = new Report(); report.Add(true, ex.Message, null); Debug.LogException(ex); EditorUtility.DisplayDialog("Level Maker", ex.Message, "OK");
        }
        void Run(Action action) { try { Paths.AssertProject(); action(); } catch (Exception ex) { SetError(ex); } }
        void OnGUI()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorGUILayout.LabelField("Testing your level", EditorStyles.boldLabel);
                if(EditorApplication.isPlaying && GUILayout.Button("Edit in Scene",GUILayout.Height(32))) { SceneView view=GetWindow<SceneView>(); view.in2DMode=false;view.orthographic=false;view.Focus(); }
                if(EditorApplication.isPlaying && GUILayout.Button(EditorApplication.isPaused?"Resume simulation":"Pause simulation"))EditorApplication.isPaused=!EditorApplication.isPaused;
                EditorGUILayout.HelpBox("Move, rotate or scale objects in the Scene while testing. These transform changes disappear when you stop. Edit meshes and materials outside Play.",MessageType.Info);
                if (EditorApplication.isPlaying && GUILayout.Button("Back to editing", GUILayout.Height(32))) EditorApplication.isPlaying = false;
                return;
            }
            Scene scene = SceneManager.GetActiveScene();
            DL_LevelMakerLevel settings = FreeLevelAuthoring.Settings(scene);
            string currentName = settings != null ? settings.title : String.IsNullOrEmpty(scene.path) ? "Choose a level or create one" : Path.GetFileNameWithoutExtension(scene.path);
            EditorGUILayout.LabelField(currentName + (scene.isDirty ? " *" : ""), EditorStyles.boldLabel);
            bool previous = GUI.enabled; GUI.enabled = !EditorApplication.isPlayingOrWillChangePlaymode;
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("New level", GUILayout.Height(30))) NewLevelDialog.Show();
            if (GUILayout.Button("Open file...")) Run(BrowseScene);
            if (GUILayout.Button("Make a copy")) Run(delegate
            {
                string path = SceneManager.GetActiveScene().path;
                if (FreeLevelAuthoring.Settings(SceneManager.GetActiveScene()) != null) FreeLevelAuthoring.Copy();
                else ConvertedLevelCatalog.CreateEditableCopy(path); RefreshBrowser();
            });
            if (GUILayout.Button("Save")) Run(delegate { Scenes.MakeCurrentEditable(); Scenes.Save(); RefreshBrowser(); });
            if (GUILayout.Button("Play", GUILayout.Height(30)))
            {
                DL_LevelMakerStartupTrace.BeginRun("editor.play_level_click");
                Run(ClientNativePlay.Start);
            }
            EditorGUILayout.EndHorizontal(); GUI.enabled = previous;
            tab = GUILayout.Toolbar(Mathf.Clamp(tab,0,3), tabs);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (tab == 0) DrawLevels(); else if (tab == 1) objectPalette.Draw(position.width, Run); else if (tab == 2) DrawEnvironment(); else DrawSimpleExport();
            advanced = EditorGUILayout.Foldout(advanced, "More tools");
            if (advanced)
            {
                if (GUILayout.Button("Save a separate copy")) Run(delegate { if(Scenes.SaveAs()) RefreshBrowser(); });
                if (GUILayout.Button("Check this level")) Run(delegate { report = Validation.Run(Purpose.Authoring, targets[targetIndex]); });
                if (report != null) { EditorGUILayout.LabelField(report.Errors + " issues", EditorStyles.boldLabel); if (GUILayout.Button("Copy details")) EditorGUIUtility.systemCopyBuffer = report.Text(); }
                if (ObjectLibraryBuilder.Running) { EditorGUILayout.LabelField(ObjectLibraryBuilder.Progress); if (GUILayout.Button("Pause object preparation")) ObjectLibraryBuilder.Pause(); }
                else if (ObjectLibraryBuilder.Paused && GUILayout.Button("Continue object preparation")) ObjectLibraryBuilder.Resume();
            }
            EditorGUILayout.LabelField("Scene: hold right mouse to look, ZQSD to move, A/E down/up. Changes during Play are temporary.", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndScrollView();
        }
        void DrawLevels()
        {
            DrawLevelBrowser();
        }

        void DrawLevelBrowser()
        {
            if (browserLevels == null) RefreshBrowser();
            int oldLibrary = libraryTab;
            libraryTab = GUILayout.Toolbar(libraryTab, new string[] { "Original levels", "My levels" });
            if (oldLibrary != libraryTab) { browserCategory = libraryTab == 1 ? (int)LevelCategory.User : 0; RebuildBrowserFilter(); }

            EditorGUILayout.BeginHorizontal();
            EditorGUI.BeginChangeCheck();
            browserQuery = EditorGUILayout.TextField("Search", browserQuery);
            if (GUILayout.Button("Refresh", GUILayout.Width(70))) RefreshBrowser();
            if (GUILayout.Button("Clear", GUILayout.Width(55)))
            {
                browserQuery = "";
                browserCategory = 0;
                browserPage = 0;
                browserScroll = Vector2.zero;
            }
            EditorGUILayout.EndHorizontal();
            if (libraryTab == 0) browserCategory = EditorGUILayout.Popup("Category", browserCategory, LevelBrowser.CategoryLabels);
            if (EditorGUI.EndChangeCheck())
            {
                browserPage = 0;
                browserScroll = Vector2.zero;
                RebuildBrowserFilter();
            }

            Scene active = SceneManager.GetActiveScene();
            string activePath = active.path != null ? active.path.Replace('\\', '/') : "";
            int shown = browserFiltered != null ? browserFiltered.Count : 0;
            int pages = Math.Max(1, (shown + 49) / 50);
            browserPage = Math.Min(browserPage, pages - 1);
            browserScroll = EditorGUILayout.BeginScrollView(browserScroll, GUILayout.Height(Mathf.Clamp(position.height - 225f, 180f, 650f)));
            if (shown > 0)
            {
                for (int i = browserPage * 50; i < Math.Min(shown, (browserPage + 1) * 50); i++)
                {
                    LevelEntry entry = browserFiltered[i];
                    bool isCurrent = String.Equals(entry.assetPath, activePath, StringComparison.OrdinalIgnoreCase);
                    bool isSelected = String.Equals(entry.assetPath, selectedBrowserPath, StringComparison.OrdinalIgnoreCase);
                    EditorGUILayout.BeginHorizontal("box");
                    EditorGUILayout.BeginVertical();
                    string title = entry.fileName;
                    EditorGUILayout.LabelField(title, (isCurrent || isSelected) ? EditorStyles.boldLabel : EditorStyles.label);
                    EditorGUILayout.LabelField(LevelBrowser.CategoryName(entry.category), EditorStyles.miniLabel);
                    EditorGUILayout.EndVertical();
                    bool rowEnabled = GUI.enabled;
                    GUI.enabled = rowEnabled && !entry.unavailable && !EditorApplication.isPlayingOrWillChangePlaymode;
                    if (GUILayout.Button(entry.unavailable ? "Not ready" : (isCurrent ? "Reload" : "Open"), GUILayout.Width(75)))
                    {
                        string path = entry.assetPath;
                        selectedBrowserPath = path;
                        Run(delegate
                        {
                            // Scenes.Open wakes Root/GAMEPLAY, repairs pink shaders, applies spawn/end icons.
                            Scenes.Open(path);
                            RefreshBrowser();
                        });
                    }
                    GUI.enabled = rowEnabled;
                    EditorGUILayout.EndHorizontal();
                }
            }
            EditorGUILayout.EndScrollView();
            if (shown == 0)
                EditorGUILayout.HelpBox("No matching levels.", MessageType.Info);
            else
            {
                EditorGUILayout.BeginHorizontal();
                bool enabled = GUI.enabled;
                GUI.enabled = enabled && browserPage > 0;
                if (GUILayout.Button("Previous page")) { browserPage--; browserScroll = Vector2.zero; }
                GUI.enabled = enabled;
                EditorGUILayout.LabelField("Page " + (browserPage + 1) + " of " + pages, GUILayout.Width(120));
                GUI.enabled = enabled && browserPage + 1 < pages;
                if (GUILayout.Button("Next page")) { browserPage++; browserScroll = Vector2.zero; }
                GUI.enabled = enabled;
                EditorGUILayout.EndHorizontal();
            }

        }
        void DrawEnvironment()
        {
            ObjectCatalog data = ObjectLibrary.Read(); if (data == null) { EditorGUILayout.HelpBox("Preparing environment choices.", MessageType.Info); return; }
            DL_LevelMakerLevel level = FreeLevelAuthoring.Settings(SceneManager.GetActiveScene());
            if (level == null) { EditorGUILayout.HelpBox("Create a new level to use the flat-ground and water controls. Converted levels retain their own environments.", MessageType.Info); ObjectPaletteView.DrawSelected(Run); return; }
            EditorGUILayout.LabelField("Ground", EditorStyles.boldLabel);
            if (data.surfaces.Count > 0)
            {
                string[] labels = data.surfaces.ConvertAll(a => a.label).ToArray();
                int previousGround = Math.Max(0, data.surfaces.FindIndex(a => a.id == level.groundAppearance));
                int chosen = EditorGUILayout.Popup("Ground appearance", previousGround, labels);
                if (chosen != previousGround) Run(delegate
                {
                    GameObject ground = GameObject.Find("Ground"); if (ground == null) throw new InvalidOperationException("Select or restore the ground first.");
                    NativeGroundAppearance.Apply(ground, data.surfaces[chosen]);
                    Undo.RecordObject(level, "Change ground appearance"); level.groundAppearance = data.surfaces[chosen].id;
                });
            }
            EditorGUILayout.LabelField("Water", EditorStyles.boldLabel);
            int current = Math.Max(0,data.water.FindIndex(a => a.id == level.waterAppearance));
            int water = data.water.Count > 0 ? ObjectPaletteView.DrawAppearance(current,data.water) : current;
            if (water != current) Run(delegate
            {
                FreeLevelAuthoring.ChangeWater(level,data.water[water]);
            });
            EditorGUILayout.LabelField("Every new level includes Episode 1 water. Appearance choices change its look.", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.Space();
            if(GUILayout.Button("Select spawn")) Run(SelectSpawn);
            if(GUILayout.Button("Select finish")) Run(delegate { Selection.activeGameObject=GameObject.Find("SpawnEndLevel"); if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.FrameSelected(); });
        }
        void DrawSimpleExport()
        {
            targetIndex = EditorGUILayout.Popup("Platform", targetIndex, targetNames);
            if(GUILayout.Button("Save and export",GUILayout.Height(32))) Run(delegate { if(Scenes.Save())report=Export.Build(targets[targetIndex],Paths.Exports); });
            if(report!=null) foreach(Finding finding in report.findings) EditorGUILayout.HelpBox(finding.text,finding.error?MessageType.Error:MessageType.Info);
        }
        void BrowseScene()
        {
            string full = EditorUtility.OpenFilePanel("Open native Dragon Land scene", Paths.Full("Assets"), "unity");
            if (!String.IsNullOrEmpty(full))
            {
                Scenes.Open(Paths.AssetPath(full));
                RefreshBrowser();
            }
        }
        void SelectSpawn()
        {
            List<Component> found = Validation.Components(SceneManager.GetActiveScene(), "SpawnPlayer");
            if (found.Count != 1) throw new InvalidOperationException("Expected one SpawnPlayer; found " + found.Count + ". Use validation to resolve duplicates.");
            Selection.activeGameObject = found[0].gameObject; if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        }
    }
}
