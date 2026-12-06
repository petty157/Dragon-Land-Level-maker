public class GachaRewardData
{
	public int Id { get; private set; }

	public float Chance { get; private set; }

	public ResourceData Reward { get; private set; }

	public bool Premium { get; private set; }

	public float Cost { get; private set; }

	public float Weight { get; set; }

	public GachaRewardData(int id, float chance, ResourceData reward, bool premium, float cost)
	{
		Id = id;
		Chance = chance;
		Reward = reward;
		Premium = premium;
		Cost = cost;
		Weight = 0f;
	}
}
