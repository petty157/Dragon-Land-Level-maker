public class LifePowerUpItem : PowerUpItem
{
	public override int Amount
	{
		get
		{
			return UserState.Instance.Lives;
		}
	}

	public override bool CanBuyItem
	{
		get
		{
			return base.CanBuyItem;
		}
	}

	public override bool ShopButtonCanBuyItem
	{
		get
		{
			return true;
		}
	}

	public LifePowerUpItem(ItemData itemData)
		: base(itemData)
	{
	}

	public override void Init()
	{
	}

	public override void Update(float deltaTime)
	{
	}

	public override bool BuyItem()
	{
		return UserState.Instance.BuyLifeItem(base.Id, "Store", string.Empty);
	}
}
