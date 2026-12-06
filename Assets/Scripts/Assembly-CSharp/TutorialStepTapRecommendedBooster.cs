using System;
using UnityEngine;

public class TutorialStepTapRecommendedBooster : TutorialStep
{
	public TutorialStepTapRecommendedBooster(TutorialStepData step)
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
		_tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.RECOMMENDED_LIFE;
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().InfiniteInmune(false);
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
