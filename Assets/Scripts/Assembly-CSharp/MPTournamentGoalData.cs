using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

public class MPTournamentGoalData
{
	private const string IDKey = "id";

	private const string NUMIDKey = "num_id";

	private const string GoalDescKey = "goal_desc";

	private const string RewardKey = "reward";

	private const string GoalTypeKey = "requirement_type";

	private const string RequirementsKey = "requirements";

	private const string ReqAmountKey = "amount";

	private const string ReqTypeKey = "type";

	private const string NotifTextKey = "goal_notif_text";

	public string ID { get; private set; }

	public int NumID { get; private set; }

	public string GoalDescription { get; private set; }

	public string NotifText { get; private set; }

	public Dictionary<MPCategory, KeyValuePair<NetworkBoosterType, int>> Requirements { get; private set; }

	public Dictionary<MPCategory, ResourceData> Rewards { get; private set; }

	public TypeTournamentGoal TypeGoal { get; private set; }

	public int GoalProgress { get; set; }

	public bool IsActive { get; set; }

	public bool IsNotificatedCompleted { get; set; }

	public MPTournamentGoalData(AttrDic node)
	{
		Rewards = new Dictionary<MPCategory, ResourceData>();
		Requirements = new Dictionary<MPCategory, KeyValuePair<NetworkBoosterType, int>>();
		ID = node["id"].AsValue.ToString();
		NumID = node["num_id"].AsValue.ToInt();
		GoalDescription = node["goal_desc"].AsValue.ToString();
		NotifText = node["goal_notif_text"].AsValue.ToString();
		AttrList asList = node["reward"].AsDic["reward"].AsList;
		IEnumerator<Attr> enumerator = asList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current.AsDic.ElementAt(0);
			Rewards.Add(GetCategory(keyValuePair.Key), new ResourceData(keyValuePair.Value.AsDic));
		}
		SetTypeGoal(node["requirement_type"].AsValue.ToString());
		AttrList asList2 = node["requirements"].AsDic["requirements"].AsList;
		IEnumerator<Attr> enumerator2 = asList2.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			KeyValuePair<string, Attr> keyValuePair2 = enumerator2.Current.AsDic.ElementAt(0);
			MPCategory category = GetCategory(keyValuePair2.Key);
			int value = keyValuePair2.Value.AsDic["amount"].AsValue.ToInt();
			NetworkBoosterType key = NetworkBoosterType.NONE;
			if (keyValuePair2.Value.AsDic.ContainsKey("type"))
			{
				string value2 = keyValuePair2.Value.AsDic["type"].AsValue.ToString();
				key = ((!string.IsNullOrEmpty(value2)) ? ((NetworkBoosterType)(int)Enum.Parse(typeof(NetworkBoosterType), value2)) : NetworkBoosterType.NONE);
			}
			Requirements.Add(category, new KeyValuePair<NetworkBoosterType, int>(key, value));
		}
	}

	public string GetLocalizedDecription(MPCategory categ)
	{
		string text = Localization.Get(GoalDescription);
		text.Replace("{0}", Requirements[categ].Value.ToString());
		text.Replace("{1}", Localization.Get(Requirements[categ].Key.ToString()));
		return text;
	}

	public void AddProgress(MPCategory categ, int amount, NetworkBoosterType type = NetworkBoosterType.NONE)
	{
		if (TypeGoal != TypeTournamentGoal.USE_SPEC_BOOSTER || Requirements[categ].Key == type)
		{
			GoalProgress += amount;
			if (Achieved(categ))
			{
				GameData.Instance.GetMessageData().AddNotificationTournamentGoal("NotificationDailyGoal", ID);
			}
		}
	}

	public void AdminPanelAddProgress(MPCategory categ)
	{
		GoalProgress = Requirements[categ].Value;
		if (Achieved(categ))
		{
			GameData.Instance.GetMessageData().AddNotificationTournamentGoal("NotificationDailyGoal", ID);
		}
	}

	public bool Achieved(MPCategory categ)
	{
		return GoalProgress >= Requirements[categ].Value;
	}

	public static MPCategory GetCategory(string text)
	{
		MPCategory result = MPCategory.BRONZE;
		switch (text)
		{
		case "silver":
			result = MPCategory.SILVER;
			break;
		case "gold":
			result = MPCategory.GOLD;
			break;
		}
		return result;
	}

	private void SetTypeGoal(string text)
	{
		switch (text)
		{
		case "score_points":
			TypeGoal = TypeTournamentGoal.SCORE_POINTS;
			break;
		case "win_races":
			TypeGoal = TypeTournamentGoal.WIN_RACES;
			break;
		case "win_races_row":
			TypeGoal = TypeTournamentGoal.WIN_RACES_ROW;
			break;
		case "use_booster":
			TypeGoal = TypeTournamentGoal.USE_BOOSTER;
			break;
		case "use_spec_booster":
			TypeGoal = TypeTournamentGoal.USE_SPEC_BOOSTER;
			break;
		}
	}
}
