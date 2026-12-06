public class DailybonusData
{
	public string Uuid { get; private set; }

	public bool Processed { get; private set; }

	public ResourceData Reward { get; private set; }

	public int Day { get; private set; }

	public bool IsCurrent { get; set; }

	public bool IsNext { get; set; }

	public DailybonusData()
	{
	}

	public DailybonusData(string uuid, bool processed, ResourceData reward, int day)
	{
		Uuid = uuid;
		Processed = processed;
		Reward = reward;
		Day = day;
		IsCurrent = false;
		IsNext = false;
	}
}
