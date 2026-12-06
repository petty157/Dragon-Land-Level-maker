using System;
using System.Collections.Generic;

public class ItemData
{
	public const int ItemLifeId = 6;

	public const int ItemEnergyId = 7;

	public const int ItemHealthId = 8;

	public const int ItemReviveId = 100;

	public int Id { get; private set; }

	public int Order { get; private set; }

	public string Name { get; private set; }

	public string PrefabName { get; private set; }

	public string SpriteName { get; private set; }

	public string PrefabGUIName { get; private set; }

	public bool InShop { get; private set; }

	public bool CanStore { get; private set; }

	public PowerUpType ItemType { get; private set; }

	public PowerUpCategory ItemCategory { get; private set; }

	public int Priority { get; private set; }

	public Dictionary<string, string> ExtraData { get; private set; }

	public PayMethod BuyUsing { get; private set; }

	public int PriceCoins { get; private set; }

	public int PriceGems { get; private set; }

	public string GUITextureImageName { get; private set; }

	public bool ShowOnStorage { get; private set; }

	public ItemData(int id, int order, string name, bool onStorage, string prefabName, string prefabGUIName, int coins, int gems, bool inShop, bool canStore, string type, string category, int priority, Dictionary<string, string> extra, string spriteName)
	{
		Id = id;
		Order = order;
		Name = name;
		PrefabName = prefabName;
		PrefabGUIName = prefabGUIName;
		SpriteName = spriteName;
		PriceCoins = coins;
		InShop = inShop;
		CanStore = canStore;
		Priority = priority;
		ExtraData = extra;
		BuyUsing = useToBuy();
		PriceGems = gems;
		ShowOnStorage = onStorage;
		if (string.IsNullOrEmpty(type))
		{
			ItemType = PowerUpType.NONE;
		}
		else
		{
			ItemType = (PowerUpType)(int)Enum.Parse(typeof(PowerUpType), type);
		}
		if (string.IsNullOrEmpty(category))
		{
			ItemCategory = PowerUpCategory.NONE;
		}
		else
		{
			ItemCategory = (PowerUpCategory)(int)Enum.Parse(typeof(PowerUpCategory), category);
		}
	}

	public int Price()
	{
		if (PriceCoins == 0)
		{
			return PriceGems;
		}
		if (PriceGems == 0)
		{
			return PriceCoins;
		}
		return 0;
	}

	public int PriceSoft()
	{
		return PriceCoins;
	}

	public int PriceHard()
	{
		return PriceGems;
	}

	private PayMethod useToBuy()
	{
		if (PriceCoins == 0)
		{
			return PayMethod.GEMS;
		}
		if (PriceGems == 0)
		{
			return PayMethod.COINS;
		}
		return PayMethod.NONE;
	}
}
