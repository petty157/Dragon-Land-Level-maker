using System;

public class TutorialStep
{
	public enum TypeButton
	{
		DEFAULT = 0,
		BACK = 1,
		CHANGEDRAGON = 2,
		ATTACK = 3
	}

	private bool _finished;

	protected TutorialStepData _stepData;

	protected TutorialManager.CallBackEndTutorial _callbackEndTutorialEvent;

	protected TutorialScreen _tutorialScreen;

	protected int _levelToTriggered = -1;

	protected TutorialManager.TypeTutorial _typeTutorial;

	protected TypeButton _typeButton;

	public TutorialStep(TutorialStepData stepData)
	{
		_stepData = stepData;
	}

	public TypeButton GetTypeButton()
	{
		return _typeButton;
	}

	public virtual bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	public virtual void OnBegin()
	{
	}

	public virtual bool CanSkipTutorial()
	{
		return false;
	}

	public virtual void OnUpdate()
	{
	}

	public virtual void OnEnd()
	{
	}

	public virtual void OnThrowEvent()
	{
	}

	public virtual void OnLevelCompleteEvent()
	{
	}

	public virtual void OnLevelWasLoaded()
	{
	}

	public virtual bool CanPressButton()
	{
		return true;
	}

	public virtual bool CanThrowCallback()
	{
		return false;
	}

	public virtual void SetCallback(TutorialManager.CallBackEndTutorial callback)
	{
		_callbackEndTutorialEvent = (TutorialManager.CallBackEndTutorial)Delegate.Combine(_callbackEndTutorialEvent, callback);
	}

	public TutorialManager.Tutorials GetTypeTutorial()
	{
		return _stepData.TypeTutorial;
	}

	public bool isFinished()
	{
		return _finished;
	}

	protected void finish()
	{
		_finished = true;
		if (!string.IsNullOrEmpty(_stepData.FunnelId))
		{
			EventTrackerHelper.Funnel("GameEvent", _stepData.FunnelId);
		}
	}
}
