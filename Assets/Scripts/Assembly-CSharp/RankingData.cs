using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

public class RankingData
{
	private const string storedFastTrackKey = "stored_fast_track_ranking";

	private Dictionary<RankingType, RankingElements> _dicRankings = new Dictionary<RankingType, RankingElements>();

	private string lastTouramentId;

	public static string StringGivenTournamentType(RankingType type)
	{
		string result = string.Empty;
		switch (type)
		{
		case RankingType.MP_BRONZE:
			result = "bronze";
			break;
		case RankingType.MP_SILVER:
			result = "silver";
			break;
		case RankingType.MP_GOLD:
			result = "gold";
			break;
		case RankingType.MP_PREVIOUS_BRONZE:
			result = "previous_bronze";
			break;
		case RankingType.MP_PREVIOUS_SILVER:
			result = "previous_silver";
			break;
		case RankingType.MP_PREVIOUS_GOLD:
			result = "previous_gold";
			break;
		case RankingType.MP_GLOBAL:
			result = "global";
			break;
		}
		return result;
	}

	private static int SortByScore(RankingCellData o1, RankingCellData o2)
	{
		if (o1.points < o2.points)
		{
			return 1;
		}
		if (o1.points > o2.points)
		{
			return -1;
		}
		return 0;
	}

	public int GetRankingUser(RankingType aType)
	{
		if (PlayerPrefs.HasKey("MPScore" + aType))
		{
			return PlayerPrefs.GetInt("MPScore" + aType);
		}
		return 0;
	}

	public List<RankingCellData> GetRanking(RankingType aType)
	{
		if (_dicRankings.ContainsKey(aType))
		{
			return _dicRankings[aType].Ranking;
		}
		return new List<RankingCellData>();
	}

	public RankingCellData GetUserRankingData(RankingType aType)
	{
		if (_dicRankings.ContainsKey(aType))
		{
			return _dicRankings[aType].User;
		}
		return null;
	}

	public void SetRanking(RankingType aType, int amount)
	{
		PlayerPrefs.SetInt("MPScore" + aType, amount);
	}

	public RankingCellData FindCellID(RankingType aType, ulong id)
	{
		RankingCellData result = null;
		List<RankingCellData> ranking = GetRanking(aType);
		for (int i = 0; i < ranking.Count; i++)
		{
			if (ranking[i].id == id)
			{
				result = ranking[i];
				break;
			}
		}
		return result;
	}

	private void InsertRankingIfNeed(RankingType aType)
	{
		if (GetRanking(aType).Contains(GetUserRankingData(aType)))
		{
			return;
		}
		int points = GetRanking(aType)[GetRanking(aType).Count - 1].points;
		int points2 = GetUserRankingData(aType).points;
		if (points2 > points)
		{
			if (GetRanking(aType).Count >= 100)
			{
				GetRanking(aType).RemoveAt(GetRanking(aType).Count - 1);
			}
			GetRanking(aType).Add(GetUserRankingData(aType));
		}
	}

	public void UpdateRanking()
	{
		for (int i = 0; i < 12; i++)
		{
			_dicRankings[(RankingType)i].Ranking.Sort();
		}
	}

	public void SetRanking(List<RankingCellData> aList, RankingType aRanking)
	{
		if (!_dicRankings.ContainsKey(aRanking))
		{
			_dicRankings.Add(aRanking, new RankingElements());
		}
		_dicRankings[aRanking].Ranking = aList;
	}

	public void SetRanking(RankingCellData rcd, RankingType aRanking)
	{
		if (!_dicRankings.ContainsKey(aRanking))
		{
			_dicRankings.Add(aRanking, new RankingElements());
		}
		_dicRankings[aRanking].User = rcd;
	}

	public int GetUserRanking(RankingType aRanking)
	{
		return _dicRankings[aRanking].User.position;
	}

