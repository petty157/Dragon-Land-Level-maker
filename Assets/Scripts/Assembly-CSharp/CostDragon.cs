public class CostDragon
{
	public enum UseToBuy
	{
		COINS = 0,
		GEMS = 1
	}

	private UseToBuy costType;

	private int _quantity;

	public UseToBuy CostType
	{
		get
		{
			return costType;
		}
	}

	public int Quantity
	{
		get
		{
			return _quantity;
		}
	}

	public CostDragon(UseToBuy isGold, int quant)
	{
		costType = isGold;
		_quantity = quant;
	}
}
