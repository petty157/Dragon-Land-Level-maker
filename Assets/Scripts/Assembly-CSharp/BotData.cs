using UnityEngine;

public class BotData
{
	public int Chance { get; private set; }

	public int MinBoosterTime { get; private set; }

	public int MaxBoosterTime { get; private set; }

	public int PathNormalChance { get; private set; }

	public int PathBoosterChance { get; private set; }

	public int MinLevel { get; private set; }

	public int MaxLevel { get; private set; }

	public BotData(int chance, int minBoosterTime, int maxBoosterTime, int pathNormalChance, int pathBoosterChance, int minLevel, int maxLevel)
	{
		Chance = chance;
		MinBoosterTime = minBoosterTime;
		MaxBoosterTime = maxBoosterTime;
		PathNormalChance = pathNormalChance;
		PathBoosterChance = pathBoosterChance;
		MinLevel = minLevel;
		MaxLevel = maxLevel;
	}

	public int GetRandomPath()
	{
		int num = Random.Range(0, PathNormalChance + PathBoosterChance);
		if (num < PathNormalChance)
		{
			return 0;
		}
		return 1;
	}
}
