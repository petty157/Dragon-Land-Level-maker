using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

public class MPTournaments
{
	private Dictionary<string, MPTournamentCategory> categories = new Dictionary<string, MPTournamentCategory>();

	private Dictionary<string, MPTournamentData> tournaments = new Dictionary<string, MPTournamentData>();

	public MPTournamentGoals Goals;

	private string _previousTournamentId = string.Empty;

	private string _currentTournamentId = string.Empty;

	private string _nextTournamentId = string.Empty;

	private DateTime _today;

	private float _timeRemaining;

	public MPTournaments(AttrList categoriesNode, AttrList tournamentNode, AttrList goalsNode)
	{
		IEnumerator<Attr> enumerator = categoriesNode.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				MPTournamentCategory mPTournamentCategory = new MPTournamentCategory(asList[i].AsDic);
				categories.Add(mPTournamentCategory.ID, mPTournamentCategory);
			}
		}
		IEnumerator<Attr> enumerator2 = tournamentNode.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			AttrList asList2 = enumerator2.Current.AsList;
			for (int j = 0; j < asList2.Count; j++)
			{
				MPTournamentData mPTournamentData = new MPTournamentData(asList2[j].AsDic);
				tournaments.Add(mPTournamentData.ID, mPTournamentData);
				mPTournamentData.AddCategory(MPCategory.BRONZE, categories[mPTournamentData.CategoriesID[0]]);
				mPTournamentData.AddCategory(MPCategory.SILVER, categories[mPTournamentData.CategoriesID[1]]);
				mPTournamentData.AddCategory(MPCategory.GOLD, categories[mPTournamentData.CategoriesID[2]]);
			}
		}
		Goals = new MPTournamentGoals(goalsNode);
	}

	public MPTournamentData GetPreviousTournament()
	{
		MPTournamentData value = null;
		tournaments.TryGetValue(_previousTournamentId, out value);
		return value;
	}

	public MPTournamentData GetCurrentTournament()
	{
		MPTournamentData value = null;
		tournaments.TryGetValue(_currentTournamentId, out value);
		return value;
	}

	public float GetNextTournamentTime()
	{
		DateTime actualTime = GetActualTime();
		int dayOfWeek = (int)actualTime.AddDays(-1.0).DayOfWeek;
		MPTournamentData value = null;
		tournaments.TryGetValue(_nextTournamentId, out value);
		if (value != null)
		{
			int num = ((value.StartDateWeekDay < dayOfWeek) ? (7 - dayOfWeek + value.StartDateWeekDay) : (value.StartDateWeekDay - dayOfWeek));
			DateTime value2 = actualTime;
			return (float)value2.Subtract(value2.TimeOfDay).AddDays(num).AddSeconds(value.StartDateTime)
				.Subtract(value2)
				.TotalSeconds;
		}
		return (float)actualTime.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
	}

	public bool IsAnyTournamentActive()
	{
		MPTournamentData currentTournament = GetCurrentTournament();
		if (currentTournament == null)
		{
			return false;
		}
		return _today.Subtract(GetActualTime()).TotalSeconds > 0.0;
	}

	private DateTime GetActualTime()
	{
		return DateTime.UtcNow.AddSeconds(HttpConnectionManager.Instance.GetServerDeltaTimestamp());
	}

	public float GetCurrentTournamentTimeRemainingFromLogin()
	{
		return _timeRemaining;
	}

	public float UpdateTournamentTimeRemainingFromLogin()
	{
		return (float)_today.Subtract(GetActualTime()).TotalSeconds;
	}

	public void UpdateTournamentTimeRemainingFromLoginWithTime(float time)
	{
	}

	public void SetCurrentTournament(string tournamentId, float timeRemaining)
	{
		_currentTournamentId = tournamentId;
		_timeRemaining = timeRemaining;
		_today = GetActualTime().AddSeconds(timeRemaining);
	}

	public void SetPreviousTournament(string tournamentId)
	{
		_previousTournamentId = tournamentId;
	}

	public void SetNextTournament(string tournamentId)
	{
		_nextTournamentId = tournamentId;
	}

	public string GetCategoryStringGivenType(RankingType aType)
	{
		string result = string.Empty;
		MPTournamentData value = GetCurrentTournament();
		if (value == null && (aType == RankingType.MP_BRONZE || aType == RankingType.MP_SILVER || aType == RankingType.MP_GOLD || aType == RankingType.MP_GLOBAL))
		{
			return result;
		}
		if (value == null)
		{
			tournaments.TryGetValue(_nextTournamentId, out value);
			if (value == null)
			{
				return result;
			}
		}
		switch (aType)
		{
		case RankingType.MP_BRONZE:
			result = value.Categories[MPCategory.BRONZE].ID;
			break;
		case RankingType.MP_SILVER:
			result = value.Categories[MPCategory.SILVER].ID;
			break;
		case RankingType.MP_GOLD:
			result = value.Categories[MPCategory.GOLD].ID;
			break;
		case RankingType.MP_PREVIOUS_BRONZE:
			result = "previous_" + value.Categories[MPCategory.BRONZE].ID;
			break;
		case RankingType.MP_PREVIOUS_SILVER:
			result = "previous_" + value.Categories[MPCategory.SILVER].ID;
			break;
		case RankingType.MP_PREVIOUS_GOLD:
			result = "previous_" + value.Categories[MPCategory.GOLD].ID;
			break;
		case RankingType.MP_GLOBAL:
			result = "global";
			break;
		}
		return result;
	}
}
