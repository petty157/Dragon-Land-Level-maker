#if UNITY_EDITOR
using System;
using SocialPoint.Attributes;
using SocialPoint.Login;
using SocialPoint.Utils;
using UnityEngine;

// Level Maker Play must NOT require the external 5192 server.
// Private Play reads the verified local profile and fresh in-memory state, then fires GameWasLoaded.
public static class DL_LevelMakerOfflineBootstrap
{
    static bool s_Applied;

    public static bool ShouldUse
    {
        get { return DL_LevelMakerNativeSession.Active; }
    }

    public static void ResetForNewPlaySession()
    {
        s_Applied = false;
    }

    public static bool TryApply()
    {
        if (!ShouldUse || s_Applied) return s_Applied;
        int traceBoot = DL_LevelMakerStartupTrace.Begin("offline.bootstrap");
        try
        {
            int traceParse = DL_LevelMakerStartupTrace.Begin("gamedata.resource_read_and_json_parse");
            AttrDic gameData = DL_LocalGameplayData.Active ? DL_LocalGameplayData.Read() : ParserGameData.GetGameDataFromFile();
            DL_LevelMakerStartupTrace.End(traceParse, gameData != null);
            if (gameData == null)
            {
                Debug.LogError("[Level Maker] Offline boot failed: Resources/gamedata.txt missing or unreadable.");
                DL_LevelMakerStartupTrace.End(traceBoot, false);
                return false;
            }

            int traceData = DL_LevelMakerStartupTrace.Begin("gamedata.load_and_construct_managers");
            if (DL_LocalGameplayData.Active) GameData.LoadLocalGameplay(gameData); else GameData.Load(gameData, true, BuildMinimalLoginData());
            DL_LevelMakerStartupTrace.End(traceData);
            int traceUser = DL_LevelMakerStartupTrace.Begin("user_state.reset_including_dragon_reference");
            if (DL_LocalGameplayData.Active) UserState.ResetLocalGameplayState(); else UserState.ResetUserState();
            DL_LevelMakerStartupTrace.End(traceUser);

            // Mark a local session so StartScene/GUIStart does not wait for network login / InitScreen.
            if (ServiceLocator.IsValid && ServiceLocator.Instance.HttpManager != null)
                ServiceLocator.Instance.HttpManager.LevelMakerMarkLocalSession();

            if (ServiceLocator.IsValid && ServiceLocator.Instance.AppEvents != null)
            {
                DL_LevelMakerStartupTrace.Mark("game_was_loaded.event_scheduled");
                ServiceLocator.Instance.OnDispatchGameWasLoaded(delegate
                {
                    int traceEvent = DL_LevelMakerStartupTrace.Begin("game_was_loaded.event_dispatch");
                    try { ServiceLocator.Instance.AppEvents.TriggerGameWasLoaded(); DL_LevelMakerStartupTrace.End(traceEvent); }
                    catch { DL_LevelMakerStartupTrace.End(traceEvent, false); throw; }
                });
            }

            s_Applied = true;
            DL_LevelMakerStartupTrace.End(traceBoot);
            DL_LevelMakerStartupTrace.Mark("offline.bootstrap_complete", "runtime", "success");
            Debug.Log(DL_LocalGameplayData.Active ? "[Level Maker] Verified local gameplay profile loaded; full GameData, Gacha, shop and offer initialization omitted." : "[Level Maker] Original offline fallback loaded.");
            return true;
        }
        catch (Exception ex)
        {
            DL_LevelMakerStartupTrace.End(traceBoot, false);
            Debug.LogError("[Level Maker] Offline boot failed: " + ex);
            return false;
        }
    }

    static LoginGenericData BuildMinimalLoginData()
    {
        AttrDic d = new AttrDic();
        d.Set("ts", new AttrLong(TimeUtils.GetTimestamp(DateTime.UtcNow)));
        d.Set("assets_url", new AttrString("file://local"));
        d.Set("store", new AttrString(""));
        return new LoginGenericData(d);
    }
}
#endif
