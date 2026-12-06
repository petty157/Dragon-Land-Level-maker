using UnityEngine;

public class TutorialStepTapButton : TutorialStep
{
	private bool _canPressButton;

	protected string _nameElementToPoint;

	protected GameObject _elementToPoint;

	public TutorialStepTapButton(TutorialStepData step)
		: base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			_levelToTriggered = array[0].ToInt();
		}
	}

	protected virtual void PrepareElementToPoint()
	{
		_nameElementToPoint = _stepData.NameElementToPoint;
		_elementToPoint = null;
	}

	public override void OnBegin()
	{
		PrepareElementToPoint();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _nameElementToPoint, _stepData.AppearMentor, 1f, true, _elementToPoint);
		_tutorialScreen.ChangesInContainer(_stepData, false);
		_canPressButton = true;
	}

	public override bool CanPressButton()
	{
		return _canPressButton;
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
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
