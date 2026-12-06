public class TutorialStepTapButtonScrollView : TutorialStepTapButton
{
	private enum StateScrollView
	{
		NONE = 0,
		ENABLE = 1,
		DISABLE = 2
	}

	private StateScrollView _enableScrollView;

	public TutorialStepTapButtonScrollView(TutorialStepData step)
		: base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			_levelToTriggered = array[0].ToInt();
			switch (array[1].ToInt())
			{
			case 0:
				_enableScrollView = StateScrollView.DISABLE;
				break;
			case 1:
				_enableScrollView = StateScrollView.ENABLE;
				break;
			}
		}
	}

	public override void OnBegin()
	{
		base.OnBegin();
		if (_enableScrollView == StateScrollView.DISABLE)
		{
			_tutorialScreen.ChangesInContainer(_stepData, false);
		}
	}

	public override void OnEnd()
	{
		if (_enableScrollView == StateScrollView.ENABLE)
		{
			_tutorialScreen.ChangesInContainer(_stepData, true);
		}
		base.OnEnd();
	}
}
