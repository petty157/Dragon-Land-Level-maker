using System.Collections.Generic;

public class DragonLevelExperience
{
	private List<int> _experienceList;

	public DragonLevelExperience(List<int> expList)
	{
		_experienceList = expList;
	}

	public int GetExpNeededForLevel(int level)
	{
		if (_experienceList == null || _experienceList.Count == 0)
			return 100;
		int idx = level - 1;
		if (idx < 0) idx = 0;
		if (idx >= _experienceList.Count) idx = _experienceList.Count - 1;
		return _experienceList[idx];
	}

	public int GetExpForMaxLevel(int level)
	{
		if (_experienceList == null) return 1000;
		int num = 0;
		for (int i = 0; i < _experienceList.Count; i++)
		{
			num += _experienceList[i];
			if (i >= level)
			{
				break;
			}
		}
		return num;
	}

	public int GetExpNeededForLevel(DragonUserState dragon, int level)
	{
		if (dragon == null) return 100;
		int num = GetDragonLevel(dragon.Id, dragon.Experience) - 1;
		int num2 = level - 1;
		int num3 = 0;
		if (_experienceList != null)
		{
			for (int i = num; i < _experienceList.Count && i < num2; i++)
			{
				num3 += _experienceList[i];
			}
		}
		return num3;
	}

	public int GetDragonLevel(int dragonID, int exp)
	{
		DragonData dragonById = (GameData.Instance != null) ? GameData.Instance.GetDragonById(dragonID) : null;
		int result = (dragonById != null) ? dragonById.MaxLevel : 50;
		int num = 0;
		if (_experienceList != null)
		{
			for (int i = 0; i < _experienceList.Count; i++)
			{
				num += _experienceList[i];
				if (exp < num)
				{
					result = i + 1;
					break;
				}
			}
		}
		return result;
	}

	public int GetRemainingExpForNextLevel(int dragonID)
	{
		DragonUserState dragonOwnedById = (UserState.Instance != null) ? UserState.Instance.GetDragonOwnedById(dragonID) : null;
		if (dragonOwnedById == null) return 0;
		int experience = dragonOwnedById.Experience;
		int num = 0;
		if (_experienceList != null)
		{
			for (int i = 0; i < _experienceList.Count; i++)
			{
				num += _experienceList[i];
				if (experience < num)
				{
					break;
				}
			}
		}
		return num - experience;
	}

	public int GetActualLevelExperience(int dragonID)
	{
		DragonUserState dragonOwnedById = (UserState.Instance != null) ? UserState.Instance.GetDragonOwnedById(dragonID) : null;
		if (dragonOwnedById == null) return 0;
		int num = dragonOwnedById.Experience;
		if (_experienceList != null)
		{
			for (int i = 0; i < _experienceList.Count && num - _experienceList[i] >= 0; i++)
			{
				num -= _experienceList[i];
			}
		}
		return num;
	}
}
