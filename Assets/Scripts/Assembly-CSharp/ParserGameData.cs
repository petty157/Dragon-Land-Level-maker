using System;
using System.Collections.Generic;
using System.Linq;
using SocialPoint.Attributes;
using UnityEngine;

public class ParserGameData
{
	private static readonly string ValueRewardMicro = "value";

	private static readonly string RewardMicro = "reward";

	private static readonly string RewardNodeMicro = "node_id";

	private static readonly string GoldAmountMicro = "base_gold_amount";

	private static readonly string levelDifficultyKey = "difficulty";

	private static readonly string skillGlide = "glide";

	private static readonly string skillClimb = "climb";

	private static readonly string skillDash = "dash";

	private static readonly string skillStomp = "stomp";

	private static readonly string skillFlap = "flap";

	private static readonly string levelDragonOverrideKey = "dragon_override";

	private static readonly string spawnedResouresEpisodes = "episodes";

	private static readonly string SceneNamesKey = "scene_names";

	private static readonly string campaignIdKey = "id";

	private static readonly string campaignNameKey = "name";

	private static readonly string campaignImageKey = "image";

	private static readonly string campaignLevelsIdKey = "levels_id";

	private static readonly string campaignNodemapIdKey = "nodemap";

	private static readonly string campaingNextKey = "campaign_next";

	private static readonly string campaignDragonRequiredKey = "dragon_required";

	private static readonly string campaignDragonUnlockedKey = "dragon_unlocked";

	private static readonly string campaignUnlockedByDefaultKey = "unlock_by_default";

	private static readonly string campaignAvailableKey = "available";

	private static readonly string campaignVisibleKey = "visible";

	private static readonly string campaignRewardKey = "reward";

	private static readonly string campaignExtraRewardKey = "extra_reward";

	private static readonly string campaignCardNameKey = "card_name";

	private static readonly string campaignGameModeToUnlockKey = "unlock_gamemode";

	private static readonly string campaignOrderKey = "order";

	private static readonly string campaignDragonUnlockedLevelKey = "dragon_unlocked_level";

	private static readonly string campaignBossRequiredCrystals = "boss_required_crystals";

	private static readonly string campaignIsPremiumEpisodesKey = "is_premium";

	private static readonly string campaignCostPremiumEpisodesKey = "cost_premium_episodes";

	private static readonly string campaignInfoPremiumEpisodesKey = "info_premium_episodes";

	private static readonly string campaignColorCrystalsKey = "crystal_color";

	private static readonly string campaignShowCinematicNodeMapKey = "show_cinematic_nodemap";

	private static readonly string levelIdKey = "lvl";

	private static readonly string levelRequirementKey = "lvlRequirement";

	private static readonly string levelWorldKey = "lvlWorld";

	private static readonly string levelNextKey = "lvlNext";

	private static readonly string levelDownloadPriorityKey = "download_priority";

	private static readonly string levelAlwaysDownloadKey = "always_download";

	private static readonly string levelMainPathNodeKey = "main_path";

	private static readonly string levelStartNodeKey = "start_node";

	private static readonly string levelUnlockByDefaultKey = "unlock_by_default";

	private static readonly string levelNodeIdKey = "node";

	private static readonly string levelNameKey = "name";

	private static readonly string levelSceneNameKey = "scene_name";

	private static readonly string levelCampaignIdKey = "campaign_id";

	private static readonly string levelElement3DKey = "nodemap_element3d";

	private static readonly string thumbnailKey = "thumbnail";

	private static readonly string minLevelReqKey = "min_level_req";

	private static readonly string maxLevelReqKey = "max_level_req";

	private static readonly string levelLearnGlideKey = "learn_glide";

	private static readonly string levelLearnAttackKey = "learn_attack";

	private static readonly string levelTimeLimitKey = "time_limit";

	private static readonly string levelTimeLimitAlertKey = "time_limit_alert";

	private static readonly string levelFirstFunnelKey = "first_funnel";

	private static readonly string levelGoal1Key = "goal1";

	private static readonly string levelGoal2Key = "goal2";

	private static readonly string levelGoal3Key = "goal3";

	private static readonly string levelGoalTitleKey = "goal_title";

	private static readonly string levelGameTypeKey = "level_game_type";

	private static readonly string levelInmortalKey = "inmortal";

	private static readonly string levelLastVersionRequiredKey = "last_version_required";

	private static readonly string levelMusicTrackKey = "music_track";

	private static readonly string levelCategoryKey = "tournament_categ";

	private static readonly string levelKeysRequiredKey = "keys_required";

	private static readonly string levelDragonRequirementsKey = "requirements";

	private static readonly string levelDragonStatKey = "stat";

	private static readonly string levelStatValueKey = "value";

	private static readonly string levelSkillValueKey = "skill";

	private static readonly string levelDragonKey = "dragon";

	private static readonly string levelDragonStatMandatoryKey = "mandatory";

	private static readonly string levelAvailableKey = "available";

	private static readonly string levelInDangertryTimeKey = "in_danger_try_time";

	private static readonly string levelMinFailedInARowKey = "min_failed_in_a_row";

	private static readonly string episodeIdNodeKey = "episode_id";

	private static readonly string levelIdNodeKey = "old_level_id";

	private static readonly string levelUpdatedIdNodeKey = "new_level_id";

	private static readonly string actionNodeKey = "action";

	private static readonly string typeLevelNodeKey = "type_level";

	private static readonly string resourceTypeKey = "type";

	private static readonly string resourceLocalSingularKey = "localization_string_singular";

	private static readonly string resourceLocalPluralKey = "localization_string_plural";

	private static readonly string resourcePrefabKey = "prefab";

	private static readonly string resourcePrefabUIKey = "prefab_ui";

	private static readonly string resourcePrefabGachaKey = "prefab_gacha";

	private static readonly string resourceIconResourceKey = "icon_resource";

	private static readonly string resourceLocalScaleKey = "ingame_localScale";

	private static readonly string resourceUseLabelKey = "ingame_useLabelWhenCatch";

	private static readonly string collectableItemLevelIdLevelKey = "lvlId";

	private static readonly string collectableItemLevelIdKey = "collectableItemId";

	private static readonly string collectableItemLevelSpawnPointKey = "spawnPoint";

	private static readonly string episodeSpawnedElementsLevelIDKey = "level_id";

	private static readonly string episodeSpawnedElementsResourceIDKey = "resource_id";

	private static readonly string episodeSpawnedElementsResourceKey = "resource";

	private static readonly string collectableIdKey = "id";

	private static readonly string collectableTypeKey = "type";

	private static readonly string collectablePrefabKey = "prefab";

	private static readonly string collectableSpriteEnabledKey = "2DSpriteEnabled";

	private static readonly string collectableSpriteDisabledKey = "2DSpriteDisabled";

	private static readonly string collectableWorldKey = "world";

	private static readonly string dragonIdKey = "id";

	private static readonly string dragonNameKey = "name";

	private static readonly string dragonCampaignKey = "campaign_id";

	private static readonly string dragonAvailableKey = "available";

	private static readonly string dragonBundleKey = "bundle";

	private static readonly string dragonPrefabNameKey = "prefab_name";

	private static readonly string dragonPreafbaNameMultiplayerKey = "prefab_name_multiplayer";

	private static readonly string dragonPrefabNameGUIKey = "prefab_gui_name";

	private static readonly string dragonImageKey = "dragon_image";

	private static readonly string dragonAttackDurationKey = "special_attack_duration";

	private static readonly string dragonAttackCooldownKey = "special_attack_cooldown";

	private static readonly string dragonElementsKey = "elements";

	private static readonly string dragonCostKey = "cost";

	private static readonly string dragonMaxLevelKey = "max_level";

	private static readonly string dragonStartLevelKey = "start_level";

	private static readonly string dragonSkillKey = "skill";

	private static readonly string dragonSkillKeyMultiplayer = "skill_mp";

	private static readonly string dragonSkinKey = "skin_selected";

	private static readonly string dragonStatGoldKey = "stat_gold";

	private static readonly string dragonStatAttackNumberKey = "stat_attack_number";

	private static readonly string dragonStatBoosterDurationKey = "stat_booster_duration";

	private static readonly string dragonStatSpeedKey = "stat_speed";

	private static readonly string dragonCoomingSoonKey = "coming_soon";

	private static readonly string dragonAttackName = "special_attack_name";

	private static readonly string dragonAttackIcon = "special_attack_icon";

	private static readonly string dragonAttackDescription = "special_attack_description";

	private static readonly string dragonScale2D = "scale_2d";

	private static readonly string dragonSpecialSkillKey = "special_skill";

	private static readonly string dragonTierKey = "tier";

	private static readonly string dragonBaseStatsKey = "base_stat";

	private static readonly string dragonStatByLevelKey = "stat_by_level";

	private static readonly string dragonStatByUpgradeKey = "stat_by_upgrade";

	private static readonly string dragonLifeKey = "life";

	private static readonly string dragonAttackDMGKey = "attack_dmg";

	private static readonly string dragonShopOrderKey = "shop_order";

	private static readonly string dragonIsPremiumKey = "is_premium";

	private static readonly string levelToOverrideDragonKey = "level_id";

	private static readonly string dragonIdOverrideKey = "dragon_override_id";

	private static readonly string dragonSkinDragonIdKey = "dragon_id";

	private static readonly string dragonSkinSkinIdKey = "skin_id";

	private static readonly string dragonSkinCostKey = "cost";

	private static readonly string dragonSkinEffectKey = "effect";

	private static readonly string dragonSkinPrefabKey = "prefab";

	private static readonly string dragonSkinTextureKey = "texture";

	private static readonly string dragonSkinShaderKey = "shader";

	private static readonly string dragonSkinSecondaryTextureKey = "secondary_texture";

	private static readonly string dragonSkinThumbKey = "thumb";

	private static readonly string dragonSkinNameKey = "name";

	private static readonly string dragonSkinIdUniqueKey = "skin_id_unique";

	private static readonly string dragonSkinTierKey = "tier";

	private static readonly string overBrightKey = "over_bright";

	private static readonly string reflectionAmountKey = "reflection_amount";

	private static readonly string secondaryShaderKey = "secondary_shader";

	private static readonly string inStoreKey = "in_store";

	private static readonly string dragonUpgradeLevelKey = "level";

	private static readonly string dragonUpgradeCostKey = "cost";

	private static readonly string dragonCapTierKey = "dragon_tier";

	private static readonly string MaxLevelKey = "max_level";

	private static readonly string TierUpgradeKey = "upgrade_time";

	private static readonly string UpgradeCostKey = "upgrade_cost";

	private static readonly string elementIdKey = "id";

	private static readonly string elementTypeKey = "type";

	private static readonly string elementPrefabGUIKey = "prefabGUI";

	private static readonly string elementPrefabKey = "prefabInGame";

	private static readonly string itemIdKey = "id";

	private static readonly string itemOrderKey = "order";

	private static readonly string itemNameKey = "name";

	private static readonly string itemPrefabKey = "prefab_name";

	private static readonly string itemPrefabGUIKey = "prefab_gui_name";

	private static readonly string itemSpriteNameKey = "sprite_name";

	private static readonly string itemCoinKey = "coins_items";

	private static readonly string itemGemKey = "gems_items";

	private static readonly string itemShopKey = "in_shop";

	private static readonly string itemCanStoreKey = "can_store";

	private static readonly string itemTypeKey = "type";

	private static readonly string itemCategoryKey = "category";

	private static readonly string itemPriorityKey = "priority";

	private static readonly string itemDurationKey = "duration_secs";

	private static readonly string itemSpeedMultiKey = "speed_mult";

	private static readonly string itemJumpMultiKey = "jump_mult";

	private static readonly string itemExtraDurationKey = "extra_duration_secs";

	private static readonly string itemExtraSpeedMultiKey = "extra_speed_mult";

	private static readonly string itemExtraJumpMultiKey = "extra_jump_mult";

	private static readonly string itemShowOnStorageKey = "show_always_on_storage";

	private static readonly string iapIdKey = "id";

	private static readonly string iapNameKey = "name";

	private static readonly string iapIdIAPKey = "iap_id";

	private static readonly string iapGemKey = "gems";

	private static readonly string iapGoldKey = "gold";

	private static readonly string iapImageKey = "image_name";

	private static readonly string iapExtraInfoKey = "extra_info";

	private static readonly string iapPayedPurchase = "paid_purchase";

	private static readonly string iapCostResource = "cost_resource";

	private static readonly string iapShow = "show";

	private static readonly string iapInGame = "in_game";

	private static readonly string iapVideoAd = "video_ad";

	private static readonly string iapShopOfferType = "shop_offer_type";

	private static readonly string iapBaseId = "base_iap_id";

