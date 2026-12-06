using System.Collections.Generic;
using UnityEngine;

public class GachaRewardsData
{
	private Dictionary<int, List<GachaRewardData>> _gachaFreeRewards = new Dictionary<int, List<GachaRewardData>>();

	private Dictionary<int, GachaRewardDataFirstTry> _gachaRewardsFirstTry = new Dictionary<int, GachaRewardDataFirstTry>();

	private List<float> _gachaFreeWeight = new List<float>();

	public GachaRewardsData(Dictionary<int, List<GachaRewardData>> freeGacha, Dictionary<int, GachaRewardDataFirstTry> firstTryGacha)
	{
		_gachaFreeRewards = freeGacha;
		_gachaRewardsFirstTry = firstTryGacha;
		CalcWeights();
	}

	public void CalcWeights()
	{
		for (int i = 0; i < _gachaFreeRewards.Count; i++)
		{
			float num = 0f;
			List<GachaRewardData> list = _gachaFreeRewards[i];
			for (int j = 0; j < list.Count; j++)
			{
				num += list[j].Chance;
				num = Mathf.Round(num * 100f) / 100f;
				list[j].Weight = num;
			}
			_gachaFreeWeight.Add(num);
		}
	}

	private int GetGachaFirstRewardBase()
	{
		ResourceData resourceData = new ResourceData(GameResourcesManager.ResourceType.GOLD, 0);
		GachaRewardDataFirstTry value;
		if (_gachaRewardsFirstTry.TryGetValue(UserState.Instance.MaxLevelReachedAnyEpisode, out value) && value != null)
		{
			resourceData = value.RewardFree;
		}
		return resourceData.Value;
	}

	private float GetGachaFirstRewardVariability()
	{
		float result = 0f;
		GlobalData globalGachaByKey = GameData.Instance.GetGlobalGachaByKey("variability_gold_prize_free_gift");
		if (globalGachaByKey != null)
		{
			result = globalGachaByKey.AsFloat;
		}
		return result;
	}

	public GachaRewardData GetFirstReward()
	{
		int num = 5;
		int gachaFirstRewardBase = GetGachaFirstRewardBase();
		float gachaFirstRewardVariability = GetGachaFirstRewardVariability();
		GlobalData globalGachaByKey = GameData.Instance.GetGlobalGachaByKey("round_gold_prize");
		if (globalGachaByKey != null)
		{
			num = globalGachaByKey.AsInt;
		}
		float num2 = Random.Range(0f - gachaFirstRewardVariability, gachaFirstRewardVariability);
		float num3 = (float)gachaFirstRewardBase * (1f + num2);
		int quantity = (int)Mathf.Round(num3 / (float)num) * num;
		return new GachaRewardData(999, 100f, new ResourceData(GameResourcesManager.ResourceType.GOLD, quantity), false, 0f);
	}

	public List<GachaRewardData> GetFreeGachaRewards()
	{
		List<GachaRewardData> rewards = new List<GachaRewardData>();
		GachaRewardData firstReward = GetFirstReward();
		if (firstReward != null)
		{
			rewards.Add(firstReward);
		}
		for (int i = 0; i < GameData.Instance.GetGlobalGachaByKey("free_gacha_reward_number").AsInt - 1; i++)
		{
			GetIndividualReward(ref rewards, i);
		}
		return rewards;
	}

	private void GetIndividualReward(ref List<GachaRewardData> rewards, int gachaRewardType, bool checkDuplicatedReward = false)
	{
		bool flag = false;
		List<GachaRewardData> list = _gachaFreeRewards[gachaRewardType];
		int attempts = 0;
		do
		{
			attempts++;
			float max = _gachaFreeWeight[gachaRewardType];
			float num = Mathf.Round(Random.Range(0.01f, max) * 100f) / 100f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			for (int i = 0; i < list.Count; i++)
			{
				num2 = num4 + 0.01f;
				num3 = list[i].Weight;
				if (num >= num2 && num <= num3)
				{
					if (checkDuplicatedReward)
					{
						if (!ExistsReward(rewards, list[i]))
						{
							GachaRewardData item = list[i];
							if (RewardIsDragonOrSkin(list[i]))
							{
								item = ((!CanGetDragonSkinReward(list[i])) ? GetSameCostReward(list[i], rewards, gachaRewardType) : GetDragonSkinReward(list[i]));
							}
							// Null dragon/skin fallback must not enter the list (stalls GivingRewardWait).
							if (item != null)
							{
								rewards.Add(item);
								flag = true;
							}
						}
					}
					else
					{
						GachaRewardData item2 = list[i];
						if (RewardIsDragonOrSkin(list[i]))
						{
							item2 = ((!CanGetDragonSkinReward(list[i])) ? GetSameCostReward(list[i], rewards, gachaRewardType) : GetDragonSkinReward(list[i]));
						}
						if (item2 != null)
						{
							rewards.Add(item2);
							flag = true;
						}
					}
					break;
				}
				num4 = num3;
			}
		}
		while (!flag && attempts < 64);
	}

