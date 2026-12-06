using System.Collections.Generic;

public class VideoAdsData
{
	public bool Enable { get; private set; }

	public int MinLevelIdLivesRequired { get; private set; }

	public int MinLevelIdResourceRequired { get; private set; }

	public int MinLiveRequired { get; private set; }

	public int DailyMaxLive { get; private set; }

	public float CooldownLive { get; private set; }

	public ResourceData RewardLive { get; private set; }

	public float CooldownRewardResources { get; private set; }

	public float VariabilityGold { get; private set; }

	public List<ResourceData> RewardResources { get; private set; }

	public bool ShowAtLobby { get; private set; }

	public bool ShowAtNodemap { get; private set; }

	public VideoAdsData(bool enable, int minLevelIdLivesRequired, int minLevelIdResourceRequired, int minLiveRequired, int dailyMax, float cooldown, ResourceData reward, float cooldownRewardResources, float variabilityGold, List<ResourceData> rewardresources, bool showAtLobby, bool showAtNodemap)
	{
		Enable = enable;
		MinLevelIdLivesRequired = minLevelIdLivesRequired;
		MinLevelIdResourceRequired = minLevelIdResourceRequired;
		MinLiveRequired = minLiveRequired;
		DailyMaxLive = dailyMax;
		CooldownLive = cooldown;
		RewardLive = reward;
		CooldownRewardResources = cooldownRewardResources;
		VariabilityGold = variabilityGold;
		RewardResources = rewardresources;
		ShowAtLobby = showAtLobby;
		ShowAtNodemap = showAtNodemap;
	}
}
