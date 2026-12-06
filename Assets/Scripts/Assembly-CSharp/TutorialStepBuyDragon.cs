using System;
using UnityEngine;

public class TutorialStepBuyDragon : TutorialStep
{
	public TutorialStepBuyDragon(TutorialStepData step)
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
		word = word.Replace("%", GameData.Instance.GetDragonById(1).Name);
		GameObject gameObject = GameObject.Find(_stepData.NameElementToPoint);
		gameObject = gameObject.GetComponent<ContainerDragonBook>().button.gameObject;
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, false, gameObject);
		_tutorialScreen.ChangesInContainer(_stepData, false);
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	public override void OnEnd()
	{
		UserState.Instance.EndTutorial(_stepData.RootTutorial);
		_tutorialScreen.ChangesInContainer(_stepData, true);
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
