public class UpgradeCostDragon
{
	public enum UseToUpgrade
	{
		COINS = 0,
		GEMS = 1
	}

	private UseToUpgrade _isGold;

	private int _cost;

	public UseToUpgrade isGold
	{
		get
		{
			return _isGold;
		}
	}

	public int Cost
	{
		get
		{
			return _cost;
		}
	}

	public UpgradeCostDragon(UseToUpgrade isGold, int cost)
	{
		_isGold = isGold;
		_cost = cost;
	}
}
