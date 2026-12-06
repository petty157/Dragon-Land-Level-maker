using System;

public class TutorialStepTapToSmallPotion : TutorialStep
{
	private int _currentTaps;

	public TutorialStepTapToSmallPotion(TutorialStepData step)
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
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
		_tutorialScreen.ChangesInContainer(_stepData, false);
	}

	public override bool CanSkipTutorial()
	{
		return false;
	}

	public override void OnThrowEvent()
	{
		_currentTaps++;
		_tutorialScreen.FlipArrow();
		if (TutorialManager.Instance.TapsArrow == _currentTaps)
		{
			TutorialManager.Instance.TapsArrow = 0;
			OnEnd();
		}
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
