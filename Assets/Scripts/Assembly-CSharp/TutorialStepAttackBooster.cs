using System;

public class TutorialStepAttackBooster : TutorialStep
{
	public TutorialStepAttackBooster(TutorialStepData step)
		: base(step)
	{
		_typeButton = TypeButton.ATTACK;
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
		string nameElementToPoint = _stepData.NameElementToPoint;
		nameElementToPoint += ((!ScreenResolution.Instance.IsMobile) ? "IPAD" : "IPHONE");
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, nameElementToPoint, _stepData.AppearMentor, 1f, true);
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.BOOSTER_ATTACK && _levelToTriggered >= UserState.Instance.EpisodeMaxLevelReached;
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
