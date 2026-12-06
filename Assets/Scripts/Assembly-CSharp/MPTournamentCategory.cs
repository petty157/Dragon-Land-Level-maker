using System.Collections.Generic;
using SocialPoint.Attributes;

public class MPTournamentCategory
{
	private const string IDKey = "id";

	private const string NameKey = "tid_name";

	private const string ImageKey = "image";

	private const string PromoKey = "promoting_players";

	private const string DemoKey = "demoting_players";

	private const string GoldMultKey = "gold_multiplier";

	private const string GemPercKey = "gem_percentage";

	private const string TournamentRewKey = "tournament_rewards";

	private const string ProgressionRewKey = "progression_rewards";

	private const string StreakRewKey = "streak_rewards";

	private const string RewardsKey = "rewards";

	public string ID { get; private set; }

	public string CategName { get; private set; }

	public string CategIcon { get; private set; }

	public float PromoAmount { get; private set; }

	public float DemoAmount { get; private set; }

	public int GoldMultiplier { get; private set; }

	public float GemPercentage { get; private set; }

	public List<PosReward> listPosRewards { get; set; }

	public MPTournamentCategory(AttrDic node)
	{
		ID = node["id"].AsValue.ToString();
		CategName = node["tid_name"].AsValue.ToString();
		CategIcon = node["image"].AsValue.ToString();
		PromoAmount = node["promoting_players"].AsValue.ToFloat();
		DemoAmount = node["demoting_players"].AsValue.ToFloat();
		GoldMultiplier = node["gold_multiplier"].AsValue.ToInt();
		GemPercentage = node["gem_percentage"].AsValue.ToFloat();
		AttrList asList = node["tournament_rewards"].AsDic["rewards"].AsList;
		listPosRewards = new List<PosReward>();
		IEnumerator<Attr> enumerator = asList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PosReward item = new PosReward(enumerator.Current.AsDic);
			listPosRewards.Add(item);
		}
	}

	public PosReward GetPosReward(int positionInRanking)
	{
		int num = 9999;
		for (int i = 0; i < listPosRewards.Count; i++)
		{
			if (listPosRewards[i].To >= positionInRanking && listPosRewards[i].From <= positionInRanking)
			{
				num = i;
				break;
			}
		}
		if (num == 9999)
		{
			return null;
		}
		return listPosRewards[num];
	}

	public int GetIndexReward(int positionInRanking)
	{
		int result = 9999;
		for (int i = 0; i < listPosRewards.Count; i++)
		{
			if (listPosRewards[i].To >= positionInRanking && listPosRewards[i].From <= positionInRanking)
			{
				result = i;
				break;
			}
		}
		return result;
	}
}
