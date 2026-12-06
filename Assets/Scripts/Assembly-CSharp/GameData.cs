using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using SocialPoint.Attributes;
using SocialPoint.Login;
using SocialPoint.Utils;
using UnityEngine;

public partial class GameData
{
	private const string DragonsSkinsKey = "dragon_skins";

	private const string DragonsKey = "dragons";

	private const string DragonsUpgradeKey = "dragon_upgrade_cost";

	private const string GlobalBackendKey = "global_backend";

	private const string GlobalSettingsKey = "global_settings";

	private const string GlobalSocialKey = "global_social_score";

	private const string GlobalEnemyKey = "globals_enemy";

	private const string GlobalNodeMapKey = "globals_nodemap";

	private const string GlobalsMicroSeriesKey = "globals_microseries";

	private const string GlobalsMultiplayerKey = "multiplayer_settings";

	private const string GlobalViralityKey = "global_virality";

	private const string IAPKey = "iap";

	private const string ItemsKey = "items";

	private const string LevelsKey = "levels";

	private const string EpisodesKey = "episodes";

	private const string LevelsEpisodesKey = "episodes_levels";

	private const string PlaysetKey = "playsets";

	private const string LevelsPlaySetKey = "playsets_levels";

	private const string LegendaryKey = "legendary";

	private const string LevelsLegendaryKey = "legendary_levels";

	private const string LevelsMpKey = "levels_mp";

	private const string LevelsMicroKey = "micro_levels";

	private const string RewardsMicroKey = "rewards_microseries";

	private const string RewardsMicroAccumulativeKey = "rewards_accumulative";

	private const string RewardsMicroNonAccumulativeKey = "rewards_non_accumulative";

	private const string RewardsGoldMicroKey = "base_gold_amount_per_node";

	private const string RenderSettingsKey = "render_settings";

	private const string GoalsKey = "goals";

	private const string AssetBundlesKey = "asset_bundles";

	private const string AssetBundlesConfigKey = "asset_bundles_config";

	private const string NotificationKey = "notifications";

	private const string MPRewardKey = "multiplayer_ranking";

	private const string TutorialsKey = "tutorials";

	private const string MultiplaberBoosterChancesKey = "multiplayer_booster_chances";

	private const string TutorialsConfigKey = "tutorials_config";

	private const string BotDataKey = "multiplayer_bots_difficulty";

	private const string PriorityPopupDataKey = "popup_priority";

	private const string TournamentConfigKey = "tournament_config";

	private const string TournamentCategKey = "tournament_categ";

	private const string TournamentGoalsKey = "tournament_goals";

	private const string SpecialSkillDataKey = "dragon_special_skills";

	private const string GachaFreeResourcesKey = "gacha_free_rewards";

	private const string GachaFirstTryTimeKey = "gacha_first_try_rewards";

	private const string GachaRewardsListKey = "gacha_list_of_rewards";

	private const string GachaGlobalConfigKey = "gacha_global_config";

	private const string DragonExperienceKey = "dragon_experience";

	private const string DragonStatBoostConfigKey = "dragon_stat_boost";

	private const string GamePlayExperienceKey = "gameplay_experience";

	private const string ResourcesKey = "game_resources";

	private const string GameplayBaseValuesKey = "gameplay_base_values";

	private const string CampaignBalancing = "campaign_balancing";

	private const string LevelsSpawnedResourcesKey = "levels_spawned_resources";

	private const string RewardRoomsKey = "reward_rooms";

	private const string EpisodeTapKey = "episodes";

	private const string LegendaryTapKey = "legendaries";

	private const string InGameTipsKey = "ingame_tips";

	private const string GameModesKey = "game_modes";

	private const string DialogsLevelsBossesKey = "dialogs_levels_bosses";

	private const string TestLevelsKey = "test_levels";

	private const string AchivementsKey = "achievements";

	private const string VideoAdsKey = "video_ads_globals";

	private const string WallOfferKey = "wall_offer_globals";

	private const string VideoAdsLevelRewardsKey = "video_ads_gold_rewards";

	private const string NavigationUIKey = "navigation_map_ui";

	private const string GamePadsKey = "gamepads";

	private const string OfferDataKey = "offer_data";

	private const string UpdateNodesKey = "update_nodes_next_version";

	private const string OverrideDragonLevelKey = "override_dragons_in_levels";

	private const string CinematicScenesKey = "cinematic_scenes";

	private const string CampaignDynamicBalancingKey = "campaign_dynamic_balancing";

	private const string ProgressiveInviteDataKey = "progressive_invite";

	public const string Gold = "Gold";

	public const string Gems = "Gems";

	public const string EnergyHeart = "Heart";

	public const string EnergyBolt = "Bolt";

	public const string SinglePlayer = "SinglePlayer";

	public const string MultiPlayer = "MultiPlayer";

	public const string FastTrack = "FastTrack";

	public const string Tutorial = "Tutorial";

	public const string Gacha = "Gacha";

	public const string FGachaDouble = "FGachaDouble";

	public const string RewardRoom = "RewardRoom";

	public const string Shop = "Store";

	public const string ShopGold = "StoreGold";

	public const string ShopGems = "StoreGems";

	public const string ClaimAndWatchLive = "ClaimAndWatchLive";

	public const string ClaimAndWatchResources = "ClaimAndWatchResources";

	public const string Lobby = "LobbyCard";

	public const string NodemapIcon = "NodemapIcon";

	public const string FunnelGame = "GameEvent";

	public const string FunnelMap = "MapPosition";

	public const string PopupOpen = "PopupOpen";

	public const string PopupClose = "PopupClose";

	public const string OpenStore = "OpenPlatformStore";

	public const string IconTap = "icon_tap";

	public const string Stage = "Stage";

	public const string DragonCap = "dragon_cap_unlock";

	public const string Revive = "revive";

	public const string Gate = "Gate";

	public const string Booster = "Booster";

	public const string Missile = "Missile";

	public const string Storm = "Storm";

	public const string Dragon = "Dragon";

	public const string Skin = "Skin";

	public const string DragonUpgrade = "Dragon_Upgrade";

	public const string DragonLevelUp = "level_up";

	public const string DragonConfigKey = "dragons_evolution_config";

	public const string MultiplayerTimeKey = "multiplayer_time";

	public const string ShopButton = "ShopButton";

	public const string LivesPlus = "LivesPlus";

	public const string NotEnoughLifes = "NotEnoughLifes";

	public const string NotEnoughEnergy = "NotEnoughEnergy";

	public const string FaceBookFriend = "FaceBookFriend";

	public const string AppUpgrade = "AppUpgrade";

	public const string CustomerSupportReward = "CustomerSupportReward";

	public const string Tournament = "Tournament";

	public const string IOSStore = "iTunes";

	public const string AndroidStore = "PlayStore";

	public const string VideoAds = "VideoAds";

	public const string FreeGems = "FreeGems";

	public const string CampaignString = "Campaign";

	public const string CampaignComplete = "CampaignComplete";

	public const string PremiumEpisodes = "PremiumEpisodes";

	public const string QuickPlay = "QuickPlay";

	public const string ClosePopup = "Close_popup";

	public const string WellcomeBackPack = "Welcome_back";

	public const string OfferWall = "OfferWall";

	public const string SidePanel = "SidePanel";

	public const string SocialInvite = "SocialInvite";

	public const string ShareReward = "ShareReward";

	public const string SGacha = "SGacha";

	public const string EpisodeShare = "EpisodeShare";

	public const string DailyBonus = "DailyBonus";

	public const string Yes = "Yes";

	public const string No = "No";

	public const string Unknown = "Unknown";

	public const string Rate = "Rate";

	public const string Support = "Support";

	public const string PopupPlayClosePlay = "Play";

	public const string PopupPlayClose = "Close";

	public const string ProgressiveInvite = "ProgressiveInvite";

	public const string TournamentGoalGetXPoints = "goal_get_points";

	public const string TournamentGoalWinXRaces = "goal_win_races";

	public const string TournamentGoalWinXRacesInARow = "goal_win_races_row";

	public const string FreeGachaRewardNumber = "free_gacha_reward_number";

	public const string LifeToGainByPotion = "life_to_gain_by_potion";

	public const string UseContinues = "use_continues";

	public const string ReviveInGems = "revive_in_gems";

	public const string MaxTimeToRevive = "max_time_revive";

	public const string MultiplyReviveGems = "multiply_revive_gems";

	public const string TimeAppearPopUpPrevive = "time_appear_popup_revive";

	public const string CompletedLevelsAppearReviveFastTrack = "need_levels_completed_to_appear_revive_fast_track";

	public const string ShowCloseButtonRevivePopup = "show_close_button_revive_popup";

	public const string GlobalEnergyRefill = "energy_refill_in_gems";

	public const string GlobalInfiniteLives = "infinite_lives_mode_enabled";

	public const string GlobalMaxLivesRecharge = "max_lives_recharge";

	public const string VariabilityGoldPriceFree = "variability_gold_prize_free_gift";

	public const string CanDoublePrizeInGacha = "can_double_prize";

	public const string LevelToUnlockGacha = "level_to_unlock_free_gacha";

	public const string RoundGoldPrice = "round_gold_prize";

	public const string SaveUserStateForItems = "SaveUserStateForItems";

	public const string GlobalNeedHeartToPlayFastTrack = "need_heart_to_play";

	public const string GlobalMultipleGoldReward = "multiple_gold_resource_reward";

	public const string GlobalUseShareFeature = "use_share_feature";

	public const string GlobalUseDefeatBossFeature = "use_defeat_boss_feature";

	public const string GlobalPremiumEpisodes = "premium_episodes";

	public const string GlobalUseTimedLevels = "campaign_timed_nodes_enable";

	public const string GlobalLastSecondsTimer = "campaign_timed_nodes_last_seconds_timer";

	public const string GlobalTimePerGems = "evolve_speed_up_time_to_gems_ratio";

	public const string ExternalConnectionFacebook = "facebook";

	public const string ExternalConnectionGameCenter = "game_center";

	public const string ExternalConnectionGooglePlay = "google_play";

	public const string ExternalConnectionCardLobby = "lobby_screen";

	public const string ExternalConnectionSettings = "settings_popup";

	public const string ExternalConnectionSidepanel = "side_panel";

	public const string ExternalConnectionRanking = "ranking_screen";

	public const string ExternalConnectionNotEnough = "not_enough_lives_popup";

	public const string ExternalConnectionMoreLives = "more_lives_popup";

	public const string ExternalConnectionFbConnectPopup = "fb_connect_popup";

