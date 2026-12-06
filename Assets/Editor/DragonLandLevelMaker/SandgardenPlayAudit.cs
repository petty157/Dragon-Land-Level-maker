using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    // One-shot: opens sandgarden, makes an editable copy, enters Play, then while
    // playing renders the real game camera to a texture and reports every pink
    // (magenta) pixel's source object. Findings: LevelMakerWork/sandgarden-play-audit.txt
    internal static class SandgardenPlayAudit
    {
        static string Root { get { return Directory.GetParent(UnityEngine.Application.dataPath).FullName; } }
        static string Flag { get { return Path.Combine(Path.Combine(Root, "LevelMakerWork"), "play-audit.flag"); } }
        static string Out { get { return Path.Combine(Path.Combine(Root, "LevelMakerWork"), "sandgarden-play-audit.txt"); } }

        static int s_State;          // 0 idle, 1 waiting for play, 2 settling, 3 done
        static float s_Next;

        // Domain reload on entering Play mode wipes statics, so the pending state
        // lives in a marker file.
        static string Pending { get { return Path.Combine(Path.Combine(Root, "LevelMakerWork"), "play-audit.pending"); } }

        [InitializeOnLoadMethod]
        static void OnLoad()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (File.Exists(Pending))
            {
                if (!Application.isPlaying) return;
                DateTime written = File.GetLastWriteTimeUtc(Pending);
                if ((DateTime.UtcNow - written).TotalSeconds < 5) return;
                File.Delete(Pending);
                try { Audit(); } catch (Exception ex) { File.WriteAllText(Out, "FAILED " + ex); }
                return;
            }
            if (!File.Exists(Flag)) return;
            File.Delete(Flag);
            File.WriteAllText(Pending, "pending");
            EditorApplication.delayCall += OpenAndPlay;
        }

        static void OpenAndPlay()
        {
            try
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                string scene = OpenCursedPlatformsOnce.SandgardenScenePath;
                EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
                string copy = ConvertedLevelCatalog.CreateEditableCopy(scene);
                UnityEngine.Debug.Log("[Level Maker] play-audit copy: " + copy);
                EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                ClientNativePlay.Start();
            }
            catch (Exception ex)
            {
                File.WriteAllText(Out, "OPEN FAILED " + ex);
            }
        }

        static void Audit()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== play mode material audit ===");

            var errorShader = new Dictionary<string, int>();
            var nullShader = new Dictionary<string, int>();
            var unsupported = new Dictionary<string, int>();
            int mats = 0;
            foreach (Material m in Resources.FindObjectsOfTypeAll<Material>())
            {
                if (m == null) continue;
                mats++;
                Shader s = m.shader;
                string key = m.name;
                if (s == null) { int n; nullShader.TryGetValue(key, out n); nullShader[key] = n + 1; continue; }
                if (s.name == "Hidden/InternalErrorShader") { int n; errorShader.TryGetValue(key, out n); errorShader[key] = n + 1; continue; }
                if (!s.isSupported) { int n; unsupported.TryGetValue(key, out n); unsupported[key] = n + 1; }
            }
            sb.AppendLine("materials seen " + mats);
            sb.AppendLine("NULL shader: " + nullShader.Count);
            foreach (var kv in nullShader) sb.AppendLine("   " + kv.Key + " x" + kv.Value);
            sb.AppendLine("ERROR shader: " + errorShader.Count);
            foreach (var kv in errorShader) sb.AppendLine("   " + kv.Key + " x" + kv.Value);
            sb.AppendLine("UNSUPPORTED: " + unsupported.Count);
            foreach (var kv in unsupported) sb.AppendLine("   " + kv.Key + " x" + kv.Value);

            // Render the real game camera and locate pink pixels.
            Camera cam = Camera.main;
            sb.AppendLine("main camera: " + (cam == null ? "NULL" : cam.name));
            if (cam != null)
            {
                const int W = 960, H = 540;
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
                        if (Physics.Raycast(ray, out hit, 8000f))
                        {
                            Renderer r = hit.collider != null ? hit.collider.GetComponent<Renderer>() : null;
                            Material m = r != null ? r.sharedMaterial : null;
                            what = "hit=" + hit.collider.gameObject.name
                                + " | mat=" + (m == null ? "NULL" : m.name)
                                + " | shader=" + (m == null || m.shader == null ? "NULL" : m.shader.name)
                                + " | tex=" + (m == null || !m.HasProperty("_MainTex") || m.GetTexture("_MainTex") == null ? "NULL" : m.GetTexture("_MainTex").name);
                        }
                        else what = "no collider (visual only)";
                        int n; hits.TryGetValue(what, out n); hits[what] = n + 1;
                    }
                }
                sb.AppendLine("pink samples on main camera: " + pink);
                foreach (var kv in hits) sb.AppendLine("   " + kv.Value + "x  " + kv.Key);

                // Same again but from every other camera, in case the game uses one of them.
                foreach (Camera other in Camera.allCameras)
                {
                    if (other == cam) continue;
                    RenderTexture rt2 = RenderTexture.GetTemporary(320, 180, 24, RenderTextureFormat.ARGB32);
                    RenderTexture p2 = other.targetTexture;
                    other.targetTexture = rt2;
                    other.Render();
                    other.targetTexture = p2;
                    RenderTexture.active = rt2;
                    Texture2D t2 = new Texture2D(320, 180, TextureFormat.RGBA32, false);
                    t2.ReadPixels(new Rect(0, 0, 320, 180), 0, 0);
                    t2.Apply();
                    RenderTexture.active = null;
                    RenderTexture.ReleaseTemporary(rt2);
                    int p = 0;
                    for (int y = 0; y < 180; y += 2)
                        for (int x = 0; x < 320; x += 2)
                        {
                            Color c = t2.GetPixel(x, y);
                            if (c.r > 0.7f && c.b > 0.7f && c.g < 0.35f) p++;
                        }
                    sb.AppendLine("camera " + other.name + " pink samples " + p);
                    UnityEngine.Object.DestroyImmediate(t2);
                }
                UnityEngine.Object.DestroyImmediate(tex);
            }

            // Walls: full runtime state.
            sb.AppendLine("=== wall renderers ===");
            var seen = new HashSet<string>();
            foreach (Renderer r in UnityEngine.Object.FindObjectsOfType<Renderer>())
            {
                if (r == null) continue;
                string go = r.gameObject.name;
                string mn = r.sharedMaterial != null ? r.sharedMaterial.name : "";
                if (go.IndexOf("wall", StringComparison.OrdinalIgnoreCase) < 0
                    && mn.IndexOf("wall", StringComparison.OrdinalIgnoreCase) < 0
                    && go.IndexOf("sandgarden", StringComparison.OrdinalIgnoreCase) < 0) continue;
                Material m = r.sharedMaterial;
                string line = "go=" + go + " enabled=" + r.enabled
                    + " | mat=" + (m == null ? "NULL" : m.name)
                    + " | shader=" + (m == null || m.shader == null ? "NULL" : m.shader.name)
                    + " | mainTex=" + (m == null || !m.HasProperty("_MainTex") || m.GetTexture("_MainTex") == null ? "NULL" : m.GetTexture("_MainTex").name)
                    + " | lightmapIndex=" + r.lightmapIndex;
                if (seen.Add(line)) sb.AppendLine("   " + line);
            }

            File.WriteAllText(Out, sb.ToString());
            UnityEngine.Debug.Log("[Level Maker] play audit written: " + Out);
        }
    }
}
