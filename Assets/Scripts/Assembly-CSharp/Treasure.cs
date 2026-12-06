public class Treasure
{
	public enum UseToBuy
	{
		COINS = 0,
		GEMS = 1,
		LIVES = 2,
		DRAGONS = 3
	}

	private UseToBuy _isGold;

	private int _quantity;

	public UseToBuy isGold
	{
		get
		{
			return _isGold;
		}
	}

	public int Quantity
	{
		get
		{
			return _quantity;
		}
	}

	public Treasure(string treasure, int quant)
	{
		selectTreasure(treasure);
		_quantity = quant;
	}

	private void selectTreasure(string treasure)
	{
		if (treasure == "d")
		{
			_isGold = UseToBuy.DRAGONS;
		}
		else if ("c".Equals(treasure))
		{
			_isGold = UseToBuy.GEMS;
		}
		else if (treasure == "i")
		{
			_isGold = UseToBuy.LIVES;
		}
		else if ("g".Equals(treasure))
		{
			_isGold = UseToBuy.COINS;
		}
	}
}
