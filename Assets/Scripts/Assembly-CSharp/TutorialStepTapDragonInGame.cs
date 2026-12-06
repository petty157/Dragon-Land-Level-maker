using System;
using UnityEngine;

public class TutorialStepTapDragonInGame : TutorialStep
{
	public TutorialStepTapDragonInGame(TutorialStepData step)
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
		string nameElementToPoint = _stepData.NameElementToPoint;
		_tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		int id = ((_stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE) ? 1 : UserState.Instance.CurrentDragonID);
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(id).Name);
		word = word.Replace("{0}", word2);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, nameElementToPoint, _stepData.AppearMentor, 1f, true);
		_tutorialScreen.ChangesInContainer(_stepData, false);
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override void OnLevelCompleteEvent()
	{
		OnEnd();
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
