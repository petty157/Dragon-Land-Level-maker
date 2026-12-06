public class TutorialStepThrowBooster : TutorialStep
{
	public TutorialStepThrowBooster(TutorialStepData step)
		: base(step)
	{
	}

	public override void OnBegin()
	{
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint + SharedDataDragon.Instance.IdRecommendedItem, false, 1f, true);
		if ((bool)GameController.instance)
		{
			JoystickController joystickControllerRef = IGameController.IGCInstance.JoystickControllerRef;
			if ((bool)joystickControllerRef && joystickControllerRef.FireButton.gameObject.activeSelf)
			{
				joystickControllerRef.FireButton.gameObject.SetActive(false);
			}
		}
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
