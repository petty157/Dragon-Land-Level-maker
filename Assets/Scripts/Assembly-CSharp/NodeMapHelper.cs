using System.Collections.Generic;
using UnityEngine;

public static class NodeMapHelper
{
	private const string firstEpisodeIdKey = "first_session_tutorial";

	private const string episodeForceKey = "force_nodemap_episode_id";

	private const string levelForceKey = "force_nodemap_level_count";

	public static int OverrideCurrentLevel = -1;

	public static bool ContinuingCampaign { get; set; }

	public static bool IsUnlockedNode(int levelId)
	{
		return !UserState.Instance.GetLevelUserStateById(levelId).IsLocked;
	}

	public static bool AreTouchesBlocked()
	{
		return Camera.main.GetComponent<NodeMapCameraEffects>().IgnoreInput;
	}

	public static bool CanOpenPopUpPlay(GAMEMODE mode, int levelId, bool gateUnlocked)
	{
		return IsUnlockedNode(levelId) && !AreTouchesBlocked();
	}

	public static bool IsNormalNode(GAMEMODE mode, int levelId)
	{
		LevelData levelById = GameData.Instance.GetLevelById(mode, levelId);
		return levelById != null && levelById.IsNormalNode;
	}

	public static bool IsBossNode(GAMEMODE mode, int levelId)
	{
		LevelData levelById = GameData.Instance.GetLevelById(mode, levelId);
		return levelById != null && levelById.IsBossNode;
	}

	public static bool LevelIsVisited(int level)
	{
		return UserState.Instance.GetLevelUserStateById(level).IsUnlocked;
	}

	public static bool LevelIsComplete(int level)
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(level);
		return levelUserStateById != null && levelUserStateById.IsComplete;
	}

	public static bool IsPremiumEpisodeLocked(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		CampaignPhaseData episode = GameData.Instance.GetEpisode(episodeId);
		return episode != null && episode.IsPremiumEpisode && campaignUserState.IsLocked;
	}

	public static bool IsPremiumEpisodeUnlocked(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		CampaignPhaseData episode = GameData.Instance.GetEpisode(episodeId);
		return episode != null && episode.IsPremiumEpisode && campaignUserState.IsUnlocked;
	}

	public static bool IsPremiumEpisodeReadyToBuy(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		CampaignPhaseData episode = GameData.Instance.GetEpisode(episodeId);
		return episode != null && episode.IsPremiumEpisode && campaignUserState.IsReadyToBuy;
	}

	public static bool IsPremiumEpisodeLock(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		return IsPremiumEpisodeLocked(episodeId, campaignUserState) || IsPremiumEpisodeReadyToBuy(episodeId, campaignUserState);
	}

	public static bool IsPremiumEpisodeReadyForTheUser(string episodeId, CampaignPhaseUserState campaignUserState)
	{
		return IsPremiumEpisodeUnlocked(episodeId, campaignUserState) || IsPremiumEpisodeReadyToBuy(episodeId, campaignUserState);
	}

	public static string SetupPremiumEpisodeCardName(string name)
	{
		return name + "_unlock";
	}

	public static bool IsRequiredToSpendKeys(int idLevel)
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(idLevel);
		if (levelUserStateById == null)
		{
			return false;
		}
		if (levelUserStateById.IsComplete || levelUserStateById.KeysSpend)
		{
			return false;
		}
		LevelData levelById = GameData.Instance.GetLevelById(idLevel);
		if (levelById == null)
		{
			return false;
		}
		return levelById.KeysRequired > 0;
	}

	public static bool IsRewardRoom(int level)
	{
		return GameData.Instance.GetRewardRoomByLevel(level) != null;
	}

	public static int GetStartLevel()
	{
		return GetMaxNormalLevel();
	}

	public static int GetMaxNormalLevel()
	{
		return UserState.Instance.EpisodeMaxLevelReached;
	}

	public static int GetCurrentLevel()
	{
		return UserState.Instance.CurrentLevel;
	}

	public static bool IsCorrectNode(int idLevel)
	{
		return idLevel > 0 && idLevel < GameData.Instance.GetLevelCount();
	}

	public static bool IsFirstSessionEpisodes()
	{
		string asString = GameData.Instance.GetGlobalByKey("first_session_tutorial").AsString;
		List<int> asIntList = GameData.Instance.GetGlobalByKey("force_nodemap_level_count").AsIntList;
		return asIntList.Contains(UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, asString)) && !TutorialManager.SkipAllTutorials;
	}
}
