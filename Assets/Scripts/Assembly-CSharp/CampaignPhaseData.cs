using System.Collections.Generic;
using UnityEngine;

public class CampaignPhaseData
{
	public ResourceData[] CostPremiumEpisodes;

	public string Id { get; private set; }

	public string Name { get; private set; }

	public string Image { get; private set; }

	public string LevelsId { get; private set; }

	public string Nodemap { get; private set; }

	public string CampaingNext { get; private set; }

	public int DragonRequired { get; private set; }

	public int DragonUnlocked { get; private set; }

	public int DragonUnlockedLevel { get; private set; }

	public bool IsUnlockedByDefault { get; private set; }

	public bool IsAvailable { get; private set; }

	public ResourceData Reward { get; private set; }

	public ResourceData ExtraReward { get; private set; }

	public string CardName { get; private set; }

	public List<string> GameModesToUnlock { get; private set; }

	public int Order { get; private set; }

	public int DefeatBossCrystals { get; private set; }

	public bool IsPremium { get; private set; }

	public string[] InfoPremiumEpisodes { get; private set; }

	public Color CrystalColor { get; private set; }

	public bool ShowCinematicNodemap { get; private set; }

	public bool IsVisbleEpisode { get; private set; }

	public bool IsPremiumEpisode
	{
		get
		{
			return GameData.Instance.GetGlobalSettingsByKeyBool("premium_episodes", false) && IsPremium;
		}
	}

	public CampaignPhaseData(string id, string name, string image, string levelsId, int order, string nodemap, string campaingNext, int dragonRequired, int dragonUnlocked, int dragonUnlockedLevel, bool unlockedByDefault, bool available, ResourceData reward, ResourceData extraReward, string cardName, List<string> gameModesToUnlock, int defeatBossCrystals, bool isPremium, ResourceData[] costPremiumEpisodes, string[] infoPremiumNodes, Color color, bool showCinematicNodemap, bool isVisible)
	{
		Id = id;
		Name = name;
		Image = image;
		LevelsId = levelsId;
		Nodemap = nodemap;
		CampaingNext = campaingNext;
		DragonRequired = dragonRequired;
		DragonUnlocked = dragonUnlocked;
		DragonUnlockedLevel = dragonUnlockedLevel;
		IsUnlockedByDefault = unlockedByDefault;
		IsAvailable = available;
		Reward = reward;
		ExtraReward = extraReward;
		CardName = cardName;
		GameModesToUnlock = gameModesToUnlock;
		Order = order;
		DefeatBossCrystals = defeatBossCrystals;
		IsPremium = isPremium;
		CostPremiumEpisodes = costPremiumEpisodes;
		InfoPremiumEpisodes = infoPremiumNodes;
		CrystalColor = color;
		ShowCinematicNodemap = showCinematicNodemap;
		IsVisbleEpisode = isVisible;
	}
}
