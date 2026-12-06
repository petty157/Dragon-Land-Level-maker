using System;

public class TutorialStepLevelComplete : TutorialStep
{
	public TutorialStepLevelComplete(TutorialStepData step)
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
	}

	public override void OnLevelWasLoaded()
	{
		TutorialManager.Instance.ThrowCallbackWithDelay(_callbackEndTutorialEvent, 10f);
	}

	public override bool CanThrowCallback()
	{
		return true;
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	public override bool CanSkipTutorial()
	{
		return false;
	}

	public override void OnLevelCompleteEvent()
	{
		if (_levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value))
		{
			OnEnd();
		}
	}

	public override void OnEnd()
	{
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
