using System;

public class TutorialStepOpenDragon : TutorialStep
{
	public TutorialStepOpenDragon(TutorialStepData step)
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
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).Name);
		word = word.Replace("{0}", word2);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint + UserState.Instance.CurrentDragonID, _stepData.AppearMentor, 1f, true);
		_tutorialScreen.ChangesInContainer(_stepData, false);
	}

	public override bool CanSkipTutorial()
	{
		return false;
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.DRAGON_BUY && _levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		_tutorialScreen.ChangesInContainer(_stepData, true);
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
