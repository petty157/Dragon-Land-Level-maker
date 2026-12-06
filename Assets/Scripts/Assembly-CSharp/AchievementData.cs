using System;

public class AchievementData
{
	private string _idAchievement = string.Empty;

	private Achievement _typeAchievement;

	public Achievement AchievementType
	{
		get
		{
			return _typeAchievement;
		}
	}

	public string IdAchievement
	{
		get
		{
			return _idAchievement;
		}
	}

	public string IdAchievementIOS { get; private set; }

	public string IdAchievementAndroid { get; private set; }

	public AchievementData(string idAchievement, string typeAchivement, string idAchievementIOS, string idAchievementAndroid)
	{
		_idAchievement = idAchievement;
		IdAchievementIOS = idAchievementIOS;
		IdAchievementAndroid = idAchievementAndroid;
		try
		{
			object obj = Enum.Parse(typeof(Achievement), typeAchivement.ToUpper());
			if (obj != null)
			{
				_typeAchievement = (Achievement)(int)obj;
			}
			else
			{
				_typeAchievement = Achievement.ACHIVEMENT_NONE;
			}
		}
		catch
		{
		}
	}
}
