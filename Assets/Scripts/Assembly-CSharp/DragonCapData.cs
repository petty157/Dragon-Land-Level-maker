public class DragonCapData
{
	public static readonly int DefaultEvolutionTime;

	public int MaxLevel { get; private set; }

	public int TierCap { get; private set; }

	public int UpgradeTime { get; private set; }

	public int UpgradeCost { get; private set; }

	public DragonCapData(int tier, int maxLevel, int upgradeTime, int upgradeCost)
	{
		TierCap = tier;
		MaxLevel = maxLevel;
		UpgradeTime = upgradeTime;
		UpgradeCost = upgradeCost;
	}
}
