using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragonLand.LevelMaker
{
    // Preview only the visibility explicitly declared by native helper scripts.
    // Restore serialized values before saving, assembly reload or Play. Never
    // infer that an arbitrary null-material wall should be hidden.
    [InitializeOnLoad]
    internal static class NativeHelperPreview
    {
        static readonly Dictionary<Renderer, bool> Original = new Dictionary<Renderer, bool>();
        static bool ReapplyAfterImport;

        static NativeHelperPreview()
        {
            EditorApplication.playmodeStateChanged += OnPlayChanged;
            EditorApplication.update += BeforeCompile;
        }

        internal static void Apply(Scene scene)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (!scene.IsValid() || !scene.isLoaded || !scene.path.Replace('\\', '/').StartsWith("Assets/LevelMaker/", StringComparison.OrdinalIgnoreCase)) return;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (DisableMesh helper in root.GetComponentsInChildren<DisableMesh>(true))
                    if (helper.enabled) Hide(helper.GetComponent<MeshRenderer>());
                foreach (InvisibleShader helper in root.GetComponentsInChildren<InvisibleShader>(true))
                    if (helper.enabled) Hide(InvisibleRenderer(helper));
            }
        }

        static Renderer InvisibleRenderer(InvisibleShader helper)
        {
            Renderer own = helper.GetComponent<Renderer>();
            return own != null ? own : helper.GetComponentInChildren<MeshRenderer>();
        }

        static void Hide(Renderer renderer)
        {
            if (renderer == null || Original.ContainsKey(renderer)) return;
            Original.Add(renderer, renderer.enabled);
            renderer.enabled = false;
        }

        internal static bool HasModel(GameObject go)
        {
            // Disabled/inactive real models still represent coins/enemies in the
            // editor. Only the exact native helper renderer is exempt.
            foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>(true))
                if (!Original.ContainsKey(renderer)) return true;
            return false;
        }

        internal static void Restore()
        {
            foreach (KeyValuePair<Renderer, bool> pair in Original)
                if (pair.Key != null) pair.Key.enabled = pair.Value;
            Original.Clear();
        }

        internal static void Reapply()
        {
            Apply(SceneManager.GetActiveScene());
            SceneView.RepaintAll();
        }

        static void BeforeCompile()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                if (Original.Count != 0) { Restore(); ReapplyAfterImport = true; }
                return;
            }
            if (ReapplyAfterImport && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                ReapplyAfterImport = false;
                Reapply();
            }
        }

        static void OnPlayChanged()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) Restore();
            else EditorApplication.delayCall += Reapply;
        }
    }

    internal sealed class RestoreNativeHelperPreviewBeforeSave : UnityEditor.AssetModificationProcessor
    {
        static string[] OnWillSaveAssets(string[] paths)
        {
            NativeHelperPreview.Restore();
            EditorApplication.delayCall += NativeHelperPreview.Reapply;
            return paths;
        }
    }
}
