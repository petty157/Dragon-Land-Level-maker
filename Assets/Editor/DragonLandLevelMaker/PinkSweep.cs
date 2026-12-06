using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    // Batch-mode diagnostic: renders the level from synthetic cameras covering its
    // bounds and reports every renderer whose projected centre pixel comes out
    // magenta (Unity's "broken material" colour). Run with:
    //   Unity.exe -batchmode -quit -projectPath <p> -executeMethod
    //     DragonLand.LevelMaker.PinkSweep.RunFromBatch -logFile <log>
    public static class PinkSweep
    {
        static string Out
        {
            get { return Path.Combine(Path.Combine(Directory.GetParent(UnityEngine.Application.dataPath).FullName, "LevelMakerWork"), "pink-sweep.txt"); }
        }

        public static void RunFromBatch()
        {
            var sb = new StringBuilder();
            try
            {
                string scene = OpenCursedPlatformsOnce.SandgardenScenePath;
                EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
                sb.AppendLine("scene " + scene);

                var renderers = new List<Renderer>();
                Bounds b = new Bounds(Vector3.zero, Vector3.zero);
                bool first = true;
                foreach (Renderer r in UnityEngine.Object.FindObjectsOfType<Renderer>())
                {
                    if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                    if (r.GetComponent<MeshFilter>() == null && r.GetComponent<ParticleSystem>() == null) continue;
                    renderers.Add(r);
                    if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds);
                }
                sb.AppendLine("active renderers " + renderers.Count + "  bounds " + b.center + " size " + b.size);

                GameObject camGo = new GameObject("PinkSweepCam");
                camGo.hideFlags = HideFlags.DontSave;
                Camera cam = camGo.AddComponent<Camera>();
                cam.enabled = false;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.05f, 0.15f, 0.05f);
                cam.cullingMask = ~0;
                cam.nearClipPlane = 0.05f;
                cam.farClipPlane = 5000f;
                cam.orthographic = true;

                // Per-object isolation: frame each renderer on its own and sample the
                // centre pixel. A material that cannot render is magenta no matter
                // where the camera is, so this finds broken ones individually.
                var pinkObjects = new Dictionary<string, int>();
                const int S = 48;
                RenderTexture rt = RenderTexture.GetTemporary(S, S, 24, RenderTextureFormat.ARGB32);
                Texture2D tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
                int checkedCount = 0;
                foreach (Renderer r in renderers)
                {
                    Bounds rb = r.bounds;
                    if (rb.size.magnitude < 0.01f) continue;
                    Vector3 fwd = new Vector3(0, 0, -1);
                    cam.transform.position = rb.center - fwd * (rb.extents.magnitude * 3f + 5f);
                    cam.transform.rotation = Quaternion.LookRotation(fwd, Vector3.up);
                    cam.orthographicSize = Mathf.Max(rb.extents.x, rb.extents.y, rb.extents.z) * 1.6f;
                    cam.targetTexture = rt;
                    cam.Render();
                    cam.targetTexture = null;
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, S, S), 0, 0);
                    tex.Apply();
                    RenderTexture.active = null;
                    checkedCount++;

                    int pink = 0;
                    for (int y = S / 4; y < 3 * S / 4; y++)
                        for (int x = S / 4; x < 3 * S / 4; x++)
                        {
                            Color c = tex.GetPixel(x, y);
                            if (c.r > 0.7f && c.b > 0.7f && c.g < 0.35f) pink++;
                        }
                    if (pink < 4) continue;
                    Material m = r.sharedMaterial;
                    string key = r.gameObject.name + " | mat=" + (m == null ? "NULL" : m.name)
                        + " | shader=" + (m == null || m.shader == null ? "NULL" : m.shader.name)
                        + " | tex=" + (m == null || !m.HasProperty("_MainTex") || m.GetTexture("_MainTex") == null ? "NULL" : m.GetTexture("_MainTex").name);
                    int n; pinkObjects.TryGetValue(key, out n); pinkObjects[key] = n + 1;
                }
                UnityEngine.Object.DestroyImmediate(tex);
                RenderTexture.ReleaseTemporary(rt);
                UnityEngine.Object.DestroyImmediate(camGo);
                sb.AppendLine("renderers isolated: " + checkedCount);

                // Materials pointing at Unity's error shader are the real "pink":
                // Unity substitutes Hidden/InternalErrorShader when a shader asset
                // fails to load, and that shader draws magenta.
                var errorShader = new Dictionary<string, int>();
                foreach (Renderer r in UnityEngine.Object.FindObjectsOfType<Renderer>())
                {
                    if (r == null || !r.gameObject.scene.IsValid()) continue;
                    foreach (Material m in r.sharedMaterials)
                    {
                        if (m == null || m.shader == null) continue;
                        string sn = m.shader.name;
                        if (sn != "Hidden/InternalErrorShader" && !string.IsNullOrEmpty(sn)) continue;
                        string key = r.gameObject.name + " | mat=" + m.name + " | shader='" + sn + "'";
                        int n; errorShader.TryGetValue(key, out n); errorShader[key] = n + 1;
                    }
                }
                sb.AppendLine("materials on error/empty shader (" + errorShader.Count + "):");
                foreach (var kv in errorShader) sb.AppendLine("   " + kv.Value + "x  " + kv.Key);

                sb.AppendLine("objects whose centre pixel is pink (" + pinkObjects.Count + "):");
                foreach (var kv in pinkObjects) sb.AppendLine("   " + kv.Value + "x  " + kv.Key);
            }
            catch (Exception ex)
            {
                sb.AppendLine("FAILED " + ex);
            }
            File.WriteAllText(Out, sb.ToString());
            UnityEngine.Debug.Log("[Level Maker] Pink sweep written: " + Out);
        }
    }
}