	public const string OfferActionClose = "close_popup";

	public const string OfferActionBuy = "buy";

	public const string OfferActionEnd = "end_offer";

	public const string GachaAuto = "auto";

	public const string GachaLobby = "lobby";

	public const string GachaFree = "FREE";

	public const string NotEnoughGems = "not_enough_gems_popup";

	public const string NotEnoughGold = "not_enough_gold_popup";

	public const string EvolveSpeedUp = "evolve_speed_up";

	public const string MessageIcon = "icon";

	public const string MessageSubject = "subject";

	public const string MessageSubjectExt = "subject_ext";

	public const string MessageBody = "body";

	public const string MessageBodyExt = "body_ext";

	public const string MessageButtonText = "button_text";

	public const string MessageType = "type";

	public const string MessageSender = "sender";

	public const string MessageReceiver = "receiver";

	public const string MessageId = "id";

	public const string MessageName = "name";

	public const string MessageParameters = "parameters";

	public const string MessageReward = "reward";

	public const string MessageInfo = "info";

	public const string MessageTournamentGoalId = "goal_id";

	public const string MessageTournamentPosition = "position";

	public const string MessageTournamentPoints = "points";

	public const string MessageTournamentCategory = "category";

	public const string MessageError = "error";

	public const string MessageNewVersion = "new_client_version";

	public const string MessageVersion = "version";

	public const string MessageResponse = "response";

	public const string ShowRatePopupCooldown = "show_rate_pop_up_cooldown";

	public const string UnlockRatePopupLevel = "unlock_rate_pop_up_level";

	public const string PlaysToShowRate = "plays_to_show_rate";

	public const string ShowRateIfEvolvePending = "show_rate_if_evolve_pending";

	public const string ShowRateIfBuyEpisodePending = "show_rate_if_buy_episode_pending";

	public const string NumberOfFriendToInviteToGift = "number_of_friend_to_invite_to_gift";

	public const string MinumumNodeCrossPromo = "minimum_node_cross_promo";

	public const string FacebookGiftDragonId = "facebook_gift_dragon_id";

	public const string FacebookGiftDragonSkin = "facebook_gift_dragon_skin";

	public const string FacebookGiftResourceType1 = "facebook_gift_resource_type_1";

	public const string FacebookGiftResourceAmount1 = "facebook_gift_resource_amount_1";

	public const string FacebookGiftResourceType2 = "facebook_gift_resource_type_2";

	public const string FacebookGiftResourceAmount2 = "facebook_gift_resource_amount_2";

	public const string UseSpeedUp = "use_speed_up";

	public const string RepulsiveForce = "repulsive_force";

	private bool _loadedFromPackage;

	private Dictionary<string, CampaignPhaseData> _episodes;

	private ContainerLevelData _levelsEpisodes;

	private Dictionary<int, LevelMpData> _levelsMp;

	private ContainerLevelData _levelsMicro;

	private List<MicroRewardData> _rewardsMicroAccumulative;

	private List<MicroRewardData> _rewardsMicroNonAccumulative;

	private List<MicroRewardGoldValuesData> _rewardsGoldMicro;

	private Dictionary<int, List<SkinsDragon>> _dragonsSkins;

	private Dictionary<int, DragonData> _dragons;

	private Dictionary<int, DragonUpgradeCostData> _dragonsUpgrade;

	private Dictionary<int, ItemData> _items;

	private Dictionary<int, IAPData> _iaps;

	private Dictionary<string, RenderData> _renderSettings;

	private Dictionary<string, GlobalData> _globalSettings;

	private Dictionary<string, GlobalData> _globalBackend;

	private Dictionary<string, GlobalData> _globalSocialScore;

	private Dictionary<string, GlobalData> _globalMicroSeries;

	private Dictionary<string, GlobalData> _globalsEnemy;

	private Dictionary<string, GlobalData> _globalsNodeMap;

	private Dictionary<string, GlobalData> _globalMultiplayer;

	private Dictionary<string, GlobalData> _globalVirality;

	private Dictionary<int, GoalsData> _goals;

	private Dictionary<string, AssetBundleData> _assetBundles;

	private Dictionary<string, NotificationData> _notifications;

	private Dictionary<int, MultiplayerRewardData> _mpRewards;

	private AssetBundleConfigData _assetBundleConfig;

	private Dictionary<int, TutorialStepData> _tutorialStepData;

	private Dictionary<int, TutorialConfigData> _tutorialsConfig;

	private MultiplayerBoosterChances _multiplayerBoosterChances;

	private Dictionary<string, List<BotData>> _botData;

	private RankingData _rankingData;

	private DLFriends _friendsData;

	private InboxMessageData _inboxMessageData;

	private PopupInitialPriorityData _priorityPopupData;

	private MPTournaments _mpTournaments;

	private Dictionary<int, SpecialSkillData> _specialSkills;

	private GachaRewardsData _gachaRewards;

	private GachaRewardsListData _gachaRewardsList;

	private Dictionary<string, GlobalData> _globalsGacha;

	private DragonLevelExperience _dragonLevelExperience;

	private DragonBoostCost _dragonBoostCost;

	private GamePlayExperienceData _gameplayExperienceData;

	private Dictionary<GameResourcesManager.ResourceType, GameResourcesData> _resourcesData;

	private GameplayElementsValues _gameplayElementValues;

	private Dictionary<GAMEMODE, List<SpawnResourceData>> _campaignSpawnedResources;

	private Dictionary<int, RewardRoomData> _rewardRoomsEpisodesData;

	private List<InGameTipsData> _inGameTipsData;

	private List<GameModeData> _gameModesData;

	private List<UpdateNodesNextVersionData> _updatedNodes;

	private Dictionary<int, DialogsLevelBossesData> _dialogsLevelEpisodeBossesData;

	private List<CinematicScenesData> _cinematicsData;

	private List<DragonCapData> _dragonsCapData;

	private List<OverrideDragonsLevelsData> _overrideDragonsByLevels;

	private Dictionary<string, AchievementData> _achivementsData;

	private Dictionary<LevelData.Difficulty, List<int>> _microLevelsPlayed;

	private CampaignDynamicBalancingData _campaignDynamicBalancing;

	private ContainerGamePadData _gamePads;

	private Dictionary<string, List<NavigationUIData>> _navigationUIData;

	private VideoAdsData _videoAds;

	private Dictionary<int, ResourceData> _videoAdsLevelReward;

	private OfferWallData _offerWall;

	private List<string> _testLevels;

	private HeartSpentType _heartSpent;

	public int AmountInvitesDone;

	private GAMEMODE _gameMode = GAMEMODE.NONE;

	private FacebookGift _facebookGift;

	private static GameData _instance;

	public OfferManager OfferManager { get; private set; }

	public ProgressiveInviteManager ProgressiveInviteManager { get; private set; }

	public ShopIAPManager ShopIAPManager { get; private set; }

	public ItemManager ItemManager { get; private set; }

	public GameplayElementsValues GameplayElementsValues
	{
		get
		{
			return _gameplayElementValues;
		}
	}

	public GAMEMODE GameMode
	{
		get
		{
			return _gameMode;
		}
		set
		{
			_gameMode = value;
		}
	}

	public RenderData RenderData { get; private set; }

	public string GameModeString
	{
		get
		{
			switch (GameMode)
			{
			case GAMEMODE.EPISODE:
				return "Campaign";
			case GAMEMODE.MICRO_SERIES:
				return "FastTrack";
			default:
				return string.Empty;
			}
		}
	}

	public bool HeartSpentOnFail
	{
		get
		{
			if (_heartSpent == HeartSpentType.NONE)
			{
				_heartSpent = ((!GetGlobalByKey("heart_spent_when_fails").AsBool) ? HeartSpentType.AT_START : HeartSpentType.ON_FAIL);
			}
			return _heartSpent == HeartSpentType.ON_FAIL;
		}
	}

	public Dictionary<LevelData.Difficulty, List<int>> MicroLevelsPlayed
	{
		get
		{
			if (_microLevelsPlayed == null)
			{
				_microLevelsPlayed = new Dictionary<LevelData.Difficulty, List<int>>();
				_microLevelsPlayed[LevelData.Difficulty.EASY] = new List<int>();
				_microLevelsPlayed[LevelData.Difficulty.MEDIUM] = new List<int>();
				_microLevelsPlayed[LevelData.Difficulty.HARD] = new List<int>();
				_microLevelsPlayed[LevelData.Difficulty.EXPERT] = new List<int>();
			}
			return _microLevelsPlayed;
		}
	}

	public string CurrentEpisodeId { get; set; }

	public DragonLevelExperience DragonLevelExperience
	{
		get
		{
			return _dragonLevelExperience;
		}
	}

	public DragonBoostCost DragonBoostCost
	{
		get
		{
			return _dragonBoostCost;
		}
	}

	public GamePlayExperienceData GamePlayExperienceData
	{
		get
		{
			return _gameplayExperienceData;
		}
	}

	public static GameData Instance
	{
		get
		{
			if (_instance == null)
			{
			}
			return _instance;
		}
	}

	public static bool IsValid
	{
		get
		{
			return _instance != null;
		}
	}

	public bool LoadedFromPackage
	{
		get
		{
			return _loadedFromPackage;
		}
	}

	public string CurrentCampaignId
	{
		get
		{
			GAMEMODE gameMode = GameMode;
			if (gameMode == GAMEMODE.EPISODE)
			{
				return CurrentEpisodeId;
			}
			return null;
		}
	}

	public Dictionary<string, CampaignPhaseData> Episodes
	{
		get
		{
			return _episodes;
		}
	}

	public ContainerLevelData LevelsEpisodes
	{
		get
		{
			return _levelsEpisodes;
		}
	}

	public ContainerLevelData LevelsMicro
	{
		get
		{
			return _levelsMicro;
		}
	}

