using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    /// <summary>
    /// Assigns Unity's built-in Scene Label Icons to gameplay markers.
    /// Uses EditorGUIUtility.SetIconForObject + sv_label_* (no custom Scene GUI).
    /// Icons are reapplied on hierarchy/scene changes so they survive reopen without
    /// requiring edits to converted scene assets.
    /// </summary>
    [InitializeOnLoad]
    internal static class LevelMakerSceneGizmos
    {
        // Unity built-in label icons: 0=gray, 1=blue, 2=teal, 3=green, 4=yellow, 5=orange, 6=red, 7=magenta.
        const int SpawnPlayerLabelIndex = 6;   // red
        const int SpawnEndLevelLabelIndex = 5; // orange

        static readonly string[] LabelIconNames =
        {
            "sv_label_0", "sv_label_1", "sv_label_2", "sv_label_3",
            "sv_label_4", "sv_label_5", "sv_label_6", "sv_label_7"
        };

        static MethodInfo s_SetIconForObject;
        static MethodInfo s_GetIconForObject;
        static Texture2D[] s_LabelIcons;
        static bool s_LoggedMapping;
        static double s_NextApply;
        static bool s_ApplyPending;

        static LevelMakerSceneGizmos()
        {
            EditorApplication.hierarchyWindowChanged -= OnHierarchyChanged;
            EditorApplication.hierarchyWindowChanged += OnHierarchyChanged;
            EditorApplication.playmodeStateChanged -= OnPlaymodeChanged;
            EditorApplication.playmodeStateChanged += OnPlaymodeChanged;
            EditorApplication.delayCall += OpenWindowIfRequested;
            EditorApplication.update += ApplyWhenDue;
            OnHierarchyChanged();
        }

        static void OnHierarchyChanged()
        {
            // Debounce: hierarchy events can spam during load.
            s_NextApply = EditorApplication.timeSinceStartup + 0.15;
            s_ApplyPending = true;
        }

        static void OnPlaymodeChanged()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
                OnHierarchyChanged();
        }

        static void ApplyWhenDue()
        {
            if (!s_ApplyPending || EditorApplication.timeSinceStartup < s_NextApply) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            s_ApplyPending = false;
            ApplyMarkerIcons();
        }

        static void OpenWindowIfRequested()
        {
            string trigger = Path.Combine(Paths.Work, "Automation/trigger_open_levelmaker.txt");
            if (!File.Exists(trigger)) return;
            try { File.Delete(trigger); }
            catch { return; }
            LevelMakerWindow.ShowMaker();
        }

        internal static void ApplyMarkerIcons()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded) return;
            NativeLightmapPreview.Apply(scene);
            NativeHelperPreview.Apply(scene);

            EnsureIconApi();
            if (s_SetIconForObject == null || s_LabelIcons == null) return;

            LogMappingOnce();

            Texture2D red = s_LabelIcons[SpawnPlayerLabelIndex];
            Texture2D orange = s_LabelIcons[SpawnEndLevelLabelIndex];
            if (red == null || orange == null)
            {
                Debug.LogWarning("[Level Maker] Native sv_label icons unavailable in this Editor.");
                return;
            }

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform[] all = root.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    Transform t = all[i];
                    if (t == null) continue;
                    GameObject go = t.gameObject;
                    string name = go.name;

                    // Models already show their location. Icons belong to empty spawn
                    // anchors, never visible coins, enemies, props or their containers.
                    if (NativeHelperPreview.HasModel(go))
                    {
                        ClearOwnedLabel(go);
                        continue;
                    }

                    if (name == "SpawnPlayer" || go.GetComponent<SpawnPlayer>() != null)
                    {
                        EnsureActiveChain(go);
                        SetIconIfNeeded(go, red);
                    }
                    else if (name == "SpawnEndLevel")
                    {
                        EnsureActiveChain(go);
                        SetIconIfNeeded(go, orange);
                    }
                    else
                    {
                        int label = RuntimeMarkerIndex(go);
                        if (label >= 0) SetIconIfNeeded(go, s_LabelIcons[label]);
                        else ClearOwnedLabel(go);
                    }
                }
            }
            SceneView.RepaintAll();
        }

        static void ClearOwnedLabel(GameObject go)
        {
            Texture2D current = GetIcon(go);
            if (current == null) return;
            foreach (Texture2D owned in s_LabelIcons)
                if (owned != null && current == owned)
                {
                    s_SetIconForObject.Invoke(null, new object[] { go, null });
                    return;
                }
        }

        static int RuntimeMarkerIndex(GameObject go)
        {
            if (go.name == "SpawnPlayer" || go.GetComponent<SpawnPlayer>() != null) return 6;
            if (go.name == "SpawnEndLevel") return 5;
            MonoBehaviour[] components = go.GetComponents<MonoBehaviour>();
            int label = -1;
            foreach (MonoBehaviour component in components)
            {
                if (component == null) continue; // Missing authoring scripts stay visible in Inspector.
                if (component is MA_EnemySpawner || component is TentacleTriggerSpawn) return 7; // enemies: magenta
                if (component is FlameTrapSpawner) return 3; // traps: green
                if (component is SpawnPlatform) return 1; // platforms: blue
                if (component is ISpawnerElement || component is CollectableItemSpawnPoint ||
                    component is BrickSpawner) return 4; // items: yellow
                if (component is ParticleWaterSpawner || component is CameraTravelSpawner) label = 2; // effects/camera: teal
                else if (component is SpawnObjects || component is SpawnObjectsWithMovement) label = 0; // mixed: gray
            }
            return label;
        }

        static void EnsureActiveChain(GameObject go)
        {
            Transform t = go.transform;
            while (t != null)
            {
                if (!t.gameObject.activeSelf)
                {
                    t.gameObject.SetActive(true);
                    EditorUtility.SetDirty(t.gameObject);
                }
                t = t.parent;
            }
        }

        static void SetIconIfNeeded(GameObject go, Texture2D icon)
        {
            if (icon == null) return;
            Texture2D current = GetIcon(go);
            if (current == icon) return;
            s_SetIconForObject.Invoke(null, new object[] { go, icon });
        }

        static Texture2D GetIcon(UnityEngine.Object obj)
        {
            if (s_GetIconForObject == null) return null;
            return s_GetIconForObject.Invoke(null, new object[] { obj }) as Texture2D;
        }

        static void EnsureIconApi()
        {
            if (s_SetIconForObject == null)
            {
                BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
                s_SetIconForObject = typeof(EditorGUIUtility).GetMethod(
                    "SetIconForObject", flags, null,
                    new Type[] { typeof(UnityEngine.Object), typeof(Texture2D) }, null);
                s_GetIconForObject = typeof(EditorGUIUtility).GetMethod(
                    "GetIconForObject", flags, null,
                    new Type[] { typeof(UnityEngine.Object) }, null);
            }

            if (s_LabelIcons != null) return;

            s_LabelIcons = new Texture2D[LabelIconNames.Length];
            for (int i = 0; i < LabelIconNames.Length; i++)
            {
                GUIContent content = EditorGUIUtility.IconContent(LabelIconNames[i]);
                s_LabelIcons[i] = content != null ? content.image as Texture2D : null;
            }
        }

        static void LogMappingOnce()
        {
            if (s_LoggedMapping) return;
            s_LoggedMapping = true;
            Debug.Log("[Level Maker] Native Label Icons applied: SpawnPlayer=sv_label_" +
                      SpawnPlayerLabelIndex + " (red), SpawnEndLevel=sv_label_" +
                      SpawnEndLevelLabelIndex + " (orange); invisible anchors only: enemies=magenta, items=yellow, platforms=blue, traps=green, effects/camera=teal, mixed spawns=gray.");
        }
    }
}
