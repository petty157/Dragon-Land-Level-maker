using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    // Temporary diagnostic: renders the sandgarden level from its own cameras and
    // reports which objects draw magenta (the "pink" that means a broken material).
    // Findings go to LevelMakerWork/sandgarden-pink.txt. Delete after use.
    internal static class RenderPinkProbe
    {
        static string Root { get { return Directory.GetParent(UnityEngine.Application.dataPath).FullName; } }
        static string Flag { get { return Path.Combine(Path.Combine(Root, "LevelMakerWork"), "pink-probe.flag"); } }
        static string Out { get { return Path.Combine(Path.Combine(Root, "LevelMakerWork"), "sandgarden-pink.txt"); } }

        [InitializeOnLoadMethod]
        static void OnLoad()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (!File.Exists(Flag)) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.isPlaying = false;
                return;
            }
            File.Delete(Flag);
            EditorApplication.delayCall += Run;
        }

        // Entry point for: Unity.exe -batchmode -quit -executeMethod
        public static void RunFromBatch()
        {
            Run();
        }

        static void Run()
        {
            var sb = new StringBuilder();
            try
            {
                string scene = OpenCursedPlatformsOnce.SandgardenScenePath;
                EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
                sb.AppendLine("scene " + scene);

                Camera[] cams = UnityEngine.Object.FindObjectsOfType<Camera>();
                sb.AppendLine("cameras: " + cams.Length);
                foreach (Camera cam in cams)
                {
                    sb.AppendLine("--- camera " + cam.name + " enabled=" + cam.enabled
                        + " depth=" + cam.depth + " culling=" + cam.cullingMask
                        + " clearFlags=" + cam.clearFlags + " ortho=" + cam.orthographic);
                    if (!cam.gameObject.activeInHierarchy) { sb.AppendLine("    (inactive)"); continue; }
                    Probe(cam, sb);
                }

                // Also sweep every material in the scene and report any whose shader
                // has no supported subshader for this platform.
                var bad = new Dictionary<string, int>();
                foreach (Renderer r in UnityEngine.Object.FindObjectsOfType<Renderer>())
                {
                    if (r == null || !r.gameObject.scene.IsValid()) continue;
                    foreach (Material m in r.sharedMaterials)
                    {
                        if (m == null || m.shader == null) continue;
                        if (m.shader.isSupported) continue;
                        string k = r.gameObject.name + " | " + m.name + " | " + m.shader.name;
                        int n; bad.TryGetValue(k, out n); bad[k] = n + 1;
                    }
                }
                sb.AppendLine("unsupported-shader renderers: " + bad.Count);
                foreach (var kv in bad) sb.AppendLine("   " + kv.Key + " x" + kv.Value);
            }
            catch (Exception ex)
            {
                sb.AppendLine("FAILED " + ex);
            }
            File.WriteAllText(Out, sb.ToString());
            UnityEngine.Debug.Log("[Level Maker] Pink probe written: " + Out);
        }

        static void Probe(Camera cam, StringBuilder sb)
        {
            const int W = 640, H = 360;
            RenderTexture rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32);
            RenderTexture prev = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = prev;

            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);

            int pink = 0;
            var hits = new Dictionary<string, int>();
            for (int y = 0; y < H; y += 2)
            {
                for (int x = 0; x < W; x += 2)
                {
                    Color c = tex.GetPixel(x, y);
                    if (!(c.r > 0.7f && c.b > 0.7f && c.g < 0.35f)) continue;
                    pink++;
                    Ray ray = cam.ScreenPointToRay(new Vector3(x * (float)Screen.width / W, y * (float)Screen.height / H, 0));
                    RaycastHit hit;
                    string what;
                    if (Physics.Raycast(ray, out hit, 5000f))
                    {
                        Renderer r = hit.collider != null ? hit.collider.GetComponent<Renderer>() : null;
                        Material m = r != null ? r.sharedMaterial : null;
                        what = "hit=" + hit.collider.gameObject.name
                            + " mat=" + (m == null ? "NULL" : m.name)
                            + " shader=" + (m == null || m.shader == null ? "NULL" : m.shader.name);
                    }
                    else what = "hit=nothing (background/skybox)";
                    int n; hits.TryGetValue(what, out n); hits[what] = n + 1;
                }
            }
            sb.AppendLine("    pink samples: " + pink);
            foreach (var kv in hits) sb.AppendLine("      " + kv.Value + "x  " + kv.Key);
            UnityEngine.Object.DestroyImmediate(tex);
        }
    }
}
