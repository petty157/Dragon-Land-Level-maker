using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

public class CampaignPhaseUserState
{
	private const string CampaignCurrentLevelAttrKey = "CurrentLevel";

	private const string CampaignMaxLevelAttrKey = "MaxLevel";

	private const string CampaignCompletedLevelAttrKey = "CompletedLevel";

	private const string CampaignCompletedLevelAnimationAttrKey = "CompletedLevelAnimation";

	private const string CampaignStatusAttrKey = "Status";

	private const string CampaignStatusChangedAttrKey = "StatusChanged";

	private const string CampaignLevelsAttrKey = "Levels";

	private const string CampaignBossUnlockedAttrKey = "BossUnlocked";

	public int CurrentLevel { get; private set; }

	public int MaxLevelReached { get; private set; }

	public int CompletedLevel { get; private set; }

	public bool CompletedLevelAnimation { get; private set; }

	public CompleteType CompleteStatus { get; private set; }

	public bool StatusChanged { get; private set; }

	public Dictionary<int, LevelUserState> Levels { get; private set; }

	public bool IsLocked
	{
		get
		{
			return CompleteStatus.Equals(CompleteType.Locked);
		}
	}

	public bool IsUnlocked
	{
		get
		{
			return CompleteStatus.Equals(CompleteType.Unlocked);
		}
	}

	public bool IsComplete
	{
		get
		{
			return CompleteStatus.Equals(CompleteType.Complete);
		}
	}

	public bool IsReadyToBuy
	{
		get
		{
			return CompleteStatus.Equals(CompleteType.ToBuy);
		}
	}

	public bool IsAvailable
	{
		get
		{
			return IsUnlocked || IsComplete || IsReadyToBuy;
		}
	}

	public bool IsReadyToPlay
	{
		get
		{
			return IsUnlocked || IsComplete;
		}
	}

	public bool BossUnlocked { get; private set; }

	public CampaignPhaseUserState()
	{
		CurrentLevel = -1;
		MaxLevelReached = -1;
		CompletedLevel = -1;
		CompletedLevelAnimation = false;
		CompleteStatus = CompleteType.Locked;
		StatusChanged = false;
		Levels = new Dictionary<int, LevelUserState>();
		BossUnlocked = false;
	}

	public CampaignPhaseUserState(AttrDic node)
	{
		CurrentLevel = node["CurrentLevel"].AsValue.ToInt();
		MaxLevelReached = node["MaxLevel"].AsValue.ToInt();
		CompletedLevel = node["CompletedLevel"].AsValue.ToInt();
		CompletedLevelAnimation = node["CompletedLevelAnimation"].AsValue.ToBool();
		CompleteStatus = (CompleteType)node["Status"].AsValue.ToInt();
		StatusChanged = node["StatusChanged"].AsValue.ToBool();
		Levels = AttrHelper.ParseLevels(node["Levels"].AsDic);
		BossUnlocked = node["BossUnlocked"].AsValue.ToBool();
	}

	public CampaignPhaseUserState(CampaignPhaseData campaignData, Dictionary<int, LevelData> levels)
		: this()
	{
		Init(campaignData);
		AddLevels(levels);
		UnlockStartNode(levels);
	}

