using System;

public class TutorialStepTapCampainCard : TutorialStep
{
	public TutorialStepTapCampainCard(TutorialStepData step)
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
		if (!UserState.Instance.ExistTutorial(_stepData.RootTutorial))
		{
			TutorialManager.Instance.FinishTutorial();
			return;
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
		_tutorialScreen.ChangesInContainer(_stepData, false);
		_tutorialScreen.HideMentor();
		_tutorialScreen.ForcePositionTextInWidget();
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.FIRST_SESSION && UserState.Instance.FirstSession && _levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
	}

	public override bool CanSkipTutorial()
	{
		return CheckSkipTutorialFirstSession();
	}

	private bool CheckSkipTutorialFirstSession()
	{
		return _stepData.TypeTutorial == TutorialManager.Tutorials.FIRST_SESSION && _stepData.RootTutorial == _stepData.TutorialId && GameData.Instance.GetGlobalByKey("first_level_tutorial").Value.ToInt() < UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
	}

	public override void OnThrowEvent()
	{
		if (UserState.Instance.ExistTutorial(_stepData.RootTutorial))
		{
			OnEnd();
		}
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen();
		_tutorialScreen.ChangesInContainer(_stepData, true);
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
