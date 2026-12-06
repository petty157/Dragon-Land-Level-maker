public class DragonUpgradeCostData
{
	public UpgradeCostDragon UpgradeCost;

	public int Level { get; private set; }

	public DragonUpgradeCostData(int level, UpgradeCostDragon upgradeD)
	{
		Level = level;
		UpgradeCost = upgradeD;
	}
}
