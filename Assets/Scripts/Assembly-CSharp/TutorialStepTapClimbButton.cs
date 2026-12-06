using System;

public class TutorialStepTapClimbButton : TutorialStep
{
	public TutorialStepTapClimbButton(TutorialStepData step)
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
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().EnableIgnoreInput(false);
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		string nameElementToPoint = _stepData.NameElementToPoint;
		nameElementToPoint += ((!ScreenResolution.Instance.IsMobile) ? "IPAD" : "IPHONE");
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, nameElementToPoint, false, 1f, true);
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
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
