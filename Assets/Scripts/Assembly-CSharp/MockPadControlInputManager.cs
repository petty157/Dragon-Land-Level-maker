using System;

public class MockPadControlInputManager : IPadControlInputManager
{
	private Action _callbackBackButton;

	private void Awake()
	{
		InitDictionaries();
		CreateButtonControlInput(IPadControlInputManager.kBackButtonAndroid, "Escape", string.Empty);
	}

	private void Update()
	{
		if (ButtonJustPressed(IPadControlInputManager.kBackButtonAndroid, false) && _callbackBackButton != null && !_lockPressed)
		{
			_callbackBackButton();
		}
	}

	public override void RegisterSpecialEvent(TypeSpecialEventPad type, Action callback)
	{
		if (type == TypeSpecialEventPad.BACK)
		{
			_callbackBackButton = (Action)Delegate.Combine(_callbackBackButton, callback);
		}
	}

	public override void RegisterEventPadConnected(Action callback)
	{
	}

	public override bool ButtonJustPressed(string button, bool checkPad = true)
	{
		ButtonControlInput button2 = GetButton(button, checkPad);
		if (button2 != null)
		{
			return button2.JustPressed;
		}
		return false;
	}

	public override void UnregisterSpecialEvent(TypeSpecialEventPad type, Action callback = null)
	{
		if (type == TypeSpecialEventPad.BACK)
		{
			_callbackBackButton = null;
		}
	}
}
