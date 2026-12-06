public class MicroRewardGoldValuesData
{
	public int NodeId { get; private set; }

	public int Value { get; private set; }

	public MicroRewardGoldValuesData(int nodeId, int value)
	{
		NodeId = nodeId;
		Value = value;
	}
}
