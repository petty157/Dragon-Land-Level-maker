public class GachaRewardDataFirstTry
{
	public int Id { get; private set; }

	public ResourceData RewardFree { get; private set; }

	public GachaRewardDataFirstTry(int id, ResourceData rewardFree)
	{
		Id = id;
		RewardFree = rewardFree;
	}
}
