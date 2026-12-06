using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

public class EventTrackerHelper
{
	private const string GoldEarningEventName = "economy.gold_earning";

	private const string GoldSpendingEventName = "economy.gold_spending";

	private const string GemsEarningEventName = "economy.gems_earning";

	private const string GemsSpendingEventName = "economy.gems_spending";

	private const string KeysEarningEventName = "economy.keys_earning";

	private const string KeysSpendingEventName = "economy.keys_spending";

	private const string CrystalEarningEventName = "economy.crystal_earning";

	private const string CrystalSpendingEventName = "economy.crystal_spending";

	private const string PotionEarningEventName = "economy.potion_earning";

	private const string PotionSpendingEventName = "economy.potion_spending";

	private const string EnergyEarningEventName = "economy.energy_earning";

	private const string EnergySpendingEventName = "economy.energy_spending";

	private const string RateAppEventName = "game.rating";

	private const string UpdateAppEventName = "game.update";

	private const string GoalCompletedEventName = "game.goal_completed";

	private const string TournamentRewardEventName = "game.tournament_reward";

	private const string FunnelEventName = "game.funnel";

	private const string LoginStepEventName = "login.step";

	private const string PaymentStepEventName = "payment.step";

	private const string LoadingEventName = "game.stage_loading";

	private const string StageStartedEventName = "game.stage_started";

	private const string StageCompletedEventName = "game.stage_completed";

	private const string StageWinEventName = "game.stage_win";

	private const string StageExitPauseEventName = "game.stage_exit_pause";

	private const string StageRestartPauseEventName = "game.stage_restart_pause";

	private const string StageSecretPortalEventName = "game.stage_secret_portal";

	private const string StageLoseEventName = "game.stage_lose";

	private const string StageReviveEventName = "game.revive";

	private const string StagePerformanceEventName = "game.performance";

	private const string StageCompletedDragonEventName = "game.stage_completed_dragon";

	private const string StageCompletedEnemyEventName = "game.stage_completed_enemy";

	private const string StageEnergyLostEventName = "game.stage_energy_lost";

	private const string StageStatPopupEventName = "game.stage_stat_required_popup";

	private const string StageStatPopupActionEventName = "game.stage_stat_required_popup_action";

	private const string MPRaceLoadingEventName = "game.multiplayer_race_loading";

	private const string MPRaceStartedEventName = "game.multiplayer_race_started";

	private const string MPRaceHitEventName = "game.multiplayer_hit";

	private const string MPRaceCompletedEventName = "game.multiplayer_race_completed";

	private const string MPExitPauseEventName = "game.multiplayer_race_exit_pause";

	private const string MPExitDisconnectedEventName = "game.multiplayer_race_exit_disconnected";

	private const string BoosterEarnedEventName = "game.booster_earned";

	private const string BoosterUsedEventName = "game.booster_used";

	private const string BoosterSpentEventName = "game.booster_spent";

	private const string DragonBuyEventName = "game.dragon_buy";

	private const string DragonLevelUpEventName = "game.dragon_level_up";

	private const string DragonExperienceEarningEventName = "game.dragon_experience_earning";

	private const string DragonStatUpgradeEventName = "game.dragon_stat_upgrade";

	private const string DragonSkinEquippedEventName = "game.dragon_skin_equipped";

	private const string GachaEventName = "game.gacha";

	private const string WelcomeBackEventName = "game.welcome_back_popup";

	private const string OpenShopEventName = "game.open_shop";

	private const string OpenGoalPopupEventName = "game.open_goal_popup";

	private const string OpenDragonCapPopupEventName = "game.open_cap_dragon_popup";

	private const string LinkExternalPlatformEventName = "game.link_external_platfrom";

	private const string OpenRankingScreenEventName = "game.open_popup_ranking_screen";

	private const string VideoAdsShowEventName = "videoads.impress";

	private const string VideoAdsEarnRewardEventName = "videoads.collect_reward";

	private const string UnlockBossEventName = "game.unlock_boss";

	private const string OpenStartLevelEventName = "game.open_popup_start_level";

	private const string PopupPlayCloseEventName = "game.close_popup_start_level";

	private const string FlashOfferPopupCloseEventName = "game.flash_offer_popup_close";

	private const string OpenBuyEpisodePopupEventName = "game.buy_episode_popup_open";

	private const string PopupMoreGoldCloseEventName = "game.not_enough_gold_popup_close";

	private const string PopupMoreGemsCloseEventName = "game.not_enough_gems_popup_close";

	private const string PopupFreeGemsCloseEventName = "game.free_gems_popup_close";

	private const string BoostDragonEventName = "game.dragon_stat_boost_purchased";

	private const string PopupDailyBonusCloseEventName = "game.daily_bonus_popup_close";

	private const string PopupUpgradeEvolveStartEventName = "game.dragon_evolve_start";

	private const string PopupUpgradeEvolveEndEventName = "game.dragon_evolve_end";

	private const string HavingFunEventName = "game.having_fun_popup_close";

	private const string ShareEventName = "virality.share_sent";

	private const string FacebookInviteEventName = "virality.facebook_invite";

	private const string MarketingLogEventName = "log.marketing";

	private const string GameFieldName = "game";

	private const string BasicFieldName = "basic";

	private const string OperationFieldName = "operation";

	private const string ResourcesFieldName = "resources";

	private const string ResourceFieldName = "resource";

	private const string EnergyTransactionFieldName = "energy_transaction";

	private const string DragonFieldName = "dragon";

	private const string GachaFieldName = "gacha";

	private const string PopUpFieldName = "popup";

	private const string OfferFieldName = "offer";

	private const string CurrencyTransactionFieldName = "currency_transaction";

	private const string MultiplayerFieldName = "multiplayer";

	private const string FacebookFieldName = "facebook";

	private const string LifeFieldName = "life";

	private const string EnergyFieldName = "energy_mp";

	private const string GoldFieldName = "gold";

	private const string GoldRequiredFieldName = "gold_required";

	private const string GemsFieldName = "gems";

	private const string GemsRequiredFieldName = "gems_required";

	private const string KeysFieldName = "keys";

	private const string CrystalRedFieldName = "crystal_red";

	private const string PotionXP1FieldName = "potion_xp1";

	private const string PotionXP2FieldName = "potion_xp2";

	private const string PotionXP3FieldName = "potion_xp3";

	private const string PotionLifeFieldName = "potion_life";

	private const string SoftCurrencyFieldName = "soft_currency";

	private const string AmountSoftCurrencyFieldName = "amount_soft";

	private const string HardCurrencyFieldName = "hard_currency";

	private const string AmountHardCurrencyFieldName = "amount_hard";

	private const string FreeFieldName = "free";

	private const string EvolveFieldName = "evolve";

	private const string ClickPointName = "click_point";

	private const string ExternalSourceName = "external_source";

	private const string UniqueIdFieldName = "unique_id";

	private const string AmountFieldName = "amount";

	private const string CategoryFieldName = "category";

	private const string UsedInFieldName = "used_in";

	private const string SubcategoryFieldName = "subcategory";

	private const string TypeFieldName = "type";

	private const string StreakDayFieldName = "streak_day";

	private const string SubTypeFieldName = "subtype";

	private const string DoubledFieldName = "doubled";

	private const string IdFieldName = "id";

	private const string StepFieldName = "step";

	private const string ResultFieldName = "result";

	private const string ProductFieldName = "product";

	private const string StatusFieldName = "status";

	private const string SourceFieldName = "source";

	private const string OpenSourceFieldName = "open_source";

	private const string DetailFieldName = "detail";

	private const string ActionFieldName = "action";

	private const string GameActionFieldName = "game_action";

	private const string ForceUpgradeFieldName = "force_upgrade";

	private const string GoalFieldName = "goal";

	private const string TournamentFieldName = "tournament";

	private const string RewardTypeFieldName = "reward_type";

	private const string RewardSubTypeFieldName = "reward_subtype";

	private const string RewardAmountFieldName = "reward_amount";

	private const string CurrentCategoryFieldName = "current_category";

	private const string CurrentRankFieldName = "current_rank";

