public abstract class BaseItem
{
	protected ItemData ItemDataRef { get; private set; }

	public int Id
	{
		get
		{
			return ItemDataRef.Id;
		}
	}

	public PayMethod BuyUsing
	{
		get
		{
			return ItemDataRef.BuyUsing;
		}
	}

	public int Price
	{
		get
		{
			return ItemDataRef.Price();
		}
	}

	public string Name
	{
		get
		{
			return ItemDataRef.Name;
		}
	}

	public int ShopOrder
	{
		get
		{
			return ItemDataRef.Order;
		}
	}

	public PowerUpType ItemType
	{
		get
		{
			return ItemDataRef.ItemType;
		}
	}

	public PowerUpCategory ItemCategory
	{
		get
		{
			return ItemDataRef.ItemCategory;
		}
	}

	public string PrefabName
	{
		get
		{
			return ItemDataRef.PrefabName;
		}
	}

	public string PrefabGUIName
	{
		get
		{
			return ItemDataRef.PrefabGUIName;
		}
	}

	public string SpriteName
	{
		get
		{
			return ItemDataRef.SpriteName;
		}
	}

	public bool ItemInShop
	{
		get
		{
			return ItemDataRef.InShop;
		}
	}

	public virtual bool CanBuyItem
	{
		get
		{
			return UserState.Instance.CanBuyItem(Id);
		}
	}

	public virtual bool ShopButtonCanBuyItem
	{
		get
		{
			return true;
		}
	}

	public virtual bool CanUseItem
	{
		get
		{
			return Amount > 0;
		}
	}

	public abstract int Amount { get; }

	public BaseItem(ItemData itemData)
	{
		ItemDataRef = itemData;
	}

	public virtual bool UsePowerUp()
	{
		if (!CanUseItem)
		{
			return false;
		}
		return UserState.Instance.UseItem(Id);
	}

	public virtual bool BuyItem()
	{
		return UserState.Instance.BuyStorageItem(Id, "Store", string.Empty);
	}
}
