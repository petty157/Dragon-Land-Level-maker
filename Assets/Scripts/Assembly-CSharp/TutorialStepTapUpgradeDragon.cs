using System;

public class TutorialStepTapUpgradeDragon : TutorialStep
{
	public TutorialStepTapUpgradeDragon(TutorialStepData step)
		: base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			_levelToTriggered = array[0].ToInt();
			_typeTutorial = (TutorialManager.TypeTutorial)(int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]);
		}
	}

	public override void OnBegin()
	{
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		word.Replace("%", GameData.Instance.GetLevelById(1).Name);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint + UserState.Instance.CurrentDragonID, true, 1f, true);
		_tutorialScreen.ChangesInContainer(_stepData, false);
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.DRAGON_UPGRADE && _levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
	}

	public override bool CanSkipTutorial()
	{
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(i);
			if (UserState.Instance.IsDragonOwned(dragonById.Id) && UserState.Instance.GetDragonLevel(dragonById.Id) > 1)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
