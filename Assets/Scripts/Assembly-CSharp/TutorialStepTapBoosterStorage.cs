using System;
using UnityEngine;

public class TutorialStepTapBoosterStorage : TutorialStep
{
	public TutorialStepTapBoosterStorage(TutorialStepData step)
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
		GUIMain.Instance.PauseGameWithPopup(true, true);
		if (!CheckHasBooster())
		{
			GiveItem();
		}
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.BOOSTER_STORAGE && _levelToTriggered == UserState.Instance.CurrentLevel && _levelToTriggered == UserState.Instance.EpisodeMaxLevelReached;
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}

	private bool CheckHasBooster()
	{
		return UserState.Instance.GetItemUserStateById(0) != null && UserState.Instance.GetItemUserStateById(0).Count > 0;
	}

	private void GiveItem()
	{
		UserState.Instance.AssignStorageItem(0, false, false, "Tutorial", string.Empty);
	}
}
