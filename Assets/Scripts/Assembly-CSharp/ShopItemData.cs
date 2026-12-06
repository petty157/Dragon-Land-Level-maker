using System;

public class ShopItemData
{
	public int Id { get; private set; }

	public GameResourcesManager.ResourceType Type { get; private set; }

	public string Name { get; private set; }

	public int Gems { get; private set; }

	public int Coins { get; private set; }

	public string ImageName { get; private set; }

	public int Amount { get; private set; }

	public PayMethod BuyUsing { get; private set; }

	public string ExtraInfo { get; private set; }

	public ShopItemData(int id, string type, string name, int gems, int coins, string image_name, int amount, string extraInfo)
	{
		Id = id;
		Type = (GameResourcesManager.ResourceType)(int)Enum.Parse(typeof(GameResourcesManager.ResourceType), type);
		Name = name;
		Gems = gems;
		Coins = coins;
		ImageName = image_name;
		Amount = amount;
		ExtraInfo = extraInfo;
		BuyUsing = useToBuy();
	}

	public bool CanBuyItem()
	{
		if (BuyUsing == PayMethod.COINS)
		{
			if (UserState.Instance.Coins >= Coins)
			{
				return true;
			}
		}
		else if (BuyUsing == PayMethod.GEMS && UserState.Instance.Gems >= Gems)
		{
			return true;
		}
		return false;
	}

	public void BuyItem()
	{
		UserState.Instance.BuyCrystal(this);
	}

	private PayMethod useToBuy()
	{
		if (Coins == 0)
		{
			return PayMethod.GEMS;
		}
		if (Gems == 0)
		{
			return PayMethod.COINS;
		}
		return PayMethod.NONE;
	}
}
