#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

// Opt-in diagnostics only. No game setters, resource loads, scene enumeration or yields.
[InitializeOnLoad]
public sealed class DL_LevelMakerStartupTrace : MonoBehaviour
{
    const string Menu = "Tools/Dragon Land Developer/Startup tracing/";
    const int MaxEvents = 4096;
    static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    static readonly List<Record> Records = new List<Record>();
    static readonly Dictionary<int, Record> OpenSpans = new Dictionary<int, Record>();
    static readonly HashSet<string> Observed = new HashSet<string>();
    static bool active, warningIssued, playRequested, sawPlay, snapshotQueued;
    static string runId, label, folder, lastEditorState;
    static long origin, frequency, processStart;
    static int processId, nextSpan, domain;
    static string Key { get { return "DL_LevelMakerTrace:" + Application.dataPath + ":"; } }
    public static bool Active { get { return active; } }

    sealed class Record
    {
        internal long ticks;
        internal int span, frame, domain;
        internal string phase, name, kind, outcome, lane;
        internal string Row()
        {
            return ticks.ToString(Invariant) + "\t" + phase + "\t" + name + "\t" + kind + "\t" +
                outcome + "\t" + span + "\t" + frame + "\t" + domain + "\t" + lane;
        }
    }

    static DL_LevelMakerStartupTrace()
    {
        try
        {
            Resume();
            EditorApplication.playmodeStateChanged += EditorStateChanged;
            EditorApplication.update += EditorTick;
            // Reset the sequence only from the explicit menus. An Edit Mode domain
            // reload can also happen on Stop, so it must not relabel warm runs.
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    [MenuItem(Menu + "Enabled")]
    static void Toggle()
    {
        try
        {
            bool enabled = !EditorPrefs.GetBool(Key + "enabled", false);
            EditorPrefs.SetBool(Key + "enabled", enabled);
            if (enabled) EditorPrefs.SetInt(Key + "nextRun", 0);
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    [MenuItem(Menu + "Enabled", true)]
    static bool ToggleValid()
    {
        UnityEditor.Menu.SetChecked(Menu + "Enabled", EditorPrefs.GetBool(Key + "enabled", false));
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem(Menu + "Mark next run as first after compilation")]
    static void MarkFirst() { EditorPrefs.SetInt(Key + "nextRun", 0); }

    [MenuItem(Menu + "Mark next run as first after compilation", true)]
    static bool MarkFirstValid() { return !EditorApplication.isPlayingOrWillChangePlaymode; }

    [MenuItem(Menu + "Open private reports")]
    static void OpenReports()
    {
        try { string path = OutputRoot(); if (Directory.Exists(path)) EditorUtility.RevealInFinder(path); }
        catch (Exception) { DiagnosticFailure(); }
    }

    // UTC names directories only. All elapsed times use the same OS Stopwatch counter.
    public static void BeginRun(string trigger)
    {
        if (active) { Mark(trigger, "editor"); return; }
        try
        {
            if (!EditorPrefs.GetBool(Key + "enabled", false)) return;
            if (!Stopwatch.IsHighResolution || Stopwatch.Frequency <= 0) { DiagnosticFailure(); return; }
            origin = Stopwatch.GetTimestamp(); frequency = Stopwatch.Frequency;
            using (Process process = Process.GetCurrentProcess())
            { processId = process.Id; processStart = process.StartTime.ToUniversalTime().Ticks; }
            runId = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss", Invariant) + "_" + Guid.NewGuid().ToString("N");
            int index = EditorPrefs.GetInt(Key + "nextRun", 0);
            label = index == 0 ? "first_after_compilation" : "warm_" + index.ToString(Invariant);
            folder = Path.Combine(OutputRoot(), runId);
            Records.Clear(); OpenSpans.Clear(); Observed.Clear(); nextSpan = 0; domain = 0;
            playRequested = false; sawPlay = false; lastEditorState = null; snapshotQueued = false;
            warningIssued = false; active = true;
            SubscribeLogs();
            Add(trigger, "editor", "mark", "observed", 0, "editor", origin);
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    public static int Begin(string name, string phase = "runtime", string lane = "main")
    {
        if (!active) return 0;
        try
        {
            int id = ++nextSpan;
            Record item = Add(name, phase, "begin", "pending", id, lane, Stopwatch.GetTimestamp());
            if (item != null) OpenSpans.Add(id, item);
            return item == null ? 0 : id;
        }
        catch (Exception) { DiagnosticFailure(); return 0; }
    }

    public static int BeginCallback(Action callback, int flow, bool yielding)
    {
        if (!active || callback == null) return 0;
        return Begin((yielding ? "yield.after." : "callback.") + callback.Method.Name,
            "runtime", "callback_flow_" + flow.ToString(Invariant));
    }

    public static void End(int id, bool success = true)
    {
        if (!active || id == 0) return;
        try
        {
            Record start;
            if (!OpenSpans.TryGetValue(id, out start)) return;
            Add(start.name, start.phase, "end", success ? "success" : "failure", id, start.lane, Stopwatch.GetTimestamp());
            OpenSpans.Remove(id);
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    public static void EndNamed(string name)
    {
        if (!active) return;
        int id = 0;
        foreach (KeyValuePair<int, Record> pair in OpenSpans)
            if (pair.Value.name == name) { id = pair.Key; break; }
        End(id);
    }

    public static void Mark(string name, string phase = "runtime", string outcome = "observed")
    {
        if (!active) return;
        try { Add(name, phase, "mark", outcome, 0, "milestone", Stopwatch.GetTimestamp()); }
        catch (Exception) { DiagnosticFailure(); }
    }

    public static void Once(string name)
    {
        if (active && Observed.Add(name)) Mark(name);
    }

    static Record Add(string name, string phase, string kind, string outcome, int span, string lane, long ticks)
    {
        if (Records.Count >= MaxEvents) { DiagnosticFailure(); return null; }
        if (ticks < origin || (Records.Count > 0 && ticks < Records[Records.Count - 1].ticks) || Stopwatch.Frequency != frequency)
        { DiagnosticFailure(); return null; }
        Record record = new Record { ticks = ticks, phase = phase, name = name, kind = kind,
            outcome = outcome, span = span, lane = lane, domain = domain,
            frame = Application.isPlaying ? Time.frameCount : -1 };
        Records.Add(record);
        return record;
    }

    public static void RequestPlay()
    {
        if (!active) return;
        try
        {
            playRequested = true;
            EditorPrefs.SetInt(Key + "nextRun", EditorPrefs.GetInt(Key + "nextRun", 0) + 1);
            int checkpoint = Begin("trace.pre_reload_checkpoint", "editor", "diagnostic_io");
            Checkpoint(); End(checkpoint);
            // The transition checkpoint preserves this marker and the completed IO span.
            Mark("editor.request_play", "editor");
            Checkpoint();
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RuntimeEntry()
    {
        if (!active) return;
        Mark("runtime.before_scene_load_callback");
    }

    static void EditorStateChanged()
    {
        if (!active) return;
        try
        {
            string state = EditorApplication.isPlaying ? "playing" :
                (EditorApplication.isPlayingOrWillChangePlaymode ? "transition_pending" : "edit_mode");
            if (state != lastEditorState) { Mark("editor.state." + state, "editor"); lastEditorState = state; }
            if (EditorApplication.isPlaying) sawPlay = true;
            // Legacy Unity has no AssemblyReloadEvents API. Save on both transition
            // edges, including the last playing callback before an exit-domain reload.
            if (playRequested && EditorApplication.isPlayingOrWillChangePlaymode)
                Checkpoint();
            if (sawPlay && EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
                Checkpoint();
            if (sawPlay && !EditorApplication.isPlayingOrWillChangePlaymode) Finish("stopped");
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    static void EditorTick()
    {
        if (!active) return;
        if (EditorApplication.isPlaying) sawPlay = true;
        if (sawPlay && !EditorApplication.isPlayingOrWillChangePlaymode) Finish("stopped");
    }

    static void SubscribeLogs()
    {
        Application.logMessageReceived -= OnLog;
        Application.logMessageReceived += OnLog;
    }

    static void OnLog(string message, string stack, LogType type)
    {
        // Deliberately never retain message/stack: they may contain private session data.
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            Mark("console." + type.ToString().ToLowerInvariant() + "_observed", Application.isPlaying ? "runtime" : "editor", "failure");
    }

    static string OutputRoot()
    {
        string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string marker = Path.Combine(project, "Assets/Editor/DragonLandLevelMaker/ProjectIdentity.txt");
        if (!String.Equals(Path.GetFullPath(File.ReadAllText(marker).Trim()), project, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Trace project identity mismatch.");
        string root = Path.Combine(project, "LevelMakerWork/StartupTimings");
        for (DirectoryInfo dir = new DirectoryInfo(root); dir != null; dir = dir.Parent)
            if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Trace output cannot traverse a reparse point.");
        return root;
    }

    static void Checkpoint()
    {
        Directory.CreateDirectory(folder);
        StringBuilder text = new StringBuilder();
        text.AppendLine("DL_STARTUP_TRACE_V1");
        text.AppendLine(runId); text.AppendLine(label);
        text.AppendLine(origin.ToString(Invariant)); text.AppendLine(frequency.ToString(Invariant));
        text.AppendLine(processId.ToString(Invariant)); text.AppendLine(processStart.ToString(Invariant));
        text.AppendLine(domain.ToString(Invariant)); text.AppendLine(nextSpan.ToString(Invariant));
        text.AppendLine(playRequested ? "1" : "0"); text.AppendLine(sawPlay ? "1" : "0");
        foreach (Record record in Records) text.AppendLine(record.Row());
        File.WriteAllText(Path.Combine(folder, "checkpoint.tsv"), text.ToString(), Encoding.UTF8);
        EditorPrefs.SetString(Key + "pending", runId);
    }

    static void Resume()
    {
        string pending = EditorPrefs.GetString(Key + "pending", "");
        if (String.IsNullOrEmpty(pending)) return;
        foreach (char c in pending)
            if (!Char.IsLetterOrDigit(c) && c != '_') throw new IOException("Invalid diagnostic run identifier.");
        folder = Path.Combine(OutputRoot(), pending);
        string[] lines = File.ReadAllLines(Path.Combine(folder, "checkpoint.tsv"));
        if (lines.Length < 11 || lines[0] != "DL_STARTUP_TRACE_V1" || lines[1] != pending)
            throw new IOException("Invalid diagnostic checkpoint.");
        using (Process process = Process.GetCurrentProcess())
            if (int.Parse(lines[5], Invariant) != process.Id || long.Parse(lines[6], Invariant) != process.StartTime.ToUniversalTime().Ticks)
            { EditorPrefs.DeleteKey(Key + "pending"); return; }
        origin = long.Parse(lines[3], Invariant); frequency = long.Parse(lines[4], Invariant);
        if (!Stopwatch.IsHighResolution || frequency != Stopwatch.Frequency || Stopwatch.GetTimestamp() < origin)
            throw new IOException("Diagnostic clock origin is not reusable.");
        runId = pending; label = lines[2]; processId = int.Parse(lines[5], Invariant);
        processStart = long.Parse(lines[6], Invariant); domain = int.Parse(lines[7], Invariant) + 1;
        nextSpan = int.Parse(lines[8], Invariant); playRequested = lines[9] == "1"; sawPlay = lines[10] == "1";
        foreach (string line in lines)
        {
            string[] cells = line.Split('\t');
            if (cells.Length != 9) continue;
            Record record = new Record { ticks = long.Parse(cells[0], Invariant), phase = cells[1], name = cells[2],
                kind = cells[3], outcome = cells[4], span = int.Parse(cells[5], Invariant),
                frame = int.Parse(cells[6], Invariant), domain = int.Parse(cells[7], Invariant), lane = cells[8] };
            Records.Add(record);
            if (record.kind == "begin") OpenSpans[record.span] = record;
            if (record.kind == "end") OpenSpans.Remove(record.span);
            if (record.kind == "mark") Observed.Add(record.name);
        }
        active = true; SubscribeLogs(); Mark("editor.domain_reloaded", "editor");
    }

    public static void Attach(GameObject host)
    {
        if (!active) return;
        try { host.AddComponent<DL_LevelMakerStartupTrace>(); }
        catch (Exception) { DiagnosticFailure(); }
    }

    FieldInfo joystickField;
    string nativeEntry;
    long observerStart;
    bool sampledPlayable;

    void Awake()
    {
        if (!active) return;
        try
        {
            observerStart = Stopwatch.GetTimestamp();
            // Avoid JoystickControllerRef: its getter searches and mutates the controller cache.
            joystickField = typeof(IGameController).GetField("_joystickController", BindingFlags.Instance | BindingFlags.NonPublic);
            nativeEntry = Path.GetFileNameWithoutExtension(DL_LevelMakerNativeSession.ScenePath);
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    void LateUpdate()
    {
        if (!active || sampledPlayable) return;
        try
        {
            Scene gui = SceneManager.GetSceneByName("GUIMicroSeriesScene");
            if (gui.IsValid() && gui.isLoaded) Once("scene.gui_micro.loaded_observed");
            Scene native = SceneManager.GetSceneByName(nativeEntry);
            bool loaded = native.IsValid() && native.isLoaded;
            if (loaded) Once("scene.native.loaded_observed");
            GameController controller = GameController.instance;
            if (controller != null)
            {
                Once("game_controller.initialized_observed");
                ProxyPlayer proxy = controller.PlayerControllerProxyRef;
                DragonCharacterController dragon = proxy == null ? null : proxy.GetDragon();
                bool dragonReady = dragon != null && dragon.gameObject.activeInHierarchy;
                if (dragonReady) Once("dragon.spawn_observed");
                JoystickController joystick = joystickField == null ? null : joystickField.GetValue(controller) as JoystickController;
                bool joystickReady = joystick != null && joystick.gameObject.activeInHierarchy;
                if (joystickReady) Once("joystick.initialized_observed");
                GUIGameSceneController hud = controller.GUISceneController;
                bool hudReady = controller.GuiMain != null && controller.GuiMain.gameObject.activeInHierarchy;
                if (hudReady) Once("hud.initialized_observed");
                DragonInputsController input = dragon == null ? null : dragon.GetInputController();
                bool inputReady = input != null && input.enabled && !input.IgnoreInput;
                if (inputReady) Once("input.enabled_observed");
                if (controller.LevelStarted) Once("authentic.level_started_observed");
                Camera camera = Camera.main;
                bool cameraReady = camera != null && camera.enabled && camera.gameObject.activeInHierarchy;
                if (cameraReady) Once("camera.active_observed");
                if (loaded && dragonReady && joystickReady && hudReady && inputReady && cameraReady && controller.LevelStarted)
                {
                    Once("gameplay.readiness_observed");
                    Once("gameplay.first_playable_frame_observed"); sampledPlayable = true;
                    QueueSnapshot();
                }
            }
            if ((Stopwatch.GetTimestamp() - observerStart) / (double)frequency > 120.0)
                Finish("observer_timeout"); // Stops diagnostics only, never gameplay.
        }
        catch (Exception) { DiagnosticFailure(); } // Only this diagnostic observer; no game callback is invoked here.
    }

    void OnDestroy()
    {
        if (!active) return;
        try { Mark("trace.observer_destroyed"); Checkpoint(); }
        catch (Exception) { DiagnosticFailure(); }
    }

    static void QueueSnapshot()
    {
        if (snapshotQueued) return;
        snapshotQueued = true;
        EditorApplication.delayCall += SaveSnapshot;
    }

    static void SaveSnapshot()
    {
        snapshotQueued = false;
        if (!active) return;
        try
        {
            int io = Begin("trace.playable_snapshot_io", "editor", "diagnostic_io");
            WriteReport("playable_observed_snapshot"); End(io); Checkpoint();
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    public static void Finish(string outcome)
    {
        if (!active) return;
        try
        {
            Mark("trace.finished", "editor", outcome);
            WriteReport(outcome); Checkpoint();
            EditorPrefs.DeleteKey(Key + "pending");
            Application.logMessageReceived -= OnLog;
            active = false;
            Debug.Log("[Level Maker trace] " + label + " report saved: " + folder);
        }
        catch (Exception) { DiagnosticFailure(); }
    }

    static double Ms(long ticks) { return ticks * 1000.0 / frequency; }
    static string Number(double value) { return value.ToString("F3", Invariant); }

    static void WriteReport(string outcome)
    {
        Directory.CreateDirectory(folder);
        StringBuilder events = new StringBuilder("run_id\trun_label\tfrequency_hz\tticks\tphase\tevent\tkind\toutcome\tspan_id\tframe\tdomain\tlane\telapsed_ms\n");
        StringBuilder spans = new StringBuilder("span_id\tphase\tevent\tlane\tstart_ms\tend_ms\tduration_ms\toutcome\n");
        List<KeyValuePair<double, string>> ranking = new List<KeyValuePair<double, string>>();
        Dictionary<int, Record> starts = new Dictionary<int, Record>();
        double dialog = 0; Record ready = null, request = null, runtime = null;
        foreach (Record record in Records)
            if (record.name == "gameplay.first_playable_frame_observed") ready = record;
        foreach (Record record in Records)
        {
            events.AppendLine(runId + "\t" + label + "\t" + frequency + "\t" + record.Row() + "\t" + Number(Ms(record.ticks - origin)));
            if (record.name == "gameplay.first_playable_frame_observed") ready = record;
            if (record.name == "editor.request_play") request = record;
            if (record.name == "runtime.before_scene_load_callback") runtime = record;
            if (record.kind == "begin") starts[record.span] = record;
            Record begin;
            if (record.kind != "end" || !starts.TryGetValue(record.span, out begin)) continue;
            double duration = Ms(record.ticks - begin.ticks);
            spans.AppendLine(record.span + "\t" + record.phase + "\t" + record.name + "\t" + record.lane + "\t" +
                Number(Ms(begin.ticks - origin)) + "\t" + Number(Ms(record.ticks - origin)) + "\t" + Number(duration) + "\t" + record.outcome);
            if (ready == null || begin.ticks <= ready.ticks)
                ranking.Add(new KeyValuePair<double, string>(duration, record.name + " [" + record.lane + "; " + record.outcome + "]"));
            if (record.name == "editor.save_dialog") dialog += duration;
            starts.Remove(record.span);
        }
        ranking.Sort(delegate(KeyValuePair<double, string> a, KeyValuePair<double, string> b) { return b.Key.CompareTo(a.Key); });
        StringBuilder summary = new StringBuilder("# Level Maker startup timing\n\n");
        summary.AppendLine("Run: " + runId + "\nLabel: " + label + "\nDiagnostic outcome: " + outcome);
        summary.AppendLine("\nClock: Stopwatch.GetTimestamp; frequency " + frequency + " Hz; origin " + origin + ". Same process/start identity checked across domain reload. UTC is used only in run names.");
        summary.AppendLine("\nSave-dialog interaction: " + Number(dialog) + " ms.");
        if (ready != null)
        {
            summary.AppendLine("Click/entry to first observed playable frame: " + Number(Ms(ready.ticks - origin)) + " ms.");
            summary.AppendLine("Excluding save-dialog interaction: " + Number(Ms(ready.ticks - origin) - dialog) + " ms (diagnostic overhead is still included).");
        }
        else summary.AppendLine("Playable frame was not observed. No successful-startup duration is inferred.");
        if (request != null && runtime != null)
            summary.AppendLine("Play request to BeforeSceneLoad callback: " + Number(Ms(runtime.ticks - request.ticks)) + " ms. Mixed Editor/domain/engine initialization, not a pure domain-reload measurement.");
        summary.AppendLine("\n## Completed startup spans by elapsed duration\n\nOnly spans begun by the first observed playable frame are ranked; later spans remain in spans.tsv. Inclusive spans overlap/nest: DO NOT SUM this list. Callback execution and yield intervals have separate names and flow IDs. Unload/resource operations can overlap gameplay initialization. Largest elapsed span is not necessarily the critical path.\n");
        foreach (KeyValuePair<double, string> span in ranking) summary.AppendLine("- " + Number(span.Key) + " ms: " + span.Value);
        summary.AppendLine("\n## First-observed milestones\n");
        foreach (Record record in Records)
            if (record.kind == "mark") summary.AppendLine("- " + Number(Ms(record.ticks - origin)) + " ms: " + record.name + " [" + record.phase + "; " + record.outcome + "; frame " + record.frame + "]");
        if (starts.Count > 0)
        {
            summary.AppendLine("\n## Incomplete spans\n\nNo completion or success is inferred for these spans. A snapshot can precede their normal completion.\n");
            foreach (Record record in starts.Values) summary.AppendLine("- " + record.name + " [span " + record.span + ", " + record.lane + "]");
        }
        summary.AppendLine("\n## Limits\n\nController initialization, dragon, joystick, HUD, input and LevelStarted are sampled in LateUpdate, not instrumented inside gameplay code. They are observations with frame-granularity uncertainty. First playable frame means the first LateUpdate sample meeting all readiness predicates, not proof of rendering or user control. The first dragon-reference load is included in ResetUserState; the later LoadDragonReference callback is separately timed. GameLoaded alone is not readiness. No private values, log text or exception stacks are recorded. Check Console and perform the visual/gameplay test. Final files are updated on Stop; a playable snapshot may still have pending coroutines. Diagnostic IO and observer work add overhead, including transition checkpoints inside the Play-request interval.");
        File.WriteAllText(Path.Combine(folder, "events.tsv"), events.ToString(), Encoding.UTF8);
        File.WriteAllText(Path.Combine(folder, "spans.tsv"), spans.ToString(), Encoding.UTF8);
        File.WriteAllText(Path.Combine(folder, "summary.md"), summary.ToString(), Encoding.UTF8);
    }

    static void DiagnosticFailure()
    {
        active = false;
        try
        {
            EditorPrefs.DeleteKey(Key + "pending");
            Application.logMessageReceived -= OnLog;
            if (!warningIssued)
            {
                warningIssued = true;
                Debug.LogWarning("[Level Maker trace] Diagnostics disabled: clock, checkpoint, observer or report IO failed. Gameplay was not stopped; any existing checkpoint remains private evidence.");
            }
        }
        catch (Exception) { } // Diagnostic failure reporting only; never wraps application execution.
    }
}
#endif
