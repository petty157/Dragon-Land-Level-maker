public class GachaRewardListData
{
	public int Id { get; private set; }

	public string Icon { get; private set; }

	public string Amount { get; private set; }

	public string Resource { get; private set; }

	public GachaRewardListData(int id, string icon, string amount, string resource)
	{
		Id = id;
		Icon = icon;
		Amount = amount;
		Resource = resource;
	}
}
