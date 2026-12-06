using UnityEngine;

public class TutorialStepUseBoosterStorage : TutorialStep
{
	public TutorialStepUseBoosterStorage(TutorialStepData step)
		: base(step)
	{
	}

	public override void OnBegin()
	{
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, false);
		_tutorialScreen.ChangesInContainer(_stepData, true);
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		_tutorialScreen.ChangesInContainer(_stepData, true);
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
		GUIMain.Instance.PauseGameWithPopup(false, false);
	}
}