	private static readonly string renderDeviceKey = "device";

	private static readonly string renderFrameRateKey = "target_framerate";

	private static readonly string renderFixedTimestepKey = "fixed_timestep";

	private static readonly string renderFixedTimestepConstKey = "fixed_timestep_const";

	private static readonly string renderHD = "hd";

	private static readonly string renderProcessorKey = "processor";

	private static readonly string dpiKey = "dpi";

	private static readonly string percResolutionKey = "perc_Resolution";

	private static readonly string renderDeviceEnemyCullingKey = "enemy";

	private static readonly string renderDevicePlatformCullingKey = "platform";

	private static readonly string renderDeviceShadowCullingKey = "shadow";

	private static readonly string renderDeviceParticleCullingKey = "particles";

	private static readonly string renderDeviceScreenShotQualityKey = "screenshot_quality";

	private static readonly string renderGraphicMemory = "graphic_memory";

	private static readonly string renderTextureQuality = "texture_quality";

	private static readonly string gachaListIDKey = "id";

	private static readonly string gachaListIconKey = "icon";

	private static readonly string gachaListAmountKey = "amount";

	private static readonly string gachaListResourceKey = "resource";

	private static readonly string gachaIDKey = "id";

	private static readonly string gachaChanceKey = "chance";

	private static readonly string gachaRewardKey = "reward";

	private static readonly string gachaPremiumKey = "premium";

	private static readonly string gachaCostKey = "cost";

	private static readonly string gachaListNodeIDKey = "node_id";

	private static readonly string gachaListRewardFreeKey = "reward_free";

	private static readonly string ingameIDKey = "id";

	private static readonly string ingameTipKey = "tip";

	private static readonly string gmIDKey = "id";

	private static readonly string gmTypeKey = "type";

	private static readonly string gmShowInLobby = "show_in_lobby";

	private static readonly string gmComingSoon = "coming_soon";

	private static readonly string gmOrder = "order_in_lobby";

	private static readonly string gmCard = "card_img";

	private static readonly string gmGameState = "has_game_state";

	private static readonly string rewardRoomIdKey = "room_id";

	private static readonly string rewardRoomLevelIdKey = "level_id";

	private static readonly string rewardRoomChestAvailableKey = "chest_available";

	private static readonly string rewardsRoomRewardKey = "rewards";

	private static readonly string globalNameKey = "name";

	private static readonly string globalValueKey = "value";

	private static readonly string idKey = "id";

	private static readonly string dialogsKey = "dialogs";

	private static readonly string prefabBossKey = "prefab_boss";

	private static readonly string scaleBossGUI = "scale_boss_gui";

	private static readonly string goalIdKey = "id";

	private static readonly string goalTextKey = "text";

	private static readonly string goalSpriteKey = "sprite";

	private static readonly string assetBundleNameKey = "name";

	private static readonly string assetBundlePrefixKey = "prefix";

	private static readonly string assetBundleParentKey = "parent";

	private static readonly string assetBundleVersionKey = "version";

	private static readonly string assetBundlePackageVersionKey = "package_version";

	private static readonly string assetBundleSizeKey = "size";

	private static readonly string assetBundleConfigStaticsIntKey = "statics_int";

	private static readonly string assetBundleConfigStaticsProdIosKey = "statics_prod_ios";

	private static readonly string assetBundleConfigStaticsProdAndroidKey = "statics_prod_android";

	private static readonly string assetBundleConfigExpirationDelayKey = "expiration_delay";

	private static readonly string notificationsIdKey = "id";

	private static readonly string notificationsTextIdKey = "tid";

	private static readonly string notificationsTimeKey = "ExtraTime";

	private static readonly string notificationsEnabledKey = "enabled";

	private static readonly string notificationTidTitleKey = "tid_title";

	private static readonly string mpRewardRankingKey = "ranking";

	private static readonly string mpRewardRewardKey = "reward";

	private static readonly string mpRewardPointsKey = "points";

	private static readonly string mpRewardGemsKey = "perc_gems";

	private static readonly string tutorialIdKey = "tutorial_id";

	private static readonly string tutorialStepIdKey = "step_id";

	private static readonly string tutorialNextStepIdKey = "next_step_id";

	private static readonly string tutorialfunnelIdKey = "funnel_id";

	private static readonly string tutorialtextKey = "text";

	private static readonly string tutorialRotationKey = "rotation";

	private static readonly string tutorialWaitingTimeBeforeAppar = "waiting_time_before_appear";

	private static readonly string nametutorialToPointKey = "name_element_to_point";

	private static readonly string nametutorialClassKey = "name_class";

	private static readonly string parametersTutorialKey = "parameters";

	private static readonly string blockingTutorialKey = "blocking";

	private static readonly string positionTutorialArrowKey = "position_arrow";

	private static readonly string typePositionTutorialMentorKey = "type_position_mentor";

	private static readonly string offsetPositionTutorialMentorKey = "offset_position_mentor";

	private static readonly string rootTutorialKey = "root_tutorial";

	private static readonly string typeTutorialKey = "type_tutorial";

	private static readonly string tutorialEnabledKey = "tutorial_enabled";

	private static readonly string tutorialShowMentorKey = "show_mentor";

	private static readonly string tutorialIdConfigKey = "id_config_tutorial";

	private static readonly string tutorialIdRootConfigKey = "id_root_tutorial";

	private static readonly string typeTutorialConfigKey = "type_tutorial";

	private static readonly string botDataChance = "chance";

	private static readonly string botDataBoosterMin = "booster_time_min";

	private static readonly string botDataBoosterMax = "booster_time_max";

	private static readonly string botDataPathNormal = "path_normal_chance";

	private static readonly string botDataPathBooster = "path_booster_chance";

	private static readonly string botDataMinLevel = "min_level";

	private static readonly string botDataMaxLevel = "max_level";

	private static readonly string popupPriorityType = "popup_type";

	private static readonly string popupPriority = "priority";

	private static readonly string statLevelKey = "level";

	private static readonly string statCostKey = "cost";

	private static readonly string statPercentKey = "percent";

	private static readonly string experienceKey = "experience";

	private static readonly string potionIdKey = "id";

	private static readonly string potionNameKey = "name";

	private static readonly string potionExperienceKey = "experience";

	private static readonly string potionImageKey = "image";

	private static readonly string potionPrefabKey = "prefab";

	private static readonly string potionCostKey = "cost";

	private static readonly string potionInShopKey = "in_shop";

	private static readonly string potionPrefabGUIKey = "prefab_gui";

	private static readonly string potionResourceImageGUIKey = "resource_image";

	private static readonly string gpXpIdKey = "id";

	private static readonly string gpXpExpKey = "experience";

	private static readonly string GamePlayBaseValuesEnemiesTab = "enemies";

	private static readonly string GamePlayBaseValuesTrapsTab = "traps";

	private static readonly string GamePlayBaseValuesEnemy = "enemy";

	private static readonly string GamePlayBaseValuesTrap = "trap";

	private static readonly string GamePlayBaseValuesHealth = "health";

	private static readonly string GamePlayBaseValuesDamage = "damage";

	private static readonly string GamePlayEpisodeBalancingTab = "episodes";

	private static readonly string CampaignBalancingLevelKey = "level";

	private static readonly string CampaignBalancingEnemyHelathKey = "enemy_health";

	private static readonly string CampaignBalancingEnemyDamageKey = "enemy_damage";

	private static readonly string CampaignBalancingTrapDamageKey = "trap_damage";

	private static readonly string CampaignDifficulty = "difficulty";

	private static readonly string CampaignBalancingEnemiesSpecificKey = "enemies_specific";

	private static readonly string CampaignBalancingTrapsSpecificKey = "traps_specific";

	private static readonly string nameButtonKey = "name_button";

	private static readonly string leftKey = "left";

	private static readonly string rightKey = "right";

	private static readonly string upKey = "up";

	private static readonly string downKey = "down";

	private static readonly string genericKey = "generic";

	private static readonly string nameButtonNoGenericKey = "name_no_generic_button";

	private static readonly string typeButtonKey = "type_button";

	private static readonly string firsClickableKey = "first_clickable";

	private static readonly string typeHightLightKey = "type_highlight";

	private static readonly string offsetXScrollKey = "offset_x_scroll";

	private static readonly string scalefactorhighlightKey = "scale_factor_hightlight";

	private static readonly string rotationArrowKey = "rotation_arrow";

	private static readonly string AchivementIdKey = "achievement_id";

	private static readonly string AchivementTypeKey = "achievement_type";

	private static readonly string AchievementIOSKey = "achievement_ios";

	private static readonly string AchievementAndroidKey = "achievement_android";

	private static readonly string CDBEnabledIdKey = "enabled";

	private static readonly string CDBResourceKey = "resource";

	private static readonly string CDBNormalReplacementKey = "normal_replacement_percentage";

	private static readonly string CDBInDangerReplacementKey = "in_danger_replacement_percentage";

	private static readonly string CDBMinNodeToEnableFeatureKey = "min_node_to_enable_feature";

	private static readonly string videoAdsEnableKey = "enable";

	private static readonly string videoLevelRequirementResourceKey = "lvlRequirementResource";

	private static readonly string videoAdsMinLiveRequiredKey = "min_live_required";

	private static readonly string videoAdsMaxDailyLiveKey = "max_daily_live";

	private static readonly string videoAdsCooldownLiveKey = "cooldown_live";

	private static readonly string videoAdsRewardLiveKey = "reward_live";

	private static readonly string videoAdsCooldownResourcesKey = "cooldown_resources";

	private static readonly string videoAdsVariabilityGoldKey = "variability_gold";

	private static readonly string videoAdsRewardResourcesKey = "reward_resources";

	private static readonly string videoAdsShowAtLobbyKey = "show_at_lobby";

	private static readonly string videoAdsShowAtNodemap = "show_at_nodemap";

	private static readonly string videoAdLevelRewardIdKey = "node_id";

	private static readonly string videoAdLevelRewardKey = "reward";

	private static readonly string AndroidOffferWallEnableKey = "enable_for_android";

	private static readonly string IOSOffferWallEnableKey = "enable_for_ios";

	private static readonly string idGamePadKey = "id";

	private static readonly string typeGamePadKey = "type_key";

	private static readonly string typeSecondaryGamePadKey = "type_secondary_key";

	private static readonly string isJoystickKey = "is_joystick";

	private static readonly string offerActive = "active";

	private static readonly string offerIDPackOffered = "id_pack_offered";

	private static readonly string offerOfferCost = "offer_cost";

	private static readonly string offerImageName = "offer_image_name";

	private static readonly string offerDiscount = "discount_number";

	private static readonly string offerDuration = "offer_duration";

	private static readonly string offerCooldown = "offer_cooldown";

	private static readonly string offerShowShop = "show_offer_at_shop";

	private static readonly string offerShowLobby = "show_offer_at_lobby";

	private static readonly string offerUnlockNode = "unlock_node";

	private static readonly string offerUnlockSession = "unlock_session";

	private static readonly string offerActiveRevive = "active_revive";

	private static readonly string offerActiveEvolve = "active_evolve";

	private static readonly string offerActiveEvolveClose = "active_evolve_close";

	private static readonly string offerActiveBoostStats = "active_boost_stats";

	private static readonly string offerActiveBoostStatsClose = "active_boost_stats_close";

	private static readonly string offerActiveBuyLivesPopup = "active_buy_lives_popup";

	private static readonly string offerActiveBuyEnergyPopup = "active_buy_energy_popup";

	private static readonly string offerActiveBuyItems = "active_buy_items";

	private static readonly string offerActiveBuyDragon = "active_buy_dragon";

	private static readonly string offerActiveBuySkin = "active_buy_skin";

	private static readonly string offerActiveBuyEpisode = "active_buy_episode";

	private static readonly string offerActiveBuyEpisodeClose = "active_buy_episode_close";

	private static readonly string offerActiveOnlyNonPayers = "feature_only_for_non_payers";

	private static readonly string idCinematicKey = "id";

	private static readonly string episodeIdCinematicKey = "episode_id";

	private static readonly string levelIdCinematicKey = "level_id";

	private static readonly string sceneNameKey = "scene_name";

	public static AttrDic GetGameDataFromFile()
	{
#if UNITY_EDITOR
		if (DL_LocalGameplayData.Active) throw new InvalidOperationException("Full GameData reads are prohibited during a verified local gameplay session.");
#endif
		return GetJsonFromFile("gamedata").AsDic;
	}

