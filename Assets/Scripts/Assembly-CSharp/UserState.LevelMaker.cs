#if UNITY_EDITOR
using System.Collections.Generic;
public partial class UserState
{
    private UserState(bool localGameplay)
    {
        // The same initial values and genuine constructors as UserState().
        // Fresh local state has no account nodes to migrate.
        _versionNumber = 3.2f;
        _lifeLostTime = TimeEx.GetTimeStampD();
        _energyLostTime = TimeEx.GetTimeStampD();
        _itemsOwned = new List<ItemUserState>();
        _gameModes = new Dictionary<string, GameModeUserState>();
        _episodes = new Dictionary<string, CampaignPhaseUserState>();
        _microSeriesWayPoints = new Dictionary<int, bool>();
        PatchCampaign(ref _episodes, GameData.Instance.Episodes, GameData.Instance.LevelsEpisodes);
        _tutorialCompleted = new List<int>();
        InitTutorials(ref _tutorials);
        InitDragons(ref _dragons);
        InitDragonsSkins(ref _dragonskins);
        InitDragonsUnlocked(ref _dragonsUnlocked);
        // All genuine dragons are available to test in a private authoring session.
        foreach (DragonData dragon in GameData.Instance.LocalGameplayDragons)
        {
            // Unimplemented database placeholders have no native player or GUI prefab.
            if (string.IsNullOrEmpty(dragon.PrefabName) || dragon.PrefabName == "-" ||
                string.IsNullOrEmpty(dragon.PrefabGUIName) || dragon.PrefabGUIName == "-") continue;
            if (!_dragons.ContainsKey(dragon.Id)) InitDragon(_dragons, dragon.Id);
            if (!_dragonskins.ContainsKey(dragon.Id)) InitDragonSkin(_dragonskins, dragon.Id, 0);
            DragonUserState ownedDragon = _dragons[dragon.Id];
            ownedDragon.AddExperienceForLevel(ownedDragon, dragon.MaxLevel);
            UpdateDragonEvolution(ownedDragon);
            if (ownedDragon.Level != dragon.MaxLevel)
                throw new System.InvalidOperationException("Original experience table did not reach maximum level for dragon " + dragon.Id);
        }
        InitBosses(ref _cinematicByEpisode);
    }
    // A fresh private session uses genuine initial dragon/skin/stat constructors.
    // It does not migrate an account, create fake friends or delete PlayerPrefs.
    public static void ResetLocalGameplayState()
    {
        _instance = new UserState(true);
        _instance._microSerieAccumulativeReward=GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool;
        SyncEnabled=false;
        _instance.UpdatePlayerDragonAssetRefLock();
    }
    private void CompleteLocalGameplayState()
    {
        if(IsMaxScore) _microSeriesMaxCoins=_microSeriesMaxCoinsPerSession;
        _microSeriesPlayed=true;
        // Authentic results still read the original in-memory score/state.
        // Private play does not send leaderboard, achievement or account updates.
    }
    public void PrepareLocalCampaignLevel(LevelData level)
    {
        if(!DL_LevelMakerNativeSession.CampaignActive || level==null)
            throw new System.InvalidOperationException("Campaign context requires an active native campaign test.");
        GameData.Instance.SetGameModeAndCampaign(GAMEMODE.EPISODE, level.CampaignId);
        CampaignPhaseUserState campaign=GetCurrentCampaign();
        if(campaign==null) throw new System.InvalidOperationException("Genuine campaign state is missing: "+level.CampaignId);
        campaign.ForceCurrentLevel(level.Id);
        _currentLevelId=level.Id;
        // Use the genuine required dragon and original initial constructors. No account is persisted.
        int dragon=DL_LevelMakerNativeSession.FreeLevelActive ? UnityEditor.EditorPrefs.GetInt(DL_LevelMakerNativeSession.Key+"freeDragon",0) : level.DragonRequirements.IdDragon;
        if(dragon>=0 && GameData.Instance.GetDragonById(dragon)!=null)
        {
            if(!_dragons.ContainsKey(dragon)) InitDragon(_dragons,dragon);
            if(!_dragonskins.ContainsKey(dragon)) InitDragonSkin(_dragonskins,dragon,0);
            ChangeDragon(dragon,false);
        }
    }
}
#endif
