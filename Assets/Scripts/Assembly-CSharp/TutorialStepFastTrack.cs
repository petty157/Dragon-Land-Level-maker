using System;

public class TutorialStepFastTrack : TutorialStep
{
	public TutorialStepFastTrack(TutorialStepData step)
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
		ServiceLocator.Instance.AllowSync(false);
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		UserState.Instance.AddLives(1, false);
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
		_tutorialScreen.ChangesInContainer(_stepData, false);
		_tutorialScreen.HideMentor();
		_tutorialScreen.ForcePositionTextInWidget();
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.FAST_TRACK;
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override void OnEnd()
	{
		TutorialManager.Instance.HideMentor();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
