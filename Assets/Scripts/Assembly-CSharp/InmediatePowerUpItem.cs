public abstract class InmediatePowerUpItem : PowerUpItem
{
	public InmediatePowerUpItem(ItemData itemData)
		: base(itemData)
	{
	}

	public abstract void ApplyPowerUp();
}
