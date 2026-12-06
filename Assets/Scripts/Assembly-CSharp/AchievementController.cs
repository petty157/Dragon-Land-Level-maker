using System.Collections.Generic;

public class AchievementController
{
	private static AchievementController _instance;

	private ISendAchievement _achievement;

	public static AchievementController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AchievementController();
			}
			return _instance;
		}
	}

	public AchievementController()
	{
		_achievement = new AndroidAchievement();
	}

	public void CheckSkillsUnlock()
	{
		Dictionary<int, DragonUserState> getDragonsOwned = UserState.Instance.GetDragonsOwned;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, DragonUserState> item in getDragonsOwned)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(item.Value.Id);
			if (!list.Contains(dragonById.SpecialSkillId))
			{
				list.Add(dragonById.SpecialSkillId);
			}
		}
		if (list.Count >= (int)GameData.Instance.GetGlobalSettingsByKey("different_skills_achivement", 5f))
		{
			DoAchivement(Achievement.UNLOCK_SKILLS);
		}
	}

	public void CheckFastrack(int number)
	{
		if (number >= (int)GameData.Instance.GetGlobalSettingsByKey("different_fastracks_achivement", 6f))
		{
			DoAchivement(Achievement.PASS_FASTRACK);
		}
	}

	public void UnlockNode()
	{
		DoAchivement(Achievement.LOCKED_NODE);
	}

	public void WinMultiplayerRace()
	{
		DoAchivement(Achievement.WIN_MULTIPLAYER);
	}

	public void MakeCombo(int number)
	{
		if (number >= (int)GameData.Instance.GetGlobalSettingsByKey("make_combo_achivement", 5f))
		{
			DoAchivement(Achievement.MAKE_COMBO);
		}
	}

	public void CheckGetSkin()
	{
		DoAchivement(Achievement.GET_SKIN);
	}

	private void UnlockEarthDragon()
	{
		DoAchivement(Achievement.UNLOCK_ROCKY);
	}

	private void UnlockPlantDragon()
	{
		DoAchivement(Achievement.UNLOCK_FLORA);
	}

	private void UnlockBlizzardDragon()
	{
		DoAchivement(Achievement.UNLOCK_BLIZZY);
	}

	private void UnlockIceCubeDragon()
	{
		DoAchivement(Achievement.UNLOCK_ICE_CUBE);
	}

	public void CheckUnlockDragon(int id)
	{
		switch (id)
		{
		case 1:
			UnlockEarthDragon();
			break;
		case 3:
			UnlockPlantDragon();
			break;
		case 6:
			UnlockBlizzardDragon();
			break;
		case 8:
			UnlockIceCubeDragon();
			break;
		case 2:
		case 4:
		case 5:
		case 7:
			break;
		}
	}

	private void DoAchivement(Achievement type)
	{
		string achivementId = GameData.Instance.GetAchivementId(type);
		if (achivementId != string.Empty)
		{
			_achievement.DoAchievement(type, achivementId);
		}
	}

	public void CompleteAchievementAdminPanel(Achievement type)
	{
		Apk03SettingsRuntime.BeforeAdminCompleteAchievement((int)type);
		DoAchivement(type);
	}
}