	private GameData(AttrDic node, bool fromPackage, LoginGenericData loginData)
	{
#if UNITY_EDITOR
        DL_PrivateRuntimeAudit.FullConstructor();
        if(DL_LocalGameplayData.Active) throw new InvalidOperationException("Full GameData construction is prohibited during private offline gameplay.");
#endif
		_loadedFromPackage = fromPackage;
		_resourcesData = ParserGameData.ParseResourcesContainer(node["game_resources"].AsList);
		_episodes = ParserGameData.ParseCampaigns(node["episodes"].AsDic);
		_levelsEpisodes = new ContainerLevelData(ParserGameData.ParseLevelContainer(node["episodes_levels"].AsDic));
		_levelsMp = ParserGameData.ParseLevelsMp(node["levels_mp"].AsList);
		_levelsMicro = ParserGameData.ParseLevelsMicro(node["micro_levels"].AsDic);
		_rewardsMicroAccumulative = ParserGameData.ParseRewardsMicro(node["rewards_microseries"].AsDic.Get("rewards_microseries").AsList, "rewards_accumulative");
		_rewardsMicroNonAccumulative = ParserGameData.ParseRewardsMicro(node["rewards_microseries"].AsDic.Get("rewards_microseries").AsList, "rewards_non_accumulative");
		_rewardsGoldMicro = ParserGameData.ParseRewardsGoldMicro(node["rewards_microseries"].AsDic.Get("base_gold_amount_per_node").AsList);
		_dragonsSkins = ParserGameData.ParseDragonsSkins(node["dragon_skins"].AsList);
		_dragons = ParserGameData.ParseDragons(node["dragons"].AsList);
		_dragonsUpgrade = ParserGameData.ParseDragonsUpgradeCost(node["dragon_upgrade_cost"].AsList);
		_renderSettings = ParserGameData.ParseRenderSettings(node["render_settings"].AsList);
		_globalSettings = ParserGameData.ParseGlobalSettings(node["global_settings"].AsList);
		_globalBackend = ParserGameData.ParseGlobalSettings(node["global_backend"].AsList);
		_globalSocialScore = ParserGameData.ParseGlobalSettings(node["global_social_score"].AsList);
		_globalMicroSeries = ParserGameData.ParseGlobalSettings(node["globals_microseries"].AsList);
		_globalsEnemy = ParserGameData.ParseGlobalSettings(node["globals_enemy"].AsList);
		_globalsNodeMap = ParserGameData.ParseGlobalSettings(node["globals_nodemap"].AsList);
		_globalMultiplayer = ParserGameData.ParseGlobalSettings(node["multiplayer_settings"].AsList);
		_globalVirality = ParserGameData.ParseGlobalSettings(node["global_virality"].AsList);
		_tutorialStepData = ParserGameData.ParseTutorial(node["tutorials"].AsList);
		_items = ParserGameData.ParseItems(node["items"].AsList);
		_iaps = ParserGameData.ParseIAP(node["iap"].AsList);
		_goals = ParserGameData.ParseGoals(node["goals"].AsList);
		_assetBundles = ParserGameData.ParseAssetBundles(node["asset_bundles"].AsList);
		_assetBundleConfig = ParserGameData.ParseAssetBundlesConfig(node["asset_bundles_config"].AsList);
		_notifications = ParserGameData.ParseNotificationData(node["notifications"].AsList);
		_mpRewards = ParserGameData.ParseMPRewardData(node["multiplayer_ranking"].AsList);
		_multiplayerBoosterChances = ParserGameData.ParseMultiplayerBoosterChances(node["multiplayer_booster_chances"].AsList);
		_tutorialsConfig = ParserGameData.ParseTutorialsConfig(node["tutorials_config"].AsList);
		_priorityPopupData = new PopupInitialPriorityData(ParserGameData.ParsePopupPriority(node["popup_priority"].AsList));
		_mpTournaments = new MPTournaments(node["tournament_categ"].AsList, node["tournament_config"].AsList, node["tournament_goals"].AsList);
		_botData = ParserGameData.ParseBotData(node["multiplayer_bots_difficulty"].AsDic);
		_specialSkills = ParserGameData.ParseSpecialSkillData(node["dragon_special_skills"].AsDic);
		_dragonLevelExperience = ParserGameData.ParseExperienceDragon(node["dragon_experience"].AsList);
		_dragonBoostCost = ParserGameData.ParseStatUpgrades(node["dragon_stat_boost"].AsList);
		_globalsGacha = ParserGameData.ParseGlobalSettings(node["gacha_global_config"].AsList);
		_gameplayExperienceData = ParserGameData.ParseGameplayExpData(node["gameplay_experience"].AsList);
		_gachaRewards = new GachaRewardsData(ParserGameData.ParseGachaData(node["gacha_free_rewards"].AsDic), ParserGameData.ParseGachaFirstTryReward(node["gacha_first_try_rewards"].AsDic));
		_gachaRewardsList = new GachaRewardsListData(ParserGameData.ParseGachaRewardListData(node["gacha_list_of_rewards"].AsDic["gacha_free_rewards"].AsList));
		_gameplayElementValues = ParserGameData.ParseGameplayElementValues(node["gameplay_base_values"].AsDic, node["campaign_balancing"].AsDic);
		_campaignSpawnedResources = ParserGameData.ParseLevelsSpawnedElements(node["levels_spawned_resources"].AsDic);
		_rewardRoomsEpisodesData = ParserGameData.ParseRewardRoomData(node["reward_rooms"].AsDic.Get("episodes").AsList);
		_inGameTipsData = ParserGameData.ParseInGameTipsData(node["ingame_tips"].AsList);
		_gameModesData = ParserGameData.ParseGameModes(node["game_modes"].AsList);
		_dialogsLevelEpisodeBossesData = ParserGameData.ParseDialogsLevelBossesData(node["dialogs_levels_bosses"].AsDic.Get("episodes").AsList);
		_cinematicsData = ParserGameData.ParseCinematics(node["cinematic_scenes"].AsList);
		_overrideDragonsByLevels = ParserGameData.ParseOverrideDragons(node["override_dragons_in_levels"].AsList);
		_updatedNodes = ParserGameData.ParserUpdateNodes(node["update_nodes_next_version"].AsList);
		_dragonsCapData = ParserGameData.ParseCapDragons(node["dragons_evolution_config"].AsList);
		_achivementsData = ParserGameData.ParseAchievement(node["achievements"].AsList);
		_campaignDynamicBalancing = ParserGameData.ParseCampaignDynamicBalancing(node["campaign_dynamic_balancing"].AsList);
		_videoAds = ParserGameData.ParseVideoAds(node["video_ads_globals"].AsList);
		_offerWall = ParserGameData.ParseOfferWall(node["wall_offer_globals"].AsList);
		_videoAdsLevelReward = ParserGameData.ParseVideoAdsLevelRewards(node["video_ads_gold_rewards"].AsList);
		ItemManager = new ItemManager(_items.Values);
		_rankingData = new RankingData();
		_friendsData = new DLFriends();
		_inboxMessageData = new InboxMessageData();
		ShopIAPManager = new ShopIAPManager(_iaps);
		OfferManager = new OfferManager(ParserGameData.GetOfferData(node["offer_data"].AsList));
		ProgressiveInviteManager = new ProgressiveInviteManager(node["progressive_invite"].AsDic, loginData.ClaimedFriends);
		_gamePads = null;
		_navigationUIData = null;
		_testLevels = null;
		RenderData = RenderData.GetCurrentRenderData(_renderSettings);
	}

	public FacebookGift GetFacebookGift()
	{
		if (_facebookGift == null)
		{
			_facebookGift = new FacebookGift();
		}
		return _facebookGift;
	}

	public void Reload()
	{
		_instance = new GameData(ParserGameData.GetGameDataFromFile(), true, null);
	}

	public void ForceLoad()
	{
		Reload();
		InitDependentSystems();
	}

	public static void Load(Attr node, bool fromPackage = false, LoginGenericData loginData = null)
	{
		_instance = new GameData(node.AsDic, fromPackage, loginData);
		InitDependentSystems();
	}

	private static void InitDependentSystems()
	{
		if (Application.isPlaying)
		{
			DownloadManager.Instance.SetConfig(_instance.GetAssetBundleConfig(), _instance.GetAssetBundles());
		}
	}

	public static bool IsCampaignMode(GAMEMODE gameMode)
	{
		return GAMEMODE.EPISODE == gameMode;
	}

	private static CampaignPhaseData GetCampaign(string campaignId, Dictionary<string, CampaignPhaseData> campaigns)
	{
		if (campaigns.ContainsKey(campaignId))
		{
			return campaigns[campaignId];
		}
		return null;
	}

	public CampaignPhaseData GetEpisode(string episodeId)
	{
		return GetCampaign(episodeId, _episodes);
	}

	public CampaignPhaseData GetRequiredEpisode(GAMEMODE gamemode)
	{
		string item = gamemode.ToString();
		foreach (KeyValuePair<string, CampaignPhaseData> episode in _episodes)
		{
			if (episode.Value.GameModesToUnlock.Contains(item))
			{
				return episode.Value;
			}
		}
		return null;
	}

	public CampaignDynamicBalancingData GetDynamicBalancingData()
	{
		return _campaignDynamicBalancing;
	}

	public bool IsInDanger(int levelId)
	{
		LevelData anyLevelById = GetAnyLevelById(levelId);
		return anyLevelById != null && UserState.Instance.FailedInARow >= anyLevelById.MinFailedLevelInARow;
	}

	public bool NeedToSpawnRandomBalancedItems()
	{
		CampaignDynamicBalancingData dynamicBalancingData = GetDynamicBalancingData();
		if (GameMode == GAMEMODE.EPISODE && dynamicBalancingData != null && dynamicBalancingData.Enabled && UserState.Instance.CurrentLevel >= dynamicBalancingData.MinNodeToEnableFeature && UserState.Instance.CurrentLevel == UserState.Instance.MaxLevelReachedAnyEpisode)
		{
			float num = ((!IsInDanger(UserState.Instance.CurrentLevel)) ? dynamicBalancingData.NormalReplacementValue : dynamicBalancingData.InDangerReplacementValue);
			float value = UnityEngine.Random.value;
			return value <= num;
		}
		return false;
	}

	public bool IsInfiniteLivesEnabled()
	{
		GlobalData globalByKey = GetGlobalByKey("infinite_lives_mode_enabled");
		if (globalByKey != null)
		{
			return globalByKey.AsBool;
		}
		return false;
	}

	public int MaxLives()
	{
		GlobalData globalByKey = GetGlobalByKey("max_lives_recharge");
		if (globalByKey != null)
		{
			return globalByKey.AsInt;
		}
		return 5;
	}

	public bool UseDefeatBossFeature()
	{
		GlobalData globalByKey = GetGlobalByKey("use_defeat_boss_feature");
		if (globalByKey != null)
		{
			return globalByKey.AsBool;
		}
		return false;
	}

