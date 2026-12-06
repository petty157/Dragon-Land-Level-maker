#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor-only transport adapter. The offline bootstrap provides local user state;
// the client continues to own
// dragon construction, cameras, challenge HUD, gameplay and admin initialization.
public class DL_LevelMakerNativeSession : MonoBehaviour
{
    public static string Key { get { return "DL_LevelMakerNative:" + Application.dataPath + ":"; } }
    public static string ScenePath { get { return EditorPrefs.GetString(Key + "scene", ""); } }
    public static bool Active { get { return !string.IsNullOrEmpty(ScenePath); } }
    public static bool FreeLevelActive { get { return Active && EditorPrefs.GetBool(Key+"freeLevel",false); } }
    public static bool CampaignActive { get { return Active && EditorPrefs.GetString(Key + "gameMode", "micro") == "campaign"; } }
    public static string ContextSceneName { get { return EditorPrefs.GetString(Key + "contextScene", Path.GetFileNameWithoutExtension(ScenePath)); } }
    static int selectedContextLevelId = -1;
    public static int ContextLevelId
    {
        get
        {
            if (!Active || selectedContextLevelId < 0)
                throw new System.InvalidOperationException("Native Play has no prepared genuine level context.");
            return selectedContextLevelId;
        }
    }

    public static void ReturnToEditing()
    {
        if (!Active) throw new System.InvalidOperationException("No native Play session to restore.");
        // Existing ClientNativePlay.Changed restores the user scene and Build Settings.
        EditorApplication.isPlaying = false;
    }

