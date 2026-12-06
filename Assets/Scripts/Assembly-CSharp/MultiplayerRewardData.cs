public class MultiplayerRewardData
{
	public int Position { get; private set; }

	public ResourceData RewardResource { get; private set; }

	public int Points { get; private set; }

	public float GemsRatio { get; private set; }

	public MultiplayerRewardData(int position, ResourceData reward, int points, float gemsRatio)
	{
		Position = position;
		RewardResource = reward;
		Points = points;
		GemsRatio = gemsRatio;
	}
}