	private void UnlockStartNode(Dictionary<int, LevelData> levels)
	{
		if (levels == null)
		{
			return;
		}
		foreach (KeyValuePair<int, LevelData> level in levels)
		{
			if (level.Value.IsStartNode)
			{
				CurrentLevel = level.Key;
				MaxLevelReached = level.Key;
				break;
			}
		}
	}

	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("CurrentLevel", CurrentLevel);
		attrDic.SetValue("MaxLevel", MaxLevelReached);
		attrDic.SetValue("CompletedLevel", CompletedLevel);
		attrDic.SetValue("CompletedLevelAnimation", CompletedLevelAnimation);
		attrDic.SetValue("Status", (int)CompleteStatus);
		attrDic.SetValue("StatusChanged", StatusChanged);
		attrDic.Set("Levels", AttrHelper.Serialize(Levels));
		attrDic.SetValue("BossUnlocked", BossUnlocked);
		return attrDic;
	}

	private void Init(CampaignPhaseData campaignData)
	{
		CompleteStatus = (campaignData.IsUnlockedByDefault ? CompleteType.Unlocked : CompleteType.Locked);
	}

	public void UnlockBoss()
	{
		BossUnlocked = true;
	}

	public void AddLevels(Dictionary<int, LevelData> levelsData)
	{
		foreach (KeyValuePair<int, LevelData> levelsDatum in levelsData)
		{
			if (!Levels.ContainsKey(levelsDatum.Key))
			{
				LevelUserState levelUserState = new LevelUserState();
				if (levelsDatum.Value.IsUnlockedByDefault)
				{
					levelUserState.UnlockLevel();
				}
				Levels[levelsDatum.Key] = levelUserState;
			}
		}
	}

	public void UnlockLevels(Dictionary<int, LevelData> levelsData, UserState userState, bool patchMode)
	{
		foreach (KeyValuePair<int, LevelData> levelsDatum in levelsData)
		{
			LevelData value = levelsDatum.Value;
			if (value != null)
			{
				LevelUserState levelUserState = Levels[value.Id];
				if (levelUserState != null && levelUserState.IsComplete)
				{
					CompleteLevel(value, levelsData, userState, patchMode);
				}
			}
		}
	}

	public void LoadingLevel(LevelData levelData, bool sendEvent = true)
	{
		CurrentLevel = levelData.Id;
		if (sendEvent)
		{
			EventTrackerHelper.Loading(levelData.Name, levelData.Id, levelData.NodeId, levelData.lvlworld, GameData.Instance.GameModeString, levelData.CampaignId);
		}
	}

	public void ExitLevel()
	{
		CompletedLevel = -1;
	}

	public bool CompleteLevel(LevelData levelData, Dictionary<int, LevelData> levels, UserState userState, bool patchMode)
	{
		bool flag = false;
		if (!patchMode)
		{
			CompletedLevel = -1;
		}
		if (Levels.ContainsKey(levelData.Id))
		{
			flag = Levels[levelData.Id].IsComplete;
		}
		CompleteLevel(levelData);
		UnlockNextLevel(levelData, userState);
		UnlockRequiredLevels(levelData, levels);
		if (levelData.IsNormalNode)
		{
			userState.UpdateLevelInfo(MaxLevelReached, levelData.Id);
		}
		return CompletedLevel != -1 && !flag;
	}

	public void ProcessCompletelLevelAnimation()
	{
		CompletedLevelAnimation = false;
	}

	public void ForceCurrentLevel(int levelForced)
	{
		CurrentLevel = levelForced;
	}

	private void RemoveLevel(int level)
	{
		if (Levels.ContainsKey(level))
		{
			Levels.Remove(level);
		}
	}

	private void UpdateLevel(int levelToRemove, int levelNew, bool forceUnlock)
	{
		if (Levels.ContainsKey(levelToRemove) && Levels.ContainsKey(levelNew))
		{
			if (forceUnlock)
			{
				Levels[levelNew] = new LevelUserState();
				Levels[levelNew].UnlockLevel();
			}
			else
			{
				Levels[levelNew] = Levels[levelToRemove];
			}
			Levels.Remove(levelToRemove);
		}
	}

	public void UpdateLevel(int levelToRemove, UpdateNodesNextVersionData.ACTION action, int levelNew, bool forceUnlock)
	{
		switch (action)
		{
		case UpdateNodesNextVersionData.ACTION.REMOVE:
			RemoveLevel(levelToRemove);
			break;
		case UpdateNodesNextVersionData.ACTION.UPDATE:
			UpdateLevel(levelToRemove, levelNew, forceUnlock);
			break;
		}
	}

	public void ForceLevel(int levelReturned, int levelMax, int lastLevelCompleted, bool forceUnlock)
	{
		if (CurrentLevel > levelReturned)
		{
			CurrentLevel = levelReturned;
		}
		if (MaxLevelReached > levelReturned)
		{
			MaxLevelReached = levelReturned;
		}
		if (CompletedLevel > lastLevelCompleted)
		{
			CompletedLevel = lastLevelCompleted;
		}
		for (int num = levelMax; num > levelReturned; num--)
		{
			if (Levels.ContainsKey(num))
			{
				Levels.Remove(num);
			}
		}
		if (forceUnlock)
		{
			Levels[levelReturned] = new LevelUserState();
			Levels[levelReturned].UnlockLevel();
		}
	}

	private void CompleteLevel(LevelData levelData)
	{
		if (Levels.ContainsKey(levelData.Id))
		{
			Levels[levelData.Id].ChangeStateLevel(CompleteType.Complete);
			if (levelData.IsBossNode)
			{
				UnlockBoss();
			}
		}
	}

	private void RecalculateMaxLevelReached(ContainerLevelData containerLevelData)
	{
		int maxLevel = GetMaxLevel(true, containerLevelData);
		MaxLevelReached = Mathf.Min(maxLevel, MaxLevelReached);
	}

	private int GetMaxLevel(bool canCheckUnlocked, ContainerLevelData containerLevel)
	{
		int num = 0;
		Dictionary<int, LevelUserState>.Enumerator enumerator = Levels.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.IsComplete || (canCheckUnlocked && enumerator.Current.Value.IsUnlocked))
			{
				LevelData levelById = containerLevel.GetLevelById(enumerator.Current.Key);
				if (levelById != null && levelById.IsNormalNode)
				{
					num = Mathf.Max(num, levelById.Id);
				}
			}
		}
		enumerator.Dispose();
		return num;
	}

	private void RecalculateCurrentLevel()
	{
		CurrentLevel = MaxLevelReached;
	}

	private void RecalculateLevelCompleted(ContainerLevelData containerLevelData)
	{
		int maxLevel = GetMaxLevel(false, containerLevelData);
		if (maxLevel != 0)
		{
			CompletedLevel = maxLevel;
		}
	}

	public void RecalculateMaxLevelReachedAndCurrentLevel(UserState userState, ContainerLevelData containerLevelData)
	{
		if (CompletedLevel != 0)
		{
			LevelData levelById = containerLevelData.GetLevelById(MaxLevelReached);
			if (levelById == null)
			{
				RecalculateMaxLevelReached(containerLevelData);
				userState.UpdateLevelInfo(MaxLevelReached, CompletedLevel);
			}
			levelById = containerLevelData.GetLevelById(CurrentLevel);
			if (levelById == null)
			{
				RecalculateCurrentLevel();
			}
			levelById = containerLevelData.GetLevelById(CompletedLevel);
			if (levelById == null)
			{
				RecalculateLevelCompleted(containerLevelData);
				userState.UpdateLevelInfo(MaxLevelReached, CompletedLevel);
			}
		}
	}

	private void UnlockNextLevel(LevelData levelData, UserState userState)
	{
		int lvlNext = levelData.LvlNext;
		if (lvlNext == -1)
		{
			return;
		}
		if (Levels.ContainsKey(lvlNext))
		{
			LevelUserState levelUserState = Levels[lvlNext];
			if (levelUserState.UnlockLevel())
			{
				CompletedLevel = levelData.Id;
				CompletedLevelAnimation = true;
				if (levelData.IsNormalNode && lvlNext != MaxLevelReached)
				{
					MaxLevelReached = lvlNext;
				}
			}
		}
		else if (userState.CompleteCampaign(levelData.Id, levelData.LvlNext))
		{
			CompletedLevel = levelData.Id;
			CompleteStatus = CompleteType.Complete;
		}
	}

	private void UnlockRequiredLevels(LevelData levelData, Dictionary<int, LevelData> levels)
	{
		foreach (KeyValuePair<int, LevelUserState> level in Levels)
		{
			if (levels.ContainsKey(level.Key))
			{
				LevelData levelData2 = levels[level.Key];
				if (levelData2.lvlRequirement == levelData.Id)
				{
					level.Value.UnlockLevel();
				}
			}
		}
	}

	public bool Unlock(string campaignId)
	{
		if (CompleteStatus.Equals(CompleteType.Locked))
		{
			if (NodeMapHelper.IsPremiumEpisodeLocked(campaignId, this))
			{
				CompleteStatus = CompleteType.ToBuy;
			}
			else
			{
				CompleteStatus = CompleteType.Unlocked;
			}
			StatusChanged = true;
			return true;
		}
		return false;
	}

	public bool Buy()
	{
		if (CompleteStatus.Equals(CompleteType.ToBuy))
		{
			CompleteStatus = CompleteType.Unlocked;
			return true;
		}
		return false;
	}

	public void ProcessStatusChanged()
	{
		StatusChanged = false;
	}

	public void PatchPremium()
	{
		if (IsUnlocked && !HasAnyLevelCompleted())
		{
			CompleteStatus = CompleteType.ToBuy;
		}
	}

	public bool HasAnyLevelCompleted()
	{
		bool result = false;
		Dictionary<int, LevelUserState>.Enumerator enumerator = Levels.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.IsComplete)
			{
				result = true;
				break;
			}
		}
		enumerator.Dispose();
		return result;
	}

	public void AdminUnlock()
	{
		Unlock(string.Empty);
		foreach (KeyValuePair<int, LevelUserState> level in Levels)
		{
			level.Value.UnlockLevel();
		}
	}
}
