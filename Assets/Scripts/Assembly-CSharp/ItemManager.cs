using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemManager
{
	public List<BaseItem> NotShopItems { get; private set; }

	public List<BaseItem> ShopItems { get; private set; }

	public List<PowerUpItem> PowerUpItems { get; private set; }

	public ItemManager(IEnumerable<ItemData> itemDataList)
	{
		ShopItems = new List<BaseItem>();
		PowerUpItems = new List<PowerUpItem>();
		foreach (ItemData itemData in itemDataList)
		{
			if (itemData.CanStore)
			{
				PowerUpItem item = ProcessPowerup(itemData);
				PowerUpItems.Add(item);
				ShopItems.Add(item);
			}
			else
			{
				ShopItems.Add(ProcessPowerup(itemData));
			}
		}
		ReorderShopItems();
	}

	private PowerUpItem ProcessPowerup(ItemData itemData)
	{
		switch (itemData.ItemType)
		{
		case PowerUpType.ATTACK:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.SPECIAL_ATTACK:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.SHIELD:
			return new ShieldPowerUpItem(itemData);
		case PowerUpType.HEART:
			return new HeartPowerUpItem(itemData);
		case PowerUpType.INVULNERABLE:
			return new InvulnerabilityPowerUpItem(itemData);
		case PowerUpType.STAMINA:
			return new PassivePowerUpItem(itemData);
		case PowerUpType.TURBO:
			return new PassivePowerUpItem(itemData);
		case PowerUpType.LIFE:
			return new LifePowerUpItem(itemData);
		case PowerUpType.ENERGY:
			return new EnergyPowerUpItem(itemData);
		case PowerUpType.EXTRA_JUMP:
			return new PassivePowerUpItem(itemData);
		case PowerUpType.MISSILE:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.STORM:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.TELEPORT:
			return new ActivePowerUpItem(itemData);
		case PowerUpType.HEALTH:
			return new HealthPowerUpItem(itemData);
		default:
			throw new ArgumentException(string.Format("Unknown powerup named: {0}", itemData.Name));
		}
	}

	private void ReorderShopItems()
	{
		ShopItems.Sort((BaseItem x, BaseItem y) => x.ShopOrder.CompareTo(y.ShopOrder));
	}

	public BaseItem FindById(int id)
	{
		BaseItem baseItem = FindPowerUpById(id);
		if (baseItem == null)
		{
			baseItem = FindQuickUseItemById(id);
		}
		return baseItem;
	}

	public PowerUpItem FindPowerUpById(int id)
	{
		return PowerUpItems.Find((PowerUpItem i) => i.Id == id);
	}

	public PowerUpItem FindPowerUpByTypeAndCategory(PowerUpType itemType, PowerUpCategory itemCategory)
	{
		for (int i = 0; i < PowerUpItems.Count; i++)
		{
			if (PowerUpItems[i].ItemType == itemType && PowerUpItems[i].ItemCategory == itemCategory)
			{
				return PowerUpItems[i];
			}
		}
		Debug.LogWarning("ItemManager : could not find item " + itemType.ToString() + " in category " + itemCategory);
		return null;
	}

	public BaseItem FindShopItemByTypeAndCategory(PowerUpType itemType, PowerUpCategory itemCategory)
	{
		for (int i = 0; i < ShopItems.Count; i++)
		{
			if (ShopItems[i].ItemInShop && ShopItems[i].ItemType == itemType && ShopItems[i].ItemCategory == itemCategory)
			{
				return ShopItems[i];
			}
		}
		Debug.LogWarning("ItemManager : could not find shop item " + itemType.ToString() + " in category " + itemCategory);
		return null;
	}

	public BaseItem FindQuickUseItemById(int id)
	{
		return ShopItems.Find((BaseItem i) => i.Id == id);
	}

	public List<ItemUserState> GetStorablePowerUpItemData()
	{
		return PowerUpItems.Select((PowerUpItem i) => i.ItemStateRef).ToList();
	}
}