	private List<RankingCellData> ParseLeaderCellList(AttrList attList)
	{
		List<RankingCellData> list = new List<RankingCellData>();
		IEnumerator<Attr> enumerator = attList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrDic asDic = enumerator.Current.AsDic;
			list.Add(parseUserData(asDic));
		}
		return list;
	}

	private RankingCellData parseUserData(AttrDic dic)
	{
		RankingCellData rankingCellData = new RankingCellData();
		rankingCellData.id = (ulong)dic.Get("id").AsValue.ToLong();
		rankingCellData.name = ((!(dic.Get("name") != null)) ? "UNKNOWN" : dic.Get("name").AsValue.ToString());
		rankingCellData.points = dic.Get("score").AsValue.ToInt();
		rankingCellData.position = dic.Get("position").AsValue.ToInt();
		rankingCellData.levelDragon = dic.Get("level").AsValue.ToInt();
		rankingCellData.dragonID = dic.Get("dragon").AsValue.ToInt();
		rankingCellData.skinID = dic.Get("skin").AsValue.ToInt();
		rankingCellData.category = MPTournamentGoalData.GetCategory(dic.Get("category").AsValue.ToString());
		rankingCellData.promotion = dic.Get("promotion").AsValue.ToInt();
		rankingCellData.campaignLastNode = dic.Get("node").AsValue.ToInt();
		rankingCellData.fastTrackLastScoreTS = (ulong)dic.Get("last_high_score_at").AsValue.ToLong();
		rankingCellData.provider = dic.Get("external_provider").AsValue.ToString();
		rankingCellData.externalID = (ulong)dic.Get("external_id").AsValue.ToLong();
		rankingCellData.fake = dic.Get("fake").AsValue.ToBool();
		return rankingCellData;
	}

	public void StoreLastFastTrackRankings(AttrDic dic)
	{
		PlayerPrefs.SetString("stored_fast_track_ranking", new JsonAttrSerializer().SerializeString(dic));
	}

	public void LoadStoredFastTrackData()
	{
		if (PlayerPrefs.HasKey("stored_fast_track_ranking"))
		{
			AttrDic asDic = new JsonAttrParser().ParseString(PlayerPrefs.GetString("stored_fast_track_ranking")).AsDic;
			LoadRankingData(asDic, RankingType.FAST_TRACK_FRIENDS);
		}
	}

	public void LoadMPRankingData(string text)
	{
		AttrDic asDic = new JsonAttrParser().ParseString(text).AsDic["tournament_leaderboard"].AsDic;
		AttrList asList = asDic.AsList;
		LoadRankingData(asList[0].AsDic, RankingType.MP_GLOBAL);
		LoadRankingData(asList[1].AsDic, RankingType.MP_BRONZE);
		LoadRankingData(asList[2].AsDic, RankingType.MP_SILVER);
		LoadRankingData(asList[3].AsDic, RankingType.MP_GOLD);
		LoadRankingData(asList[4].AsDic, RankingType.MP_PREVIOUS_BRONZE);
		LoadRankingData(asList[5].AsDic, RankingType.MP_PREVIOUS_SILVER);
		LoadRankingData(asList[6].AsDic, RankingType.MP_PREVIOUS_GOLD);
	}

	public void LoadSocialRanking(string text)
	{
		AttrDic asDic = new JsonAttrParser().ParseString(text).AsDic;
		LoadRankingData(asDic["multiplayer"].AsDic["global"].AsDic, RankingType.MP_GLOBAL);
		LoadRankingData(asDic["multiplayer"].AsDic["friends"].AsDic, RankingType.MP_GLOBAL_FRIENDS);
		LoadRankingData(asDic["campaign"].AsDic["global"].AsDic, RankingType.CAMPAIGN);
		LoadRankingData(asDic["campaign"].AsDic["friends"].AsDic, RankingType.CAMPAIGN_FRIENDS);
		LoadRankingData(asDic["fast_track"].AsDic["global"].AsDic, RankingType.FAST_TRACK);
		LoadRankingData(asDic["fast_track"].AsDic["friends"].AsDic, RankingType.FAST_TRACK_FRIENDS);
		StoreLastFastTrackRankings(asDic["fast_track"].AsDic["friends"].AsDic);
	}

	public void LoadRankingData(AttrDic dic, RankingType type)
	{
		AttrDic asDic = dic.Get("ranking").AsDic;
		List<RankingCellData> aList = ParseLeaderCellList(asDic.AsList);
		SetRanking(aList, type);
		if (dic.ContainsKey("user"))
		{
			AttrDic asDic2 = dic.Get("user").AsDic;
			SetRanking(parseUserData(asDic2), type);
		}
	}

	private static bool IsRankingLast(RankingType type)
	{
		return type == RankingType.MP_PREVIOUS_GOLD || type == RankingType.MP_PREVIOUS_BRONZE || type == RankingType.MP_PREVIOUS_SILVER;
	}

	private static bool IsRankingActual(RankingType type)
	{
		return type == RankingType.MP_GOLD || type == RankingType.MP_BRONZE || type == RankingType.MP_SILVER;
	}
}
