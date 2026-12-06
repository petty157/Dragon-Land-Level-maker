using System.Collections.Generic;

public class GamePlayExperienceController
{
	private Dictionary<int, int> _dragonXp = new Dictionary<int, int>();

	private Dictionary<GAMEPLAY_ITEM, int> _objectXp = new Dictionary<GAMEPLAY_ITEM, int>();

	public void AddXP(int dragonID, GAMEPLAY_ITEM item)
	{
		if (!_dragonXp.ContainsKey(dragonID))
		{
			_dragonXp.Add(dragonID, 0);
		}
		_dragonXp[dragonID] += GameData.Instance.GamePlayExperienceData.DicItems[item];
		if (!_objectXp.ContainsKey(item))
		{
			_objectXp.Add(item, 0);
		}
		_objectXp[item] += GameData.Instance.GamePlayExperienceData.DicItems[item];
	}

	public int GetDragonXp(int dragonID)
	{
		if (_dragonXp.ContainsKey(dragonID))
		{
			return _dragonXp[dragonID];
		}
		return 0;
	}

	public int GetObjectExp(GAMEPLAY_ITEM item)
	{
		if (_objectXp.ContainsKey(item))
		{
			return _objectXp[item];
		}
		return 0;
	}

	public int GetAllExp()
	{
		int num = 0;
		for (int i = 0; i < 14; i++)
		{
			if (_objectXp.ContainsKey((GAMEPLAY_ITEM)i))
			{
				num += _objectXp[(GAMEPLAY_ITEM)i];
			}
		}
		return num;
	}

	public bool ApplyXpToDragons(int dragonID)
	{
		if (!_dragonXp.ContainsKey(dragonID))
		{
			_dragonXp.Add(dragonID, 0);
		}
		return UserState.Instance.AddExperienceToDragon(dragonID, false, true, _dragonXp[dragonID], "Stage", EventTrackerHelper.GetStageSessionUID());
	}
}
