#if UNITY_EDITOR
using System;
using System.Collections.Generic;

// The private facade retains the concrete loading/localization/UI services consumed by gameplay.
public partial class ServiceLocator
{
    void StartReducedForLevelMaker()
    {
        _instance = this;
        _loaded = true;
        List<Action> steps = new List<Action>();
        steps.Add(InitPrivateComponents);
        steps.Add(InitBaseLoadingManager);
        steps.Add(InitLocalizationManager);
        steps.Add(InitInGameGUIControllersSpawner);
        steps.Add(BootPrivateGameplay);
        StartCoroutine(RunPrivateSteps(steps));
    }

    void InitPrivateComponents()
    {
        InitRandomUtils();
        InitPathManager();
        InitAppEvents();
        Breadcrumbs = new SocialPoint.Crash.BreadcrumbManager();
        HttpClient = new DL_OfflineHttpClient();
        // No account storage, login, social SDK, analytics, command queue or crash uploader.
    }

    void BootPrivateGameplay()
    {
        if (!DL_LevelMakerOfflineBootstrap.TryApply())
            throw new InvalidOperationException("Private offline bootstrap failed; see the original Console error.");
    }

    System.Collections.IEnumerator RunPrivateSteps(List<Action> steps)
    {
        foreach (Action step in steps)
        {
            int span = DL_LevelMakerStartupTrace.Begin("private.bootstrap." + step.Method.Name);
            step(); // Never swallow a failed service initializer.
            DL_LevelMakerStartupTrace.End(span);
            yield return null;
        }
    }

    void OnPrivateGameWasLoaded()
    {
        int span = DL_LevelMakerStartupTrace.Begin("private.game_was_loaded");
        InitBackButton();
        FirstTimeLoadedLobby = true;
        UserState.Instance.LoadDragonReference();
        GameLoaded = true;
        DL_LevelMakerStartupTrace.Mark("service.game_loaded_flag_set");
        if (SharedDataDragon.Instance.adminController == null)
        {
            DL_LevelMakerStartupTrace.Mark("admin.scene_load_requested");
            LoadingManager.LoadLevelAdditive("GUIAdminPanel");
        }
        DL_LevelMakerStartupTrace.End(span);
    }
}
#endif
