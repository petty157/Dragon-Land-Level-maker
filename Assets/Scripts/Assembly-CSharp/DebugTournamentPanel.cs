using System.Collections.Generic;
using UnityEngine;

public class DebugTournamentPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	private List<string> goalKeys;

	public DebugTournamentPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Bronze", Color.white, SetBronzeCategory));
		_buttons.Add(new DebugButtonInfo("Silver", Color.white, SetSilverCategory));
		_buttons.Add(new DebugButtonInfo("Gold", Color.white, SetGoldCategory));
		_buttons.Add(new DebugButtonInfo("Set Time To Finish To 10s", Color.white, SetTimeToFinishTournament));
		_buttons.Add(new DebugButtonInfo("Win 100 points", Color.white, Win));
		_buttons.Add(new DebugButtonInfo("Win goal 1", Color.white, WinGoal0));
		_buttons.Add(new DebugButtonInfo("Win goal 2", Color.white, WinGoal1));
		_buttons.Add(new DebugButtonInfo("Win goal 3", Color.white, WinGoal2));
		goalKeys = new List<string>(GameData.Instance.GetTournamentsGoals().GetGoalsData().Keys);
		for (int i = 0; i < GameData.Instance.GetTournamentsGoals().GetGoalsData().Count; i++)
		{
			string id = goalKeys[i];
			string text = string.Format("Goal : {0}", GameData.Instance.GetTournamentsGoals().GetGoalData(id).ID);
			_buttons.Add(new DebugButtonInfo(text, Color.white, SetTournamentGoal, i));
		}
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	private void SetBronzeCategory(DebugButtonInfo buttonInfo)
	{
		CommandHelper.ChangeTournamentCategoryCommand(RankingData.StringGivenTournamentType(RankingType.MP_BRONZE), 0, 0, 1);
	}

	private void SetSilverCategory(DebugButtonInfo buttonInfo)
	{
		CommandHelper.ChangeTournamentCategoryCommand(RankingData.StringGivenTournamentType(RankingType.MP_SILVER), 0, 0, 1);
	}

	private void SetGoldCategory(DebugButtonInfo buttonInfo)
	{
		CommandHelper.ChangeTournamentCategoryCommand(RankingData.StringGivenTournamentType(RankingType.MP_GOLD), 0, 0, 1);
	}

	private void WinGoal0(DebugButtonInfo buttonInfo)
	{
		MPTournamentGoals tournamentsGoals = GameData.Instance.GetTournamentsGoals();
		tournamentsGoals.AdminPanelAddProgress(0);
		tournamentsGoals.SendTournamentGoalsProgressToBackend();
	}

	private void WinGoal1(DebugButtonInfo buttonInfo)
	{
		MPTournamentGoals tournamentsGoals = GameData.Instance.GetTournamentsGoals();
		tournamentsGoals.AdminPanelAddProgress(1);
		tournamentsGoals.SendTournamentGoalsProgressToBackend();
	}

	private void WinGoal2(DebugButtonInfo buttonInfo)
	{
		MPTournamentGoals tournamentsGoals = GameData.Instance.GetTournamentsGoals();
		tournamentsGoals.AdminPanelAddProgress(2);
		tournamentsGoals.SendTournamentGoalsProgressToBackend();
	}

	private void Win(DebugButtonInfo buttonInfo)
	{
		CommandHelper.SendStartRaceCommand();
		CommandHelper.SendEndRaceCommand(1, 0, 0, 1);
	}

	private void SetTournamentGoal(DebugButtonInfo buttonInfo)
	{
		string activeGoal = goalKeys[buttonInfo.IntParam];
		GameData.Instance.GetTournamentsGoals().SetActiveGoal(activeGoal);
	}

	private void SetTimeToFinishTournament(DebugButtonInfo buttonInfo)
	{
		GameData.Instance.UpdateCurrentTournamentTimeRemainingSinceLoginWithTime(10f);
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}
}
