using System.Collections.Generic;
using SocialPoint.Attributes;

public class MPTournamentGoals
{
	private Dictionary<string, MPTournamentGoalData> Goals;

	private List<string> ActiveGoals = new List<string>();

	public MPTournamentGoals(AttrList node)
	{
		Goals = new Dictionary<string, MPTournamentGoalData>();
		IEnumerator<Attr> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrList asList = enumerator.Current.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				MPTournamentGoalData mPTournamentGoalData = new MPTournamentGoalData(asList[i].AsDic);
				Goals.Add(mPTournamentGoalData.ID, mPTournamentGoalData);
			}
		}
	}

	public void SetActiveGoal(string id)
	{
		if (ActiveGoals.Count > 0)
		{
			Goals[ActiveGoals[0]].IsActive = false;
			ActiveGoals.RemoveAt(0);
		}
		ActiveGoals.Add(id);
		Goals[id].IsActive = true;
		Goals[id].GoalProgress = 0;
	}

	public Dictionary<string, MPTournamentGoalData> GetGoalsData()
	{
		return Goals;
	}

	public MPTournamentGoalData GetGoalData(string id)
	{
		if (Goals.ContainsKey(id))
		{
			return Goals[id];
		}
		return null;
	}

	public void SendTournamentGoalsProgressToBackend()
	{
		foreach (KeyValuePair<string, MPTournamentGoalData> goal in Goals)
		{
			if (goal.Value.IsActive && !goal.Value.IsNotificatedCompleted)
			{
				CommandHelper.UpdateMPGoalMessageCommand(goal.Value.ID, goal.Value.GoalProgress);
				if (goal.Value.Achieved(UserState.Instance.CurrentTournamentCategoryType) && !goal.Value.IsNotificatedCompleted)
				{
					goal.Value.IsNotificatedCompleted = true;
					CommandHelper.FinishMPGoalMessageCommand(goal.Value.ID);
				}
			}
		}
	}

	public void ResetAllGoals()
	{
		foreach (KeyValuePair<string, MPTournamentGoalData> goal in Goals)
		{
			goal.Value.IsActive = false;
			goal.Value.GoalProgress = 0;
		}
		ActiveGoals.Clear();
	}

	public void InitializeTournamentGoalByBackend(string id, int progress)
	{
		if (Goals.ContainsKey(id))
		{
			Goals[id].IsActive = true;
			Goals[id].GoalProgress = progress;
			Goals[id].IsNotificatedCompleted = Goals[id].Achieved(UserState.Instance.CurrentTournamentCategoryType);
			ActiveGoals.Add(Goals[id].ID);
		}
	}

	public void AdminPanelAddProgress(int index)
	{
		MPTournamentGoalData value;
		Goals.TryGetValue(ActiveGoals[index], out value);
		if (value != null)
		{
			value.AdminPanelAddProgress(UserState.Instance.CurrentTournamentCategoryType);
		}
	}
}
