using System.Collections.Generic;
using SocialPoint.Attributes;

public class MPTournamentData
{
	private const string IDKey = "id";

	private const string TitleKey = "title";

	private const string CategoriesKey = "categories";

	private const string StartDateKey = "start_date";

	private const string EndDateKey = "end_date";

	private const string WeekdayKey = "week_day";

	private const string TimeKey = "time";

	private const string MessageCenterIconKey = "message_center_icon";

	private const string MessageCenterTitleKey = "message_center_title_id";

	private const string MessageCenterPrizeDescKey = "message_center_prize_description_tid";

	private const string MessageCenterPrizeActionKey = "message_center_prize_action_tid";

	private const string MessageCenterNoPrizeDescKey = "message_center_no_prize_description_tid";

	private const string MessageCenterNoPrizeActionKey = "message_center_no_prize_action_tid";

	public string ID;

	public string Title;

	public List<string> CategoriesID { get; set; }

	public Dictionary<MPCategory, MPTournamentCategory> Categories { get; set; }

	public int StartDateWeekDay { get; set; }

	public float StartDateTime { get; set; }

	public int EndDateWeekDay { get; set; }

	public float EndDateTime { get; set; }

	public string MessageCenterIcon { get; set; }

	public string MessageCenterTitle { get; set; }

	public string MessageCenterPrizeDescription { get; set; }

	public string MessageCenterPrizeAction { get; set; }

	public string MessageCenterNoPrizeDescription { get; set; }

	public string MessageCenterNoPrizeAction { get; set; }

	public MPTournamentData(AttrDic node)
	{
		ID = node["id"].AsValue.ToString();
		Title = node["title"].AsValue.ToString();
		CategoriesID = new List<string>();
		IEnumerator<Attr> enumerator = node["categories"].AsList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				CategoriesID.Add(asList[i].AsValue.ToString());
			}
		}
		StartDateWeekDay = node["start_date"].AsDic["week_day"].AsValue.ToInt();
		StartDateTime = node["start_date"].AsDic["time"].AsValue.ToFloat();
		EndDateWeekDay = node["end_date"].AsDic["week_day"].AsValue.ToInt();
		EndDateTime = node["end_date"].AsDic["time"].AsValue.ToFloat();
		MessageCenterIcon = node["message_center_icon"].AsValue.ToString();
		MessageCenterTitle = node["message_center_title_id"].AsValue.ToString();
		MessageCenterPrizeDescription = node["message_center_prize_description_tid"].AsValue.ToString();
		MessageCenterPrizeAction = node["message_center_prize_action_tid"].AsValue.ToString();
		MessageCenterNoPrizeDescription = node["message_center_no_prize_description_tid"].AsValue.ToString();
		MessageCenterNoPrizeAction = node["message_center_no_prize_action_tid"].AsValue.ToString();
		Categories = new Dictionary<MPCategory, MPTournamentCategory>();
	}

	public void AddCategory(MPCategory category, MPTournamentCategory tournamentCategory)
	{
		Categories.Add(category, tournamentCategory);
	}
}
