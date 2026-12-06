using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

public class VideoAdsUserState
{
	private const string VideoAdLastVideoTSLiveKey = "last_video_ts_live";

	private const string VideoAdFirstVideoTSResourceKey = "first_video_ts_resource";

	private const string VideoAdDailyCountLiveKey = "daily_count_live";

	private const string VideoAdIndexResourceKey = "index_resource";

	public double LastVideoTSRewardLive { get; private set; }

	public double FirstVideoTSRewardResource { get; private set; }

	public int DailyCountRewardLive { get; private set; }

	public int IndexRewardResource { get; private set; }

	public VideoAdsUserState()
	{
		LastVideoTSRewardLive = 0.0;
		FirstVideoTSRewardResource = 0.0;
		DailyCountRewardLive = 0;
		IndexRewardResource = 0;
	}

	public VideoAdsUserState(AttrDic node)
	{
		LastVideoTSRewardLive = node["last_video_ts_live"].AsValue.ToDouble();
		FirstVideoTSRewardResource = node["first_video_ts_resource"].AsValue.ToDouble();
		DailyCountRewardLive = node["daily_count_live"].AsValue.ToInt();
		IndexRewardResource = node["index_resource"].AsValue.ToInt();
	}

	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("last_video_ts_live", LastVideoTSRewardLive);
		attrDic.SetValue("first_video_ts_resource", FirstVideoTSRewardResource);
		attrDic.SetValue("daily_count_live", DailyCountRewardLive);
		attrDic.SetValue("index_resource", IndexRewardResource);
		return attrDic;
	}

	private void ResetDailyLive()
	{
		DailyCountRewardLive = 0;
	}

	private void ResetLastVideoTSLive()
	{
		LastVideoTSRewardLive = 0.0;
	}

	public void ResetLive()
	{
		ResetDailyLive();
		ResetLastVideoTSLive();
	}

	private void ResetIndexResource()
	{
		IndexRewardResource = 0;
	}

	private void ResetFirstVideoTSResource()
	{
		FirstVideoTSRewardResource = 0.0;
	}

	public void ResetResource()
	{
		ResetIndexResource();
		ResetFirstVideoTSResource();
	}

	public void Reset()
	{
		ResetResource();
		ResetLive();
	}

	public bool IsVideoAdRewardLivesAvaliable(int currentLives, int minLiveRequired, int dailyMax, double deltaTime, double currentTS)
	{
		if (currentLives >= minLiveRequired)
		{
			return false;
		}
		if (dailyMax <= DailyCountRewardLive)
		{
			return false;
		}
		if (currentTS - LastVideoTSRewardLive <= deltaTime)
		{
			return false;
		}
		return true;
	}

	public void UpdateLiveReward(double thresholdTS)
	{
		if (LastVideoTSRewardLive < thresholdTS)
		{
			ResetDailyLive();
		}
	}

	public ResourceData WatchVideoForLiveReward(double time)
	{
		LastVideoTSRewardLive = time;
		DailyCountRewardLive++;
		return GameData.Instance.GetVideoAdsData().RewardLive;
	}

	public bool UpdateRewardResource(double time)
	{
		if (time - FirstVideoTSRewardResource > (double)GameData.Instance.GetVideoAdsData().CooldownRewardResources)
		{
			ResetResource();
			return true;
		}
		if (IndexRewardResource < GameData.Instance.GetVideoAdsData().RewardResources.Count)
		{
			return true;
		}
		return false;
	}

	public float VideoAdRewardResourceTimeLeft(double time)
	{
		return Mathf.Max(0f, (float)((double)GameData.Instance.GetVideoAdsData().CooldownRewardResources - (time - FirstVideoTSRewardResource)));
	}

	public ResourceData WatchVideoForRewardResource(double time)
	{
		List<ResourceData> rewardResources = GameData.Instance.GetVideoAdsData().RewardResources;
		if (rewardResources.Count > 0 && IndexRewardResource < rewardResources.Count)
		{
			if (IndexRewardResource == 0)
			{
				FirstVideoTSRewardResource = time;
			}
			ResourceData result = SetupReward(rewardResources[IndexRewardResource]);
			IndexRewardResource++;
			return result;
		}
		return null;
	}

	private static ResourceData SetupReward(ResourceData reward)
	{
		if (reward.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			return GetLevelReward(UserState.Instance.MaxLevelReached, GameData.Instance.GetVideoAdsLevelRewards(), GameData.Instance.GetVideoAdsData().VariabilityGold);
		}
		return reward;
	}

	private static ResourceData GetLevelReward(int levelId, Dictionary<int, ResourceData> levelRewards, float variance)
	{
		while (!levelRewards.ContainsKey(levelId))
		{
			levelId--;
		}
		if (levelRewards.ContainsKey(levelId))
		{
			float num = levelRewards[levelId].Value;
			float num2 = Random.Range(0f - variance, variance);
			float num3 = num + num * num2;
			return new ResourceData(GameResourcesManager.ResourceType.GOLD, (int)num3);
		}
		return null;
	}
}
