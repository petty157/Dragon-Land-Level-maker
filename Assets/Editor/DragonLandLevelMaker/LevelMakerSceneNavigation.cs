using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    [InitializeOnLoad] internal static class LevelMakerSceneNavigation
    {
        static SceneView flying;
        static int control;
        static bool fast;
        static bool ownsTools;
        static Tool previousTool;
        static PivotMode previousPivot;
        static double last;
        static readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
        static string Key { get { return "DL_LevelMakerNavigation:" + Application.dataPath + ":"; } }
        static bool Azerty { get { return EditorPrefs.GetBool(Key + "azerty", true); } }
        static float Speed { get { return EditorPrefs.GetFloat(Key + "speed-v2", 3f); } }

        static LevelMakerSceneNavigation()
        {
            SceneView.onSceneGUIDelegate += OnSceneGUI;
            EditorApplication.update += Update;
        }
        [MenuItem("Level Maker/Navigation/ZQSD (AZERTY)")]
        static void SetAzerty() { Stop(); EditorPrefs.SetBool(Key + "azerty", true); }
        [MenuItem("Level Maker/Navigation/ZQSD (AZERTY)", true)]
        static bool CheckAzerty() { Menu.SetChecked("Level Maker/Navigation/ZQSD (AZERTY)", Azerty); return true; }
        [MenuItem("Level Maker/Navigation/WASD (QWERTY)")]
        static void SetQwerty() { Stop(); EditorPrefs.SetBool(Key + "azerty", false); }
        [MenuItem("Level Maker/Navigation/WASD (QWERTY)", true)]
        static bool CheckQwerty() { Menu.SetChecked("Level Maker/Navigation/WASD (QWERTY)", !Azerty); return true; }
        [MenuItem("Level Maker/Navigation/Speed/Slow")]
        static void Slow(){Stop();EditorPrefs.SetFloat(Key+"speed-v2",3f);}
        [MenuItem("Level Maker/Navigation/Speed/Medium")]
        static void Medium(){Stop();EditorPrefs.SetFloat(Key+"speed-v2",6f);}
        [MenuItem("Level Maker/Navigation/Speed/Fast")]
        static void Fast(){Stop();EditorPrefs.SetFloat(Key+"speed-v2",12f);}
        [MenuItem("Level Maker/Navigation/Controls")]
        static void Help()
        {
            EditorUtility.DisplayDialog("Scene navigation", "Hold the right mouse button in the perspective Scene view.\n\n" +
                (Azerty ? "ZQSD: move. A/E: down/up." : "WASD: move. Q/E: down/up.") +
                "\nMouse: look. Shift: faster. Wheel: adjust speed.\nRelease the right mouse button to stop.\nF still frames the selected object.", "OK");
        }
        [MenuItem("Level Maker/Navigation/3D perspective")]
        internal static void ResetPerspective()
        {
            Stop();SceneView view=SceneView.lastActiveSceneView;if(view==null)return;
            view.in2DMode=false;view.orthographic=false;view.rotation=Quaternion.Euler(35,45,0);view.size=30;
            GameObject ground=GameObject.Find("Ground");if(ground!=null && ground.GetComponent<Renderer>()!=null)view.pivot=ground.GetComponent<Renderer>().bounds.center;
            view.Repaint();
        }
        static void Stop()
        {
            if (ownsTools) { Tools.current = previousTool; Tools.pivotMode = previousPivot; ownsTools = false; }
            flying = null; held.Clear(); fast = false;
        }
        static bool MovementKey(KeyCode key)
        {
            return key == KeyCode.S || key == KeyCode.D || key == KeyCode.E ||
                key == (Azerty ? KeyCode.Z : KeyCode.W) || key == (Azerty ? KeyCode.Q : KeyCode.A) ||
                key == (Azerty ? KeyCode.A : KeyCode.Q);
        }
        static void OnSceneGUI(SceneView view)
        {
            if (System.IO.Path.GetFileName(Paths.Project) != "DragonLandLevelMaker") return;
            Event e = Event.current;
            int id = GUIUtility.GetControlID("DLSceneFly".GetHashCode(), FocusType.Passive);
            if (flying == null && control != 0)
            {
                if (GUIUtility.hotControl == control) GUIUtility.hotControl = 0;
                control = 0;
            }
            if(!EditorApplication.isCompiling && e.rawType==EventType.MouseDown && e.button==1 && !e.alt && !e.control && (view.in2DMode || view.orthographic))
            {
                view.in2DMode=false;view.orthographic=false;
                if(Mathf.Abs(Vector3.Dot(view.rotation*Vector3.forward,Vector3.up))>.95f)view.rotation=Quaternion.Euler(35,45,0);
                view.Repaint();
            }
            if ((!EditorApplication.isPlaying && EditorApplication.isPlayingOrWillChangePlaymode) || view.in2DMode || view.orthographic)
            { Stop(); return; }
            if (e.type == EventType.MouseDown && e.button == 1 && !e.alt && !e.control &&
                (GUIUtility.hotControl == 0 || (flying == view && GUIUtility.hotControl == control)))
            {
                // A fresh press never inherits motion from a lost release event.
                Stop();
                flying = view; control = id; GUIUtility.hotControl = id; view.Focus();
                previousTool = Tools.current; previousPivot = Tools.pivotMode; ownsTools = true;
                last = EditorApplication.timeSinceStartup; fast = e.shift; e.Use();
            }
            if (flying != view) return;
            fast = e.shift;
            // Another scene tool may already have consumed the release. rawType
            // still identifies it, so our held-key state must be cleared anyway.
            if ((e.rawType == EventType.MouseUp && e.button == 1) || e.rawType == EventType.MouseLeaveWindow ||
                (e.rawType == EventType.KeyDown && e.keyCode == KeyCode.Escape))
            {
                if (GUIUtility.hotControl == control) GUIUtility.hotControl = 0;
                control = 0; Stop(); if (e.type != EventType.Used) e.Use(); return;
            }
            if ((e.type == EventType.KeyDown || e.rawType == EventType.KeyUp) && MovementKey(e.keyCode))
            {
                if (e.type == EventType.KeyDown) held.Add(e.keyCode); else held.Remove(e.keyCode);
                if (e.type != EventType.Used) e.Use();
            }
            if (e.type == EventType.MouseDrag && e.button == 1)
            {
                Vector3 eye = view.camera.transform.position;
                float distance = Vector3.Distance(view.pivot, eye);
                Vector3 angles = view.rotation.eulerAngles;
                float pitch = angles.x > 180f ? angles.x - 360f : angles.x;
                Quaternion rotation = Quaternion.Euler(Mathf.Clamp(pitch + e.delta.y * .2f, -89f, 89f), angles.y + e.delta.x * .2f, 0f);
                view.rotation = rotation;
                view.pivot = eye + rotation * Vector3.forward * distance;
                view.Repaint(); e.Use();
            }
            if (e.type == EventType.ScrollWheel)
            {
                EditorPrefs.SetFloat(Key + "speed-v2", Mathf.Clamp(Speed * Mathf.Pow(1.15f, -e.delta.y), .1f, 500f));
                e.Use();
            }
        }
        static float Axis(KeyCode positive, KeyCode negative)
        { return (held.Contains(positive) ? 1f : 0f) - (held.Contains(negative) ? 1f : 0f); }
        static void Update()
        {
            if (flying == null) return;
            if (EditorWindow.focusedWindow != flying || (!EditorApplication.isPlaying && EditorApplication.isPlayingOrWillChangePlaymode))
            { Stop(); return; }
            double now = EditorApplication.timeSinceStartup;
            // Unity also assigns menu shortcuts to these letters. Flying must not
            // leave the user's editing tool or pivot mode changed.
            Tools.current = previousTool; Tools.pivotMode = previousPivot;
            float dt = Mathf.Clamp((float)(now - last), 0f, .05f); last = now;
            Vector3 direction = flying.rotation * new Vector3(Axis(KeyCode.D, Azerty ? KeyCode.Q : KeyCode.A), 0f,
                Axis(Azerty ? KeyCode.Z : KeyCode.W, KeyCode.S)) + Vector3.up * Axis(KeyCode.E, Azerty ? KeyCode.A : KeyCode.Q);
            if (direction.sqrMagnitude < .001f) return;
            flying.pivot += direction.normalized * Speed * (fast ? 2f : 1f) * dt;
            flying.Repaint();
        }
    }
}
