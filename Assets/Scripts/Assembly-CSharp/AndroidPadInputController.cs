using System;
using UnityEngine;

public class AndroidPadInputController : IPadControlInputManager
{
	private Action _callbackBackButton;
	private bool _backKeyConsumed;

	private void Awake()
	{
		InitDictionaries();
		CreateButtonControlInput(IPadControlInputManager.kBackButtonAndroid, "Escape", string.Empty);
	}

	private void Update()
	{
		bool isBackHeld = Input.GetKey(KeyCode.Escape) || ButtonPressed(IPadControlInputManager.kBackButtonAndroid, false);
		if (!isBackHeld)
		{
			_backKeyConsumed = false;
			return;
		}

		if (_backKeyConsumed)
		{
			return;
		}

		bool isBackDown = Input.GetKeyDown(KeyCode.Escape) || ButtonJustPressed(IPadControlInputManager.kBackButtonAndroid, false);
		if (isBackDown && _callbackBackButton != null && !_lockPressed)
		{
			_backKeyConsumed = true;
			_callbackBackButton();
		}
	}

	public override void RegisterSpecialEvent(TypeSpecialEventPad type, Action callback)
	{
		if (type == TypeSpecialEventPad.BACK)
		{
			_callbackBackButton = callback;
			if (Input.GetKey(KeyCode.Escape) || ButtonPressed(IPadControlInputManager.kBackButtonAndroid, false))
			{
				_backKeyConsumed = true;
			}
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

	public override bool ButtonPressed(string button, bool checkPad = true)
	{
		ButtonControlInput button2 = GetButton(button, checkPad);
		if (button2 != null)
		{
			return button2.Pressed;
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