	public Dictionary<string, CampaignPhaseData> GetCampaigns(GAMEMODE mode)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return Episodes;
		}
		return null;
	}

	public CampaignPhaseData GetPreviousCampaing(GAMEMODE mode, string campaignId)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return GetPreviousCampaing(_episodes, campaignId);
		}
		return null;
	}

	public CampaignPhaseData GetPreviousCampaing(Dictionary<string, CampaignPhaseData> campaigns, string campaignId)
	{
		foreach (KeyValuePair<string, CampaignPhaseData> campaign in campaigns)
		{
			if (campaign.Value.CampaingNext == campaignId)
			{
				return campaign.Value;
			}
		}
		return null;
	}

	public void SelectLevelContainerForCurrentGameMode(string levelContainerId)
	{
		GAMEMODE gameMode = GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			CurrentEpisodeId = levelContainerId;
		}
	}

	public CampaignPhaseData GetCurrentCampaign()
	{
		GAMEMODE gameMode = GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetCampaign(Episodes, CurrentEpisodeId);
		}
		return null;
	}

	public CampaignPhaseData GetCampaign(string campaignId)
	{
		return GetCampaign(GameMode, campaignId);
	}

	public CampaignPhaseData GetCampaign(GAMEMODE gameMode, string campaignId)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return null;
		}
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetCampaign(Episodes, campaignId);
		}
		return null;
	}

	private static CampaignPhaseData GetCampaign(Dictionary<string, CampaignPhaseData> campaigns, string campaignId)
	{
		if (campaignId != null && campaigns.ContainsKey(campaignId))
		{
			return campaigns[campaignId];
		}
		return null;
	}

	public LevelData FindLevelAndSetGameMode(string name)
	{
		return FindLevelAndSetGameMode(GAMEMODE.EPISODE, _levelsEpisodes, name);
	}

	private LevelData FindLevelAndSetGameMode(GAMEMODE mode, ContainerLevelData container, string name)
	{
		string campaignName = null;
		LevelData levelBySceneName = container.GetLevelBySceneName(name, out campaignName);
		if (levelBySceneName != null)
		{
			SetGameModeAndCampaign(mode, campaignName);
			return levelBySceneName;
		}
		return null;
	}

	public void SetGameModeAndCampaign(GAMEMODE mode, string campaign)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			CurrentEpisodeId = campaign;
		}
		GameMode = mode;
	}

	public LevelData GetLevelById(int id)
	{
		return GetLevelById(GameMode, id);
	}

	public LevelData GetLevelById(GAMEMODE mode, int id)
	{
		switch (mode)
		{
		case GAMEMODE.EPISODE:
			return GetLevelById(_levelsEpisodes, CurrentEpisodeId, id);
		case GAMEMODE.MICRO_SERIES:
			return GetAnyLevelById(_levelsMicro, id);
		default:
			return null;
		}
	}

	public LevelData GetLevelById(GAMEMODE mode, string campaignId, int id)
	{
		switch (mode)
		{
		case GAMEMODE.EPISODE:
			return GetLevelById(_levelsEpisodes, campaignId, id);
		case GAMEMODE.MICRO_SERIES:
			return GetAnyLevelById(_levelsMicro, id);
		default:
			return null;
		}
	}

	private static LevelData GetLevelById(ContainerLevelData container, string campaignId, int levelId)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return null;
		}
		return container.GetLevelById(campaignId, levelId);
	}

	public LevelData GetAnyLevelById(int levelId)
	{
		return GetAnyLevelById(GameMode, levelId);
	}

	public LevelData GetAnyLevelById(GAMEMODE mode, int levelId)
	{
		switch (mode)
		{
		case GAMEMODE.EPISODE:
			return GetAnyLevelById(_levelsEpisodes, levelId);
		case GAMEMODE.MICRO_SERIES:
			return GetAnyLevelById(_levelsMicro, levelId);
		default:
			return null;
		}
	}

	private static LevelData GetAnyLevelById(ContainerLevelData container, int levelId)
	{
		return container.GetLevelById(levelId);
	}

	public LevelData GetAnyLevelByName(string name)
	{
		string campaignName;
		return _levelsEpisodes.GetLevelBySceneName(name, out campaignName);
	}

	public LevelData GetLevelByDownloadPriority(GAMEMODE gameMode, string campaignId, int priority)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetLevelByDownloadPriority(_levelsEpisodes, campaignId, priority);
		}
		return null;
	}

	private static LevelData GetLevelByDownloadPriority(ContainerLevelData containerLevel, string campaignId, int levelId)
	{
		return containerLevel.GetLevelByDownloadPriority(campaignId, levelId);
	}

	public LevelData GetFirstLevelInCampaign(GAMEMODE gameMode, string campaignId)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetFirstLevelInCampaign(_levelsEpisodes, campaignId);
		}
		return null;
	}

	private static LevelData GetFirstLevelInCampaign(ContainerLevelData containerLevel, string campaignId)
	{
		return containerLevel.GetFirstLevelInCampaign(campaignId);
	}

	public int GetLevelCount()
	{
		GAMEMODE gameMode = GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetLevelCount(_levelsEpisodes, CurrentEpisodeId);
		}
		return 1;
	}

	private static int GetLevelCount(ContainerLevelData container, string campaignId)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return 1;
		}
		return container.GetLevelCount(campaignId);
	}

	public Dictionary<int, LevelData> GetCurrentLevels()
	{
		GAMEMODE gameMode = GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetCampaignLevels(_levelsEpisodes, CurrentEpisodeId);
		}
		return null;
	}

	public Dictionary<int, LevelData> GetCampaignLevels(GAMEMODE gameMode, string campaignId)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetCampaignLevels(_levelsEpisodes, campaignId);
		}
		return null;
	}

	private static Dictionary<int, LevelData> GetCampaignLevels(ContainerLevelData container, string campaingId)
	{
		if (string.IsNullOrEmpty(campaingId))
		{
			return null;
		}
		return container.GetLevels(campaingId);
	}

	public int GetLevelNodeIDByCampaignIDAndLevelID(GAMEMODE gameMode, string campaignId, int id)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetLevelNodeIDByCampaignIDAndLevelID(_levelsEpisodes, campaignId, id);
		}
		return -1;
	}

	public int GetLevelNodeIDByCampaignIDAndLevelID(ContainerLevelData container, string campaignId, int id)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return 0;
		}
		return container.GetLevelNodeId(campaignId, id);
	}

	public List<UpdateNodesNextVersionData> GetUpdateNodes()
	{
		return _updatedNodes;
	}

	public ContainerLevelData GetContainerLevel(GAMEMODE mode)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return LevelsEpisodes;
		}
		return null;
	}

	public bool IsLevelMicroChallenge(string levelName)
	{
		List<LevelData> allLevels = LevelsMicro.GetAllLevels();
		foreach (LevelData item in allLevels)
		{
			if (item.SceneName == levelName)
			{
				return true;
			}
		}
		return false;
	}

	public int GetHeartsByLevelId(int levelId)
	{
		return 0;
	}

	public string GetLevelAudioResourceName(int _id)
	{
		Apk03SettingsRuntime.EnsureMoonworldPlaylists();
		return GetLevelAudioResourceName(GetLevelById(_id));
	}

	public string GetLevelAudioResourceName(LevelData lD)
	{
		Apk03SettingsRuntime.EnsureMoonworldPlaylists();
		if (lD != null && MasterAudio.Instance != null && !string.IsNullOrEmpty(lD.MusicTrack))
		{
			MasterAudio.Playlist playlist = MasterAudio.GrabPlaylist(lD.MusicTrack);
			if (playlist != null && playlist.MusicSettings != null && playlist.MusicSettings.Count > 0)
			{
				MusicSetting musicSetting = playlist.MusicSettings[0];
				if (musicSetting != null && musicSetting.download)
				{
					return musicSetting.resourceFileName;
				}
			}
		}
		return null;
	}

	public List<MicroRewardData> GetMicroWayPoints()
	{
		return (!Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool) ? _rewardsMicroNonAccumulative : _rewardsMicroAccumulative;
	}

	public MicroRewardData GetMicroWayPointByWayPoint(int waypoint)
	{
		return (!Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool) ? _rewardsMicroNonAccumulative.Find((MicroRewardData x) => x.WayPoint == waypoint) : _rewardsMicroAccumulative.Find((MicroRewardData x) => x.WayPoint == waypoint);
	}

	public string GetWayPointSprite(int waypoint)
	{
		MicroRewardData microWayPointByWayPoint = GetMicroWayPointByWayPoint(waypoint);
		return (microWayPointByWayPoint == null) ? string.Empty : microWayPointByWayPoint.GetRewardIcon();
	}

	public int GetWayPointReward(int waypoint)
	{
		MicroRewardData microWayPointByWayPoint = GetMicroWayPointByWayPoint(waypoint);
		return (microWayPointByWayPoint != null) ? GemCurrencyMult.DisplayValue(microWayPointByWayPoint.Reward) : 0;
	}

	public int GetGoldRewardFastTrack(int waypoint)
	{
		MicroRewardData microWayPointByWayPoint = GetMicroWayPointByWayPoint(waypoint);
		return (microWayPointByWayPoint != null) ? microWayPointByWayPoint.GetGoldValue() : 0;
	}

	public int GetMicroWayPointsGoldRewardsByNode(int node)
	{
		MicroRewardGoldValuesData microRewardGoldValuesData = _rewardsGoldMicro.Find((MicroRewardGoldValuesData x) => x.NodeId == node);
		return (microRewardGoldValuesData != null) ? microRewardGoldValuesData.Value : 0;
	}

	public List<int> GetLevelsIdsMicroByDifficulty(LevelData.Difficulty difficulty)
	{
		Dictionary<int, LevelData> campaignLevels = GetCampaignLevels(_levelsMicro, difficulty.ToString());
		return (campaignLevels == null) ? new List<int>() : new List<int>(campaignLevels.Keys);
	}

	public LevelMpData GetLevelMpById(int id)
	{
		if (_levelsMp.ContainsKey(id))
		{
			return _levelsMp[id];
		}
		return null;
	}

	public List<LevelMpData> GetLevelsMultiplayer()
	{
		List<LevelMpData> list = new List<LevelMpData>();
		foreach (LevelMpData value in _levelsMp.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public int GetLevelMpCount()
	{
		return _levelsMp.Count;
	}

	public LevelMpData GetLevelMultiplayerRegLevel(int progression)
	{
		List<int> list = new List<int>();
		foreach (int key in _levelsMp.Keys)
		{
			LevelMpData levelMpData = _levelsMp[key];
			if (progression >= levelMpData.MinLevelRequirement && progression <= levelMpData.MaxLevelRequirement)
			{
				list.Add(key);
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			return _levelsMp[list[index]];
		}
		return _levelsMp[0];
	}

	public int GetLevelMultiplayerId(int category)
	{
		List<int> list = new List<int>();
		foreach (LevelMpData value in _levelsMp.Values)
		{
			if (value.Available && Array.Exists(value.Categories, (MPCategory element) => element == (MPCategory)category))
			{
				list.Add(value.Id);
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			return list[index];
		}
		return 0;
	}

	public LevelMpData GetLevelMpByDownloadPriority(int priority)
	{
		foreach (KeyValuePair<int, LevelMpData> item in _levelsMp)
		{
			if (item.Value.DownloadPriority == priority)
			{
				return item.Value;
			}
		}
		return null;
	}

	public LevelMpData GetFirstLevelMpDownloadPriority()
	{
		return GetLevelMpByDownloadPriority(1);
	}

	public Dictionary<GameResourcesManager.ResourceType, GameResourcesData> GetResources()
	{
		return _resourcesData;
	}

	public GameResourcesData GetResourceFromType(GameResourcesManager.ResourceType resourceType)
	{
		GameResourcesData value = null;
		_resourcesData.TryGetValue(resourceType, out value);
		return value;
	}

	public List<GoalsData> GetGoalsForLevel(int levelId)
	{
		List<GoalsData> list = new List<GoalsData>();
		LevelData anyLevelById = GetAnyLevelById(levelId);
		if (anyLevelById != null)
		{
			list.Add(GetGoalForId(anyLevelById.Goal1));
			list.Add(GetGoalForId(anyLevelById.Goal2));
			list.Add(GetGoalForId(anyLevelById.Goal3));
		}
		return list;
	}

	public GoalsData GetGoalForId(int goalID)
	{
		if (_goals.ContainsKey(goalID))
		{
			return _goals[goalID];
		}
		return null;
	}

	public DragonData GetDragonById(int id)
	{
		if (_dragons.ContainsKey(id))
		{
			return _dragons[id];
		}
		return null;
	}

	public List<SkinsDragon> GetDragonsByTier(DragonTier tier)
	{
		List<SkinsDragon> list = new List<SkinsDragon>();
		foreach (KeyValuePair<int, DragonData> dragon in _dragons)
		{
			DragonData value = dragon.Value;
			if (value.Tier == tier)
			{
				SkinsDragon dragonSkinByDragonIdAndSkinId = GetDragonSkinByDragonIdAndSkinId(value.Id, 0);
				list.Add(dragonSkinByDragonIdAndSkinId);
			}
		}
		return list;
	}

	public List<DragonData> GetDragonsBySpecialSkill(LevelData levelData, int maxNumber = int.MaxValue)
	{
		List<DragonData> list = new List<DragonData>();
		int skillBasedLevel = (int)levelData.DragonRequirements.SkillBasedLevel;
		int num = 0;
		Dictionary<int, DragonData>.Enumerator enumerator = _dragons.GetEnumerator();
		while (enumerator.MoveNext() && num < maxNumber)
		{
			DragonData value = enumerator.Current.Value;
			if (value.SpecialSkillId == skillBasedLevel)
			{
				list.Add(value);
				num++;
			}
		}
		enumerator.Dispose();
		return list;
	}

	public List<SkinsDragon> GetAllSkins()
	{
		List<SkinsDragon> list = new List<SkinsDragon>();
		foreach (List<SkinsDragon> value in _dragonsSkins.Values)
		{
			foreach (SkinsDragon item in value)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<SkinsDragon> GetDragonSkinsByTier(DragonTier tier)
	{
		List<SkinsDragon> list = new List<SkinsDragon>();
		foreach (KeyValuePair<int, List<SkinsDragon>> dragonsSkin in _dragonsSkins)
		{
			List<SkinsDragon> value = dragonsSkin.Value;
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].Tier == tier && value[i].DragonID > 0)
				{
					list.Add(value[i]);
				}
			}
		}
		return list;
	}

	public int GetDragonCount()
	{
		return _dragons.Count;
	}

	public int GetIdDragonByShopOrder(int order)
	{
		foreach (KeyValuePair<int, DragonData> dragon in _dragons)
		{
			if (dragon.Value.ShopOrder == order)
			{
				return dragon.Value.Id;
			}
		}
		return 0;
	}

	public int GetShopOrder(int dragonId)
	{
		foreach (KeyValuePair<int, DragonData> dragon in _dragons)
		{
			if (dragon.Value.Id == dragonId)
			{
				return dragon.Value.ShopOrder;
			}
		}
		return 0;
	}

	public int GetDragonLevel(int dragonId)
	{
		if (UserState.Instance.IsDragonOwned(dragonId))
		{
			return UserState.Instance.GetDragonLevel(dragonId);
		}
		return 1;
	}

	public int GetDragonMaxLevel(int dragonId)
	{
		DragonData dragonById = GetDragonById(dragonId);
		return dragonById.MaxLevel;
	}

	public DragonUpgradeCostData GetDragonUpgradeCostData(int dragonId)
	{
		DragonUpgradeCostData value = null;
		DragonData dragonById = GetDragonById(dragonId);
		int num = UserState.Instance.GetDragonLevel(dragonId) + 1;
		if (num <= dragonById.MaxLevel)
		{
			_dragonsUpgrade.TryGetValue(num, out value);
		}
		return value;
	}

	public int GetDragonUpgradeCostQuantity(int dragonId)
	{
		DragonUpgradeCostData value = null;
		DragonData dragonById = GetDragonById(dragonId);
		int num = UserState.Instance.GetDragonLevel(dragonId) + 1;
		if (num <= dragonById.MaxLevel)
		{
			_dragonsUpgrade.TryGetValue(num, out value);
		}
		return value.UpgradeCost.Cost;
	}

	public int GetDragonSkinCount()
	{
		return _dragonsSkins.Count;
	}

	public List<SkinsDragon> GetDragonSkinsByDragonId(int dragonId)
	{
		List<SkinsDragon> value;
		_dragonsSkins.TryGetValue(dragonId, out value);
		return value;
	}

	public List<SkinsDragon> GetDragonSkinsByDragonIdInStoreAndOwned(int dragonId)
	{
		List<SkinsDragon> list = new List<SkinsDragon>();
		List<SkinsDragon> value;
		_dragonsSkins.TryGetValue(dragonId, out value);
		DragonData dragonById = Instance.GetDragonById(dragonId);
		if (dragonById != null)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].InStore || UserState.Instance.HasSkinOwned(dragonById, value[i].SkinID))
				{
					list.Add(value[i]);
				}
			}
		}
		return list;
	}

	public SkinsDragon GetDragonSkinsByUniqueSkinId(int uniqueSkinId)
	{
		foreach (List<SkinsDragon> value in _dragonsSkins.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].SkinUniqueID == uniqueSkinId)
				{
					return value[i];
				}
			}
		}
		return null;
	}

	public bool GetDragonOverrideInLevel(int level, ref int idDragon)
	{
		for (int i = 0; i < _overrideDragonsByLevels.Count; i++)
		{
			if (level == _overrideDragonsByLevels[i].LevelId)
			{
				idDragon = _overrideDragonsByLevels[i].DragonIdOverride;
				return true;
			}
		}
		return false;
	}

	public SkinsDragon GetDragonSkinByDragonIdAndSkinId(int dragonId, int SkinId)
	{
		if (_dragonsSkins == null)
		{
			return null;
		}
		List<SkinsDragon> value;
		_dragonsSkins.TryGetValue(dragonId, out value);
		if (value != null && SkinId < value.Count)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (SkinId == value[i].SkinID)
				{
					return value[i];
				}
			}
		}
		return null;
	}

	public string GetSkinTexture(int dragonId, int selectedSkin)
	{
		return GetDragonSkinByDragonIdAndSkinId(dragonId, selectedSkin).Texture;
	}

	public int GetAvailableDragonCount()
	{
		int num = 0;
		foreach (DragonData value in _dragons.Values)
		{
			if (value.Available)
			{
				num++;
			}
		}
		return num;
	}

	public List<DragonData> GetAvailableDragons()
	{
		List<DragonData> list = new List<DragonData>();
		foreach (DragonData value in _dragons.Values)
		{
			if (value.Available)
			{
				list.Add(value);
			}
		}
		return list;
	}

	private DragonCapData GetDragonCapDataByIdDragon(int id)
	{
		int capEvolution = UserState.Instance.GetDragonOwnedById(id).CapEvolution;
		if (capEvolution >= _dragonsCapData.Count)
		{
			return null;
		}
		return _dragonsCapData[capEvolution];
	}

	private DragonCapData GetDragonCapDataById(int idTier)
	{
		if (idTier >= _dragonsCapData.Count)
		{
			return null;
		}
		return _dragonsCapData[idTier];
	}

	public bool MaxTierDragonEvolution(int currentDragon)
	{
		int dragonLevel = GetDragonLevel(currentDragon);
		DragonCapData dragonCapDataByIdDragon = GetDragonCapDataByIdDragon(currentDragon);
		if (dragonCapDataByIdDragon == null)
		{
			return false;
		}
		return dragonCapDataByIdDragon.MaxLevel == dragonLevel && dragonCapDataByIdDragon.UpgradeTime != DragonCapData.DefaultEvolutionTime && GetGlobalSettingsByKeyBool("actived_dragons_cap");
	}

	public int GetCostByDragon(int idDragon)
	{
		DragonCapData dragonCapDataByIdDragon = GetDragonCapDataByIdDragon(idDragon);
		return dragonCapDataByIdDragon.UpgradeCost;
	}

	public int GetMaxLevel(int id)
	{
		DragonCapData dragonCapDataByIdDragon = GetDragonCapDataByIdDragon(id);
		return (dragonCapDataByIdDragon != null) ? dragonCapDataByIdDragon.MaxLevel : 0;
	}

	public int GetTierIdBylevel(int level)
	{
		if (_dragonsCapData.Count == 0)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < _dragonsCapData.Count; i++)
		{
			num = _dragonsCapData[i].MaxLevel;
			if (level <= num)
			{
				return num2;
			}
			num2++;
		}
		return num2;
	}

	public int NextMaxLevelDragonEvolution(int id)
	{
		DragonCapData dragonCapDataByIdDragon = GetDragonCapDataByIdDragon(id);
		if (dragonCapDataByIdDragon == null)
		{
			return 0;
		}
		return (dragonCapDataByIdDragon.UpgradeTime == DragonCapData.DefaultEvolutionTime) ? dragonCapDataByIdDragon.MaxLevel : GetDragonCapDataById(dragonCapDataByIdDragon.TierCap).MaxLevel;
	}

	public int NextMaxLevelDragonEvolutionTime(int id)
	{
		DragonCapData dragonCapDataByIdDragon = GetDragonCapDataByIdDragon(id);
		if (dragonCapDataByIdDragon == null)
		{
			return 0;
		}
		return dragonCapDataByIdDragon.UpgradeTime;
	}

	public int GetUpgradeTimeEvolutionDragon(int id)
	{
		DragonCapData dragonCapDataByIdDragon = GetDragonCapDataByIdDragon(id);
		return (dragonCapDataByIdDragon != null) ? dragonCapDataByIdDragon.UpgradeTime : 0;
	}

	public int GetGemsCostForSpeedUp(int id)
	{
		int num = UserState.Instance.GetDragonEvolveTS(id) - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
		int globalSettingsByKeyInt = GetGlobalSettingsByKeyInt("evolve_speed_up_time_to_gems_ratio");
		int b = Mathf.CeilToInt((float)num / (float)globalSettingsByKeyInt);
		return Mathf.Max(0, b);
	}

	public ItemData GetPowerUpInShopByType(PowerUpType type, PowerUpCategory category)
	{
		foreach (KeyValuePair<int, ItemData> item in _items)
		{
			ItemData value = item.Value;
			if (value.ItemType == type && value.ItemCategory == category)
			{
				return value;
			}
		}
		return null;
	}

	public IEnumerable<ItemData> GetItems()
	{
		return _items.Values;
	}

	public ItemData GetItemById(int id)
	{
		ItemData value = null;
		_items.TryGetValue(id, out value);
		return value;
	}

	public ItemData GetItemByType(PowerUpType type)
	{
		Dictionary<int, ItemData>.Enumerator enumerator = _items.GetEnumerator();
		while (enumerator.MoveNext())
		{
			ItemData value = enumerator.Current.Value;
			if (value.ItemType == type)
			{
				return value;
			}
		}
		enumerator.Dispose();
		return null;
	}

	public List<ItemData> GetItemByIds(List<ItemUserState> _itemsOwned)
	{
		List<ItemData> list = new List<ItemData>();
		foreach (ItemUserState item in _itemsOwned)
		{
			ItemData itemById = GetItemById(item.ItemId);
			if (itemById != null)
			{
				list.Add(itemById);
			}
		}
		return list;
	}

	public int GetItemsCount()
	{
		return _items.Count;
	}

	public ItemData GetReviveitem()
	{
		return GetItemById(100);
	}

	public CollectableItemData GetCollectableItemById(int id)
	{
		return null;
	}

	public CollectableItemsLevelData GetCollectableItemPerSpawnPoint(int lvlId, int spawnPoint)
	{
		return null;
	}

	public IEnumerable<IAPData> GetIAPs()
	{
		return _iaps.Values;
	}

	public List<IAPData> GetIAPGems()
	{
		return (!IsGemsIAPOfferActive()) ? ShopIAPManager.normalGemIAPList : ShopIAPManager.offerIAPList;
	}

	public List<IAPData> GetIAPGold()
	{
		return (!IsGoldIAPOfferActive()) ? ShopIAPManager.normalGoldIAPList : ShopIAPManager.offerIAPList;
	}

	public string[] GetIAPIds()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, IAPData> iap in _iaps)
		{
			list.Add(iap.Value.IapId);
		}
		return list.ToArray();
	}

	public IAPData GetIAPDataByInternalId(int iapId)
	{
		if (!_iaps.ContainsKey(iapId))
		{
			return null;
		}
		return _iaps[iapId];
	}

	public IAPData GetIAPDataById(string iapId)
	{
		foreach (KeyValuePair<int, IAPData> iap in _iaps)
		{
			if (iap.Value.IapId == iapId)
			{
				return iap.Value;
			}
		}
		return null;
	}

	public bool IsFlashOfferActive()
	{
		return OfferManager.IsActive && OfferManager.CanBeBought;
	}

	public bool IsShopOfferActive()
	{
		return ShopIAPManager.IsActive;
	}

	public bool IsGemsIAPOfferActive()
	{
		return ShopIAPManager.IsActive && ShopIAPManager.OfferType == ShopOfferType.cash_offer;
	}

	public bool IsGoldIAPOfferActive()
	{
		return ShopIAPManager.IsActive && ShopIAPManager.OfferType == ShopOfferType.gold_offer;
	}

	public Dictionary<string, RenderData> GetRenderSettings()
	{
		return _renderSettings;
	}

	public Dictionary<string, GlobalData> GetGlobalSettings()
	{
		return _globalSettings;
	}

	public Dictionary<string, GlobalData> GetGlobalSocialScore()
	{
		return _globalSocialScore;
	}

	public Dictionary<string, GlobalData> GetGlobalNodeMap()
	{
		return _globalsNodeMap;
	}

	public Dictionary<string, GlobalData> GetGlobalsGacha()
	{
		return _globalsGacha;
	}

	public Dictionary<string, GlobalData> GetGlobalsEnemy()
	{
		return _globalsEnemy;
	}

	public GlobalData GetGlobalByKey(string key, string defaultValue = "0")
	{
		return GetGlobalByKey(_globalSettings, key, defaultValue);
	}

	public GlobalData GetMultiplayerGlobalByKey(string key)
	{
		return GetGlobalByKey(_globalMultiplayer, key);
	}

	public GlobalData GetViralityGlobalByKey(string key, string defaultValue)
	{
		return GetGlobalByKey(_globalVirality, key, defaultValue);
	}

	public GlobalData GetGlobalMicroSeriesByKey(string key)
	{
		return GetGlobalByKey(_globalMicroSeries, key);
	}

	public GlobalData GetGlobalNodeMapByKey(string key)
	{
		return GetGlobalByKey(_globalsNodeMap, key);
	}

	public GlobalData GetGlobalGachaByKey(string key, string defaultValue = "0")
	{
		return GetGlobalByKey(_globalsGacha, key, defaultValue);
	}

	public GlobalData GetGlobalBackendByKey(string key, string defaultValue = "0")
	{
		return GetGlobalByKey(_globalBackend, key, defaultValue);
	}

	private static GlobalData GetGlobalByKey(Dictionary<string, GlobalData> globals, string key, string defaultValue = "0")
	{
		GlobalData value = null;
		if (globals.TryGetValue(key, out value))
		{
			return value;
		}
		if (value == null)
		{
			value = new GlobalData(key, defaultValue);
		}
		return value;
	}

	public bool IsGlobalEnabled(string key, bool defaultValue)
	{
		GlobalData globalByKey = GetGlobalByKey(key);
		if (globalByKey != null)
		{
			return globalByKey.AsBool;
		}
		return defaultValue;
	}

	public float GetGlobalSettingsByKey(string key, float defaultValue = 1f)
	{
		return GetNumericGlobalByKey(_globalSettings, key, defaultValue);
	}

	public int GetGlobalSettingsByKeyInt(string key, int defaultValue = 1)
	{
		return GetNumericGlobalByKeyAsInt(_globalSettings, key, defaultValue);
	}

	public float GetGlobalNodeMapByKey(string key, float defaultValue = 1f)
	{
		return GetNumericGlobalByKey(_globalsNodeMap, key, defaultValue);
	}

	public float GetGlobalsEnemyByKey(string key, float defaultValue = 1f)
	{
		return GetNumericGlobalByKey(_globalsEnemy, key, defaultValue);
	}

	private static float GetNumericGlobalByKey(Dictionary<string, GlobalData> globals, string key, float defaultValue = 1f)
	{
		GlobalData value = null;
		if (globals.TryGetValue(key, out value))
		{
			return value.AsFloat;
		}
		return defaultValue;
	}

	private static int GetNumericGlobalByKeyAsInt(Dictionary<string, GlobalData> globals, string key, int defaultValue = 1)
	{
		GlobalData value = null;
		if (globals.TryGetValue(key, out value))
		{
			return value.AsInt;
		}
		return defaultValue;
	}

	public bool GetGlobalSettingsByKeyBool(string key, bool defaultValue = true)
	{
		GlobalData value = null;
		if (_globalSettings.TryGetValue(key, out value))
		{
			return value.AsBool;
		}
		return defaultValue;
	}

	public float GetGlobalSettingsByKeyFloat(string key, float defaultValue = 1f)
	{
		GlobalData value = null;
		if (_globalSettings.TryGetValue(key, out value))
		{
			return value.AsFloat;
		}
		return defaultValue;
	}

	public double RefillTime()
	{
		return GetGlobalSettingsByKey("time_refill_per_life", 1800f);
	}

	public double EnergyRefillTime()
	{
		return GetGlobalSettingsByKey("time_refill_per_energy", 1800f);
	}

	public double BonusPlayTime()
	{
		return GetGlobalSettingsByKey("time_play_bonus", 1800f);
	}

	public AssetBundleData GetSceneBundle(string key)
	{
		AssetBundleData value = null;
		_assetBundles.TryGetValue(key, out value);
		return value;
	}

	public Dictionary<string, AssetBundleData> GetAssetBundles()
	{
		return _assetBundles;
	}

	public AssetBundleConfigData GetAssetBundleConfig()
	{
		return _assetBundleConfig;
	}

	public Dictionary<string, NotificationData> GetNotifications()
	{
		return _notifications;
	}

	public MultiplayerRewardData GetMPReward(int rankingPos)
	{
		if (_mpRewards.ContainsKey(rankingPos))
		{
			return _mpRewards[rankingPos];
		}
		return null;
	}

	public TutorialStepData GetStepData(int stepID)
	{
		if (_tutorialStepData == null || !_tutorialStepData.ContainsKey(stepID))
		{
			return null;
		}
		return _tutorialStepData[stepID];
	}

	public TutorialConfigData GetTutorialConfigData(TutorialManager.Tutorials tutorial)
	{
		if (_tutorialsConfig == null)
		{
			return null;
		}
		for (int i = 0; i < _tutorialsConfig.Count; i++)
		{
			if (_tutorialsConfig[i].TypeTutorial == tutorial)
			{
				return _tutorialsConfig[i];
			}
		}
		return null;
	}

	public TutorialConfigData GetTutorialConfigDataById(int idTutorialConfig)
	{
		if (_tutorialsConfig == null || !_tutorialsConfig.ContainsKey(idTutorialConfig))
		{
			return null;
		}
		return _tutorialsConfig[idTutorialConfig];
	}

	public int CountTutorialConfigsData()
	{
		if (_tutorialsConfig == null)
		{
			return 0;
		}
		return _tutorialsConfig.Count;
	}

	public NetworkBoosterType GetMultiplayerBoosterForPosition(int position)
	{
		return _multiplayerBoosterChances.GetBoosterForPosition(position - 1);
	}

	public InboxMessageData GetMessageData()
	{
		return _inboxMessageData;
	}

	public SpawnResourceData GetSpawnResourceData(GAMEMODE mode, int levelID, int resourceId)
	{
		List<SpawnResourceData> value = null;
		if (_campaignSpawnedResources.TryGetValue(mode, out value))
		{
			return value.Find((SpawnResourceData x) => x.LevelID == levelID && x.ResourceId == resourceId);
		}
		return null;
	}

	public List<SpawnResourceData> GetAllSpawnResourceData(GAMEMODE mode, int levelID)
	{
		List<SpawnResourceData> value = null;
		if (_campaignSpawnedResources.TryGetValue(mode, out value))
		{
			return value.FindAll((SpawnResourceData x) => x.LevelID == levelID);
		}
		return null;
	}

	public SpawnResourceData GetSpawnResourceDataForCurrentLevel(int resourceId)
	{
		return GetSpawnResourceData(GameMode, UserState.Instance.CurrentLevel, resourceId);
	}

	public SpawnResourceData GetSpawnResourceDataForCurrentLevelEditor(LevelData level, int resourceId)
	{
		if (level != null)
		{
			return GetSpawnResourceData(GameMode, level.Id, resourceId);
		}
		return null;
	}

	public List<SpawnResourceData> GetSpawnResourceDataForCurrentLevelEditor(LevelData level)
	{
		if (level != null)
		{
			return GetAllSpawnResourceData(GameMode, level.Id);
		}
		return null;
	}

	public Dictionary<GameResourcesManager.ResourceType, int> GetAllSpawnResourcesByEpisode()
	{
		Dictionary<GameResourcesManager.ResourceType, int> dictionary = new Dictionary<GameResourcesManager.ResourceType, int>();
		dictionary.Add(GameResourcesManager.ResourceType.RED_CRYSTAL, 0);
		dictionary.Add(GameResourcesManager.ResourceType.KEY, 0);
		dictionary.Add(GameResourcesManager.ResourceType.GEMS, 0);
		Dictionary<int, LevelData> currentLevels = GetCurrentLevels();
		foreach (KeyValuePair<int, LevelData> item in currentLevels)
		{
			Dictionary<GameResourcesManager.ResourceType, int> dictionary3;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary2 = (dictionary3 = dictionary);
			GameResourcesManager.ResourceType key2;
			GameResourcesManager.ResourceType key = (key2 = GameResourcesManager.ResourceType.RED_CRYSTAL);
			int num = dictionary3[key2];
			dictionary2[key] = num + GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, item.Value.Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary5;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary4 = (dictionary5 = dictionary);
			GameResourcesManager.ResourceType key3 = (key2 = GameResourcesManager.ResourceType.KEY);
			num = dictionary5[key2];
			dictionary4[key3] = num + GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, item.Value.Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary7;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary6 = (dictionary7 = dictionary);
			GameResourcesManager.ResourceType key4 = (key2 = GameResourcesManager.ResourceType.GEMS);
			num = dictionary7[key2];
			dictionary6[key4] = num + GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, item.Value.Id);
		}
		return dictionary;
	}

	public Dictionary<GameResourcesManager.ResourceType, int> GetAllSpawnResourcesByEpisode(GAMEMODE gameMode, string campaingId)
	{
		Dictionary<GameResourcesManager.ResourceType, int> dictionary = new Dictionary<GameResourcesManager.ResourceType, int>();
		dictionary.Add(GameResourcesManager.ResourceType.RED_CRYSTAL, 0);
		dictionary.Add(GameResourcesManager.ResourceType.KEY, 0);
		dictionary.Add(GameResourcesManager.ResourceType.GEMS, 0);
		Dictionary<int, LevelData> campaignLevels = GetCampaignLevels(gameMode, campaingId);
		foreach (KeyValuePair<int, LevelData> item in campaignLevels)
		{
			Dictionary<GameResourcesManager.ResourceType, int> dictionary3;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary2 = (dictionary3 = dictionary);
			GameResourcesManager.ResourceType key2;
			GameResourcesManager.ResourceType key = (key2 = GameResourcesManager.ResourceType.RED_CRYSTAL);
			int num = dictionary3[key2];
			dictionary2[key] = num + GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, gameMode, item.Value.Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary5;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary4 = (dictionary5 = dictionary);
			GameResourcesManager.ResourceType key3 = (key2 = GameResourcesManager.ResourceType.KEY);
			num = dictionary5[key2];
			dictionary4[key3] = num + GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, gameMode, item.Value.Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary7;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary6 = (dictionary7 = dictionary);
			GameResourcesManager.ResourceType key4 = (key2 = GameResourcesManager.ResourceType.GEMS);
			num = dictionary7[key2];
			dictionary6[key4] = num + GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, gameMode, item.Value.Id);
		}
		return dictionary;
	}

	public Dictionary<int, GameResourcesManager.ResourceType> GetMostValuableNotPickedItemPerEpisode(GameResourcesManager.ResourceType type = GameResourcesManager.ResourceType.NONE)
	{
		Dictionary<int, GameResourcesManager.ResourceType> dictionary = new Dictionary<int, GameResourcesManager.ResourceType>();
		Dictionary<int, LevelData> currentLevels = GetCurrentLevels();
		foreach (KeyValuePair<int, LevelData> item in currentLevels)
		{
			if (type == GameResourcesManager.ResourceType.NONE)
			{
				if (UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, item.Key) < GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, item.Key))
				{
					dictionary.Add(item.Key, GameResourcesManager.ResourceType.RED_CRYSTAL);
				}
				else if (UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, item.Key) < GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, item.Key))
				{
					dictionary.Add(item.Key, GameResourcesManager.ResourceType.KEY);
				}
				else if (UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, item.Key) < GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, item.Key))
				{
					dictionary.Add(item.Key, GameResourcesManager.ResourceType.GEMS);
				}
			}
			else if (UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(type, item.Key) < GetAllSpawnResourcesInLevelByTypeAndLevelId(type, item.Key))
			{
				dictionary.Add(item.Key, type);
			}
		}
		return dictionary;
	}

	public int GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, int levelId)
	{
		return GetAllSpawnResourcesInLevelByTypeAndLevelId(resourceType, GameMode, levelId);
	}

	public int GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, GAMEMODE gameMode, int levelId)
	{
		List<SpawnResourceData> value;
		if (gameMode != GAMEMODE.NONE && _campaignSpawnedResources.TryGetValue(gameMode, out value))
		{
			List<SpawnResourceData> list = value.FindAll((SpawnResourceData x) => x.LevelID == levelId && x.ResourceToSpawn.TypeResource == resourceType);
			return list.Count;
		}
		return 0;
	}

	public int GetAllSpawnResourcesInLevelByType(GameResourcesManager.ResourceType resourceType)
	{
		return GetAllSpawnResourcesInLevelByType(resourceType, GameMode);
	}

	public int GetAllSpawnResourcesInLevelByType(GameResourcesManager.ResourceType resourceType, GAMEMODE gameMode)
	{
		List<SpawnResourceData> value;
		if (_campaignSpawnedResources.TryGetValue(gameMode, out value))
		{
			List<SpawnResourceData> list = value.FindAll((SpawnResourceData x) => x.LevelID == UserState.Instance.GetCurrentCampaign().CurrentLevel && x.ResourceToSpawn.TypeResource == resourceType);
			return list.Count;
		}
		return 0;
	}

	public RankingData GetRankingData()
	{
		return _rankingData;
	}

	public PopupInitialPriorityData GetPriorityPopupData()
	{
		return _priorityPopupData;
	}

	public MPTournaments GetTournaments()
	{
		return _mpTournaments;
	}

	public MPTournamentData GetCurrentTournament()
	{
		return _mpTournaments.GetCurrentTournament();
	}

	public MPTournamentData GetPreviousTournament()
	{
		return _mpTournaments.GetPreviousTournament();
	}

	public bool IsAnyTournamentActive()
	{
		return _mpTournaments.IsAnyTournamentActive();
	}

	public float GetCurrentTournamentTimeRemainingSinceLogin()
	{
		return _mpTournaments.GetCurrentTournamentTimeRemainingFromLogin();
	}

	public float GetNextTournamentTimeRemaining()
	{
		return _mpTournaments.GetNextTournamentTime();
	}

	public float UpdateCurrentTournamentTimeRemainingSinceLogin()
	{
		return _mpTournaments.UpdateTournamentTimeRemainingFromLogin();
	}

	public void UpdateCurrentTournamentTimeRemainingSinceLoginWithTime(float time)
	{
		_mpTournaments.UpdateTournamentTimeRemainingFromLoginWithTime(time);
	}

	public void SetCurrentTournament(string tournamentId, float timeRemaining)
	{
		_mpTournaments.SetCurrentTournament(tournamentId, timeRemaining);
	}

	public void SetPreviousTournament(string tournamentId)
	{
		_mpTournaments.SetPreviousTournament(tournamentId);
	}

	public void SetNextTournament(string tournamentId)
	{
		_mpTournaments.SetNextTournament(tournamentId);
	}

	public MPTournamentCategory GetCurrentTournamentCategory(MPCategory category)
	{
		MPTournamentData currentTournament = GetCurrentTournament();
		if (currentTournament == null)
		{
			return null;
		}
		MPTournamentCategory value = null;
		currentTournament.Categories.TryGetValue(category, out value);
		return value;
	}

	public MPTournamentGoals GetTournamentsGoals()
	{
		MPTournaments tournaments = GetTournaments();
		return tournaments.Goals;
	}

	public MPTournamentGoalData GetTournamentsGoalsById(string id)
	{
		MPTournaments tournaments = GetTournaments();
		return tournaments.Goals.GetGoalData(id);
	}

	public void UpdateTournamentGoalProgress(string id, int addProgress = 0, NetworkBoosterType boosterType = NetworkBoosterType.NONE)
	{
		MPTournamentGoalData goalData = GetTournamentsGoals().GetGoalData(id);
		if (goalData != null && goalData.IsActive)
		{
			if (addProgress == 0)
			{
				goalData.GoalProgress = 0;
			}
			else if (!goalData.Achieved(UserState.Instance.CurrentTournamentCategoryType))
			{
				goalData.AddProgress(UserState.Instance.CurrentTournamentCategoryType, addProgress, boosterType);
			}
		}
	}

	public void ResetAllGoals()
	{
		MPTournaments tournaments = GetTournaments();
		tournaments.Goals.ResetAllGoals();
	}

	public void InitializeTournamentGoalProgress(string id, int Progress = 0)
	{
		MPTournaments tournaments = GetTournaments();
		tournaments.Goals.InitializeTournamentGoalByBackend(id, Progress);
	}

	public DLFriends GetDLFriendsData()
	{
		return _friendsData;
	}

	public BotData GetRandomBotData(MPCategory category)
	{
		List<BotData> list = null;
		if (category == MPCategory.NONE)
		{
			list = _botData["default"];
		}
		else
		{
			string key = category.ToString().ToLower();
			list = ((!_botData.ContainsKey(key)) ? _botData["default"] : _botData[key]);
		}
		int num = 0;
		foreach (BotData item in list)
		{
			num += item.Chance;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		foreach (BotData item2 in list)
		{
			if (num2 < item2.Chance)
			{
				return item2;
			}
			num2 -= item2.Chance;
		}
		return null;
	}

	public BotData GetRandomBotSinglePlayerData()
	{
		int maxLevel = UserState.Instance.MaxLevelReachedAnyEpisode;
		List<BotData> list = _botData["default"].FindAll((BotData x) => x.Chance <= maxLevel);
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count - 1);
			return list[index];
		}
		return null;
	}

	public SpecialSkillData GetSpecialSkillByDragonId(int dragonId)
	{
		return GetSpecialSkillById(GetDragonById(dragonId).SpecialSkillId);
	}

	public SpecialSkillData GetSpecialSkillById(int id)
	{
		if (_specialSkills.ContainsKey(id))
		{
			return _specialSkills[id];
		}
		return null;
	}

	public SpecialSkillData GetSpecialSkillByName(string name)
	{
		foreach (SpecialSkillData value in _specialSkills.Values)
		{
			if (value.Name == name)
			{
				return value;
			}
		}
		return null;
	}

	public List<DragonData> GetDragonsWithSkill(SpecialSkillData skd)
	{
		List<DragonData> list = new List<DragonData>();
		foreach (DragonData value in _dragons.Values)
		{
			if (value.SpecialSkillId == skd.Id)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<GachaRewardListData> GetGachaRewardList()
	{
		return _gachaRewardsList.GetFreeGachaRewards();
	}

	public List<GachaRewardData> GetGachaReward()
	{
		return _gachaRewards.GetFreeGachaRewards();
	}

	public DialogsLevelBossesData GetDialogIntro(int id)
	{
		if (_dialogsLevelEpisodeBossesData == null || !_dialogsLevelEpisodeBossesData.ContainsKey(id))
		{
			return null;
		}
		return _dialogsLevelEpisodeBossesData[id];
	}

	public DialogsLevelBossesData GetDialogBossByLevel(int id)
	{
		GAMEMODE gameMode = GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			if (_dialogsLevelEpisodeBossesData == null || !_dialogsLevelEpisodeBossesData.ContainsKey(id))
			{
				return null;
			}
			return _dialogsLevelEpisodeBossesData[id];
		}
		return null;
	}

	public string GetRandomIngameTip()
	{
		return _inGameTipsData[UnityEngine.Random.Range(0, _inGameTipsData.Count - 1)].Tip;
	}

	public List<GameModeData> GetGameModes()
	{
		return _gameModesData;
	}

	public GameModeData GetGameMode(GAMEMODE mode)
	{
		return _gameModesData.Find((GameModeData x) => x.Type == mode);
	}

	private Dictionary<int, RewardRoomData> GetRewardRoom()
	{
		GAMEMODE gameMode = GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			return _rewardRoomsEpisodesData;
		}
		return null;
	}

	public RewardRoomData GetEpisodeRewardRoomByLevelId(int levelId)
	{
		if (_rewardRoomsEpisodesData.ContainsKey(levelId))
		{
			return _rewardRoomsEpisodesData[levelId];
		}
		return null;
	}

	public RewardRoomData GetRewardRoomByLevelId(GAMEMODE gameMode, int levelId)
	{
		if (gameMode == GAMEMODE.EPISODE && _rewardRoomsEpisodesData.ContainsKey(levelId))
		{
			return _rewardRoomsEpisodesData[levelId];
		}
		return null;
	}

	public string GetAchivementId(Achievement typeAchivement)
	{
		foreach (KeyValuePair<string, AchievementData> achivementsDatum in _achivementsData)
		{
			if (typeAchivement == achivementsDatum.Value.AchievementType)
			{
				return achivementsDatum.Value.IdAchievementAndroid;
			}
		}
		return string.Empty;
	}

	public KeyValuePair<int, int> GetEpisodeLevelFromID(int idLevel)
	{
		LevelData anyLevelById = GetAnyLevelById(GAMEMODE.EPISODE, idLevel);
		while (anyLevelById == null && idLevel > 1)
		{
			idLevel--;
			anyLevelById = GetAnyLevelById(GAMEMODE.EPISODE, idLevel);
		}
		if (anyLevelById == null)
		{
			return new KeyValuePair<int, int>(1, 1);
		}
		int lvlworld = anyLevelById.lvlworld;
		int nodeId = anyLevelById.NodeId;
		return new KeyValuePair<int, int>(lvlworld, nodeId);
	}

	public bool ExistAnyRewardRoomActived()
	{
		Dictionary<int, RewardRoomData> rewardRoom = GetRewardRoom();
		if (rewardRoom == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, RewardRoomData> item in rewardRoom)
		{
			if (!UserState.Instance.GetEpisodeLevelUserStateByAnyId(item.Key).IsComplete)
			{
				return true;
			}
		}
		return false;
	}

	public RewardRoomData GetRewardRoomByLevel(int level)
	{
		Dictionary<int, RewardRoomData> rewardRoom = GetRewardRoom();
		if (rewardRoom == null || !rewardRoom.ContainsKey(level))
		{
			return null;
		}
		return rewardRoom[level];
	}

	public RewardRoomData GetRewardRoomByIdRoom(int idRoom)
	{
		Dictionary<int, RewardRoomData> rewardRoom = GetRewardRoom();
		if (rewardRoom == null)
		{
			return null;
		}
		for (int i = 0; i < rewardRoom.Count; i++)
		{
			if (rewardRoom[i].IdRoom == idRoom)
			{
				return rewardRoom[i];
			}
		}
		return null;
	}

	public bool IsRewardRoom(int level)
	{
		return GameMode == GAMEMODE.EPISODE && GetRewardRoomByLevel(level) != null;
	}

	public GameplayElementsValues.EnemyValues GetEnemyValues(GAMEMODE gameMode, int level, string enemyIdentifier, string enemyName)
	{
		return _gameplayElementValues.GetEnemyValues(gameMode, level, enemyIdentifier, enemyName);
	}

	public GameplayElementsValues.TrapValues GetTrapValues(GAMEMODE gameMode, int level, string trapIdentifier, string trapName)
	{
		return _gameplayElementValues.GetTrapValues(gameMode, level, trapIdentifier, trapName);
	}

	public string GetEpisodeThatUnlocksDragon(int idDragon)
	{
		foreach (KeyValuePair<string, CampaignPhaseData> episode in _episodes)
		{
			if (episode.Value.DragonUnlocked == idDragon)
			{
				return episode.Value.Name;
			}
		}
		return "X";
	}

	public bool GetDragonToUnlockInGameMode(GAMEMODE gamemode, int dragonId, bool anyDragon = false)
	{
		Dictionary<string, CampaignPhaseData> campaigns = GetCampaigns(gamemode);
		foreach (KeyValuePair<string, CampaignPhaseData> item in campaigns)
		{
			if (dragonId == item.Value.DragonUnlocked && !anyDragon)
			{
				return true;
			}
			if (anyDragon && item.Value.DragonUnlocked > 0)
			{
				return true;
			}
		}
		return false;
	}

	public DragonData GetDragonToUnlockInCampaign(CampaignPhaseData campaigData)
	{
		DragonData result = null;
		if (campaigData != null && campaigData.DragonUnlocked != -1)
		{
			result = GetDragonById(campaigData.DragonUnlocked);
		}
		return result;
	}

	public bool HasDragonToUnlockInCampaign(CampaignPhaseData campaigData)
	{
		bool result = false;
		if (campaigData != null)
		{
			result = campaigData.DragonUnlocked != -1;
		}
		return result;
	}

	public List<string> GetTestLevels()
	{
		return _testLevels;
	}

	public NavigationUIData GetNavigationUIData(string typeUI, string row, bool canContains = false)
	{
		foreach (KeyValuePair<string, List<NavigationUIData>> navigationUIDatum in _navigationUIData)
		{
			if (!typeUI.Equals(navigationUIDatum.Key))
			{
				continue;
			}
			for (int i = 0; i < navigationUIDatum.Value.Count; i++)
			{
				if (navigationUIDatum.Value[i].NameButton.Equals(row) || (canContains && row.Contains(navigationUIDatum.Value[i].NameButton)))
				{
					return navigationUIDatum.Value[i];
				}
			}
		}
		return null;
	}

	public ContainerGamePadData GetContainerGamePadData()
	{
		return _gamePads;
	}

	public VideoAdsData GetVideoAdsData()
	{
		return _videoAds;
	}

	public Dictionary<int, ResourceData> GetVideoAdsLevelRewards()
	{
		return _videoAdsLevelReward;
	}

	public bool MultiplayerDeactivated()
	{
		GlobalData globalByKey = Instance.GetGlobalByKey("deactivate_multiplayer");
		return globalByKey != null && globalByKey.Value.ToBool();
	}

	public bool RankingDeactivated()
	{
		GlobalData globalByKey = Instance.GetGlobalByKey("deactivate_ranking");
		return globalByKey != null && globalByKey.Value.ToBool();
	}

	public OfferWallData GetOfferWallData()
	{
		return _offerWall;
	}

	public bool IsOfferWallEnabled()
	{
		OfferWallData offerWallData = GetOfferWallData();
		if (offerWallData != null)
		{
			return offerWallData.Enable;
		}
		return false;
	}

	public bool ShowCinematicScene(string episode, int levelId, ref string sceneName)
	{
		for (int i = 0; i < _cinematicsData.Count; i++)
		{
			if (_cinematicsData[i].EpisodeId == episode && _cinematicsData[i].IdLevel == levelId && !NodeMapHelper.LevelIsComplete(levelId))
			{
				sceneName = _cinematicsData[i].SceneName;
				return true;
			}
		}
		return false;
	}
}