	private const string FunnelFieldName = "funnel";

	private const string LoginFieldName = "login";

	private const string PaymentFieldName = "payment";

	private const string LoadingFieldName = "loading";

	private const string OriginFieldName = "origin";

	private const string MaxLevelRequiredFieldName = "number_max_level_required";

	private const string MaxLevelFieldName = "max_level";

	private const string EvolutionTimeFieldName = "time";

	private const string EvolutionPriceGemsFieldName = "price_gems";

	private const string EvolutionSpeedUpFieldName = "speed_up";

	private const string EvolutionRemainingTimeFieldName = "remaining_time";

	private const string EvolutionGemsPaidFieldName = "gems_paid";

	private const string HaveFunFieldName = "have_fun";

	private const string ProgressiveInviteEventName = "virality.invite_reward_received";

	private const string ProgressiveInviteRewardFieldCategory = "reward";

	private const string ProgressiveInviteStepFieldName = "step";

	private const string ProgressiveInviteGemsFieldName = "gems";

	private const string ProgressiveInviteGoldFieldName = "gold";

	private const string ProgressiveInviteSkinFieldName = "skin_id";

	private const string ProgressiveInviteDragonFieldName = "dragon_id";

	private const string CloseActionFieldName = "close_action";

	private const string ActionTriggeredFieldName = "action_triggered";

	private const string ShowFirstTime = "show_first_time";

	private const string GemsMissingFieldName = "gems_missing";

	private const string GoldMissingFieldName = "gold_missing";

	private const string DateLastConnectedFieldName = "date_last_connected";

	private const string GemsAmountFieldName = "gems_amount";

	private const string GoldAmountFieldName = "gold_amount";

	private const string Booster1TypeFieldName = "booster_1_type";

	private const string Booster2TypeFieldName = "booster_2_type";

	private const string Booster3TypeFieldName = "booster_3_type";

	private const string Booster1AmountFieldName = "booster_1_amount";

	private const string Booster2AmountFieldName = "booster_2_amount";

	private const string Booster3AmountFieldName = "booster_3_amount";

	private const string StageStartFieldName = "stage_start";

	private const string StageFieldName = "stage";

	private const string StageEndFieldName = "stage_end";

	private const string StageEnergyLostFieldName = "stage_energy_lost";

	private const string HPFieldName = "hit_points";

	private const string LoadingTimeFieldName = "loading_time";

	private const string UIDFieldName = "uid";

	private const string StageSessionUIDFieldName = "uuid";

	private const string StageNodeFieldName = "node";

	private const string StageEpisodeFieldName = "episode";

	private const string StageTypeFieldName = "type";

	private const string StageSubtypeFieldName = "subtype";

	private const string StageCheckpointFieldName = "checkpoint_id";

	private const string StageRewardFieldName = "reward";

	private const string StageLockedFieldName = "locked";

	private const string StageFirstUnlockedFieldName = "first_unlocked";

	private const string StageExtraFieldName = "extra";

	private const string StageDragonsUsedFieldName = "num_dragons_used";

	private const string StageSkinsUsedFieldName = "num_skins_used";

	private const string StageTimeFieldName = "start_datetime";

	private const string StageEnemyAmountFieldName = "enemy_amount";

	private const string StageEnemyTypeFieldName = "enemy_type";

	private const string StageSuccesFieldName = "success";

	private const string StageExitPauseFieldName = "exit_pause";

	private const string StageRestartPauseFieldName = "restart_pause";

	private const string StageSecretPortalFieldName = "secret_portal";

	private const string StageTimeSpentFieldName = "time_spent";

	private const string StageEnemiesKilledFieldName = "enemies_killed";

	private const string StageLifesPickedFieldName = "lifes_picked";

	private const string StageHPLostFieldName = "hp_lost";

	private const string StageGemsCollectedFieldName = "gems_collected";

	private const string StageRedCrystalsCollectedFieldName = "red_crystals_collected";

	private const string StageKeysCollectedFieldName = "keys_collected";

	private const string StagePotionXP1FieldName = "potion_xp1_collected";

	private const string StagePotionXP2FieldName = "potion_xp2_collected";

	private const string StagePotionXP3FieldName = "potion_xp3_collected";

	private const string StagePotionHPFieldName = "potion_hp_collected";

	private const string StageBoosterCollectedFieldName = "boosters_collected";

	private const string StageDamageDealtFieldName = "damage_dealt";

	private const string StageKillAppFieldName = "kill_app";

	private const string StageWithFriendsFieldName = "playing_with_friends";

	private const string StageBotCountFieldName = "number_of_bots";

	private const string StageHitCountFieldName = "number_of_hits";

	private const string StagePointsFieldName = "points";

	private const string StageBoosterUserFieldName = "booster_used";

	private const string StageRankingFieldName = "ranking";

	private const string StageLifeConsumed = "life_consumed";

	private const string StageTimeOut = "time_out";

	private const string NameFieldName = "name";

	private const string LevelFieldName = "level";

	private const string LevelEndFieldName = "level_end";

	private const string LevelUpFieldName = "level_up";

	private const string SkinFieldName = "skin";

	private const string Elemental1FieldName = "elemental_type_1";

	private const string Elemental2FieldName = "elemental_type_2";

	private const string Elemental3FieldName = "elemental_type_3";

	private const string BoostLevelFieldName = "boost_level";

	private const string BoosterFieldName = "booster";

	private const string ReasonFieldName = "reason";

	private const string XCoordFieldName = "x";

	private const string YCoordFieldName = "y";

	private const string ZCoordFieldName = "z";

	private const string LastHitFieldName = "last_hit_point";

	private const string CompactCoordFieldName = "compact_coords";

	private const string DragonBuyTransactionFieldName = "dragon_buy";

	private const string DragonLevelUpFieldName = "dragon_level_up";

	private const string DragonXPEarningFieldName = "dragon_experience_earning";

	private const string DragonStatFieldName = "dragon_stat";

	private const string StatCurrentValueFieldName = "current_value";

	private const string StatIncreasedValueFieldName = "increased_value";

	private const string StatCapacityFieldName = "capacity";

	private const string StatIncreasedCapacityFieldName = "increased_capacity";

	private const string StatRequiredValueFieldName = "required_value";

	private const string StatRecommendedValuesFieldName = "recommended_values";

	private const string FastTrackFinishEventName = "game.fast_track_finish";

	private const string FieldFastTrackScore = "score";

	private const string FieldFastTrackIsHighScore = "is_high_score";

	private const string FieldFastTrackLevelsCompleted = "levels_completed";

	private const string FieldFastTrackLastLevelId = "last_level_id";

	private const string FieldFastTrackDifficulty = "difficulty";

	private const string FieldHasEvolvedDragon = "has_evolved";

	private const string FieldEvolvedGemsRequired = "gems_required";

	private const string FieldEvolvedTier = "tier";

	private const string FieldHasUnlockedBos = "has_unlocked_boss";

	private const string FieldCollectedCrystals = "collected_crystals";

	private const string FieldNeededCrystals = "needed_crystals";

	private const string FieldDragonStatRequiredLife = "required_life";

	private const string FieldDragonStatsMaxLife = "max_life";

	private const string FieldDragonRequiredDragon = "required_dragon";

	private const string FieldDragonMandatoryLife = "mandatory_life";

	private const string FieldDragonStat = "stat";

	private const string FieldPopupCloseAction = "close_action";

	private const string MinFpsField = "fps_min";

	private const string MaxFpsField = "fps_max";

	private const string AverageFpsField = "fps_average";

	private const string UserCanUnlockFieldName = "can_unlock";

	private const string BothRequiredFiledName = "both_mandatory";

	private const string NumInvitesFieldName = "num_invites";

	private const string HandicatFieldName = "handicap_factor";

	public const string LoginStepComponentsLoading = "1000";

	public const string LoginStepComponentsLoaded = "1001";

	public const string LoginStepGameLoading = "1002";

	public const string LoginStepGameLoaded = "1003";

	public const string LoginStepMainViewLoading = "1004";

	public const string LoginStepMainViewLoaded = "1005";

	public const string PrefLoginStepSendUrgent = "send_login_step_as_urgent";