	public static List<MicroRewardData> ParseRewardsMicro(AttrList node, string key)
	{
		List<MicroRewardData> list = new List<MicroRewardData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrDic asDic = enumerator.Current.AsDic;
			MicroRewardData microRewards = GetMicroRewards(asDic.AsDic[key].AsDic);
			list.Add(microRewards);
		}
		enumerator.Dispose();
		return list;
	}

	public static List<MicroRewardGoldValuesData> ParseRewardsGoldMicro(AttrList node)
	{
		List<MicroRewardGoldValuesData> list = new List<MicroRewardGoldValuesData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			MicroRewardGoldValuesData microGoldRewards = GetMicroGoldRewards(enumerator.Current.AsDic);
			list.Add(microGoldRewards);
		}
		enumerator.Dispose();
		return list;
	}

	private static MicroRewardData GetMicroRewards(AttrDic node)
	{
		int checkpoint = node[ValueRewardMicro].AsValue.ToInt();
		ResourceData reward = new ResourceData(node[RewardMicro].AsDic);
		return new MicroRewardData(checkpoint, reward);
	}

	private static MicroRewardGoldValuesData GetMicroGoldRewards(AttrDic node)
	{
		int nodeId = node[RewardNodeMicro].AsValue.ToInt();
		int value = node[GoldAmountMicro].AsValue.ToInt();
		return new MicroRewardGoldValuesData(nodeId, value);
	}

	public static Dictionary<string, CampaignPhaseData> ParseCampaigns(AttrDic node)
	{
		Dictionary<string, CampaignPhaseData> dictionary = new Dictionary<string, CampaignPhaseData>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CampaignPhaseData campaignData = GetCampaignData(asList[i].AsDic);
				dictionary[campaignData.Id] = campaignData;
			}
		}
		return dictionary;
	}

	public static Dictionary<string, Dictionary<int, LevelData>> ParseLevelContainer(AttrDic node)
	{
		Dictionary<string, Dictionary<int, LevelData>> dictionary = new Dictionary<string, Dictionary<int, LevelData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			dictionary.Add(enumerator.Current.Key, ParseLevelList(enumerator.Current.Value.AsList));
		}
		return dictionary;
	}

	public static ContainerLevelData ParseLevelsMicro(AttrDic node)
	{
		Dictionary<string, Dictionary<int, LevelData>> dictionary = new Dictionary<string, Dictionary<int, LevelData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			ParseLevelListMicro(dictionary, enumerator.Current.Value.AsList);
		}
		return new ContainerLevelData(dictionary);
	}

	public static Dictionary<int, LevelData> ParseLevelList(AttrList node)
	{
		Dictionary<int, LevelData> dictionary = new Dictionary<int, LevelData>();
		for (int i = 0; i < node.Count; i++)
		{
			LevelData levelData = GetLevelData(node[i].AsDic);
			dictionary.Add(levelData.Id, levelData);
		}
		return dictionary;
	}

	public static List<UpdateNodesNextVersionData> ParserUpdateNodes(AttrList node)
	{
		List<UpdateNodesNextVersionData> list = new List<UpdateNodesNextVersionData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				UpdateNodesNextVersionData updatedNode = GetUpdatedNode(asList[i].AsDic);
				list.Add(updatedNode);
			}
		}
		return list;
	}

	public static void ParseLevelListMicro(Dictionary<string, Dictionary<int, LevelData>> levelContainer, AttrList node)
	{
		Dictionary<int, LevelData> dictionary = new Dictionary<int, LevelData>();
		Dictionary<int, LevelData> dictionary2 = new Dictionary<int, LevelData>();
		Dictionary<int, LevelData> dictionary3 = new Dictionary<int, LevelData>();
		Dictionary<int, LevelData> dictionary4 = new Dictionary<int, LevelData>();
		for (int i = 0; i < node.Count; i++)
		{
			AttrDic asDic = node[i].AsDic;
			int id = asDic[levelIdKey].AsValue.ToInt();
			string sceneName = asDic[levelSceneNameKey].AsValue.ToString();
			string musicTrack = asDic[levelMusicTrackKey].AsValue.ToString();
			LevelData.Difficulty difficulty = LevelData.Difficulty.NONE;
			try
			{
				try {
					difficulty = (LevelData.Difficulty)(int)Enum.Parse(typeof(LevelData.Difficulty), asDic[levelDifficultyKey].AsValue.ToString(), true);
				} catch (Exception) {
					difficulty = LevelData.Difficulty.EASY;
				}
			}
			catch
			{
			}
			List<LevelData.PlayableSkill> list = new List<LevelData.PlayableSkill>();
			if (asDic[skillGlide].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.GLIDE);
			}
			if (asDic[skillClimb].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.WALL_CLIMB);
			}
			if (asDic[skillDash].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.DASH);
			}
			if (asDic[skillStomp].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.STOMP);
			}
			if (asDic[skillFlap].AsValue.ToBool())
			{
				list.Add(LevelData.PlayableSkill.FLAP_WINGS);
			}
			List<DragonOverrideData> list2 = null;
			AttrList asList = asDic[levelDragonOverrideKey].AsList;
			if (asList != null && asList.Count > 0)
			{
				list2 = new List<DragonOverrideData>();
				for (int j = 0; j < asList.Count; j++)
				{
					list2.Add(new DragonOverrideData(asList[j].AsDic));
				}
			}
			LevelData levelData = new LevelData(id, sceneName, difficulty, LevelData.GameType.MICRO, musicTrack, list, list2);
			switch (difficulty)
			{
			case LevelData.Difficulty.EASY:
				dictionary.Add(levelData.Id, levelData);
				break;
			case LevelData.Difficulty.MEDIUM:
				dictionary2.Add(levelData.Id, levelData);
				break;
			case LevelData.Difficulty.HARD:
				dictionary3.Add(levelData.Id, levelData);
				break;
			case LevelData.Difficulty.EXPERT:
				dictionary4.Add(levelData.Id, levelData);
				break;
			}
		}
		levelContainer.Add(LevelData.Difficulty.EASY.ToString(), dictionary);
		levelContainer.Add(LevelData.Difficulty.MEDIUM.ToString(), dictionary2);
		levelContainer.Add(LevelData.Difficulty.HARD.ToString(), dictionary3);
		levelContainer.Add(LevelData.Difficulty.EXPERT.ToString(), dictionary4);
	}

	public static Dictionary<int, LevelData> ParseLevels(AttrList node)
	{
		Dictionary<int, LevelData> dictionary = new Dictionary<int, LevelData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				LevelData levelData = GetLevelData(asList[i].AsDic);
				dictionary[levelData.Id] = levelData;
			}
		}
		return dictionary;
	}

	public static Dictionary<int, LevelMpData> ParseLevelsMp(AttrList node)
	{
		Dictionary<int, LevelMpData> dictionary = new Dictionary<int, LevelMpData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				LevelMpData levelMpData = GetLevelMpData(asList[i].AsDic);
				dictionary[levelMpData.Id] = levelMpData;
			}
		}
		return dictionary;
	}

	public static Dictionary<GameResourcesManager.ResourceType, GameResourcesData> ParseResourcesContainer(AttrList node)
	{
		Dictionary<GameResourcesManager.ResourceType, GameResourcesData> dictionary = new Dictionary<GameResourcesManager.ResourceType, GameResourcesData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GameResourcesData resourcesData = GetResourcesData(asList[i].AsDic);
				if (resourcesData != null)
				{
					dictionary[resourcesData.ResourceType] = resourcesData;
				}
			}
		}
		return dictionary;
	}

	public static List<CollectableItemsLevelData> ParseCollectableItemsPerLevel(AttrList node)
	{
		List<CollectableItemsLevelData> list = new List<CollectableItemsLevelData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CollectableItemsLevelData collectableItemsPerLevelData = GetCollectableItemsPerLevelData(asList[i].AsDic);
				list.Add(collectableItemsPerLevelData);
			}
		}
		return list;
	}

	public static Dictionary<GAMEMODE, List<SpawnResourceData>> ParseLevelsSpawnedElements(AttrDic node)
	{
		Dictionary<GAMEMODE, List<SpawnResourceData>> dictionary = new Dictionary<GAMEMODE, List<SpawnResourceData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			List<SpawnResourceData> list = new List<SpawnResourceData>();
			AttrList asList = enumerator.Current.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				SpawnResourceData spawnedElements = GetSpawnedElements(asList[i].AsDic);
				list.Add(spawnedElements);
			}
			GAMEMODE gAMEMODE = GAMEMODE.NONE;
			if (enumerator.Current.Key.Equals(spawnedResouresEpisodes))
			{
				gAMEMODE = GAMEMODE.EPISODE;
			}
			else
			{
				Debug.LogWarning("Error parsing spawned objects per level. The key " + enumerator.Current.Key + " doesn't exists");
			}
			if (gAMEMODE != GAMEMODE.NONE)
			{
				dictionary.Add(GAMEMODE.EPISODE, list);
			}
		}
		return dictionary;
	}

	public static Dictionary<int, CollectableItemData> ParseCollectableItems(AttrList node)
	{
		Dictionary<int, CollectableItemData> dictionary = new Dictionary<int, CollectableItemData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CollectableItemData collectableItemsData = GetCollectableItemsData(asList[i].AsDic);
				dictionary[collectableItemsData.Id] = collectableItemsData;
			}
		}
		return dictionary;
	}

	public static Dictionary<int, DragonData> ParseDragons(AttrList node)
	{
		Dictionary<int, DragonData> dictionary = new Dictionary<int, DragonData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				DragonData dragonData = GetDragonData(asList[i].AsDic);
				dictionary[dragonData.Id] = dragonData;
			}
		}
		return dictionary;
	}

	public static List<OverrideDragonsLevelsData> ParseOverrideDragons(AttrList node)
	{
		List<OverrideDragonsLevelsData> list = new List<OverrideDragonsLevelsData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				OverrideDragonsLevelsData dragonOverride = GetDragonOverride(asList[i].AsDic);
				list.Add(dragonOverride);
			}
		}
		return list;
	}

	public static Dictionary<int, List<SkinsDragon>> ParseDragonsSkins(AttrList node)
	{
		Dictionary<int, List<SkinsDragon>> dictionary = new Dictionary<int, List<SkinsDragon>>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				SkinsDragon dragonSkinsData = GetDragonSkinsData(asList[i].AsDic);
				if (dictionary.ContainsKey(dragonSkinsData.DragonID))
				{
					dictionary[dragonSkinsData.DragonID].Add(dragonSkinsData);
					continue;
				}
				dictionary[dragonSkinsData.DragonID] = new List<SkinsDragon> { dragonSkinsData };
			}
		}
		return dictionary;
	}

	public static Dictionary<int, DragonUpgradeCostData> ParseDragonsUpgradeCost(AttrList node)
	{
		Dictionary<int, DragonUpgradeCostData> dictionary = new Dictionary<int, DragonUpgradeCostData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				DragonUpgradeCostData dragonUpgradeCostData = GetDragonUpgradeCostData(asList[i].AsDic);
				dictionary[dragonUpgradeCostData.Level] = dragonUpgradeCostData;
			}
		}
		return dictionary;
	}

	public static List<DragonCapData> ParseCapDragons(AttrList node)
	{
		List<DragonCapData> list = new List<DragonCapData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				DragonCapData capDragons = GetCapDragons(asList[i].AsDic);
				list.Add(capDragons);
			}
		}
		return list;
	}

	public static List<string> ParseTestLevels(AttrList node)
	{
		List<string> list = new List<string>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				string item = asDic[SceneNamesKey].AsValue.ToString();
				list.Add(item);
			}
		}
		return list;
	}

	public static Dictionary<int, TutorialStepData> ParseTutorial(AttrList node)
	{
		Dictionary<int, TutorialStepData> dictionary = new Dictionary<int, TutorialStepData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				TutorialStepData stepData = GetStepData(asList[i].AsDic);
				dictionary.Add(stepData.TutorialId, stepData);
			}
		}
		return dictionary;
	}

	public static Dictionary<int, TutorialConfigData> ParseTutorialsConfig(AttrList node)
	{
		Dictionary<int, TutorialConfigData> dictionary = new Dictionary<int, TutorialConfigData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				TutorialConfigData tutorialConfigData = GetTutorialConfigData(asList[i].AsDic);
				dictionary.Add(tutorialConfigData.IdConfigTutorial, tutorialConfigData);
			}
		}
		return dictionary;
	}

	public static Dictionary<int, ItemData> ParseItems(AttrList node)
	{
		Dictionary<int, ItemData> dictionary = new Dictionary<int, ItemData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				ItemData itemData = GetItemData(asList[i].AsDic);
				dictionary[itemData.Id] = itemData;
			}
		}
		return dictionary;
	}

	public static Dictionary<int, IAPData> ParseIAP(AttrList node)
	{
		Dictionary<int, IAPData> dictionary = new Dictionary<int, IAPData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				IAPData iAPData = GetIAPData(asList[i].AsDic);
				dictionary[iAPData.Id] = iAPData;
			}
		}
		enumerator.Dispose();
		return dictionary;
	}

	public static Dictionary<string, RenderData> ParseRenderSettings(AttrList node)
	{
		Dictionary<string, RenderData> dictionary = new Dictionary<string, RenderData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				RenderData renderData = GetRenderData(asList[i].AsDic);
				dictionary[renderData.Device] = renderData;
			}
		}
		return dictionary;
	}

	public static List<GachaRewardListData> ParseGachaRewardListData(AttrList node)
	{
		List<GachaRewardListData> list = new List<GachaRewardListData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			GachaRewardListData gachasListData = GetGachasListData(enumerator.Current.AsDic);
			list.Add(gachasListData);
		}
		return list;
	}

	public static Dictionary<int, List<GachaRewardData>> ParseGachaData(AttrDic node)
	{
		Dictionary<int, List<GachaRewardData>> dictionary = new Dictionary<int, List<GachaRewardData>>();
		int num = 0;
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			List<GachaRewardData> list = new List<GachaRewardData>();
			AttrList asList = enumerator.Current.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GachaRewardData gachasData = GetGachasData(asList[i].AsDic);
				if (gachasData.Chance > 0f)
				{
					list.Add(gachasData);
				}
			}
			dictionary.Add(num, list);
			num++;
		}
		return dictionary;
	}

	public static List<GachaRewardData> ParseGachaListData(AttrDic node)
	{
		List<GachaRewardData> list = new List<GachaRewardData>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GachaRewardData gachasData = GetGachasData(asList[i].AsDic);
				list.Add(gachasData);
			}
		}
		return list;
	}

	public static Dictionary<int, GachaRewardDataFirstTry> ParseGachaFirstTryReward(AttrDic node)
	{
		Dictionary<int, GachaRewardDataFirstTry> dictionary = new Dictionary<int, GachaRewardDataFirstTry>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GachaRewardDataFirstTry gachasFirstTryData = GetGachasFirstTryData(asList[i].AsDic);
				dictionary.Add(gachasFirstTryData.Id, gachasFirstTryData);
			}
		}
		return dictionary;
	}

	public static List<InGameTipsData> ParseInGameTipsData(AttrList node)
	{
		List<InGameTipsData> list = new List<InGameTipsData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				InGameTipsData inGameTipsData = GetInGameTipsData(asList[i].AsDic);
				list.Add(inGameTipsData);
			}
		}
		return list;
	}

	public static List<GameModeData> ParseGameModes(AttrList node)
	{
		List<GameModeData> list = new List<GameModeData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GameModeData gameModesData = GetGameModesData(asList[i].AsDic);
				list.Add(gameModesData);
			}
		}
		return list;
	}

	public static Dictionary<string, GlobalData> ParseGlobalSettings(AttrList node)
	{
		Dictionary<string, GlobalData> dictionary = new Dictionary<string, GlobalData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GlobalData globalData = GetGlobalData(asList[i].AsDic);
				dictionary[globalData.Name] = globalData;
			}
		}
		return dictionary;
	}

	public static Dictionary<int, DialogsLevelBossesData> ParseDialogsLevelBossesData(AttrList node)
	{
		Dictionary<int, DialogsLevelBossesData> dictionary = new Dictionary<int, DialogsLevelBossesData>();
		for (int i = 0; i < node.Count; i++)
		{
			DialogsLevelBossesData dialogLevelBossData = GetDialogLevelBossData(node[i].AsDic);
			dictionary[dialogLevelBossData.IdLevel] = dialogLevelBossData;
		}
		return dictionary;
	}

	public static Dictionary<int, GoalsData> ParseGoals(AttrList node)
	{
		Dictionary<int, GoalsData> dictionary = new Dictionary<int, GoalsData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GoalsData goalsData = GetGoalsData(asList[i].AsDic);
				dictionary[goalsData.Id] = goalsData;
			}
		}
		return dictionary;
	}

	public static Dictionary<string, AssetBundleData> ParseAssetBundles(AttrList node)
	{
		Dictionary<string, AssetBundleData> dictionary = new Dictionary<string, AssetBundleData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AssetBundleData bundleData = GetBundleData(asList[i].AsDic);
				dictionary[bundleData.Name] = bundleData;
			}
		}
		return dictionary;
	}

	public static AssetBundleConfigData ParseAssetBundlesConfig(AttrList node)
	{
		AssetBundleConfigData result = null;
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			result = GetAssetBundleConfigData(asList[0].AsDic);
		}
		return result;
	}

	public static Dictionary<string, NotificationData> ParseNotificationData(AttrList node)
	{
		Dictionary<string, NotificationData> dictionary = new Dictionary<string, NotificationData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				NotificationData notificationData = GetNotificationData(asList[i].AsDic);
				dictionary[notificationData.Id] = notificationData;
			}
		}
		return dictionary;
	}

	public static Dictionary<int, MultiplayerRewardData> ParseMPRewardData(AttrList node)
	{
		Dictionary<int, MultiplayerRewardData> dictionary = new Dictionary<int, MultiplayerRewardData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				MultiplayerRewardData mPRewardData = GetMPRewardData(asList[i].AsDic);
				dictionary[mPRewardData.Position] = mPRewardData;
			}
		}
		return dictionary;
	}

	private static Attr GetJsonFromFile(string fileName)
	{
#if UNITY_EDITOR
        long started=DL_PrivateRuntimeAudit.Tick();
        if(fileName=="gamedata" && DL_LocalGameplayData.Active)
            throw new InvalidOperationException("Full GameData reads are prohibited during private offline gameplay.");
#endif
		TextAsset textAsset = Resources.Load(fileName) as TextAsset;
        Attr parsed=new JsonAttrParser().ParseString(textAsset.ToString());
#if UNITY_EDITOR
        DL_PrivateRuntimeAudit.DataRead(fileName,textAsset.ToString(),started);
#endif
        return parsed;
	}

	private static CampaignPhaseData GetCampaignData(AttrDic node)
	{
		string id = node[campaignIdKey].AsValue.ToString();
		string name = node[campaignNameKey].AsValue.ToString();
		string image = node[campaignImageKey].AsValue.ToString();
		string levelsId = node[campaignLevelsIdKey].AsValue.ToString();
		string nodemap = node[campaignNodemapIdKey].AsValue.ToString();
		string campaingNext = node[campaingNextKey].AsValue.ToString();
		int dragonRequired = node[campaignDragonRequiredKey].AsValue.ToInt();
		int dragonUnlocked = node[campaignDragonUnlockedKey].AsValue.ToInt();
		int dragonUnlockedLevel = node[campaignDragonUnlockedLevelKey].AsValue.ToInt();
		bool unlockedByDefault = node[campaignUnlockedByDefaultKey].AsValue.ToBool();
		bool available = node[campaignAvailableKey].AsValue.ToBool();
		string cardName = node[campaignCardNameKey].AsValue.ToString();
		int order = node[campaignOrderKey].AsValue.ToInt();
		int defeatBossCrystals = node[campaignBossRequiredCrystals].AsValue.ToInt();
		bool showCinematicNodemap = node[campaignShowCinematicNodeMapKey].AsValue.ToBool();
		bool isVisible = node[campaignVisibleKey].AsValue.ToBool();
		List<string> list = new List<string>();
		AttrList asList = node[campaignInfoPremiumEpisodesKey].AsList;
		string[] array = new string[asList.Count];
		AttrList asList2 = node[campaignGameModeToUnlockKey].AsList;
		if (asList2 != null)
		{
			for (int i = 0; i < asList2.Count; i++)
			{
				list.Add(asList2[i].AsValue.ToString());
			}
		}
		for (int j = 0; j < asList.Count; j++)
		{
			array[j] = asList[j].AsValue.ToString();
		}
		AttrList asList3 = node[campaignColorCrystalsKey].AsList;
		Color color = Color.white;
		int index = 0;
		int index2 = 1;
		int index3 = 2;
		float num = 255f;
		if (asList3 != null && asList3.Count > 2)
		{
			color = new Color((float)asList3[index].AsValue.ToInt() / num, (float)asList3[index2].AsValue.ToInt() / num, (float)asList3[index3].AsValue.ToInt() / num);
		}
		ResourceData reward = new ResourceData(node[campaignRewardKey].AsDic);
		ResourceData extraReward = null;
		AttrDic asDic = node[campaignExtraRewardKey].AsDic;
		if (asDic != null && asDic.Count > 0)
		{
			extraReward = new ResourceData(asDic);
		}
		bool isPremium = node[campaignIsPremiumEpisodesKey].AsValue.ToBool();
		AttrList asList4 = node[campaignCostPremiumEpisodesKey].AsList;
		ResourceData[] array2 = new ResourceData[asList4.Count];
		for (int k = 0; k < asList4.Count; k++)
		{
			array2[k] = new ResourceData(asList4[k].AsDic);
		}
		return new CampaignPhaseData(id, name, image, levelsId, order, nodemap, campaingNext, dragonRequired, dragonUnlocked, dragonUnlockedLevel, unlockedByDefault, available, reward, extraReward, cardName, list, defeatBossCrystals, isPremium, array2, array, color, showCinematicNodemap, isVisible);
	}

	private static LevelData GetLevelData(AttrDic node)
	{
		int id = node[levelIdKey].AsValue.ToInt();
		int lvlRequirement = node[levelRequirementKey].AsValue.ToInt();
		int lvlworld = node[levelWorldKey].AsValue.ToInt();
		int lvlNext = node[levelNextKey].AsValue.ToInt();
		int keysRequired = node[levelKeysRequiredKey].AsValue.ToInt();
		bool mainPathNode = node[levelMainPathNodeKey].AsValue.ToBool();
		bool startNode = node[levelStartNodeKey].AsValue.ToBool();
		bool unlockByDefault = node[levelUnlockByDefaultKey].AsValue.ToBool();
		int nodeId = node[levelNodeIdKey].AsValue.ToInt();
		string name = node[levelNameKey].AsValue.ToString();
		string sceneName = node[levelSceneNameKey].AsValue.ToString();
		string campaignId = node[levelCampaignIdKey].AsValue.ToString();
		string empty = string.Empty;
		bool learnGlide = node[levelLearnGlideKey].AsValue.ToBool();
		bool learnAttack = node[levelLearnAttackKey].AsValue.ToBool();
		int timeLimit = node[levelTimeLimitKey].AsValue.ToInt();
		int timeLimitAlert = node[levelTimeLimitAlertKey].AsValue.ToInt();
		string text = node[levelFirstFunnelKey].AsValue.ToString();
		int goal = node[levelGoal1Key].AsValue.ToInt();
		int goal2 = node[levelGoal2Key].AsValue.ToInt();
		int goal3 = node[levelGoal3Key].AsValue.ToInt();
		string goalTitle = node[levelGoalTitleKey].AsValue.ToString();
		string level_gametype = node[levelGameTypeKey].AsValue.ToString();
		bool inmortal = node[levelInmortalKey].AsValue.ToBool();
		string lastVersionRequired = node[levelLastVersionRequiredKey].AsValue.ToString();
		string musicTrack = node[levelMusicTrackKey].AsValue.ToString();
		int minInDangerTryTime = node[levelInDangertryTimeKey].AsValue.ToInt();
		int minFailedLevelInARow = node[levelMinFailedInARowKey].AsValue.ToInt();
		AttrDic asDic = node.Get(levelDragonRequirementsKey).AsDic;
		DragonRequirements.Requirement req = DragonRequirements.Requirement.LIFE;
		if (asDic.ContainsKey(levelDragonStatKey))
		{
			try {
				req = (DragonRequirements.Requirement)(int)Enum.Parse(typeof(DragonRequirements.Requirement), asDic.Get(levelDragonStatKey).AsValue.ToString(), true);
			} catch (Exception) {
				req = DragonRequirements.Requirement.NONE;
			}
		}
		int idDragon = -1;
		if (asDic.ContainsKey(levelDragonKey))
		{
			idDragon = asDic.Get(levelDragonKey).AsValue.ToInt();
		}
		string skill = string.Empty;
		if (asDic.ContainsKey(levelSkillValueKey))
		{
			skill = asDic[levelSkillValueKey].AsValue.ToString();
		}
		float value = 0f;
		if (asDic.ContainsKey(levelStatValueKey))
		{
			value = asDic[levelStatValueKey].AsValue.ToFloat();
		}
		bool mand = false;
		if (asDic.ContainsKey(levelDragonStatMandatoryKey))
		{
			mand = asDic[levelDragonStatMandatoryKey].AsValue.ToBool();
		}
		DragonRequirements dragonRequirements = new DragonRequirements(req, value, mand, idDragon, skill);
		if (text == "-")
		{
			text = string.Empty;
		}
		List<string> list = new List<string>();
		AttrList asList = node[levelElement3DKey].AsList;
		if (asList != null)
		{
			for (int i = 0; i < asList.Count; i++)
			{
				list.Add(asList[i].AsValue.ToString());
			}
		}
		return new LevelData(id, lvlRequirement, lvlworld, lvlNext, mainPathNode, startNode, unlockByDefault, nodeId, name, sceneName, campaignId, empty, list, learnGlide, learnAttack, timeLimit, timeLimitAlert, text, goal, goal2, goal3, keysRequired, goalTitle, level_gametype, inmortal, lastVersionRequired, musicTrack, dragonRequirements, minInDangerTryTime, minFailedLevelInARow);
	}

	private static UpdateNodesNextVersionData GetUpdatedNode(AttrDic node)
	{
		int levelToRemove = node[levelIdNodeKey].AsValue.ToInt();
		int levelNew = node[levelUpdatedIdNodeKey].AsValue.ToInt();
		string episodeId = node[episodeIdNodeKey].AsValue.ToString();
		string action = node[actionNodeKey].AsValue.ToString();
		string gameType = node[typeLevelNodeKey].AsValue.ToString();
		return new UpdateNodesNextVersionData(episodeId, levelToRemove, levelNew, action, gameType);
	}

	private static LevelMpData GetLevelMpData(AttrDic node)
	{
		int id = node[levelIdKey].AsValue.ToInt();
		string sceneName = node[levelSceneNameKey].AsValue.ToString();
		string thumbnail = node[thumbnailKey].AsValue.ToString();
		int minLevelReq = node[minLevelReqKey].AsValue.ToInt();
		int maxLevelReq = node[maxLevelReqKey].AsValue.ToInt();
		bool available = node[levelAvailableKey].AsValue.ToBool();
		int downloadPriority = node[levelDownloadPriorityKey].AsValue.ToInt();
		bool alwaysDownload = node[levelAlwaysDownloadKey].AsValue.ToBool();
		MPCategory[] array = null;
		AttrList asList = node[levelCategoryKey].AsList;
		if (asList != null)
		{
			array = new MPCategory[asList.Count];
			for (int i = 0; i < asList.Count; i++)
			{
				array[i] = (MPCategory)asList[i].AsValue.ToInt();
			}
		}
		return new LevelMpData(id, sceneName, thumbnail, minLevelReq, maxLevelReq, downloadPriority, available, alwaysDownload, array);
	}

	private static GameResourcesData GetResourcesData(AttrDic node)
	{
		string text = node[resourceTypeKey].AsValue.ToString();
		if (Enum.IsDefined(typeof(GameResourcesManager.ResourceType), text.ToUpper()))
		{
			string localizationStringSingular = node[resourceLocalSingularKey].AsValue.ToString();
			string localizationStringPlural = node[resourceLocalPluralKey].AsValue.ToString();
			string prefab = node[resourcePrefabKey].AsValue.ToString();
			string prefabUI = node[resourcePrefabUIKey].AsValue.ToString();
			string prefabGacha = node[resourcePrefabGachaKey].AsValue.ToString();
			string iconResource = node[resourceIconResourceKey].AsValue.ToString();
			float localScale = node[resourceLocalScaleKey].AsValue.ToFloat();
			bool useLabelWhenCatch = node[resourceUseLabelKey].AsValue.ToBool();
			return new GameResourcesData(text, localizationStringSingular, localizationStringPlural, prefab, prefabUI, prefabGacha, iconResource, localScale, useLabelWhenCatch);
		}
		Debug.Log(text);
		return null;
	}

	private static CollectableItemsLevelData GetCollectableItemsPerLevelData(AttrDic node)
	{
		int lvlId = node[collectableItemLevelIdLevelKey].AsValue.ToInt();
		int collectableItemId = node[collectableItemLevelIdKey].AsValue.ToInt();
		int spawnPoint = node[collectableItemLevelSpawnPointKey].AsValue.ToInt();
		return new CollectableItemsLevelData(lvlId, collectableItemId, spawnPoint);
	}

	private static SpawnResourceData GetSpawnedElements(AttrDic node)
	{
		int levelID = node[episodeSpawnedElementsLevelIDKey].AsValue.ToInt();
		int resourceId = node[episodeSpawnedElementsResourceIDKey].AsValue.ToInt();
		ResourceData resourceToSpawn = new ResourceData(node[episodeSpawnedElementsResourceKey].AsDic);
		return new SpawnResourceData(levelID, resourceId, resourceToSpawn);
	}

	private static CollectableItemData GetCollectableItemsData(AttrDic node)
	{
		int id = node[collectableIdKey].AsValue.ToInt();
		int type = node[collectableTypeKey].AsValue.ToInt();
		string prefab = node[collectablePrefabKey].AsValue.ToString();
		string spriteEnabled = node[collectableSpriteEnabledKey].AsValue.ToString();
		string spriteDisabled = node[collectableSpriteDisabledKey].AsValue.ToString();
		int world = node[collectableWorldKey].AsValue.ToInt();
		return new CollectableItemData(id, type, prefab, spriteEnabled, spriteDisabled, world);
	}

	private static DragonData GetDragonData(AttrDic node)
	{
		int id = node[dragonIdKey].AsValue.ToInt();
		string name = node[dragonNameKey].AsValue.ToString();
		string campaignId = node[dragonCampaignKey].AsValue.ToString();
		bool available = node[dragonAvailableKey].AsValue.ToBool();
		int shopOrder = node[dragonShopOrderKey].AsValue.ToInt();
		string bundle = node[dragonBundleKey].AsValue.ToString();
		string prefabName = node[dragonPrefabNameKey].AsValue.ToString();
		string prefabMultiplayerName = node[dragonPreafbaNameMultiplayerKey].AsValue.ToString();
		string prefabGUIName = node[dragonPrefabNameGUIKey].AsValue.ToString();
		string imageName = node[dragonImageKey].AsValue.ToString();
		float specialAttackDuration = node[dragonAttackDurationKey].AsValue.ToFloat();
		float specialAttackCooldown = node[dragonAttackCooldownKey].AsValue.ToFloat();
		string text = node[dragonElementsKey].AsValue.ToString();
		int maxLevel = node[dragonMaxLevelKey].AsValue.ToInt();
		int startLevel = node[dragonStartLevelKey].AsValue.ToInt();
		int skill = node[dragonSkillKey].AsValue.ToInt();
		string skillMultiplayer = node[dragonSkillKeyMultiplayer].AsValue.ToString();
		int skinSelected = node[dragonSkinKey].AsValue.ToInt();
		bool comingSoon = node[dragonCoomingSoonKey].AsValue.ToBool();
		string specialAttackName = node[dragonAttackName].AsValue.ToString();
		string specialAttackIcon = node[dragonAttackIcon].AsValue.ToString();
		string specialAttackDescription = node[dragonAttackDescription].AsValue.ToString();
		float scale2D = node[dragonScale2D].AsValue.ToFloat();
		int specialSkillId = node[dragonSpecialSkillKey].AsValue.ToInt();
		int tier = node[dragonTierKey].AsValue.ToInt();
		bool isPremium = node[dragonIsPremiumKey].AsValue.ToBool();
		CostDragon costD = null;
		StatDragon statGold = null;
		StatDragon statAttackNumber = null;
		StatDragon statBoosterDuration = null;
		StatDragon statSpeed = null;
		string[] array = text.Split(',');
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i].ToInt());
		}
		if (node[dragonCostKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair = node[dragonCostKey].AsDic.ElementAt(0);
			string key = keyValuePair.Key;
			costD = new CostDragon((!"g".Equals(key)) ? CostDragon.UseToBuy.GEMS : CostDragon.UseToBuy.COINS, keyValuePair.Value.AsValue.ToInt());
		}
		if (node[dragonStatGoldKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair2 = node[dragonStatGoldKey].AsDic.ElementAt(0);
			KeyValuePair<string, Attr> keyValuePair3 = node[dragonStatGoldKey].AsDic.ElementAt(1);
			KeyValuePair<string, Attr> keyValuePair4 = node[dragonStatGoldKey].AsDic.ElementAt(2);
			statGold = new StatDragon(DragonBonusEffects.GOLD, keyValuePair2.Value.AsValue.ToFloat(), keyValuePair3.Value.AsValue.ToFloat(), keyValuePair4.Value.AsValue.ToFloat());
		}
		if (node[dragonStatAttackNumberKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair5 = node[dragonStatAttackNumberKey].AsDic.ElementAt(0);
			KeyValuePair<string, Attr> keyValuePair6 = node[dragonStatAttackNumberKey].AsDic.ElementAt(1);
			KeyValuePair<string, Attr> keyValuePair7 = node[dragonStatAttackNumberKey].AsDic.ElementAt(2);
			statAttackNumber = new StatDragon(DragonBonusEffects.ATTACK_NUMBER, keyValuePair5.Value.AsValue.ToFloat(), keyValuePair6.Value.AsValue.ToFloat(), keyValuePair7.Value.AsValue.ToFloat());
		}
		if (node[dragonStatBoosterDurationKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair8 = node[dragonStatBoosterDurationKey].AsDic.ElementAt(0);
			KeyValuePair<string, Attr> keyValuePair9 = node[dragonStatBoosterDurationKey].AsDic.ElementAt(1);
			KeyValuePair<string, Attr> keyValuePair10 = node[dragonStatBoosterDurationKey].AsDic.ElementAt(2);
			KeyValuePair<string, Attr> keyValuePair11 = node[dragonStatBoosterDurationKey].AsDic.ElementAt(3);
			statBoosterDuration = new StatDragon(DragonBonusEffects.BOOSTER_DURATION, keyValuePair8.Value.AsValue.ToFloat(), keyValuePair9.Value.AsValue.ToFloat(), keyValuePair10.Value.AsValue.ToFloat(), keyValuePair11.Value.AsValue.ToFloat());
		}
		if (node[dragonStatSpeedKey].AsDic.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair12 = node[dragonStatSpeedKey].AsDic.ElementAt(0);
			KeyValuePair<string, Attr> keyValuePair13 = node[dragonStatSpeedKey].AsDic.ElementAt(1);
			KeyValuePair<string, Attr> keyValuePair14 = node[dragonStatSpeedKey].AsDic.ElementAt(2);
			KeyValuePair<string, Attr> keyValuePair15 = node[dragonStatSpeedKey].AsDic.ElementAt(3);
			statSpeed = new StatDragon(DragonBonusEffects.SPEED, keyValuePair12.Value.AsValue.ToFloat(), keyValuePair13.Value.AsValue.ToFloat(), keyValuePair14.Value.AsValue.ToFloat(), keyValuePair15.Value.AsValue.ToFloat());
		}
		float num = 0f;
		PassiveStats byLevelStats;
		PassiveStats byUpgradeStats;
		PassiveStats baseStats = (byLevelStats = (byUpgradeStats = null));
		if (node.ContainsKey(dragonBaseStatsKey))
		{
			float health = node[dragonBaseStatsKey].AsDic[dragonLifeKey].AsValue.ToFloat();
			num = node[dragonBaseStatsKey].AsDic[dragonAttackDMGKey].AsValue.ToFloat();
			baseStats = new PassiveStats(health, num);
		}
		if (node.ContainsKey(dragonStatByLevelKey))
		{
			float health = node[dragonStatByLevelKey].AsDic[dragonLifeKey].AsValue.ToFloat();
			num = node[dragonStatByLevelKey].AsDic[dragonAttackDMGKey].AsValue.ToFloat();
			byLevelStats = new PassiveStats(health, num);
		}
		if (node.ContainsKey(dragonStatByUpgradeKey))
		{
			float health = node[dragonStatByUpgradeKey].AsDic[dragonLifeKey].AsValue.ToFloat();
			num = node[dragonStatByUpgradeKey].AsDic[dragonAttackDMGKey].AsValue.ToFloat();
			byUpgradeStats = new PassiveStats(health, num);
		}
		return new DragonData(id, name, campaignId, available, shopOrder, bundle, prefabName, prefabMultiplayerName, prefabGUIName, imageName, specialAttackDuration, specialAttackCooldown, list, costD, maxLevel, startLevel, skill, skillMultiplayer, skinSelected, statGold, statAttackNumber, statBoosterDuration, statSpeed, comingSoon, specialAttackName, specialAttackIcon, specialAttackDescription, scale2D, specialSkillId, baseStats, byLevelStats, byUpgradeStats, tier, isPremium);
	}

	private static OverrideDragonsLevelsData GetDragonOverride(AttrDic node)
	{
		int levelId = node[levelToOverrideDragonKey].AsValue.ToInt();
		int dragonIdOverride = node[dragonIdOverrideKey].AsValue.ToInt();
		return new OverrideDragonsLevelsData(levelId, dragonIdOverride);
	}

	private static SkinsDragon GetDragonSkinsData(AttrDic node)
	{
		int idDragon = node[dragonSkinDragonIdKey].AsValue.ToInt();
		int num = node[dragonSkinSkinIdKey].AsValue.ToInt();
		string prefab = node[dragonSkinPrefabKey].AsValue.ToString();
		string texture = node[dragonSkinTextureKey].AsValue.ToString();
		string shader = node[dragonSkinShaderKey].AsValue.ToString();
		string secondaryTexture = node[dragonSkinSecondaryTextureKey].AsValue.ToString();
		string thumb = node[dragonSkinThumbKey].AsValue.ToString();
		string name = node[dragonSkinNameKey].AsValue.ToString();
		int skinUnique = node[dragonSkinIdUniqueKey].AsValue.ToInt();
		int tier = node[dragonSkinTierKey].AsValue.ToInt();
		float overBright = node[overBrightKey].AsValue.ToFloat();
		float reflectionAmount = node[reflectionAmountKey].AsValue.ToFloat();
		string secondaryShader = node[secondaryShaderKey].AsValue.ToString();
		bool inStore = node[inStoreKey].AsValue.ToBool();
		CostDragon costD = null;
		if (node[dragonSkinCostKey].AsDic.Count > 0)
		{
			List<string> list = node[dragonSkinCostKey].AsDic.Keys.ToList();
			string value = list[0];
			costD = new CostDragon((!"g".Equals(value)) ? CostDragon.UseToBuy.GEMS : CostDragon.UseToBuy.COINS, node[dragonSkinCostKey].AsDic.Get(list[0]).AsValue.ToInt());
		}
		string type = "NONE";
		float bonus = 0f;
		if (num != 0 && node[dragonSkinEffectKey].AsDic.Count > 0)
		{
			List<string> list2 = node[dragonSkinEffectKey].AsDic.Keys.ToList();
			if (list2.Count == 2)
			{
				type = node[dragonSkinEffectKey].AsDic.Get(list2[0]).AsValue.ToString();
				bonus = node[dragonSkinEffectKey].AsDic.Get(list2[1]).AsValue.ToFloat();
			}
		}
		return new SkinsDragon(idDragon, num, costD, type, bonus, prefab, texture, shader, secondaryTexture, thumb, name, skinUnique, tier, overBright, reflectionAmount, secondaryShader, inStore);
	}

	private static DragonUpgradeCostData GetDragonUpgradeCostData(AttrDic node)
	{
		int level = node[dragonUpgradeLevelKey].AsValue.ToInt();
		UpgradeCostDragon upgradeD = null;
		if (node[dragonCostKey].AsDic.Count > 0)
		{
			List<string> list = node[dragonUpgradeCostKey].AsDic.Keys.ToList();
			string value = list[0];
			upgradeD = new UpgradeCostDragon((!"g".Equals(value)) ? UpgradeCostDragon.UseToUpgrade.GEMS : UpgradeCostDragon.UseToUpgrade.COINS, node[dragonUpgradeCostKey].AsDic.Get(list[0]).AsValue.ToInt());
		}
		return new DragonUpgradeCostData(level, upgradeD);
	}

	private static DragonCapData GetCapDragons(AttrDic node)
	{
		int tier = node[dragonCapTierKey].AsValue.ToInt();
		int maxLevel = node[MaxLevelKey].AsValue.ToInt();
		int upgradeTime = node[TierUpgradeKey].AsValue.ToInt();
		int upgradeCost = node[UpgradeCostKey].AsValue.ToInt();
		return new DragonCapData(tier, maxLevel, upgradeTime, upgradeCost);
	}

	private static ElementData GetElementData(AttrDic node)
	{
		int id = node[elementIdKey].AsValue.ToInt();
		string name = node[elementTypeKey].AsValue.ToString();
		string namePrefabGUI = node[elementPrefabGUIKey].AsValue.ToString();
		string namePrefabGame = node[elementPrefabKey].AsValue.ToString();
		return new ElementData(id, name, namePrefabGUI, namePrefabGame);
	}

	private static ItemData GetItemData(AttrDic node)
	{
		int id = node[itemIdKey].AsValue.ToInt();
		int order = node[itemOrderKey].AsValue.ToInt();
		string name = node[itemNameKey].AsValue.ToString();
		string prefabName = node[itemPrefabKey].AsValue.ToString();
		string prefabGUIName = node[itemPrefabGUIKey].AsValue.ToString();
		string spriteName = node[itemSpriteNameKey].AsValue.ToString();
		int coins = node[itemCoinKey].AsValue.ToInt();
		int gems = node[itemGemKey].AsValue.ToInt();
		bool inShop = node[itemShopKey].AsValue.ToBool();
		bool canStore = node[itemCanStoreKey].AsValue.ToBool();
		string type = node[itemTypeKey].AsValue.ToString();
		string category = node[itemCategoryKey].AsValue.ToString();
		int priority = node[itemPriorityKey].AsValue.ToInt();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary[itemDurationKey] = node[itemExtraDurationKey].AsValue.ToString();
		dictionary[itemSpeedMultiKey] = node[itemExtraSpeedMultiKey].AsValue.ToString();
		dictionary[itemJumpMultiKey] = node[itemExtraJumpMultiKey].AsValue.ToString();
		bool onStorage = node[itemShowOnStorageKey].AsValue.ToBool();
		return new ItemData(id, order, name, onStorage, prefabName, prefabGUIName, coins, gems, inShop, canStore, type, category, priority, dictionary, spriteName);
	}

	private static IAPData GetIAPData(AttrDic node)
	{
		int id = node[iapIdKey].AsValue.ToInt();
		string name = node[iapNameKey].AsValue.ToString();
		string iap_id = node[iapIdIAPKey].AsValue.ToString();
		int gems = node[iapGemKey].AsValue.ToInt();
		int coins = node[iapGoldKey].AsValue.ToInt();
		string image_name = node[iapImageKey].AsValue.ToString();
		string extra_info = node[iapExtraInfoKey].AsValue.ToString();
		bool flag = node[iapPayedPurchase].AsValue.ToBool();
		bool show = node[iapShow].AsValue.ToBool();
		bool inGame = node[iapInGame].AsValue.ToBool();
		bool flag2 = node[iapVideoAd].AsValue.ToBool();
		string shopOfferType = node[iapShopOfferType].AsValue.ToString();
		int baseIAPId = node[iapBaseId].AsValue.ToInt();
		ResourceData rd = null;
		if (!flag && !flag2)
		{
			rd = new ResourceData(node[iapCostResource].AsDic);
		}
		return new IAPData(id, name, iap_id, gems, coins, image_name, extra_info, flag, rd, show, inGame, flag2, shopOfferType, baseIAPId);
	}

	private static RenderData GetRenderData(AttrDic node)
	{
		return new RenderData(node[renderDeviceKey].AsValue.ToString(), node[renderFrameRateKey].AsValue.ToInt(), node[renderFixedTimestepKey].AsValue.ToFloat(), node[renderFixedTimestepConstKey].AsValue.ToFloat(), node[renderHD].AsValue.ToBool(), node[renderProcessorKey].AsValue.ToInt(), node[dpiKey].AsValue.ToInt(), node[percResolutionKey].AsValue.ToFloat(), node[renderDeviceEnemyCullingKey].AsValue.ToFloat(), node[renderDevicePlatformCullingKey].AsValue.ToFloat(), node[renderDeviceShadowCullingKey].AsValue.ToFloat(), node[renderDeviceParticleCullingKey].AsValue.ToFloat(), node[renderDeviceScreenShotQualityKey].AsValue.ToFloat(), node[renderGraphicMemory].AsValue.ToInt(), node[renderTextureQuality].AsValue.ToInt());
	}

	private static GachaRewardListData GetGachasListData(AttrDic node)
	{
		int id = node[gachaListIDKey].AsValue.ToInt();
		string icon = node[gachaListIconKey].AsValue.ToString();
		string amount = node[gachaListAmountKey].AsValue.ToString();
		string resource = node[gachaListResourceKey].AsValue.ToString();
		return new GachaRewardListData(id, icon, amount, resource);
	}

	private static GachaRewardData GetGachasData(AttrDic node)
	{
		int id = node[gachaIDKey].AsValue.ToInt();
		float chance = node[gachaChanceKey].AsValue.ToFloat();
		ResourceData reward = new ResourceData(node[gachaRewardKey].AsDic);
		bool premium = node[gachaPremiumKey].AsValue.ToBool();
		float cost = node[gachaCostKey].AsValue.ToFloat();
		return new GachaRewardData(id, chance, reward, premium, cost);
	}

	private static GachaRewardDataFirstTry GetGachasFirstTryData(AttrDic node)
	{
		int id = node[gachaListNodeIDKey].AsValue.ToInt();
		ResourceData rewardFree = new ResourceData(node[gachaListRewardFreeKey].AsDic);
		return new GachaRewardDataFirstTry(id, rewardFree);
	}

	private static InGameTipsData GetInGameTipsData(AttrDic node)
	{
		int id = node[ingameIDKey].AsValue.ToInt();
		string tip = node[ingameTipKey].AsValue.ToString();
		return new InGameTipsData(id, tip);
	}

	private static GameModeData GetGameModesData(AttrDic node)
	{
		int id = node[gmIDKey].AsValue.ToInt();
		string type = node[gmTypeKey].AsValue.ToString();
		bool showInLobby = node[gmShowInLobby].AsValue.ToBool();
		bool comingSoon = node[gmComingSoon].AsValue.ToBool();
		int orderInLobby = node[gmOrder].AsValue.ToInt();
		string card = node[gmCard].AsValue.ToString();
		bool hasGameState = node[gmGameState].AsValue.ToBool();
		return new GameModeData(id, type, showInLobby, comingSoon, orderInLobby, card, hasGameState);
	}

	public static Dictionary<int, RewardRoomData> ParseRewardRoomData(AttrList list)
	{
		Dictionary<int, RewardRoomData> dictionary = new Dictionary<int, RewardRoomData>();
		for (int i = 0; i < list.Count; i++)
		{
			AttrDic asDic = list[i].AsDic;
			int idRoom = asDic[rewardRoomIdKey].AsValue.ToInt();
			int num = asDic[rewardRoomLevelIdKey].AsValue.ToInt();
			int chestAvailable = asDic[rewardRoomChestAvailableKey].AsValue.ToInt();
			List<ResourceData> rewards = GetRewards(asDic[rewardsRoomRewardKey].AsList);
			RewardRoomData value = new RewardRoomData(idRoom, num, chestAvailable, rewards);
			dictionary[num] = value;
		}
		return dictionary;
	}

	private static List<ResourceData> GetRewards(AttrList nodes)
	{
		List<ResourceData> list = new List<ResourceData>();
		for (int i = 0; i < nodes.Count; i++)
		{
			list.Add(new ResourceData(nodes[i].AsDic));
		}
		return list;
	}

	private static GlobalData GetGlobalData(AttrDic node)
	{
		return new GlobalData(node[globalNameKey].AsValue.ToString(), node[globalValueKey].ToString());
	}

	private static DialogsLevelBossesData GetDialogLevelBossData(AttrDic node)
	{
		DialogsLevelBossesData dialogsLevelBossesData = new DialogsLevelBossesData(node[idKey].AsValue.ToInt(), node[prefabBossKey].AsValue.ToString(), node[scaleBossGUI].AsValue.ToFloat());
		AttrList asList = node[dialogsKey].AsList;
		for (int i = 0; i < asList.Count; i++)
		{
			AttrDic asDic = asList[i].AsDic;
			dialogsLevelBossesData.AddDialog(asDic.Keys.ToList()[0], asDic[asDic.Keys.ToList()[0]].AsValue.ToString());
		}
		return dialogsLevelBossesData;
	}

	private static GoalsData GetGoalsData(AttrDic node)
	{
		int id = node[goalIdKey].AsValue.ToInt();
		string text = node[goalTextKey].AsValue.ToString();
		string spriteName = node[goalSpriteKey].AsValue.ToString();
		return new GoalsData(id, text, spriteName);
	}

	private static AssetBundleData GetBundleData(AttrDic json)
	{
		string name = json[assetBundleNameKey].AsValue.ToString();
		string prefix = json[assetBundlePrefixKey].AsValue.ToString();
		string parent = json[assetBundleParentKey].AsValue.ToString();
		int version = json[assetBundleVersionKey].AsValue.ToInt();
		int packageVersion = json[assetBundlePackageVersionKey].AsValue.ToInt();
		long size = json[assetBundleSizeKey].AsValue.ToLong();
		return new AssetBundleData(name, prefix, parent, version, packageVersion, size);
	}

	private static AssetBundleConfigData GetAssetBundleConfigData(AttrDic json)
	{
		string staticsIntUrl = json[assetBundleConfigStaticsIntKey].AsValue.ToString();
		string staticsProdIosUrl = json[assetBundleConfigStaticsProdIosKey].AsValue.ToString();
		string staticsProdAndroidUrl = json[assetBundleConfigStaticsProdAndroidKey].AsValue.ToString();
		int expirationDelay = json[assetBundleConfigExpirationDelayKey].AsValue.ToInt();
		return new AssetBundleConfigData(staticsIntUrl, staticsProdIosUrl, staticsProdAndroidUrl, expirationDelay);
	}

	private static NotificationData GetNotificationData(AttrDic json)
	{
		string id = json[notificationsIdKey].AsValue.ToString();
		string textId = json[notificationsTextIdKey].AsValue.ToString();
		double extraTime = json[notificationsTimeKey].AsValue.ToDouble();
		bool enabled = json[notificationsEnabledKey].AsValue.ToBool();
		string titleTextId = json[notificationTidTitleKey].AsValue.ToString();
		return new NotificationData(id, textId, titleTextId, extraTime, enabled);
	}

	private static MultiplayerRewardData GetMPRewardData(AttrDic json)
	{
		int position = json[mpRewardRankingKey].AsValue.ToInt();
		ResourceData reward = new ResourceData(json[mpRewardRewardKey].AsDic);
		int points = json[mpRewardPointsKey].AsValue.ToInt();
		float gemsRatio = json[mpRewardGemsKey].AsValue.ToFloat();
		return new MultiplayerRewardData(position, reward, points, gemsRatio);
	}

	private static TutorialStepData GetStepData(AttrDic node)
	{
		int tutorialId = node[tutorialIdKey].AsValue.ToInt();
		int idStep = node[tutorialStepIdKey].AsValue.ToInt();
		int nextStepId = node[tutorialNextStepIdKey].AsValue.ToInt();
		string funnelId = node[tutorialfunnelIdKey].AsValue.ToString();
		string text = node[tutorialtextKey].AsValue.ToString();
		int num = node[tutorialRotationKey].AsValue.ToInt();
		float waitingTimeBeforeAppear = node[tutorialWaitingTimeBeforeAppar].AsValue.ToFloat();
		string nameElementToPoint = node[nametutorialToPointKey].AsValue.ToString();
		string nameClass = node[nametutorialClassKey].AsValue.ToString();
		string parameters = node[parametersTutorialKey].AsValue.ToString();
		bool blocking = node[blockingTutorialKey].AsValue.ToBool();
		int rootTutorial = node[rootTutorialKey].AsValue.ToInt();
		bool enabled = node[tutorialEnabledKey].AsValue.ToBool();
		bool appearMentor = node[tutorialShowMentorKey].AsValue.ToBool();
		Vector3 vector = Vector3.one * -1f;
		PrototypeHelper.ConvertStringToVector3(node[positionTutorialArrowKey].AsValue.ToString(), out vector);
		string positionMentor = node[typePositionTutorialMentorKey].AsValue.ToString();
		Vector3 vector2 = Vector3.one * -1f;
		PrototypeHelper.ConvertStringToVector3(node[offsetPositionTutorialMentorKey].AsValue.ToString(), out vector2);
		string typeTutorial = node[typeTutorialKey].AsValue.ToString();
		return new TutorialStepData(tutorialId, nameClass, idStep, nextStepId, text, blocking, positionMentor, nameElementToPoint, vector, num, vector2, parameters, funnelId, rootTutorial, typeTutorial, enabled, waitingTimeBeforeAppear, appearMentor);
	}

	private static TutorialConfigData GetTutorialConfigData(AttrDic node)
	{
		int idConfig = node[tutorialIdConfigKey].AsValue.ToInt();
		int idRoot = node[tutorialIdRootConfigKey].AsValue.ToInt();
		string typeTutorial = node[typeTutorialConfigKey].AsValue.ToString();
		return new TutorialConfigData(idConfig, idRoot, typeTutorial);
	}

	public static MultiplayerBoosterChances ParseMultiplayerBoosterChances(AttrList node)
	{
		MultiplayerBoosterChances multiplayerBoosterChances = new MultiplayerBoosterChances();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				multiplayerBoosterChances.SetRawData(i, asList[i].AsDic);
			}
		}
		return multiplayerBoosterChances;
	}

	public static Dictionary<string, List<BotData>> ParseBotData(AttrDic node)
	{
		Dictionary<string, List<BotData>> dictionary = new Dictionary<string, List<BotData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string key = enumerator.Current.Key;
			AttrList asList = enumerator.Current.Value.AsList;
			List<BotData> list = new List<BotData>();
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				int chance = asDic[botDataChance].AsValue.ToInt();
				int minBoosterTime = asDic[botDataBoosterMin].AsValue.ToInt();
				int maxBoosterTime = asDic[botDataBoosterMax].AsValue.ToInt();
				int pathNormalChance = asDic[botDataPathNormal].AsValue.ToInt();
				int pathBoosterChance = asDic[botDataPathBooster].AsValue.ToInt();
				int minLevel = asDic[botDataMinLevel].AsValue.ToInt();
				int maxLevel = asDic[botDataMaxLevel].AsValue.ToInt();
				BotData item = new BotData(chance, minBoosterTime, maxBoosterTime, pathNormalChance, pathBoosterChance, minLevel, maxLevel);
				list.Add(item);
			}
			dictionary[key] = list;
		}
		return dictionary;
	}

	public static Dictionary<int, PriorityPopups> ParsePopupPriority(AttrList node)
	{
		Dictionary<int, PriorityPopups> dictionary = new Dictionary<int, PriorityPopups>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				int key = asDic[popupPriority].AsValue.ToInt();
				PriorityPopups value = (PriorityPopups)asDic[popupPriorityType].AsValue.ToInt();
				dictionary[key] = value;
			}
		}
		return dictionary;
	}

	public static Dictionary<int, SpecialSkillData> ParseSpecialSkillData(AttrDic node)
	{
		Dictionary<int, SpecialSkillData> dictionary = new Dictionary<int, SpecialSkillData>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				int num = asDic["skill_id"].AsValue.ToInt();
				string name = asDic["name"].AsValue.ToString();
				int maxEnergy = asDic["max_energy"].AsValue.ToInt();
				int refillRateSec = asDic["refill_rate_sec"].AsValue.ToInt();
				int energyCost = asDic["energy_cost"].AsValue.ToInt();
				float damage = asDic["damage"].AsValue.ToFloat();
				float stunTime = asDic["stun_time"].AsValue.ToFloat();
				string iconName = asDic["icon_name"].AsValue.ToString();
				SpecialSkillData value = new SpecialSkillData(num, name, maxEnergy, refillRateSec, energyCost, damage, stunTime, iconName);
				dictionary[num] = value;
			}
		}
		return dictionary;
	}

	public static DragonBoostCost ParseStatUpgrades(AttrList node)
	{
		List<BoosterCostInfo> list = new List<BoosterCostInfo>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				int level = asList[i].AsDic[statLevelKey].AsValue.ToInt();
				ResourceData cost = new ResourceData(asList[i].AsDic[statCostKey].AsDic);
				float percent = asList[i].AsDic[statPercentKey].AsValue.ToFloat() / 100f;
				BoosterCostInfo item = new BoosterCostInfo(level, percent, cost);
				list.Add(item);
			}
		}
		return new DragonBoostCost(list);
	}

	public static DragonLevelExperience ParseExperienceDragon(AttrList node)
	{
		List<int> list = new List<int>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				int item = asList[i].AsDic[experienceKey].AsValue.ToInt();
				list.Add(item);
			}
		}
		return new DragonLevelExperience(list);
	}

	public static PotionData ParsePotionData(AttrList node)
	{
		List<PotionItem> list = new List<PotionItem>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				int id = asList[i].AsDic[potionIdKey].AsValue.ToInt();
				int experience = asList[i].AsDic[potionExperienceKey].AsValue.ToInt();
				bool inShop = asList[i].AsDic[potionInShopKey].AsValue.ToBool();
				string name = asList[i].AsDic[potionNameKey].AsValue.ToString();
				string image = asList[i].AsDic[potionImageKey].AsValue.ToString();
				string prefab = asList[i].AsDic[potionPrefabKey].AsValue.ToString();
				ResourceData cost = new ResourceData(asList[i].AsDic[potionCostKey].AsDic);
				string prefabGUI = asList[i].AsDic[potionPrefabGUIKey].AsValue.ToString();
				string resourceImage = asList[i].AsDic[potionResourceImageGUIKey].AsValue.ToString();
				PotionItem item = new PotionItem(id, name, experience, image, prefab, cost, inShop, prefabGUI, resourceImage);
				list.Add(item);
			}
		}
		return new PotionData(list);
	}

	public static Dictionary<int, Dictionary<string, int>> ParseBalancing(AttrList node)
	{
		Dictionary<int, Dictionary<string, int>> dictionary = new Dictionary<int, Dictionary<string, int>>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				AttrDic asDic = asList[i].AsDic;
				int key = asDic["level_id"].AsValue.ToInt();
				foreach (string key2 in asDic.Keys)
				{
					if (key2 != "level_id")
					{
						dictionary2[key2] = asDic[key2].AsValue.ToInt();
					}
				}
				dictionary[key] = dictionary2;
			}
		}
		return dictionary;
	}

	public static GamePlayExperienceData ParseGameplayExpData(AttrList node)
	{
		Dictionary<GAMEPLAY_ITEM, int> dictionary = new Dictionary<GAMEPLAY_ITEM, int>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GAMEPLAY_ITEM key;
				try {
					key = (GAMEPLAY_ITEM)(int)Enum.Parse(typeof(GAMEPLAY_ITEM), asList[i].AsDic[gpXpIdKey].AsValue.ToString(), true);
				} catch (Exception) {
					continue;
				}
				int value = asList[i].AsDic[gpXpExpKey].AsValue.ToInt();
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, value);
				}
			}
		}
		return new GamePlayExperienceData(dictionary);
	}

	public static GameplayElementsValues ParseGameplayElementValues(AttrDic baseValues, AttrDic campaignBalancing)
	{
		Dictionary<string, GameplayElementsValues.EnemyValues> baseEnemyData = ParseBaseEnemyValues(baseValues.Get(GamePlayBaseValuesEnemiesTab).AsList);
		Dictionary<string, GameplayElementsValues.TrapValues> baseTrapData = ParseBaseTrapValues(baseValues.Get(GamePlayBaseValuesTrapsTab).AsList);
		Dictionary<int, GameplayElementsValues.GameplayBalancingValues> balancingValues = GetBalancingValues(campaignBalancing.Get(GamePlayEpisodeBalancingTab).AsList);
		return new GameplayElementsValues(baseEnemyData, baseTrapData, balancingValues);
	}

	private static Dictionary<string, GameplayElementsValues.EnemyValues> ParseBaseEnemyValues(AttrList enemyValues)
	{
		Dictionary<string, GameplayElementsValues.EnemyValues> dictionary = new Dictionary<string, GameplayElementsValues.EnemyValues>();
		for (int i = 0; i < enemyValues.Count; i++)
		{
			AttrDic asDic = enemyValues[i].AsDic;
			string key = asDic[GamePlayBaseValuesEnemy].AsValue.ToString();
			int health = asDic[GamePlayBaseValuesHealth].AsValue.ToInt();
			int damage = asDic[GamePlayBaseValuesDamage].AsValue.ToInt();
			dictionary[key] = new GameplayElementsValues.EnemyValues(health, damage);
		}
		return dictionary;
	}

	private static Dictionary<string, GameplayElementsValues.TrapValues> ParseBaseTrapValues(AttrList trapValues)
	{
		Dictionary<string, GameplayElementsValues.TrapValues> dictionary = new Dictionary<string, GameplayElementsValues.TrapValues>();
		for (int i = 0; i < trapValues.Count; i++)
		{
			AttrDic asDic = trapValues[i].AsDic;
			string key = asDic[GamePlayBaseValuesTrap].AsValue.ToString();
			int damage = asDic[GamePlayBaseValuesDamage].AsValue.ToInt();
			dictionary[key] = new GameplayElementsValues.TrapValues(damage);
		}
		return dictionary;
	}

	private static Dictionary<int, GameplayElementsValues.GameplayBalancingValues> GetBalancingValues(AttrList campaignBalancing)
	{
		Dictionary<int, GameplayElementsValues.GameplayBalancingValues> dictionary = new Dictionary<int, GameplayElementsValues.GameplayBalancingValues>();
		for (int i = 0; i < campaignBalancing.Count; i++)
		{
			AttrDic asDic = campaignBalancing[i].AsDic;
			int key = asDic[CampaignBalancingLevelKey].AsValue.ToInt();
			float enemyHealth = asDic[CampaignBalancingEnemyHelathKey].AsValue.ToFloat();
			float enemyDamage = asDic[CampaignBalancingEnemyDamageKey].AsValue.ToFloat();
			float trapDamage = asDic[CampaignBalancingTrapDamageKey].AsValue.ToFloat();
			string difficulty = string.Empty;
			if (asDic.ContainsKey(CampaignDifficulty))
			{
				difficulty = asDic[CampaignDifficulty].AsValue.ToString();
			}
			Dictionary<string, GameplayElementsValues.EnemyValues> specificEnemies = ParseBaseEnemyValues(asDic[CampaignBalancingEnemiesSpecificKey].AsList);
			Dictionary<string, GameplayElementsValues.TrapValues> specificTraps = ParseBaseTrapValues(asDic[CampaignBalancingTrapsSpecificKey].AsList);
			GameplayElementsValues.GameplayBalancingValues value = new GameplayElementsValues.GameplayBalancingValues(enemyHealth, enemyDamage, trapDamage, specificEnemies, specificTraps, difficulty);
			dictionary[key] = value;
		}
		return dictionary;
	}

	public static Dictionary<string, List<NavigationUIData>> ParserNavigationGameData(AttrDic navigationsDic)
	{
		Dictionary<string, List<NavigationUIData>> dictionary = new Dictionary<string, List<NavigationUIData>>();
		foreach (KeyValuePair<string, Attr> item in navigationsDic)
		{
			List<NavigationUIData> list = new List<NavigationUIData>();
			AttrList asList = item.Value.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AttrDic asDic = asList[i].AsDic;
				list.Add(new NavigationUIData(asDic[nameButtonKey].AsValue.ToString(), asDic[leftKey].AsValue.ToString(), asDic[rightKey].AsValue.ToString(), asDic[upKey].AsValue.ToString(), asDic[downKey].AsValue.ToString(), asDic[genericKey].AsValue.ToBool(), asDic[nameButtonNoGenericKey].AsValue.ToString(), asDic[typeButtonKey].AsValue.ToString(), asDic[firsClickableKey].AsValue.ToBool(), asDic[typeHightLightKey].AsValue.ToString(), asDic[offsetXScrollKey].AsValue.ToFloat(), asDic[scalefactorhighlightKey].AsValue.ToFloat(), asDic[rotationArrowKey].AsValue.ToFloat()));
			}
			dictionary[item.Key] = list;
		}
		return dictionary;
	}

	public static Dictionary<string, AchievementData> ParseAchievement(AttrList achivementDic)
	{
		Dictionary<string, AchievementData> dictionary = new Dictionary<string, AchievementData>();
		IEnumerator<Attr> enumerator = achivementDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				AchievementData achievement = GetAchievement(asList[i].AsDic);
				dictionary[achievement.IdAchievement] = achievement;
			}
		}
		return dictionary;
	}

	private static AchievementData GetAchievement(AttrDic node)
	{
		string idAchievement = node[AchivementIdKey].AsValue.ToString();
		string typeAchivement = node[AchivementTypeKey].AsValue.ToString();
		string idAchievementIOS = node[AchievementIOSKey].AsValue.ToString();
		string idAchievementAndroid = node[AchievementAndroidKey].AsValue.ToString();
		return new AchievementData(idAchievement, typeAchivement, idAchievementIOS, idAchievementAndroid);
	}

	public static CampaignDynamicBalancingData ParseCampaignDynamicBalancing(AttrList node)
	{
		CampaignDynamicBalancingData result = null;
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			result = GetCampaignDynamicBalancing(asList[0].AsDic);
		}
		return result;
	}

	private static CampaignDynamicBalancingData GetCampaignDynamicBalancing(AttrDic node)
	{
		bool enabled = node[CDBEnabledIdKey].AsValue.ToBool();
		ResourceData resource = new ResourceData(node[CDBResourceKey].AsDic);
		float normalReplacementValue = node[CDBNormalReplacementKey].AsValue.ToFloat();
		float inDangerReplacementValue = node[CDBInDangerReplacementKey].AsValue.ToFloat();
		int minNodeToEnableFeature = node[CDBMinNodeToEnableFeatureKey].AsValue.ToInt();
		return new CampaignDynamicBalancingData(enabled, resource, normalReplacementValue, inDangerReplacementValue, minNodeToEnableFeature);
	}

	public static VideoAdsData ParseVideoAds(AttrList node)
	{
		VideoAdsData result = null;
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			result = GetVideoAdsData(asList[0].AsDic);
		}
		return result;
	}

	private static VideoAdsData GetVideoAdsData(AttrDic json)
	{
		bool enable = json[videoAdsEnableKey].AsValue.ToBool();
		int minLevelIdLivesRequired = json[levelRequirementKey].AsValue.ToInt();
		int minLevelIdResourceRequired = json[videoLevelRequirementResourceKey].AsValue.ToInt();
		int minLiveRequired = json[videoAdsMinLiveRequiredKey].AsValue.ToInt();
		int dailyMax = json[videoAdsMaxDailyLiveKey].AsValue.ToInt();
		float cooldown = json[videoAdsCooldownLiveKey].AsValue.ToFloat();
		float cooldownRewardResources = json[videoAdsCooldownResourcesKey].AsValue.ToFloat();
		float variabilityGold = json[videoAdsVariabilityGoldKey].AsValue.ToFloat();
		ResourceData reward = new ResourceData(json[videoAdsRewardLiveKey].AsDic);
		bool showAtLobby = json[videoAdsShowAtLobbyKey].AsValue.ToBool();
		bool showAtNodemap = json[videoAdsShowAtNodemap].AsValue.ToBool();
		List<ResourceData> list = new List<ResourceData>();
		AttrList asList = json[videoAdsRewardResourcesKey].AsList;
		for (int i = 0; i < asList.Count; i++)
		{
			list.Add(new ResourceData(asList[i].AsDic));
		}
		return new VideoAdsData(enable, minLevelIdLivesRequired, minLevelIdResourceRequired, minLiveRequired, dailyMax, cooldown, reward, cooldownRewardResources, variabilityGold, list, showAtLobby, showAtNodemap);
	}

	public static Dictionary<int, ResourceData> ParseVideoAdsLevelRewards(AttrList node)
	{
		Dictionary<int, ResourceData> dictionary = new Dictionary<int, ResourceData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				GetLevelReward(asList[i].AsDic, dictionary);
			}
		}
		return dictionary;
	}

	public static void GetLevelReward(AttrDic node, Dictionary<int, ResourceData> videoAdsLevelRewards)
	{
		int key = node[videoAdLevelRewardIdKey].AsValue.ToInt();
		ResourceData value = new ResourceData(node[videoAdLevelRewardKey].AsDic);
		videoAdsLevelRewards.Add(key, value);
	}

	public static OfferWallData ParseOfferWall(AttrList node)
	{
		OfferWallData result = null;
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			result = GetOfferWallData(asList[0].AsDic);
		}
		return result;
	}

	private static OfferWallData GetOfferWallData(AttrDic json)
	{
		bool enableForAndroid = json[AndroidOffferWallEnableKey].AsValue.ToBool();
		bool enableForIOS = json[IOSOffferWallEnableKey].AsValue.ToBool();
		return new OfferWallData(enableForAndroid, enableForIOS);
	}

	public static Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>> ParseGamePadContainer(AttrDic node)
	{
		Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>> dictionary = new Dictionary<string, Dictionary<string, ContainerGamePadData.ButtonData>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			dictionary.Add(enumerator.Current.Key, ParseGamePadList(enumerator.Current.Value.AsList));
		}
		return dictionary;
	}

	public static Dictionary<string, ContainerGamePadData.ButtonData> ParseGamePadList(AttrList node)
	{
		Dictionary<string, ContainerGamePadData.ButtonData> dictionary = new Dictionary<string, ContainerGamePadData.ButtonData>();
		for (int i = 0; i < node.Count; i++)
		{
			ContainerGamePadData.ButtonData gamePadData = GetGamePadData(node[i].AsDic);
			dictionary.Add(gamePadData.IdButton, gamePadData);
		}
		return dictionary;
	}

	private static ContainerGamePadData.ButtonData GetGamePadData(AttrDic node)
	{
		string idButton = node[idGamePadKey].AsValue.ToString();
		string keyButton = node[typeGamePadKey].AsValue.ToString();
		string secondaryKeyButton = node[typeSecondaryGamePadKey].AsValue.ToString();
		bool isJoystick = node[isJoystickKey].AsValue.ToBool();
		return new ContainerGamePadData.ButtonData(idButton, keyButton, secondaryKeyButton, isJoystick);
	}

	public static OfferData GetOfferData(AttrList node)
	{
		AttrDic attrDic = null;
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		AttrDic attrDic2 = new AttrDic();
		while (enumerator.MoveNext())
		{
			IEnumerator<Attr> enumerator2 = enumerator.Current.AsList.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				attrDic = enumerator2.Current.AsDic;
				attrDic2.SetValue(attrDic["name"].AsValue.ToString(), attrDic["value"].AsValue.ToString());
			}
		}
		bool jsonActivated = attrDic2[offerActive].AsValue.ToBool();
		bool offerShop = attrDic2[offerShowShop].AsValue.ToBool();
		bool offerLobby = attrDic2[offerShowLobby].AsValue.ToBool();
		bool activeRevive = attrDic2[offerActiveRevive].AsValue.ToBool();
		bool activeEvolve = attrDic2[offerActiveEvolve].AsValue.ToBool();
		bool activeEvolveClose = attrDic2[offerActiveEvolveClose].AsValue.ToBool();
		bool activeBoostStats = attrDic2[offerActiveBoostStats].AsValue.ToBool();
		bool activeBoostStatsClose = attrDic2[offerActiveBoostStatsClose].AsValue.ToBool();
		bool activeBuyLives = attrDic2[offerActiveBuyLivesPopup].AsValue.ToBool();
		bool activeBuyEnergy = attrDic2[offerActiveBuyEnergyPopup].AsValue.ToBool();
		bool activeBuyItems = attrDic2[offerActiveBuyItems].AsValue.ToBool();
		bool activeBuyDragon = attrDic2[offerActiveBuyDragon].AsValue.ToBool();
		bool activeBuySkin = attrDic2[offerActiveBuySkin].AsValue.ToBool();
		bool activeBuyEpisode = attrDic2[offerActiveBuyEpisode].AsValue.ToBool();
		bool activeBuyEpisodeClose = attrDic2[offerActiveBuyEpisodeClose].AsValue.ToBool();
		bool onlyPayers = attrDic2[offerActiveOnlyNonPayers].AsValue.ToBool();
		int idPackOffered = attrDic2[offerIDPackOffered].AsValue.ToInt();
		int discountNumber = attrDic2[offerDiscount].AsValue.ToInt();
		int num = attrDic2[offerDuration].AsValue.ToInt();
		int num2 = attrDic2[offerCooldown].AsValue.ToInt();
		int unlockNode = attrDic2[offerUnlockNode].AsValue.ToInt();
		int unlockSession = attrDic2[offerUnlockSession].AsValue.ToInt();
		string offerID = attrDic2[offerOfferCost].AsValue.ToString();
		string text = attrDic2[offerImageName].AsValue.ToString();
		return new OfferData(jsonActivated, offerShop, offerLobby, activeRevive, activeEvolve, activeEvolveClose, activeBoostStats, activeBoostStatsClose, activeBuyLives, activeBuyEnergy, activeBuyItems, activeBuyDragon, activeBuySkin, activeBuyEpisode, activeBuyEpisodeClose, onlyPayers, idPackOffered, discountNumber, num, num2, unlockNode, unlockSession, offerID, text);
	}

	public static List<CinematicScenesData> ParseCinematics(AttrList node)
	{
		List<CinematicScenesData> list = new List<CinematicScenesData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CinematicScenesData cinematic = GetCinematic(asList[i].AsDic);
				list.Add(cinematic);
			}
		}
		return list;
	}

	private static CinematicScenesData GetCinematic(AttrDic node)
	{
		int idCinematic = node[idCinematicKey].AsValue.ToInt();
		int idLevel = node[levelIdCinematicKey].AsValue.ToInt();
		string episodeId = node[episodeIdCinematicKey].AsValue.ToString();
		string sceneName = node[sceneNameKey].AsValue.ToString();
		return new CinematicScenesData(idCinematic, idLevel, episodeId, sceneName);
	}
}
