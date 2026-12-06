using System;

public class TutorialStepBackButton : TutorialStep
{
	private int _kSkipStepsTutorial = -1;

	public TutorialStepBackButton(TutorialStepData step)
		: base(step)
	{
		_typeButton = TypeButton.BACK;
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			_levelToTriggered = array[0].ToInt();
			_typeTutorial = (TutorialManager.TypeTutorial)(int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]);
			if (array.Length > 2)
			{
				_kSkipStepsTutorial = array[2].ToInt();
			}
		}
	}

	public override void OnBegin()
	{
		if (_stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_EPISODE && UserState.Instance.EpisodeMaxLevelReached == _levelToTriggered)
		{
			TutorialManager.Instance.InitTutorial(_kSkipStepsTutorial, _callbackEndTutorialEvent);
			return;
		}
		ServiceLocator.Instance.AllowSync(false);
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(1).Name);
		word = word.Replace("{0}", word2);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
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
