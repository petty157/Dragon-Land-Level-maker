using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    // The live scene is retained for Unity's normal Play snapshot. The disk copy
    // is a recovery fallback, never a replacement for the user's saved file.
    internal static class NativePlayAuthoringState
    {
        [Serializable] internal class RootState { public int index; public string name; public bool active; }
        [Serializable] internal class Snapshot
        {
            public string userScene, checkpoint;
            public bool dirty;
            public RootState[] roots;
        }
        static string Key { get { return DL_LevelMakerNativeSession.Key + "authoringState"; } }
        internal static string Checkpoint
        {
            get
            {
                string json = EditorPrefs.GetString(Key, "");
                if (json.Length == 0) throw new InvalidOperationException("Protect editing state before staging Play.");
                return JsonUtility.FromJson<Snapshot>(json).checkpoint;
            }
        }

        internal static void Capture(Scene scene)
        {
            if (SceneManager.sceneCount != 1)
                throw new InvalidOperationException("Direct Play requires one open editing scene. Close other scenes first.");
            if (EditorPrefs.HasKey(Key))
                throw new InvalidOperationException("Restore the previous authoring snapshot before starting another test.");
            Snapshot state = new Snapshot();
            state.userScene = scene.path;
            state.dirty = scene.isDirty;
            state.checkpoint = "Assets/LevelMaker/SessionRecovery/" + Guid.NewGuid().ToString("N") + "/" + Path.GetFileName(scene.path);
            GameObject[] roots = scene.GetRootGameObjects();
            state.roots = new RootState[roots.Length];
            for (int i = 0; i < roots.Length; i++)
                state.roots[i] = new RootState { index = roots[i].transform.GetSiblingIndex(), name = roots[i].name, active = roots[i].activeSelf };
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(state.checkpoint)));
            if (!EditorSceneManager.SaveScene(scene, state.checkpoint, true))
                throw new IOException("Could not protect unsaved edits with a recovery snapshot. Play was cancelled.");
            string sidecar = Paths.Full(scene.path + ".conversion.json");
            if (File.Exists(sidecar)) File.Copy(sidecar, Paths.Full(state.checkpoint + ".conversion.json"), false);
            EditorPrefs.SetString(Key, JsonUtility.ToJson(state));
            File.WriteAllText(Paths.Full(state.checkpoint + ".session.json"), JsonUtility.ToJson(state, true));
        }

        internal static void Suspend(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects()) root.SetActive(false);
        }

        internal static bool Restore()
        {
            string json = EditorPrefs.GetString(Key, "");
            if (json.Length == 0) return false; // Support sessions started before this fix.
            Snapshot state = JsonUtility.FromJson<Snapshot>(json);
            Scene scene = SceneManager.GetSceneByPath(state.userScene);
            bool matching = scene.IsValid() && scene.isLoaded;
            if (matching)
            {
                GameObject[] roots = scene.GetRootGameObjects();
                matching = roots.Length == state.roots.Length;
                foreach (RootState saved in state.roots)
                {
                    GameObject found = null;
                    foreach (GameObject root in roots)
                        if (root.transform.GetSiblingIndex() == saved.index && root.name == saved.name) found = root;
                    if (found == null) { matching = false; break; }
                }
                if (matching) foreach (RootState saved in state.roots)
                    foreach (GameObject root in roots)
                        if (root.transform.GetSiblingIndex() == saved.index) root.SetActive(saved.active);
            }
            if (matching)
            {
                string verification = Path.GetDirectoryName(state.checkpoint).Replace('\\', '/') + "/restore-verification.unity";
                if (!EditorSceneManager.SaveScene(scene, verification, true))
                    throw new IOException("Could not verify restored editing state; recovery snapshot retained.");
                string before = File.ReadAllText(Paths.Full(state.checkpoint)), after = File.ReadAllText(Paths.Full(verification));
                matching = EqualSerializedEdits(before, after);
                if (matching && before != after) File.WriteAllText(Paths.Full(state.checkpoint + ".rotation-normalization.txt"), "All serialized editing data matches except equivalent unit-quaternion rounding (maximum component difference 2e-7). The exact checkpoint is retained.\n");
            }
            if (!matching)
            {
                // Recover every serialized edit if the Editor lost its in-memory scene.
                // No saved UserLevels file is overwritten, even during recovery.
                scene = RecoverCheckpoint(state.checkpoint, state.userScene);
            }
            else
            {
                // Remove only the bootstrap scene added for this session.
                Scene startup = SceneManager.GetSceneByPath("Assets/Scenes/Default/StartScene.unity");
                SceneManager.SetActiveScene(scene);
                if (startup.IsValid() && startup.isLoaded) EditorSceneManager.CloseScene(startup, true);
                // Exact serialized verification passed: keep the retained scene instead of loading it again.
            }
            SceneManager.SetActiveScene(scene);
            if (state.dirty || !matching) EditorSceneManager.MarkSceneDirty(scene);
            EditorPrefs.DeleteKey(Key);
            Debug.Log("[Level Maker] Editing state restored. Unsaved recovery snapshot: " + state.checkpoint);
            return true;
        }

        internal static bool EqualSerializedEdits(string before, string after)
        {
            if (before == after) return true;
            // Unity normalizes an unchanged Transform quaternion on scene reload.
            // Compare only that representational change; every other serialized byte
            // (positions, geometry, components, IDs and settings) must still match.
            string pattern = @"(?m)^  m_LocalRotation: \{x: ([^,]+), y: ([^,]+), z: ([^,]+), w: ([^}]+)\}";
            var left = System.Text.RegularExpressions.Regex.Matches(before, pattern);
            var right = System.Text.RegularExpressions.Regex.Matches(after, pattern);
            if (left.Count != right.Count || System.Text.RegularExpressions.Regex.Replace(before, pattern, "__rotation__") != System.Text.RegularExpressions.Regex.Replace(after, pattern, "__rotation__")) return false;
            for (int i = 0; i < left.Count; i++)
            {
                if (left[i].Value == right[i].Value) continue;
                double[] a = new double[4], b = new double[4]; double lengthA = 0, lengthB = 0;
                for (int j = 0; j < 4; j++)
                {
                    a[j] = Double.Parse(left[i].Groups[j + 1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    b[j] = Double.Parse(right[i].Groups[j + 1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    if (Double.IsNaN(a[j]) || Double.IsNaN(b[j]) || Math.Abs(a[j] - b[j]) > .0000002) return false;
                    lengthA += a[j] * a[j]; lengthB += b[j] * b[j];
                }
                if (Math.Abs(lengthA - 1) > .000001 || Math.Abs(lengthB - 1) > .000001) return false;
                for (int j = 0; j < 4; j++) if (Math.Abs(a[j] / Math.Sqrt(lengthA) - b[j] / Math.Sqrt(lengthB)) > .00000006) return false;
            }
            return true;
        }

        internal static Scene RecoverCheckpoint(string checkpoint, string userScene)
        {
            if (!checkpoint.StartsWith("Assets/LevelMaker/SessionRecovery/", StringComparison.Ordinal) ||
                checkpoint.Contains("..") || !Paths.UserScene(userScene))
                throw new InvalidOperationException("Recovery must use a Level Maker session snapshot and editable scene.");
            // Copy bytes, rather than serializing through missing components again.
            string recovered = "Assets/LevelMaker/UserLevels/Recovered/" + Guid.NewGuid().ToString("N") + "/" + Path.GetFileName(userScene);
            Directory.CreateDirectory(Path.GetDirectoryName(Paths.Full(recovered)));
            File.Copy(Paths.Full(checkpoint), Paths.Full(recovered), false);
            string sidecar = Paths.Full(checkpoint + ".conversion.json");
            if (File.Exists(sidecar)) File.Copy(sidecar, Paths.Full(recovered + ".conversion.json"), false);
            AssetDatabase.ImportAsset(recovered, ImportAssetOptions.ForceSynchronousImport);
            Scene scene = EditorSceneManager.OpenScene(recovered);
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.LogWarning("[Level Maker] Unity changed serialized editing data during Play. Restored the complete checkpoint into " + recovered + ". Your previous saved file is unchanged. Snapshot: " + checkpoint);
            return scene;
        }
    }
}
