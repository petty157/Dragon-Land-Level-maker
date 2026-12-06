public class BoosterCostInfo
{
	public int Level { get; private set; }

	public float Percent { get; private set; }

	public ResourceData Cost { get; private set; }

	public BoosterCostInfo(int level, float percent, ResourceData cost)
	{
		Level = level;
		Percent = percent;
		Cost = cost;
	}
}