    public static void PrepareStartupScene(Scene scene)
    {
        if (!Active || !scene.IsValid() || !scene.isLoaded ||
            scene.path != "Assets/Scenes/Default/StartScene.unity") return;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.GetComponent<UIRoot>() != null)
            {
                // Keep UIParentController and the existing UI framework alive for the
                // service bootstrap. Hide artwork only after runtime loading is confirmed.
                Transform cover = root.transform.Find("SceneParent/Container");
                Transform loading = root.transform.Find("LoadingObj");
                if (cover != null) cover.gameObject.SetActive(false);
                if (loading != null) loading.gameObject.SetActive(false);
            }
            // This recovered StartScene also contains serialized NGUI draw-call roots.
            // They are presentation leftovers, separate from ServiceLocator/MasterAudio.
            if (root.GetComponent<UIDrawCall>() != null) root.SetActive(false);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (!Active) return;
        DL_LevelMakerStartupTrace.Mark("native_session.install_entry");
        GameObject host = new GameObject("Level Maker native scene session (Editor only)");
        DontDestroyOnLoad(host);
        host.AddComponent<DL_LevelMakerNativeSession>();
        DL_LevelMakerStartupTrace.Attach(host);
        DL_LevelMakerStartupTrace.Mark("native_session.install_complete");
    }

    bool startupPresentationPrepared;
    void Update()
    {
        if (startupPresentationPrepared || !Active) return;
        // Unity 5.3 can still report isLoaded == false in Install's runtime-init
        // callback. Presentation must not gate creation or startup of this session.
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded) return;
        if (scene.path == "Assets/Scenes/Default/StartScene.unity")
            DL_LevelMakerStartupTrace.Once("scene.start.loaded_and_valid_observed");
        PrepareStartupScene(scene);
        startupPresentationPrepared = true;
    }

    string startupError;
    void OnGUI()
    {
        // No full-screen overlay during successful startup or gameplay.
        if (startupError == null) return;
        if (SceneManager.GetActiveScene().name != "StartScene") return;
        int previousDepth = GUI.depth;
        GUI.depth = -10000;
        GUILayout.BeginArea(new Rect(Screen.width / 2 - 230, Screen.height / 2 - 60, 460, 160), GUI.skin.box);
        GUILayout.Label(startupError);
        if (GUILayout.Button("Back to editing")) EditorApplication.isPlaying = false;
        GUILayout.EndArea();
        GUI.depth = previousDepth;
    }

    IEnumerator Start()
    {
        int traceSession = DL_LevelMakerStartupTrace.Begin("native_session.wait_for_bootstrap");
        float deadline = Time.realtimeSinceStartup + 60f;
        while (!ServiceLocator.IsValid || !ServiceLocator.Instance.GameLoaded || !UserState.IsValid)
        {
            if (Time.realtimeSinceStartup > deadline)
            {
                startupError = "Could not initialize offline game data. Check Console for Level Maker offline boot errors (Resources/gamedata.txt).";
                Debug.LogError("[Level Maker] Level startup timed out — offline bootstrap did not finish (no server required).");
                DL_LevelMakerStartupTrace.End(traceSession, false);
                DL_LevelMakerStartupTrace.Finish("native_session_timeout");
                yield break;
            }
            yield return null;
        }
        DL_LevelMakerStartupTrace.End(traceSession);
        int traceSettle = DL_LevelMakerStartupTrace.Begin("native_session.two_frame_settle", "runtime", "native_session");
        // Brief settle for admin additive load / dragon refs — no InitScreen / QuickPlay.
        yield return null;
        yield return null;
        DL_LevelMakerStartupTrace.End(traceSettle);
        if (CampaignActive)
        {
            selectedContextLevelId = DL_LevelMakerCampaignSession.PrepareContext().Id;
            hostCampaign = gameObject.AddComponent<DL_LevelMakerCampaignSession>();
            yield return StartCoroutine(hostCampaign.LoadSelectedLevel());
            yield break;
        }
        int traceContext = DL_LevelMakerStartupTrace.Begin("micro_challenge.context_preparation");
        string requested = Path.GetFileNameWithoutExtension(ScenePath);
        LevelData context = null;
        foreach (LevelData level in GameData.Instance.LevelsMicro.GetAllLevels())
            if (level.SceneName == requested) { context = level; break; }
        if (context == null)
            foreach (LevelData level in GameData.Instance.LevelsMicro.GetAllLevels())
                if (level.SceneName == "chg_adv_toboggan") { context = level; break; }
        if (context == null)
        {
            DL_LevelMakerStartupTrace.End(traceContext, false);
            DL_LevelMakerStartupTrace.Finish("missing_challenge_context");
            startupError = "Game data does not contain the Toboggan challenge needed to test this level.";
            Debug.LogError("[Level Maker] Dev GameData has no registered native level or chg_adv_toboggan template context. Add the genuine micro-challenge record before testing.");
            yield break;
        }
        // GetLevelById uses GameMode. Select the micro table BEFORE constructing its queue.
        GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
        if (GameData.Instance.GetLevelById(context.Id) == null)
        {
            DL_LevelMakerStartupTrace.End(traceContext, false);
            DL_LevelMakerStartupTrace.Finish("missing_micro_level");
            startupError = "The selected challenge is missing from the micro level table.";
            Debug.LogError("[Level Maker] " + startupError);
            yield break;
        }
        int previousLevel = MicroSeriesUserState.AdminForceMicroLevel;
        selectedContextLevelId = context.Id;
        bool previousAutomatic = MicroSeriesUserState.AdminAutomaticDebug;
        try
        {
            MicroSeriesUserState.AdminAutomaticDebug = false;
            MicroSeriesUserState.AdminForceMicroLevel = context.Id;
            UserState.Instance.ConsumeMicroSerie();
            // Populates dragon/skin queues before original GameController.Awake.
            UserState.Instance.GetCurrentMicroSerie().GetCurrentLevelData();
        }
        catch (System.Exception ex)
        {
            startupError = "Could not prepare the level: " + ex.Message + " See Console for details.";
            Debug.LogException(ex);
        }
        finally
        {
            MicroSeriesUserState.AdminForceMicroLevel = previousLevel;
            MicroSeriesUserState.AdminAutomaticDebug = previousAutomatic;
        }
        DL_LevelMakerStartupTrace.End(traceContext, startupError == null);
        if (startupError != null) { DL_LevelMakerStartupTrace.Finish("context_preparation_failed"); yield break; }
        GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
        Debug.Log("[Level Maker] Direct Play — loading authentic GUIMicroSeriesScene + native level " + ScenePath);
        DL_LevelMakerStartupTrace.Begin("scene.gui_micro.request_to_awake", "runtime", "scene_load");
        ServiceLocator.Instance.LoadingManager.LoadLevel("GUIMicroSeriesScene");
    }
    DL_LevelMakerCampaignSession hostCampaign;
}
#endif
