using System;
using UnityEngine;

public class TutorialStepGetRecommendedBooster : TutorialStep
{
	public TutorialStepGetRecommendedBooster(TutorialStepData step)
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
		if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead)
		{
			TutorialManager.Instance.InitTutorial(132, _callbackEndTutorialEvent);
			return;
		}
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		_tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().InfiniteInmune(true);
		GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInputInAction = true;
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		if (typeTutorial == TutorialManager.Tutorials.RECOMMENDED_LIFE)
		{
			int itemId = 8;
			if (!CheckHasBooster(itemId))
			{
				GiveItem(itemId);
			}
			return true;
		}
		return false;
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}

	private bool CheckHasBooster(int itemId)
	{
		return UserState.Instance.GetItemUserStateById(itemId) != null && UserState.Instance.GetItemUserStateById(itemId).Count > 0;
	}

	private void GiveItem(int itemId)
	{
		UserState.Instance.AssignStorageItem(itemId, false, false, "Tutorial", string.Empty);
	}
}