	private bool ExistsReward(List<GachaRewardData> rewards, GachaRewardData currentReward)
	{
		if (currentReward == null)
		{
			return false;
		}
		GachaRewardData gachaRewardData = rewards.Find((GachaRewardData x) => x != null && x.Id == currentReward.Id && x.Cost == currentReward.Cost);
		return gachaRewardData != null;
	}

	private bool RewardIsDragonOrSkin(GachaRewardData currentReward)
	{
		return currentReward.Reward.TypeResource == GameResourcesManager.ResourceType.DRAGON || currentReward.Reward.TypeResource == GameResourcesManager.ResourceType.SKIN;
	}

	private List<SkinsDragon> GetDragonsByTier(DragonTier tier)
	{
		List<SkinsDragon> dragonsByTier = GameData.Instance.GetDragonsByTier(tier);
		for (int num = dragonsByTier.Count - 1; num >= 0; num--)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonsByTier[num].DragonID);
			if (dragonOwnedById != null)
			{
				dragonsByTier.RemoveAt(num);
			}
		}
		return dragonsByTier;
	}

	private List<SkinsDragon> GetSkinsByTier(DragonTier tier)
	{
		List<SkinsDragon> dragonSkinsByTier = GameData.Instance.GetDragonSkinsByTier(tier);
		for (int num = dragonSkinsByTier.Count - 1; num >= 0; num--)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(dragonSkinsByTier[num].DragonID);
			if (UserState.Instance.HasSkinOwned(dragonById, dragonSkinsByTier[num].SkinID))
			{
				dragonSkinsByTier.RemoveAt(num);
			}
		}
		return dragonSkinsByTier;
	}

	private bool CanGetDragonSkinReward(GachaRewardData currentReward)
	{
		bool result = false;
		switch (currentReward.Reward.TypeResource)
		{
		case GameResourcesManager.ResourceType.DRAGON:
		{
			List<SkinsDragon> dragonsByTier = GetDragonsByTier(currentReward.Reward.Tier);
			if (dragonsByTier.Count > 0)
			{
				result = true;
			}
			break;
		}
		case GameResourcesManager.ResourceType.SKIN:
		{
			List<SkinsDragon> skinsByTier = GetSkinsByTier(currentReward.Reward.Tier);
			if (skinsByTier.Count > 0)
			{
				result = true;
			}
			break;
		}
		}
		return result;
	}

	private GachaRewardData GetDragonSkinReward(GachaRewardData currentReward)
	{
		GachaRewardData result = null;
		switch (currentReward.Reward.TypeResource)
		{
		case GameResourcesManager.ResourceType.DRAGON:
		{
			List<SkinsDragon> dragonsByTier = GetDragonsByTier(currentReward.Reward.Tier);
			if (dragonsByTier.Count > 0)
			{
				int index2 = Random.Range(0, dragonsByTier.Count);
				currentReward.Reward.SetType(dragonsByTier[index2].SkinUniqueID);
				result = currentReward;
			}
			break;
		}
		case GameResourcesManager.ResourceType.SKIN:
		{
			List<SkinsDragon> skinsByTier = GetSkinsByTier(currentReward.Reward.Tier);
			if (skinsByTier.Count > 0)
			{
				int index = Random.Range(0, skinsByTier.Count);
				currentReward.Reward.SetType(skinsByTier[index].SkinUniqueID);
				result = currentReward;
			}
			break;
		}
		}
		return result;
	}

	private GachaRewardData GetSameCostReward(GachaRewardData currentReward, List<GachaRewardData> rewards, int gachaRewardType)
	{
		List<GachaRewardData> list = _gachaFreeRewards[gachaRewardType];
		GachaRewardData result = null;
		float cost = currentReward.Cost;
		float num = float.MaxValue;
		for (int i = 0; i < list.Count; i++)
		{
			if (ExistsReward(rewards, list[i]))
			{
				continue;
			}
			float num2 = Mathf.Abs(list[i].Cost - cost);
			if (!(num2 < num))
			{
				continue;
			}
			if (RewardIsDragonOrSkin(list[i]))
			{
				if (CanGetDragonSkinReward(list[i]))
				{
					num = num2;
					result = GetDragonSkinReward(list[i]);
				}
			}
			else
			{
				num = num2;
				result = list[i];
			}
		}
		return result;
	}

	private int SortByCost(GachaRewardData o1, GachaRewardData o2)
	{
		if (o1.Cost > o2.Cost)
		{
			return 1;
		}
		if (o1.Cost < o2.Cost)
		{
			return -1;
		}
		return 0;
	}
}
