public class InGameTipsData
{
	public int Id { get; private set; }

	public string Tip { get; private set; }

	public InGameTipsData(int id, string tip)
	{
		Id = id;
		Tip = tip;
	}
}
