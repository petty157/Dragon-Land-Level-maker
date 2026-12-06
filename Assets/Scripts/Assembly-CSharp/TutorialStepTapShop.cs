using System;

public class TutorialStepTapShop : TutorialStep
{
	private static readonly int kIdEndTutorial = 62;

	public TutorialStepTapShop(TutorialStepData step)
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
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
	}

	public override bool CanSkipTutorial()
	{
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
		int nextStepId = _stepData.NextStepId;
		if (GameData.Instance.GetGlobalByKey("tutorial_fast_track_direct_lobby").AsBool)
		{
			nextStepId = kIdEndTutorial;
		}
		TutorialManager.Instance.InitTutorial(nextStepId, _callbackEndTutorialEvent);
	}
}