	private static string _stageSessionUID;

	private static int _stageTimeStamp;

	private static int _stageHitPoints;

	private static string _gachaSessionUID;

	private static string _loginStepSessionUID;

	public static bool LoginStepSendUrgent = true;

	public static void GoldEarning(long amount, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		TrackEventWithCommandQueue("economy.gold_earning", attrDic);
	}

	public static void GoldSpending(long amount, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		TrackEventWithCommandQueue("economy.gold_spending", attrDic);
	}

	public static void GemsEarning(long amount, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		TrackEventWithCommandQueue("economy.gems_earning", attrDic);
	}

	public static void GemsSpending(long amount, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		TrackEventWithCommandQueue("economy.gems_spending", attrDic);
	}

	public static void KeysEarning(long amount, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		TrackEventWithCommandQueue("economy.keys_earning", attrDic);
	}

	public static void KeysSpending(long amount, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		TrackEventWithCommandQueue("economy.keys_spending", attrDic);
	}

	public static void LinkExternalPlatform(string clickPoint, string provider)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = new AttrDic();
		attrDic2.SetValue("click_point", clickPoint);
		attrDic2.SetValue("external_source", provider);
		attrDic.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("game.link_external_platfrom", attrDic);
	}

	public static void OpenRanking()
	{
		AttrDic data = CreateTrackData();
		TrackEventWithAnalyticQueue("game.open_popup_ranking_screen", data);
	}

	public static void CrystalEarning(long amount, string category, string subcategory, string resourceType)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		AttrDic attr3 = CreateResourceTypeTrackData(resourceType, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		attrDic.Set("resource", attr3);
		TrackEventWithCommandQueue("economy.crystal_earning", attrDic);
	}

	public static void CrystalSpending(long amount, string category, string subcategory, string resourceType)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		AttrDic attr3 = CreateResourceTypeTrackData(resourceType, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		attrDic.Set("resource", attr3);
		TrackEventWithCommandQueue("economy.crystal_spending", attrDic);
	}

	public static void PotionEarning(long amount, string category, string subcategory, string resourceType, string resourceSubtype)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		AttrDic attr3 = CreateResourceTypeTrackData(resourceType, resourceSubtype);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		attrDic.Set("resource", attr3);
		TrackEventWithCommandQueue("economy.potion_earning", attrDic);
	}

	public static void PotionSpending(long amount, string category, string subcategory, string resourceType, string resourceSubtype)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOperationTrackData(amount, category, subcategory);
		AttrDic attr3 = CreateResourceTypeTrackData(resourceType, resourceSubtype);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		attrDic.Set("resource", attr3);
		TrackEventWithCommandQueue("economy.potion_spending", attrDic);
	}

	public static void EnergyEarning(string category, short amount)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateEnergyEarningTransactionTrackData(category, amount);
		attrDic.Set("game", attr);
		attrDic.Set("energy_transaction", attr2);
		TrackEventWithCommandQueue("economy.energy_earning", attrDic);
	}

	public static void EnergySpending(string category, string usedIn, short amount)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateEnergySpendingTransactionTrackData(category, usedIn, amount);
		attrDic.Set("game", attr);
		attrDic.Set("energy_transaction", attr2);
		TrackEventWithCommandQueue("economy.energy_spending", attrDic);
	}

	public static void ShareScreenShot(string type, int episode, int node, int score, bool isHighScore, string source)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateShareStageTrackData(type, episode, node);
		AttrDic attr2 = CreateShareTrackTrackData(score, isHighScore, source);
		attrDic.Set("stage", attr);
		attrDic.Set("game", attr2);
		TrackEventWithAnalyticQueue("virality.share_sent", attrDic);
	}

	public static void DragonBoostPurchased(int dragonId, int level, int gems, int blevel)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = new AttrDic();
		attrDic2.SetValue("gems", gems);
		AttrDic attrDic3 = new AttrDic();
		attrDic3.Set("resources", attrDic2);
		AttrDic attrDic4 = new AttrDic();
		attrDic4.SetValue("level", level);
		attrDic4.SetValue("id", dragonId);
		attrDic4.SetValue("boost_level", blevel);
		attrDic.Set("game", attrDic3);
		attrDic.Set("dragon", attrDic4);
		TrackEventWithCommandQueue("game.dragon_stat_boost_purchased", attrDic);
	}

	public static void RateApp(string action)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateActionTrackData(action, false);
		attrDic.Set("game_action", attr);
		TrackEventWithAnalyticQueue("game.rating", attrDic);
	}

	public static void HavingFun(string haveFunAction, string closeAction)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("have_fun", haveFunAction);
		attrDic.SetValue("close_action", closeAction);
		AttrDic attrDic2 = CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic();
		if (UserState.IsValid)
		{
			attrDic3.SetValue("level", UserState.Instance.MaxLevelCompleted);
			attrDic2.Set("basic", attrDic3);
		}
		AttrDic attrDic4 = new AttrDic();
		attrDic4.Set("popup", attrDic);
		attrDic4.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("game.having_fun_popup_close", attrDic4);
	}

	public static void ProgressiveFriendClaimed(int step, GameResourcesManager.ResourceType resourceType, int fieldValue)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("step", step);
		attrDic.SetValue("gems", (resourceType == GameResourcesManager.ResourceType.GEMS) ? fieldValue : 0);
		attrDic.SetValue("gold", (resourceType == GameResourcesManager.ResourceType.GOLD) ? fieldValue : 0);
		attrDic.SetValue("skin_id", (resourceType == GameResourcesManager.ResourceType.SKIN) ? fieldValue : 0);
		attrDic.SetValue("dragon_id", (resourceType == GameResourcesManager.ResourceType.DRAGON) ? fieldValue : 0);
		AttrDic attrDic2 = CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic();
		if (UserState.IsValid)
		{
			attrDic3.SetValue("level", UserState.Instance.MaxLevelCompleted);
			attrDic2.Set("basic", attrDic3);
		}
		AttrDic attrDic4 = new AttrDic();
		attrDic4.Set("reward", attrDic);
		attrDic4.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("virality.invite_reward_received", attrDic4);
	}

	public static void UpdateApp(string action, bool forceUpgrade)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateActionTrackData(action, forceUpgrade);
		attrDic.Set("game_action", attr);
		TrackEventWithAnalyticQueue("game.update", attrDic);
	}

	public static void GoalCompleted(int id, string type)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateGoalTrackData(id, type);
		attrDic.Set("game", attr);
		attrDic.Set("goal", attr2);
		TrackEventWithCommandQueue("game.goal_completed", attrDic);
	}

	public static void FlashOfferPopupClose(string closeAction, string actionTrigger, int missingGems, bool firstTime)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("close_action", closeAction);
		attrDic3.SetValue("action_triggered", actionTrigger);
		attrDic3.SetValue("show_first_time", firstTime);
		attrDic.Set("popup", attrDic3);
		attrDic2["resources"].AsDic.SetValue("gems_missing", missingGems);
		attrDic.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("game.flash_offer_popup_close", attrDic);
	}

	public static void NoMoreGoldPopupClose(string closeAction, string actionTrigger, int missingGold)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("close_action", closeAction);
		attrDic3.SetValue("action_triggered", actionTrigger);
		attrDic.Set("popup", attrDic3);
		attrDic2["resources"].AsDic.SetValue("gold_missing", missingGold);
		attrDic.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("game.not_enough_gold_popup_close", attrDic);
	}

	public static void NoMoreGemsPopupClose(string closeAction, string actionTrigger, int missingGems)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("close_action", closeAction);
		attrDic3.SetValue("action_triggered", actionTrigger);
		attrDic.Set("popup", attrDic3);
		attrDic2["resources"].AsDic.SetValue("gems_missing", missingGems);
		attrDic.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("game.not_enough_gems_popup_close", attrDic);
	}

	public static void FreeGemsPopupClose(string closeAction, string source)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("close_action", closeAction);
		attrDic2.SetValue("source", source);
		attrDic.Set("popup", attrDic3);
		attrDic.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("game.free_gems_popup_close", attrDic);
	}

	public static void DailyBonusPopupClose(string source, int streak_day, int amount, string type)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		attrDic2.SetValue("streak_day", streak_day);
		AttrDic attrDic3 = CreateOperationTrackData(amount, source, string.Empty);
		attrDic3.SetValue("type", type);
		attrDic.Set("game", attrDic2);
		attrDic.Set("operation", attrDic3);
		TrackEventWithAnalyticQueue("game.daily_bonus_popup_close", attrDic);
	}

	public static void PopupUpgradeEvolveStart(int time, int price_gems, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attrDic2 = CreateTrackData();
		attrDic2.SetValue("time", Mathf.Max(0, time));
		attrDic2.SetValue("price_gems", price_gems);
		AttrDic attr2 = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("evolve", attrDic2);
		TrackEventWithAnalyticQueue("game.dragon_evolve_start", attrDic);
	}

	public static void PopupUpgradeEvolveEnd(bool speed_up, int remaining_time, int gems_paid, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attrDic2 = CreateTrackData();
		attrDic2.SetValue("speed_up", speed_up);
		attrDic2.SetValue("remaining_time", Mathf.Max(0, remaining_time));
		attrDic2.SetValue("gems_paid", gems_paid);
		AttrDic attr2 = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("evolve", attrDic2);
		TrackEventWithAnalyticQueue("game.dragon_evolve_end", attrDic);
	}

	public static void TournamentEndReward(string rewardType, int amount, string rewardSubType, string category, int ranking)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateTournamentTrackData(rewardType, amount, rewardSubType, category, ranking);
		attrDic.Set("tournament", attr);
		TrackEventWithCommandQueue("game.tournament_reward", attrDic);
	}

	public static void Funnel(string type, int step)
	{
		Funnel(type, step.ToString());
	}

	public static void Funnel(string type, string step)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateFunnelTrackData(type, step);
		attrDic.Set("funnel", attr);
		TrackEventWithAnalyticQueue("game.funnel", attrDic);
	}

	public static void LoginStep(string step)
	{
		string loginStepSessionUID = GetLoginStepSessionUID();
		if (!string.IsNullOrEmpty(loginStepSessionUID))
		{
			AttrDic attrDic = CreateTrackData();
			AttrDic attr = CreateLoginStepTrackData(loginStepSessionUID, step);
			attrDic.Set("login", attr);
			if (LoginStepSendUrgent)
			{
				TrackUrgentEventWithAnalyticQueue("login.step", attrDic);
			}
			else
			{
				TrackEventWithAnalyticQueue("login.step", attrDic);
			}
		}
	}

	public static void PaymentStep(string uid, string step, string result, string productId)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreatePaymentStepTrackData(uid, step, result, productId);
		attrDic.Set("payment", attr);
		TrackEventWithAnalyticQueue("payment.step", attrDic);
	}

	public static void Loading(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		attrDic.Set("stage", attr);
		TrackEventWithAnalyticQueue("game.stage_loading", attrDic);
	}

	public static void StageStarted(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, int hitPoints, string recommendedStat, bool dragonRecommendedStats, int loadingTime, float handicap)
	{
		GenerateStageSession();
		StoreStageHP(hitPoints);
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateStageStartTrackData(hitPoints, loadingTime);
		AttrDic attrDic2 = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, isReward, isLocked, isFirstUnlocked, isExtra, 0, 0, GetStageSessionTimeStamp());
		AttrDic attr3 = CreateDragonStatTrackData(recommendedStat, dragonRecommendedStats);
		attrDic2.SetValue("handicap_factor", handicap);
		attrDic.Set("game", attr);
		attrDic.Set("stage_start", attr2);
		attrDic.Set("stage", attrDic2);
		attrDic.Set("dragon_stat", attr3);
		TrackEventWithAnalyticQueue("game.stage_started", attrDic);
	}

	public static void StageEnd(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isSuccess, bool exit, bool restart, bool secret, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, bool lifeConsumed, int dragonsUsed, int skinsUsed, int enemiesKilled, int timeSpent, int lifePicked, int hpLost, int hitPoints, int damageDealt, int gemsCollected, int redCrystalsCollected, int keysCollected, int potionHpCollected, int boosterCollected, bool timeOut, float handicap)
	{
		StageCompleted("game.stage_completed", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, handicap);
		if (stageType != "FastTrack")
		{
			if (isSuccess)
			{
				StageCompleted("game.stage_win", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
			else if (exit)
			{
				StageCompleted("game.stage_exit_pause", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
			else if (restart)
			{
				StageCompleted("game.stage_restart_pause", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
			else if (secret)
			{
				StageCompleted("game.stage_secret_portal", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
			else
			{
				StageCompleted("game.stage_lose", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
		}
	}

	private static void StageCompleted(string eventName, string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isSuccess, bool exit, bool restart, bool secret, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, bool lifeConsumed, int dragonsUsed, int skinsUsed, int enemiesKilled, int timeSpent, int lifePicked, int hpLost, int hitPoints, int damageDealt, int gemsCollected, int redCrystalsCollected, int keysCollected, int potionHpCollected, int boosterCollected, bool timeOut, float handicap)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateStageStartTrackData(hitPoints);
		AttrDic attrDic2 = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, isReward, isLocked, isFirstUnlocked, isExtra, dragonsUsed, skinsUsed, GetStageSessionTimeStamp());
		if (eventName.Equals("game.stage_completed"))
		{
			attrDic2.SetValue("handicap_factor", handicap);
		}
		AttrDic attr3 = CreateStageEndTrackData(isSuccess, exit, restart, secret, lifeConsumed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, 0, 0, 0, potionHpCollected, boosterCollected, timeOut);
		attrDic.Set("game", attr);
		attrDic.Set("stage_start", attr2);
		attrDic.Set("stage", attrDic2);
		attrDic.Set("stage_end", attr3);
		TrackEventWithCommandQueue(eventName, attrDic);
	}

	public static void StageRevive(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int gemsRequired)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = new AttrDic();
		AttrDic attr = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("gems", gemsRequired);
		attrDic2.Set("resources", attrDic3);
		attrDic.Set("game", attrDic2);
		attrDic.Set("stage", attr);
		TrackEventWithCommandQueue("game.revive", attrDic);
	}

	public static void StagePerformance(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int min, int max, int average)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attr2 = CreatePerformanceTrackData(min, max, average);
		attrDic.Set("stage", attr);
		attrDic.Set("game", attr2);
		TrackEventWithAnalyticQueue("game.performance", attrDic);
	}

	public static void FastTrackFinish(int score, bool isHighScore, int levelsCompleted, int lastLevelId, int waypointsReached, string difficulty, string reason)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateFastTrackFinishGameData(score, isHighScore, levelsCompleted, lastLevelId, waypointsReached, difficulty, reason);
		attrDic.Set("game", attr);
		AttrDic attrDic2 = new AttrDic();
		attrDic2.SetValue("uuid", GetStageSessionUID());
		attrDic.Set("stage", attrDic2);
		TrackEventWithCommandQueue("game.fast_track_finish", attrDic);
	}

	public static void DragonStageCompleted(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int id, string name, int level, int levelEnd, bool levelUp, int skin, int hpLost, int hp, int damageDealt)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attr2 = CreateDragonStageTrackData(id, name, level, levelEnd, levelUp, hpLost, hp, damageDealt, skin);
		attrDic.Set("stage", attr);
		attrDic.Set("dragon", attr2);
		TrackEventWithCommandQueue("game.stage_completed_dragon", attrDic);
	}

	public static void OpenPopupStart(float requiredLife, float maxLife, int requiredDragon, string stat, bool mandatoryLife, string stageId, long stageUniqueId, int stageEpisodeId, int stageNodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStageTrackData(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attrDic2 = new AttrDic();
		attrDic2.SetValue("required_dragon", requiredDragon);
		attrDic2.SetValue("stat", stat);
		attrDic2.SetValue("mandatory_life", mandatoryLife);
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("required_life", requiredLife);
		attrDic3.SetValue("max_life", maxLife);
		attrDic.Set("dragon", attrDic2);
		attrDic.Set("dragon_stat", attrDic3);
		attrDic.Set("stage", attr);
		TrackEventWithAnalyticQueue("game.open_popup_start_level", attrDic);
	}

	public static void ClosePopupPlay(float requiredLife, float maxLife, int requiredDragon, string stat, bool mandatoryLife, string stageId, long stageUniqueId, int stageEpisodeId, int stageNodeId, string stageType, string stageSubType, string closeAction)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStageTrackData(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attrDic2 = new AttrDic();
		attrDic2.SetValue("required_dragon", requiredDragon);
		attrDic2.SetValue("stat", stat);
		attrDic2.SetValue("mandatory_life", mandatoryLife);
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("required_life", requiredLife);
		attrDic3.SetValue("max_life", maxLife);
		AttrDic attrDic4 = new AttrDic();
		attrDic4.SetValue("close_action", closeAction);
		attrDic.Set("dragon", attrDic2);
		attrDic.Set("dragon_stat", attrDic3);
		attrDic.Set("stage", attr);
		attrDic.Set("popup", attrDic4);
		TrackEventWithAnalyticQueue("game.close_popup_start_level", attrDic);
	}

	public static void OpenPopupBuyEpisode(string episodeId, bool unlocked, int gold, int gems, bool bothRequired)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		AttrDic attr = CreateBuyEpisodeTrackData(episodeId, unlocked, gold, gems, bothRequired);
		attrDic2.Set("episode", attr);
		attrDic.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("game.buy_episode_popup_open", attrDic);
	}

	public static void UnlockBoss(bool gameHasUnlockedBoss, int gameCollectedCrystals, int gameNeededCrystals, string stageId, long stageUniqueId, int stageEpisodeId, int stageNodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStageTrackData(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attrDic2 = CreateGameTrackData();
		attrDic2.SetValue("has_unlocked_boss", gameHasUnlockedBoss);
		attrDic2.SetValue("collected_crystals", gameCollectedCrystals);
		attrDic2.SetValue("needed_crystals", gameNeededCrystals);
		attrDic.Set("game", attrDic2);
		attrDic.Set("stage", attr);
		TrackEventWithAnalyticQueue("game.unlock_boss", attrDic);
	}

	public static void EnemyStageCompleted(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int dragonId, int skinId, string enemyType, int amount)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, enemyType, amount);
		AttrDic attr2 = CreateDragonStageTrackData(dragonId, skinId);
		attrDic.Set("stage", attr);
		attrDic.Set("dragon", attr2);
		TrackEventWithCommandQueue("game.stage_completed_enemy", attrDic);
	}

	public static void LostHeartPiece(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, int dragonsUsed, int skinsUsed, int checkpoint, string reason, int damage, int dragonId, int hit_points, string coordCompacts, Vector3 position, bool lastHit)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStageStartTrackData(GetStageSessionHP());
		AttrDic attr2 = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, isReward, isLocked, isFirstUnlocked, isExtra, dragonsUsed, skinsUsed, GetStageSessionTimeStamp());
		AttrDic attr3 = CreateStageEnergyLostTrackData(checkpoint, reason, damage, coordCompacts, position, lastHit);
		AttrDic attr4 = CreateDragonEnergyLostTrackTrackData(dragonId, hit_points);
		attrDic.Set("stage_start", attr);
		attrDic.Set("stage", attr2);
		attrDic.Set("stage_energy_lost", attr3);
		attrDic.Set("dragon", attr4);
		TrackEventWithAnalyticQueue("game.stage_energy_lost", attrDic);
	}

	public static void BoosterEarned(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, string itemName, int itemUid, bool singlePlayer, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attr3 = CreateBoosterTrackData(itemName, itemUid, (!singlePlayer) ? "MultiPlayer" : "SinglePlayer");
		AttrDic attr4 = CreateOperationTrackData(1L, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("stage", attr2);
		attrDic.Set("booster", attr3);
		attrDic.Set("operation", attr4);
		TrackEventWithCommandQueue("game.booster_earned", attrDic);
	}

	public static void BoosterUsed(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int checkpointId, string itemName, int itemUid, bool singlePlayer)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, checkpointId);
		AttrDic attr3 = CreateBoosterTrackData(itemName, itemUid, (!singlePlayer) ? "MultiPlayer" : "SinglePlayer");
		attrDic.Set("game", attr);
		attrDic.Set("stage", attr2);
		attrDic.Set("booster", attr3);
		TrackEventWithCommandQueue("game.booster_used", attrDic);
	}

	public static void BoosterSpending(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int checkpointId, string itemName, int itemUid, bool singlePlayer)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateStageTrackData(stageId, stageUniqueId, GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, checkpointId);
		AttrDic attr3 = CreateBoosterTrackData(itemName, itemUid, (!singlePlayer) ? "MultiPlayer" : "SinglePlayer");
		attrDic.Set("game", attr);
		attrDic.Set("stage", attr2);
		attrDic.Set("booster", attr3);
		TrackEventWithCommandQueue("game.booster_spent", attrDic);
	}

	public static void OpenShop(string source, string detail)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateOriginTrackData(source, detail);
		attrDic.Set("game", attr);
		attrDic.Set("origin", attr2);
		TrackEventWithAnalyticQueue("game.open_shop", attrDic);
	}

	public static void OpenDailyGoal(string source)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateOriginTrackData(source, string.Empty);
		attrDic.Set("origin", attr);
		TrackEventWithAnalyticQueue("game.open_goal_popup", attrDic);
	}

	public static void FacebookInvite(int num, string source)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("num_invites", num);
		attrDic2.SetValue("source", source);
		attrDic.Set("facebook", attrDic3);
		attrDic.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("virality.facebook_invite", attrDic);
	}

	public static void BuyDragon(int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, int soft_currency, int hard_currency, bool free)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = CreateTransactionTrackData("dragon_buy", id.ToString(), soft_currency, hard_currency, free);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("currency_transaction", attr3);
		TrackEventWithCommandQueue("game.dragon_buy", attrDic);
	}

	public static void LevelUpDragon(int id, string name, int level, int levelEnd, int skin, string elementalType1, string elementalType2, string elementalType3, int soft_currency, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateDragonTrackData(id, name, level, levelEnd, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = CreateTransactionTrackData("dragon_level_up", id.ToString(), soft_currency, 0L, false);
		AttrDic attr4 = CreateOperationTrackData(soft_currency, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("currency_transaction", attr3);
		attrDic.Set("operation", attr4);
		TrackEventWithCommandQueue("game.dragon_level_up", attrDic);
	}

	public static void ExperienceUpDragon(int id, string name, int level, int levelEnd, int skin, string elementalType1, string elementalType2, string elementalType3, int soft_currency, string category, string subcategory)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateDragonTrackData(id, name, level, levelEnd, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = CreateTransactionTrackData("dragon_experience_earning", id.ToString(), soft_currency, 0L, false);
		AttrDic attr4 = CreateOperationTrackData(soft_currency, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("currency_transaction", attr3);
		attrDic.Set("operation", attr4);
		TrackEventWithCommandQueue("game.dragon_experience_earning", attrDic);
	}

	public static void LevelUpDragonStat(int id, string name, int level, int levelEnd, int skin, string elementalType1, string elementalType2, string elementalType3, int soft_currency, string category, string subcategory, string statType, float currentValue, float increasedValue, float capacity, float increasedCapacity, bool recommendedValues)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateDragonTrackData(id, name, level, levelEnd, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = CreateDragonStatTrackData(statType, currentValue, increasedValue, capacity, increasedCapacity, recommendedValues, 0f);
		AttrDic attr4 = CreateOperationTrackData(soft_currency, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("dragon_stat", attr3);
		attrDic.Set("operation", attr4);
		TrackEventWithCommandQueue("game.dragon_stat_upgrade", attrDic);
	}

	public static void EquipSkinDragon(int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		attrDic.Set("dragon", attr);
		TrackEventWithAnalyticQueue("game.dragon_skin_equipped", attrDic);
	}

	public static void MultiplayerRaceLoading(int botCount)
	{
		GenerateStageSession();
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateMPTrackData(GetStageSessionUID(), false, false, botCount, 0, 0, 0, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("multiplayer", attr2);
		TrackEventWithAnalyticQueue("game.multiplayer_race_loading", attrDic);
	}

	public static void MultiplayerRaceStarted(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, int botCount, int loadingTime)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = CreateMPTrackData(GetStageSessionUID(), friends, false, botCount, 0, 0, 0, string.Empty, loadingTime);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("multiplayer", attr3);
		TrackEventWithAnalyticQueue("game.multiplayer_race_started", attrDic);
	}

	public static void MultiplayerHit(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, string reason)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr2 = CreateMPTrackData(GetStageSessionUID(), friends, false, 0, 0, 0, 0, reason);
		attrDic.Set("dragon", attr);
		attrDic.Set("multiplayer", attr2);
		TrackEventWithAnalyticQueue("game.multiplayer_hit", attrDic);
	}

	public static void MultiplayerRaceEnd(bool friends, bool exitPause, bool disconnected, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, bool exit, int botCount, int hitCount, int points, int ranking)
	{
		MultiplayerRaceCompleted(friends, id, name, level, skin, elementalType1, elementalType2, elementalType3, exit, botCount, hitCount, points, ranking);
		if (exitPause)
		{
			MultiplayerRaceExit(friends, id, name, level, skin, elementalType1, elementalType2, elementalType3, botCount, hitCount, points, ranking);
		}
		if (disconnected)
		{
			MultiplayerDisconnected(friends, id, name, level, skin, elementalType1, elementalType2, elementalType3, botCount, hitCount, points, ranking);
		}
	}

	private static void MultiplayerRaceCompleted(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, bool exit, int botCount, int hitCount, int points, int ranking)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = CreateMPTrackData(GetStageSessionUID(), friends, exit, botCount, hitCount, points, ranking, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("multiplayer", attr3);
		TrackEventWithCommandQueue("game.multiplayer_race_completed", attrDic);
	}

	private static void MultiplayerRaceExit(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, int botCount, int hitCount, int points, int ranking)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = CreateMPTrackData(GetStageSessionUID(), friends, true, botCount, hitCount, points, ranking, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("multiplayer", attr3);
		TrackEventWithCommandQueue("game.multiplayer_race_exit_pause", attrDic);
	}

	private static void MultiplayerDisconnected(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, int botCount, int hitCount, int points, int ranking)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameTrackData();
		AttrDic attr2 = CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = CreateMPTrackData(GetStageSessionUID(), friends, true, botCount, hitCount, points, ranking, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("multiplayer", attr3);
		TrackEventWithCommandQueue("game.multiplayer_race_exit_disconnected", attrDic);
	}

	public static void Gacha(ResourceData resourceData, string gachaType, string source, bool doubled)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGachaTrackData(_gachaSessionUID, gachaType, resourceData, source, doubled);
		attrDic.Set("gacha", attr);
		TrackEventWithCommandQueue("game.gacha", attrDic);
	}

	public static void WelcomeBack(List<ResourceData> resourceData, string lastConnection)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		int val = 0;
		int val2 = 0;
		int num = 0;
		string[] array = new string[3] { "booster_1_type", "booster_2_type", "booster_3_type" };
		string[] array2 = new string[3] { "booster_1_amount", "booster_2_amount", "booster_3_amount" };
		string[] array3 = new string[3]
		{
			string.Empty,
			string.Empty,
			string.Empty
		};
		int[] array4 = new int[3];
		for (int i = 0; i < resourceData.Count; i++)
		{
			if (resourceData[i] != null)
			{
				switch (resourceData[i].TypeResource)
				{
				case GameResourcesManager.ResourceType.GEMS:
					val = resourceData[i].Value;
					break;
				case GameResourcesManager.ResourceType.GOLD:
					val2 = resourceData[i].Value;
					break;
				case GameResourcesManager.ResourceType.BOOSTER:
					array3[num] = GameData.Instance.GetItemById(resourceData[i].Type).Name;
					array4[num] = resourceData[i].Value;
					num++;
					break;
				}
			}
		}
		attrDic2.SetValue("date_last_connected", lastConnection);
		attrDic2.SetValue("gems_amount", val);
		attrDic2.SetValue("gold_amount", val2);
		for (int j = 0; j < array3.Length; j++)
		{
			attrDic2.SetValue(array[j], array3[j]);
			attrDic2.SetValue(array2[j], array4[j]);
		}
		attrDic.Set("game", attrDic2);
		TrackEventWithCommandQueue("game.welcome_back_popup", attrDic);
	}

	public static void OpenStatPopup(int dragonId, int skinId, string statType, float currentValue, int requiredValue)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateDragonStageTrackData(dragonId, skinId);
		AttrDic attr2 = CreateDragonStatTrackData(statType, currentValue, 0f, 0f, 0f, false, requiredValue);
		attrDic.Set("dragon", attr);
		attrDic.Set("dragon_stat", attr2);
		TrackEventWithAnalyticQueue("game.stage_stat_required_popup", attrDic);
	}

	public static void PopupAction(string action)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateStagePopupTrackData(action);
		attrDic.Set("popup", attr);
		TrackEventWithAnalyticQueue("game.stage_stat_required_popup_action", attrDic);
	}

	public static void VideoAdShow(string source)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attrDic2 = CreateGameTrackData();
		attrDic2.SetValue("source", source);
		attrDic.Set("game", attrDic2);
		TrackEventWithAnalyticQueue("videoads.impress", attrDic);
	}

	public static void VideoAdRewardEarning(GameResourcesManager.ResourceType resourceType, int amount)
	{
		AttrDic attrDic = CreateTrackData();
		AttrDic attr = CreateGameRewardTrackData(resourceType, amount);
		attrDic.Set("game", attr);
		TrackEventWithCommandQueue("videoads.collect_reward", attrDic);
	}

	public static void MarketingLog(string source, string log)
	{
		AttrDic attrDic = CreateTrackData();
		attrDic.SetValue("source", source);
		attrDic.SetValue("detail", log);
		TrackEventWithAnalyticQueue("log.marketing", attrDic);
	}

	private static void GenerateStageSession()
	{
		_stageSessionUID = RandomUtils.GetUuid("N");
		_stageTimeStamp = TimeEx.GetTimeStamp();
	}

	public static string GetStageSessionUID()
	{
		return _stageSessionUID;
	}

	private static int GetStageSessionTimeStamp()
	{
		return _stageTimeStamp;
	}

	private static void StoreStageHP(int hitPoints)
	{
		_stageHitPoints = hitPoints;
	}

	private static int GetStageSessionHP()
	{
		return _stageHitPoints;
	}

	public static void GenerateGachaSession()
	{
		_gachaSessionUID = RandomUtils.GetUuid("N");
	}

	public static void GenerateLoginStepSessionUID()
	{
		_loginStepSessionUID = RandomUtils.GetUuid("N");
		LoadPrefLoginStepSendUrgent();
	}

	private static void LoadPrefLoginStepSendUrgent()
	{
		if (PlayerPrefs.HasKey("send_login_step_as_urgent"))
		{
			bool.TryParse(PlayerPrefs.GetString("send_login_step_as_urgent"), out LoginStepSendUrgent);
		}
	}

	public static void SetPrefLoginStepSendUrgent(string value)
	{
		PlayerPrefs.SetString("send_login_step_as_urgent", value);
		PlayerPrefs.Save();
	}

	public static string GetLoginStepSessionUID()
	{
		return _loginStepSessionUID;
	}

	public static void ClearLoginStepSessionUID()
	{
		_loginStepSessionUID = string.Empty;
	}

	private static AttrDic CreateTrackData()
	{
		return new AttrDic();
	}

	private static AttrDic CreateGameTrackData()
	{
		AttrDic attrDic = new AttrDic();
		AttrDic attrDic2 = new AttrDic();
		AttrDic attrDic3 = new AttrDic();
		if (UserState.IsValid)
		{
			attrDic2.SetValue("life", UserState.Instance.Lives);
			attrDic2.SetValue("energy_mp", 0);
			attrDic2.SetValue("gold", UserState.Instance.Coins);
			attrDic2.SetValue("gems", UserState.Instance.Gems);
			attrDic2.SetValue("keys", UserState.Instance.Keys);
			attrDic2.SetValue("crystal_red", UserState.Instance.RedCrystals);
			attrDic2.SetValue("potion_xp1", 0);
			attrDic2.SetValue("potion_xp2", 0);
			attrDic2.SetValue("potion_xp3", 0);
			attrDic2.SetValue("potion_life", UserState.Instance.GetAmountItem(8));
			attrDic3.SetValue("level", UserState.Instance.MaxLevelCompleted);
		}
		attrDic.Set("resources", attrDic2);
		attrDic.Set("basic", attrDic3);
		return attrDic;
	}

	private static AttrDic CreateGameRewardTrackData(GameResourcesManager.ResourceType resourceType, int amount)
	{
		AttrDic attrDic = new AttrDic();
		AttrDic attrDic2 = new AttrDic();
		string val = string.Empty;
		switch (resourceType)
		{
		case GameResourcesManager.ResourceType.GEMS:
			val = "gems";
			break;
		case GameResourcesManager.ResourceType.GOLD:
			val = "gold";
			break;
		case GameResourcesManager.ResourceType.LIVES:
			val = "life";
			break;
		}
		if (UserState.IsValid)
		{
			attrDic2.SetValue("level", UserState.Instance.MaxLevelCompleted);
		}
		attrDic.SetValue("reward_type", val);
		attrDic.SetValue("reward_amount", amount);
		attrDic.Set("basic", attrDic2);
		return attrDic;
	}

	private static AttrDic CreateOperationTrackData(long amount, string category, string subcategory)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("amount", amount);
		attrDic.SetValue("category", category);
		attrDic.SetValue("subcategory", subcategory);
		return attrDic;
	}

	private static AttrDic CreateResourceTypeTrackData(string type, string subtype)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("type", type);
		if (!string.IsNullOrEmpty(subtype))
		{
			attrDic.SetValue("subtype", subtype);
		}
		return attrDic;
	}

	private static AttrDic CreateEnergyEarningTransactionTrackData(string category, short amount)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("category", category);
		attrDic.SetValue("amount", amount);
		return attrDic;
	}

	private static AttrDic CreateEnergySpendingTransactionTrackData(string category, string usedIn, short amount)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("category", category);
		attrDic.SetValue("amount", amount);
		attrDic.SetValue("used_in", usedIn);
		return attrDic;
	}

	private static AttrDic CreateActionTrackData(string action, bool forceUpgrade)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("type", action);
		attrDic.SetValue("force_upgrade", forceUpgrade);
		return attrDic;
	}

	private static AttrDic CreateGoalTrackData(int id, string type)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", id);
		attrDic.SetValue("type", type);
		return attrDic;
	}

	private static AttrDic CreateShareStageTrackData(string type, int episode, int node)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("type", type);
		attrDic.SetValue("episode", episode);
		attrDic.SetValue("node", node);
		return attrDic;
	}

	private static AttrDic CreateShareTrackTrackData(int score, bool isHighScore, string source)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("score", score);
		attrDic.SetValue("is_high_score", isHighScore);
		attrDic.SetValue("source", source);
		return attrDic;
	}

	private static AttrDic CreateTournamentTrackData(string rewardType, int amount, string rewardSubType, string category, int ranking)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("reward_type", rewardType);
		attrDic.SetValue("reward_subtype", amount);
		attrDic.SetValue("reward_amount", rewardSubType);
		attrDic.SetValue("current_category", category);
		attrDic.SetValue("current_rank", ranking);
		return attrDic;
	}

	private static AttrDic CreateFunnelTrackData(string type, string step)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("type", type);
		attrDic.SetValue("step", step);
		return attrDic;
	}

	private static AttrDic CreateLoginStepTrackData(string uid, string step)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("uid", uid);
		attrDic.SetValue("step", step);
		return attrDic;
	}

	private static AttrDic CreatePaymentStepTrackData(string uid, string step, string result, string productId)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("uid", uid);
		attrDic.SetValue("step", step);
		attrDic.SetValue("result", result);
		attrDic.SetValue("product", productId);
		return attrDic;
	}

	private static AttrDic CreateLoadingTrackData(string status)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("status", status);
		return attrDic;
	}

	private static AttrDic CreateOriginTrackData(string source, string detail)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("source", source);
		if (!string.IsNullOrEmpty(detail))
		{
			attrDic.SetValue("detail", detail);
		}
		return attrDic;
	}

	private static AttrDic CreateDragonCapTrackData(bool hasEvolved, int idDragon, int tier)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("has_evolved", hasEvolved);
		attrDic.SetValue("id", idDragon);
		attrDic.SetValue("tier", tier);
		return attrDic;
	}

	private static AttrDic CreateGachaTrackData(string uid, string gachaType, ResourceData resource, string source, bool doubled)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("unique_id", uid);
		attrDic.SetValue("type", gachaType);
		attrDic.SetValue("open_source", source);
		attrDic.SetValue("amount", resource.Value);
		attrDic.SetValue("category", ResourceData.GetStringResource(resource.TypeResource));
		attrDic.SetValue("doubled", doubled);
		switch (resource.TypeResource)
		{
		case GameResourcesManager.ResourceType.DRAGON:
		case GameResourcesManager.ResourceType.SKIN:
			attrDic.SetValue("subcategory", resource.Type.ToString());
			break;
		case GameResourcesManager.ResourceType.BOOSTER:
			attrDic.SetValue("subcategory", GameData.Instance.GetItemById(resource.Type).Name);
			break;
		}
		return attrDic;
	}

	private static AttrDic CreateStagePopupTrackData(string action)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("action", action);
		return attrDic;
	}

	private static AttrDic CreateBuyEpisodeTrackData(string episodeId, bool unlocked, int gold, int gems, bool bothRequired)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", episodeId);
		attrDic.SetValue("can_unlock", unlocked);
		attrDic.SetValue("gold_required", gold);
		attrDic.SetValue("gems_required", gems);
		attrDic.SetValue("both_mandatory", bothRequired);
		return attrDic;
	}

	private static AttrDic CreateStageStartTrackData(int hp)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("hit_points", hp);
		return attrDic;
	}

	private static AttrDic CreateStageStartTrackData(int hp, int loadingTime)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("hit_points", hp);
		attrDic.SetValue("loading_time", loadingTime);
		return attrDic;
	}

	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		return attrDic;
	}

	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, string sessionUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("uuid", sessionUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		return attrDic;
	}

	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, string sessionUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int checkPoint)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("uuid", sessionUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		attrDic.SetValue("checkpoint_id", checkPoint);
		return attrDic;
	}

	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, string sessionUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, string enemyType, int amount)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("uuid", sessionUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		attrDic.SetValue("enemy_type", enemyType);
		attrDic.SetValue("enemy_amount", amount);
		return attrDic;
	}

	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, string sessionUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, int dragonsUsed, int skinsUsed, int timeStamp)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("uuid", sessionUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		attrDic.SetValue("reward", isReward);
		attrDic.SetValue("locked", isLocked);
		attrDic.SetValue("first_unlocked", isFirstUnlocked);
		attrDic.SetValue("extra", isExtra);
		attrDic.SetValue("num_dragons_used", dragonsUsed);
		attrDic.SetValue("num_skins_used", skinsUsed);
		attrDic.SetValue("start_datetime", timeStamp);
		return attrDic;
	}

	private static AttrDic CreateStageEndTrackData(bool isSuccess, bool exit, bool restart, bool secret, bool lifeConsumed, int enemiesKilled, int timeSpent, int lifesPicked, int hpLost, int hitPoints, int damageDealt, int gemsCollected, int redCrystalsCollected, int keysCollected, int potionXp1Collected, int potionXp2Collected, int potionXp3Collected, int potionHpCollected, int boosterCollected, bool timeOut)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("success", isSuccess);
		attrDic.SetValue("exit_pause", exit);
		attrDic.SetValue("restart_pause", restart);
		attrDic.SetValue("secret_portal", secret);
		attrDic.SetValue("enemies_killed", enemiesKilled);
		attrDic.SetValue("time_spent", timeSpent);
		attrDic.SetValue("lifes_picked", lifesPicked);
		attrDic.SetValue("hp_lost", hpLost);
		attrDic.SetValue("hit_points", hitPoints);
		attrDic.SetValue("damage_dealt", damageDealt);
		attrDic.SetValue("gems_collected", gemsCollected);
		attrDic.SetValue("red_crystals_collected", redCrystalsCollected);
		attrDic.SetValue("keys_collected", keysCollected);
		attrDic.SetValue("potion_xp1_collected", potionXp1Collected);
		attrDic.SetValue("potion_xp2_collected", potionXp2Collected);
		attrDic.SetValue("potion_xp3_collected", potionXp3Collected);
		attrDic.SetValue("potion_hp_collected", potionHpCollected);
		attrDic.SetValue("boosters_collected", boosterCollected);
		attrDic.SetValue("kill_app", false);
		attrDic.SetValue("life_consumed", lifeConsumed);
		attrDic.SetValue("time_out", timeOut);
		return attrDic;
	}

	private static AttrDic CreateDragonStageTrackData(int id, string name, int level, int levelEnd, bool levelUp, int hpLost, int hp, int damageDealt, int skin)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", id);
		attrDic.SetValue("name", name);
		attrDic.SetValue("level", level);
		attrDic.SetValue("level_end", levelEnd);
		attrDic.SetValue("level_up", levelUp);
		attrDic.SetValue("hp_lost", hpLost);
		attrDic.SetValue("hit_points", hp);
		attrDic.SetValue("damage_dealt", damageDealt);
		attrDic.SetValue("skin", skin);
		return attrDic;
	}

	private static AttrDic CreateDragonStageTrackData(int id, int skin)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", id);
		attrDic.SetValue("skin", skin);
		return attrDic;
	}

	private static AttrDic CreateDragonEnergyLostTrackTrackData(int id, int hit_points)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", id);
		attrDic.SetValue("hit_points", hit_points);
		return attrDic;
	}

	private static AttrDic CreateStageEnergyLostTrackData(int checkpoint, string reason, int amount, string coordCompacts, Vector3 position, bool lastHit)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("checkpoint_id", checkpoint);
		attrDic.SetValue("reason", reason);
		attrDic.SetValue("amount", amount);
		attrDic.SetValue("compact_coords", coordCompacts);
		attrDic.SetValue("last_hit_point", lastHit);
		attrDic.SetValue("x", (int)position.x);
		attrDic.SetValue("y", (int)position.y);
		attrDic.SetValue("z", (int)position.z);
		return attrDic;
	}

	private static AttrDic CreateBoosterTrackData(string name, int id, string type)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("name", name);
		attrDic.SetValue("id", id);
		attrDic.SetValue("type", type);
		return attrDic;
	}

	private static AttrDic CreateDragonTrackData(int id, string name, int level, int levelEnd, int skin, string elementalType1, string elementalType2, string elementalType3)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("id", id);
		attrDic.SetValue("name", name);
		attrDic.SetValue("level", level);
		attrDic.SetValue("level_end", levelEnd);
		attrDic.SetValue("skin", skin);
		attrDic.SetValue("elemental_type_1", elementalType1);
		attrDic.SetValue("elemental_type_2", elementalType2);
		attrDic.SetValue("elemental_type_3", elementalType3);
		return attrDic;
	}

	private static AttrDic CreateDragonStatTrackData(string statType, bool recommendedValues)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("type", statType);
		attrDic.SetValue("recommended_values", recommendedValues);
		return attrDic;
	}

	private static AttrDic CreateDragonStatTrackData(string statType, float currentValue, float increasedValue, float capacity, float increasedCapacity, bool recommendedValues, float requiredValue)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("type", statType);
		attrDic.SetValue("current_value", currentValue);
		attrDic.SetValue("increased_value", increasedValue);
		attrDic.SetValue("capacity", capacity);
		attrDic.SetValue("increased_capacity", increasedCapacity);
		attrDic.SetValue("required_value", requiredValue);
		attrDic.SetValue("recommended_values", recommendedValues);
		return attrDic;
	}

	private static AttrDic CreateTransactionTrackData(string category, string subcategory, long soft_currency, long hard_currency, bool free)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("category", category);
		attrDic.SetValue("subcategory", subcategory);
		attrDic.SetValue("amount_soft", soft_currency);
		attrDic.SetValue("amount_hard", hard_currency);
		attrDic.SetValue("free", free);
		return attrDic;
	}

	private static AttrDic CreateMPTrackData(string uid, bool friends, bool exit, int botCount, int hitCount, int points, int ranking, string reason)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("uid", uid);
		attrDic.SetValue("playing_with_friends", friends);
		attrDic.SetValue("exit_pause", exit);
		attrDic.SetValue("number_of_bots", botCount);
		attrDic.SetValue("number_of_hits", hitCount);
		attrDic.SetValue("points", points);
		attrDic.SetValue("ranking", ranking);
		if (!string.IsNullOrEmpty(reason))
		{
			attrDic.SetValue("reason", reason);
		}
		return attrDic;
	}

	private static AttrDic CreateMPTrackData(string uid, bool friends, bool exit, int botCount, int hitCount, int points, int ranking, string reason, int loadingTime)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("uid", uid);
		attrDic.SetValue("playing_with_friends", friends);
		attrDic.SetValue("exit_pause", exit);
		attrDic.SetValue("number_of_bots", botCount);
		attrDic.SetValue("number_of_hits", hitCount);
		attrDic.SetValue("points", points);
		attrDic.SetValue("ranking", ranking);
		attrDic.SetValue("loading_time", loadingTime);
		if (!string.IsNullOrEmpty(reason))
		{
			attrDic.SetValue("reason", reason);
		}
		return attrDic;
	}

	private static AttrDic CreateFastTrackFinishGameData(int score, bool isHighScore, int levelsCompleted, int lastLevelId, int waypointsReached, string difficulty, string reason)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("score", score);
		attrDic.SetValue("is_high_score", isHighScore);
		attrDic.SetValue("levels_completed", levelsCompleted);
		attrDic.SetValue("last_level_id", lastLevelId);
		attrDic.SetValue("difficulty", difficulty);
		attrDic.SetValue("reason", reason);
		AttrDic attrDic2 = new AttrDic();
		if (UserState.IsValid)
		{
			attrDic2.SetValue("level", UserState.Instance.MaxLevelCompleted);
			attrDic.Set("basic", attrDic2);
		}
		AttrDic attrDic3 = new AttrDic();
		attrDic3.SetValue("gems", waypointsReached);
		attrDic.Set("resources", attrDic3);
		return attrDic;
	}

	private static AttrDic CreatePerformanceTrackData(float min, float max, float average)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("fps_min", min);
		attrDic.SetValue("fps_max", max);
		attrDic.SetValue("fps_average", average);
		return attrDic;
	}

	private static void TrackEventWithCommandQueue(string eventId, AttrDic data)
	{
		if (ServiceLocator.Instance != null && ServiceLocator.Instance.EventTracker != null)
		{
			ServiceLocator.Instance.EventTracker.TrackEvent(eventId, data, TrackerErrorDelegate);
		}
	}

	private static void TrackEventWithAnalyticQueue(string eventId, AttrDic data)
	{
		if (ServiceLocator.Instance != null && ServiceLocator.Instance.EventTracker != null)
		{
			ServiceLocator.Instance.EventTracker.TrackSystemEvent(eventId, data, TrackerErrorDelegate);
		}
	}

	private static void TrackUrgentEventWithAnalyticQueue(string eventId, AttrDic data)
	{
		if (ServiceLocator.Instance != null && ServiceLocator.Instance.EventTracker != null)
		{
			ServiceLocator.Instance.EventTracker.TrackUrgentSystemEvent(eventId, data, TrackerErrorDelegate);
		}
	}

	private static void TrackerErrorDelegate(Command cmd, Error err, Attr resp)
	{
		if (Error.IsNullOrEmpty(err))
		{
		}
	}
}
