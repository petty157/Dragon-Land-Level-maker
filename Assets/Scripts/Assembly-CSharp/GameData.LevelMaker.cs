#if UNITY_EDITOR
using SocialPoint.Attributes;
public partial class GameData
{
    private GameData(AttrDic node, int localGameplayProfile)
    {
        _loadedFromPackage = true;
        _resourcesData = ParserGameData.ParseResourcesContainer(node["game_resources"].AsList);
        _episodes = ParserGameData.ParseCampaigns(node["episodes"].AsDic);
        _levelsEpisodes = new ContainerLevelData(ParserGameData.ParseLevelContainer(node["episodes_levels"].AsDic));
        _levelsMicro = ParserGameData.ParseLevelsMicro(node["micro_levels"].AsDic);
        _rewardsMicroAccumulative = ParserGameData.ParseRewardsMicro(node["rewards_microseries"].AsDic.Get("rewards_microseries").AsList, "rewards_accumulative");
        _rewardsMicroNonAccumulative = ParserGameData.ParseRewardsMicro(node["rewards_microseries"].AsDic.Get("rewards_microseries").AsList, "rewards_non_accumulative");
        _rewardsGoldMicro = ParserGameData.ParseRewardsGoldMicro(node["rewards_microseries"].AsDic.Get("base_gold_amount_per_node").AsList);
        _dragonsSkins = ParserGameData.ParseDragonsSkins(node["dragon_skins"].AsList);
        _dragons = ParserGameData.ParseDragons(node["dragons"].AsList);
        _dragonsUpgrade = ParserGameData.ParseDragonsUpgradeCost(node["dragon_upgrade_cost"].AsList);
        _renderSettings = ParserGameData.ParseRenderSettings(node["render_settings"].AsList);
        _globalSettings = ParserGameData.ParseGlobalSettings(node["global_settings"].AsList);
        _globalMicroSeries = ParserGameData.ParseGlobalSettings(node["globals_microseries"].AsList);
        _globalsEnemy = ParserGameData.ParseGlobalSettings(node["globals_enemy"].AsList);
        _items = ParserGameData.ParseItems(node["items"].AsList);
        // Installed editor assets are resolved by the existing direct asset loader.
        // No CDN catalog, remote root URL or download configuration is needed.
        _assetBundles = new System.Collections.Generic.Dictionary<string, AssetBundleData>();
        _tutorialsConfig = ParserGameData.ParseTutorialsConfig(node["tutorials_config"].AsList);
        _specialSkills = ParserGameData.ParseSpecialSkillData(node["dragon_special_skills"].AsDic);
        _dragonLevelExperience = ParserGameData.ParseExperienceDragon(node["dragon_experience"].AsList);
        _dragonBoostCost = ParserGameData.ParseStatUpgrades(node["dragon_stat_boost"].AsList);
        _gameplayExperienceData = ParserGameData.ParseGameplayExpData(node["gameplay_experience"].AsList);
        _gameplayElementValues = ParserGameData.ParseGameplayElementValues(node["gameplay_base_values"].AsDic, node["campaign_balancing"].AsDic);
        _campaignSpawnedResources = ParserGameData.ParseLevelsSpawnedElements(node["levels_spawned_resources"].AsDic);
        _gameModesData = ParserGameData.ParseGameModes(node["game_modes"].AsList);
        _overrideDragonsByLevels = ParserGameData.ParseOverrideDragons(node["override_dragons_in_levels"].AsList);
        _dragonsCapData = ParserGameData.ParseCapDragons(node["dragons_evolution_config"].AsList);
        _campaignDynamicBalancing = ParserGameData.ParseCampaignDynamicBalancing(node["campaign_dynamic_balancing"].AsList);
        if (DL_LevelMakerNativeSession.CampaignActive)
        {
            _goals = ParserGameData.ParseGoals(node["goals"].AsList);
            _rewardRoomsEpisodesData = ParserGameData.ParseRewardRoomData(node["reward_rooms"].AsDic.Get("episodes").AsList);
            _dialogsLevelEpisodeBossesData = ParserGameData.ParseDialogsLevelBossesData(node["dialogs_levels_bosses"].AsDic.Get("episodes").AsList);
            _cinematicsData = ParserGameData.ParseCinematics(node["cinematic_scenes"].AsList);
            _tutorialStepData = ParserGameData.ParseTutorial(node["tutorials"].AsList);
            _globalVirality = ParserGameData.ParseGlobalSettings(node["global_virality"].AsList);
            _inGameTipsData = ParserGameData.ParseInGameTipsData(node["ingame_tips"].AsList);
        }
        ItemManager = new ItemManager(_items.Values);
        RenderData = RenderData.GetCurrentRenderData(_renderSettings);
    }
    public System.Collections.Generic.IEnumerable<DragonData> LocalGameplayDragons { get { return _dragons.Values; } }
    public static void LoadLocalGameplay(AttrDic node)
    {
        _instance = new GameData(node, 0);
        // The original dependent-system initializer configures the online DownloadManager.
        // Direct Play already enables the existing project asset loader before bootstrap.
    }
}
#endif
