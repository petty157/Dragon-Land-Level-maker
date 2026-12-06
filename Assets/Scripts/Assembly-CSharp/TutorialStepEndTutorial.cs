public class TutorialStepEndTutorial : TutorialStep
{
	public TutorialStepEndTutorial(TutorialStepData step)
		: base(step)
	{
	}

	public override void OnBegin()
	{
		finish();
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.EndTutorial(_stepData.RootTutorial);
		if (_callbackEndTutorialEvent != null)
		{
			_callbackEndTutorialEvent();
		}
		if (TutorialManager.Instance.GetTypeTutorial() != TutorialManager.Tutorials.FAST_TRACK)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		if (TutorialManager.Instance.GetTypeTutorial() != TutorialManager.Tutorials.PLAY_NODE_MAP && _stepData.TypeTutorial != TutorialManager.Tutorials.DRAGON_UPGRADE)
		{
			UIController.Instance.UnlockCamera(false);
		}
		TutorialManager.Instance.FinishTutorial();
		ServiceLocator.Instance.AppEvents.TriggerMainTutorialFinished();
	}
}
