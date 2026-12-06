public class HeartPowerUpItem : InmediatePowerUpItem
{
	public override bool CanUseItem
	{
		get
		{
			return base.CanUseItem && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().IsDamaged;
		}
	}

	public HeartPowerUpItem(ItemData itemData)
		: base(itemData)
	{
	}

	public override void Init()
	{
	}

	public override void Update(float deltaTime)
	{
	}

	public override void ApplyPowerUp()
	{
		if (CanUseItem)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().AddHeart(50);
		}
	}
}
