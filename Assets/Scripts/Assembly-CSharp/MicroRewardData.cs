public class MicroRewardData
{
	public const int NextWayPointNotExists = -1;

	public const int DefaultNextWayPointCoins = 0;

	public int WayPoint { get; private set; }

	public ResourceData Reward { get; private set; }

	public MicroRewardData(int checkpoint, ResourceData reward)
	{
		WayPoint = checkpoint;
		Reward = reward;
	}

	public void UpdateRewardValue(int goldValue)
	{
		if (Reward.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			Reward.Value = (int)(Reward.Multiplier * (float)goldValue);
		}
	}

	public int GetGoldValue()
	{
		if (Reward.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			return (int)(Reward.Multiplier * (float)GameData.Instance.GetMicroWayPointsGoldRewardsByNode(UserState.Instance.MaxLevelReachedAnyEpisode));
		}
		return Reward.Value;
	}

	public string GetRewardIcon()
	{
		return GameResourcesManager.GetIconResource(Reward);
	}
}
