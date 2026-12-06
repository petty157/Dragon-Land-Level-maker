using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    [InitializeOnLoad]
    internal static class ClientNativePlay
    {
        static string Key { get { return DL_LevelMakerNativeSession.Key; } }
        static bool redirecting;

        static ClientNativePlay()
        {
            EditorApplication.playmodeStateChanged += Changed;
            EditorApplication.playmodeStateChanged += InterceptUnityPlay;
        }

        static void InterceptUnityPlay()
        {
            if (redirecting) return;
            if (!EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isPlaying) return;
            if (DL_LevelMakerNativeSession.Active) return;
            Scene scene = SceneManager.GetActiveScene();
            if (String.IsNullOrEmpty(scene.path) || !Paths.UserScene(scene.path)) return;
            redirecting = true;
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += delegate
            {
                try { Start(); }
                catch (Exception ex)
                {
                    DL_LevelMakerStartupTrace.Finish("editor_action_failed");
                    Debug.LogError("[Level Maker] Play level failed: " + ex.Message);
                    EditorUtility.DisplayDialog("Level Maker", ex.Message, "OK");
                }
                finally { redirecting = false; }
            };
        }

        internal static void Start()
        {
            using (new EditorOperation("Starting level", "Preparing your level for Play...")) { StartCore(); }
        }
        private static void StartCore()
        {
            Paths.AssertProject();
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            ObjectLibraryBuilder.Pause();
            if (ObjectLibraryBuilder.Busy) throw new InvalidOperationException("Object preparation is pausing. Try Play again in a moment.");
            if (DL_LevelMakerNativeSession.Active) Restore();
            else NativePlayAuthoringState.Restore();

            Scene selected = SceneManager.GetActiveScene();
            if (!selected.IsValid() || !selected.isLoaded) throw new InvalidOperationException("Open a loaded native level before Play.");
            ConvertedLevelCatalog.Entry conversion = ConvertedLevelCatalog.Find(selected.path);
            DL_LevelMakerLevel freeLevel = FreeLevelAuthoring.Settings(selected);
            if(freeLevel!=null)BlankLevelSetup.Ensure(freeLevel,true);
            string contextName = freeLevel != null ? freeLevel.contextSceneName : conversion != null && !String.IsNullOrEmpty(conversion.originalFilename)
                ? Path.GetFileNameWithoutExtension(conversion.originalFilename) : Path.GetFileNameWithoutExtension(selected.path);
            bool campaign = DL_LevelMakerCampaignSession.HasCampaignContext(contextName);
            if (!campaign && conversion != null && Validation.Components(selected, "GameModeMicro").Count != 1)
                throw new InvalidOperationException("No genuine campaign or micro-challenge record was found for " + contextName + ". The scene filename and its original conversion mapping must identify a registered level.");

            DL_LevelMakerStartupTrace.BeginRun("editor.direct_play_entry");
            Scenes.MakeCurrentEditable();
            ConvertedGeometryRepair.EnsureCurrentCopy();
            Scene scene = SceneManager.GetActiveScene();
            if (!Paths.UserScene(scene.path)) { DL_LevelMakerStartupTrace.Finish("not_a_user_scene"); return; }

            // Never silently overwrite the UserLevels .unity file.
            bool writeUserLevels = false;
            if (scene.isDirty)
            {
                int traceDialog = DL_LevelMakerStartupTrace.Begin("editor.save_dialog", "editor", "user_interaction");
                EditorOperation.BeforeDialog();
                int choice = EditorUtility.DisplayDialogComplex(
                    "Play Level",
                    "The level has unsaved changes.\n\n" +
                    "Save and Play saves your editable copy.\n\n" +
                    "Play without saving tests your current edits and keeps them when you return.\n" +
                    "Changes made during gameplay are temporary.\n\n" +
                    "Cancel keeps editing.",
                    "Save and Play",
                    "Cancel",
                    "Play without saving");
                DL_LevelMakerStartupTrace.End(traceDialog);
                if (choice == 1) { DL_LevelMakerStartupTrace.Finish("cancelled"); return; } // Cancel
                writeUserLevels = (choice == 0);
                EditorOperation.Report("Preparing the playable copy...", .2f);
            }

            string userScenePath = scene.path;
            string entry = Path.GetFileNameWithoutExtension(userScenePath);

            if (writeUserLevels && !Scenes.Save())
            { DL_LevelMakerStartupTrace.Finish("user_save_cancelled"); return; }
            int traceSnapshot = DL_LevelMakerStartupTrace.Begin("editor.authoring_recovery_snapshot", "editor", "editor");
            NativePlayAuthoringState.Capture(scene);
            EditorOperation.Report("Preparing gameplay objects and materials...", .4f);
            DL_LevelMakerStartupTrace.End(traceSnapshot);
            int traceStaging = DL_LevelMakerStartupTrace.Begin("editor.scene_staging", "editor", "editor");
            string stagingScene = "Assets/LevelMaker/PlayStaging/" + entry + "/" + Guid.NewGuid().ToString("N") + "/" + entry + ".unity";
            string stagingFull = Paths.Full(stagingScene);
            Directory.CreateDirectory(Path.GetDirectoryName(stagingFull));
            try
            {
                stagingScene = NativePlayStaging.Prepare(NativePlayAuthoringState.Checkpoint, stagingScene, campaign);
                stagingFull = Paths.Full(stagingScene);
            }
            catch { NativePlayAuthoringState.Restore(); throw; }
            DL_LevelMakerStartupTrace.End(traceStaging);

            if (!File.Exists(stagingFull))
                throw new IOException("PlayStaging scene missing after SaveAsCopy: " + stagingScene);

            int traceBackup = DL_LevelMakerStartupTrace.Begin("editor.build_settings_backup", "editor", "editor");
            string backup = Path.Combine(Paths.Work, "Backups/NativePlay/" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff"));
            Directory.CreateDirectory(backup);
            File.Copy(Paths.Full("ProjectSettings/EditorBuildSettings.asset"), Path.Combine(backup, "EditorBuildSettings.asset"), false);
            List<string> rows = new List<string>();
            foreach (EditorBuildSettingsScene item in EditorBuildSettings.scenes)
                rows.Add((item.enabled ? "1" : "0") + "\t" + item.path);
            File.WriteAllLines(Path.Combine(backup, "build-scenes.txt"), rows.ToArray());
            DL_LevelMakerStartupTrace.End(traceBackup);

            EditorPrefs.SetString(Key + "backup", backup);
            EditorPrefs.SetBool(Key + "directBefore", DL_EditorDirectAssetLoader.IsEnabled);
            EditorPrefs.SetBool(Key + "seenPlay", false);
            // ScenePath must be the Build Settings entry actually loaded (staging), so
            // EditorLoadNativeLevel / diagnostics match the played file. Restore still
            // retains the unsaved UserLevels scene through Unity's Play snapshot.
            EditorPrefs.SetString(Key + "scene", stagingScene);
            EditorPrefs.SetString(Key + "userScene", userScenePath);
            EditorPrefs.SetString(Key + "staging", stagingScene);
            EditorPrefs.SetString(Key + "contextScene", contextName);
            EditorPrefs.SetString(Key + "gameMode", campaign ? "campaign" : "micro");
            EditorPrefs.SetBool(Key+"freeLevel",freeLevel!=null);
            if(freeLevel!=null && freeLevel.preferredDragonId>=0)EditorPrefs.SetInt(Key+"freeDragon",freeLevel.preferredDragonId);
            DL_LocalGameplayData.Enabled = true;
            DL_LevelMakerOfflineBootstrap.ResetForNewPlaySession();

            int traceSettings = DL_LevelMakerStartupTrace.Begin("editor.build_settings_update", "editor", "editor");
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(delegate(EditorBuildSettingsScene x)
            {
                return x.path == userScenePath || x.path == stagingScene ||
                       Path.GetFileNameWithoutExtension(x.path) == entry;
            });
            scenes.Add(new EditorBuildSettingsScene(stagingScene, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            DL_LevelMakerStartupTrace.End(traceSettings);

            Debug.Log("[Level Maker] Direct Play â€” entry '" + entry + "' via staging " + stagingScene +
                      (writeUserLevels ? " (UserLevels saved)" : " (UserLevels NOT written)"));
            DL_EditorDirectAssetLoader.IsEnabled = true;
            try
            {
                PlayerPrefs.DeleteKey("pref_environment_sps_v2");
                PlayerPrefs.Save();
                EditorPrefs.SetBool("DL_LM_LoadSandbox", false);
                // StartScene only boots ServiceLocator / offline GameData â€” NativeSession jumps to GUIMicroSeriesScene.
                int traceOpen = DL_LevelMakerStartupTrace.Begin("editor.open_start_scene", "editor", "editor");
                NativePlayAuthoringState.Suspend(scene);
                EditorOperation.Report("Loading the offline game...", .85f);
                Scene startup = EditorSceneManager.OpenScene("Assets/Scenes/Default/StartScene.unity", OpenSceneMode.Additive);
                SceneManager.SetActiveScene(startup);
                DL_LevelMakerStartupTrace.End(traceOpen);
                DL_LevelMakerStartupTrace.RequestPlay();
                // Close the operation's progress window before Unity starts its
                // Play-mode assembly reload. ClearProgressBar pumps native events
                // in Unity 5.6 and must not run with a Play request pending.
                EditorApplication.delayCall -= EnterPlay;
                EditorApplication.delayCall += EnterPlay;
            }
            catch { DL_LevelMakerStartupTrace.Finish("play_request_failed"); Restore(); throw; }
        }

        static void EnterPlay()
        {
            try { EditorApplication.isPlaying = true; }
            catch { DL_LevelMakerStartupTrace.Finish("play_request_failed"); Restore(); throw; }
        }

        static void Changed()
        {
            if (String.IsNullOrEmpty(EditorPrefs.GetString(Key + "scene", ""))) return;
            if (EditorApplication.isPlaying) EditorPrefs.SetBool(Key + "seenPlay", true);
            else if (!EditorApplication.isPlayingOrWillChangePlaymode) Restore();
        }

        [MenuItem("Level Maker/Advanced/Restore interrupted test")]
        internal static void Restore()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            string userScene = EditorPrefs.GetString(Key + "userScene", "");
            if (String.IsNullOrEmpty(userScene))
                userScene = EditorPrefs.GetString(Key + "scene", "");
            string backup = EditorPrefs.GetString(Key + "backup", "");
            string staging = EditorPrefs.GetString(Key + "staging", "");
            if (String.IsNullOrEmpty(userScene)) return;
            string list = Path.Combine(backup, "build-scenes.txt");
            if (!File.Exists(list)) throw new IOException("Native session snapshot missing: " + list);
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
            foreach (string row in File.ReadAllLines(list))
                scenes.Add(new EditorBuildSettingsScene(row.Substring(2), row[0] == '1'));
            EditorBuildSettings.scenes = scenes.ToArray();
            DL_EditorDirectAssetLoader.IsEnabled = EditorPrefs.GetBool(Key + "directBefore", false);
            if (!NativePlayAuthoringState.Restore())
            {
                EditorSceneManager.OpenScene(userScene);
                if (Paths.UserScene(userScene)) Scenes.PrepareForAuthoring(false);
            }
            EditorPrefs.DeleteKey(Key + "scene");
            EditorPrefs.DeleteKey(Key + "userScene");
            EditorPrefs.DeleteKey(Key + "seenPlay");
            EditorPrefs.DeleteKey(Key + "backup");
            EditorPrefs.DeleteKey(Key + "directBefore");
            EditorPrefs.DeleteKey(Key + "staging");
            EditorPrefs.DeleteKey(Key + "contextScene");
            EditorPrefs.DeleteKey(Key + "gameMode");
            EditorPrefs.DeleteKey(Key+"freeLevel");
            if (!String.IsNullOrEmpty(staging))
                Debug.Log("[Level Maker] Restored UserLevels edit scene. Staging play copy was: " + staging);
        }
    }
}
