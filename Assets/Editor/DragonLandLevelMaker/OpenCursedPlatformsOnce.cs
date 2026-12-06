using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace DragonLand.LevelMaker
{
    // One-shot helpers for the freshly converted levels.
    // Also available from the Level Maker menu.
    public static class OpenCursedPlatformsOnce
    {
        public const string ScenePath =
            "Assets/LevelMaker/ConvertedLevels/android_etc/v312/adventure/1819cc5220c77d18-a68bbb42ede91120/generation-1/ep4_adv_cursedplatforms.unity";

        public const string PyramidScenePath =
            "Assets/LevelMaker/ConvertedLevels/android_etc/v312/adventure/549adb599eb50197-50a4d1d59a5c4615/generation-1/ep4_adv_insidepyramid.unity";

        public const string SandgardenScenePath =
            "Assets/LevelMaker/ConvertedLevels/unknown/unknown/adventure/1dbb8a7fbbda4969-fe4d33312d0d65a5/generation-1/ep2_adventure_sandgarden.unity";

        [MenuItem("Level Maker/Open converted ep2_adventure_sandgarden")]
        public static void OpenSandgarden()
        {
            OpenScene(SandgardenScenePath);
        }

        [MenuItem("Level Maker/Make editable copy of ep2_adventure_sandgarden")]
        public static void MakeSandgardenCopy()
        {
            UnityEngine.Debug.Log("[Level Maker] Editable copy: " + ConvertedLevelCatalog.CreateEditableCopy(SandgardenScenePath));
        }

        [MenuItem("Level Maker/Test ep2_adventure_sandgarden (editable copy + Play)")]
        public static void TestSandgarden()
        {
            EditorApplication.delayCall += delegate
            {
                try
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                    OpenScene(SandgardenScenePath);
                    MakeSandgardenCopy();
                    EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                    ClientNativePlay.Start();
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError("[Level Maker] Test level failed: " + ex.Message);
                }
            };
        }

        [MenuItem("Level Maker/Open converted ep4_adv_insidepyramid (3-3)")]
        public static void OpenPyramid()
        {
            OpenScene(PyramidScenePath);
        }

        [MenuItem("Level Maker/Open converted ep4_adv_cursedplatforms")]
        public static void OpenFomMenu()
        {
            Open();
        }

        public static void Open()
        {
            OpenScene(ScenePath);
        }

        static void OpenScene(string path)
        {
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            UnityEngine.Debug.Log("[Level Maker] Opened " + path);
        }

        // Same path the Level Browser uses: a converted scene must become a
        // UserLevels editing copy before it can be played or exported.
        [MenuItem("Level Maker/Make editable copy of ep4_adv_cursedplatforms")]
        public static void MakeEditableCopy()
        {
            UnityEngine.Debug.Log("[Level Maker] Editable copy: " + ConvertedLevelCatalog.CreateEditableCopy(ScenePath));
        }

        [MenuItem("Level Maker/Make editable copy of ep4_adv_insidepyramid (3-3)")]
        public static void MakePyramidCopy()
        {
            UnityEngine.Debug.Log("[Level Maker] Editable copy: " + ConvertedLevelCatalog.CreateEditableCopy(PyramidScenePath));
        }

        [MenuItem("Level Maker/Test ep4_adv_cursedplatforms (editable copy + Play)")]
        public static void TestLevel()
        {
            EditorApplication.delayCall += delegate
            {
                try
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                    Open();
                    MakeEditableCopy();
                    // Play refuses to run on a dirty scene without a modal prompt;
                    // the copy is brand new, so saving it is the "Save and Play" path.
                    EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                    ClientNativePlay.Start();
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError("[Level Maker] Test level failed: " + ex.Message);
                }
            };
        }

        [MenuItem("Level Maker/Test ep4_adv_insidepyramid (editable copy + Play)")]
        public static void TestPyramid()
        {
            EditorApplication.delayCall += delegate
            {
                try
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                    OpenScene(PyramidScenePath);
                    MakePyramidCopy();
                    EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                    ClientNativePlay.Start();
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError("[Level Maker] Test level failed: " + ex.Message);
                }
            };
        }

        // Plays an already saved editing copy (no prompts, safe for command line).
        public static void PlayEditableCopy()
        {
            PlayCopy("ep4_adv_cursedplatforms.unity");
        }

        public static void PlayPyramidCopy()
        {
            PlayCopy("ep4_adv_insidepyramid.unity");
        }

        public static void PlaySandgardenCopy()
        {
            PlayCopy("ep2_adventure_sandgarden.unity");
        }

        static void PlayCopy(string fileName)
        {
            string copy = FindEditableCopy(fileName);
            if (copy == null)
            {
                UnityEngine.Debug.LogError("[Level Maker] No saved editing copy found for " + fileName);
                return;
            }
            EditorSceneManager.OpenScene(copy, OpenSceneMode.Single);
            UnityEngine.Debug.Log("[Level Maker] Playing editing copy: " + copy);
            ClientNativePlay.Start();
        }

        static string FindEditableCopy(string fileName)
        {
            string root = "Assets/LevelMaker/UserLevels/Converted";
            if (!System.IO.Directory.Exists(root)) return null;
            string newest = null;
            DateTime stamp = DateTime.MinValue;
            foreach (string path in System.IO.Directory.GetFiles(root, fileName, System.IO.SearchOption.AllDirectories))
            {
                DateTime written = System.IO.File.GetLastWriteTimeUtc(path);
                if (written > stamp) { stamp = written; newest = path.Replace('\\', '/'); }
            }
            return newest;
        }
    }
}
