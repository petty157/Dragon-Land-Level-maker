using System.Collections.Generic;

public class DragonBoostCost
{
	private List<BoosterCostInfo> _boostList;

	public List<BoosterCostInfo> BoostList
	{
		get
		{
			return _boostList;
		}
	}

	public DragonBoostCost(List<BoosterCostInfo> upgradeList)
	{
		_boostList = upgradeList;
	}

	public BoosterCostInfo GetBoostInfo(int level)
	{
		if (level < 0)
		{
			return new BoosterCostInfo(0, 0f, new ResourceData(GameResourcesManager.ResourceType.GEMS, 0));
		}
		if (level >= _boostList.Count)
		{
			return null;
		}
		return _boostList[level];
	}

	public bool IsAtMax(int levelBoost)
	{
		return _boostList[_boostList.Count - 1].Level == levelBoost;
	}
}
