using System;
using System.Collections.Generic;
using UnityEngine;

public class IOSPadControlInputManager : IPadControlInputManager
{
	private Action _callbackMenu;

	private Array names;

	private void Awake()
	{
		Init();
	}

	public override void CheckPads()
	{
		StartCoroutine(CheckForControllers());
	}

	private void Start()
	{
		names = Enum.GetValues(typeof(KeyCode));
	}

	private void Update()
	{
		if (!_gamePadsConnected)
		{
			return;
		}
		foreach (object name in names)
		{
			if (name.ToString().Contains("Joystick") && Input.GetKey((KeyCode)(int)name))
			{
				if (Input.touchCount > 0)
				{
					Debug.Log(Input.GetTouch(0).position);
				}
				Debug.Log(name);
			}
		}
		foreach (KeyValuePair<string, ButtonControlInput> item in _buttonDictionary)
		{
			item.Value.Update();
		}
		CheckMenuButton();
	}

	protected override void InitButtons()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		cInput.ResetInputs();
		bool flag = false;
		if (!GameData.Instance.GetContainerGamePadData().GamePads.ContainsKey(_nameJoystick))
		{
			return;
		}
		Dictionary<string, ContainerGamePadData.ButtonData> dictionary = GameData.Instance.GetContainerGamePadData().GamePads[_nameJoystick];
		foreach (KeyValuePair<string, ContainerGamePadData.ButtonData> item in dictionary)
		{
			string idButton = item.Value.IdButton;
			if (idButton.Contains("axis") && !flag)
			{
				if (idButton.Contains("x_"))
				{
					text = idButton;
				}
				else
				{
					text2 = idButton;
				}
				if (text != string.Empty && text2 != string.Empty)
				{
					flag = true;
					CreateJoystickControlInput(_nameJoystick, text, text2);
				}
			}
			else
			{
				CreateButtonControlInput(idButton, item.Value.KeyButton, item.Value.SecondaryKeyButton);
			}
		}
	}

	private void CheckMenuButton()
	{
		if (ButtonJustPressed(IPadControlInputManager.kMenu) && _callbackMenu != null)
		{
			_callbackMenu();
		}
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

	public override void RegisterEventJustPressed(string button, Action callback)
	{
		if (!GamePadIsConnected())
		{
			_callbacksNotRegisteredButtons[button] = callback;
			return;
		}
		ButtonControlInput button2 = GetButton(button);
		if (button2 != null)
		{
			button2.EventJustPressed += callback;
		}
	}

	public override void UnRegisterEventJustPressed(string button, Action callback)
	{
		_callbacksNotRegisteredButtons[button] = null;
		ButtonControlInput button2 = GetButton(button);
		if (button2 != null)
		{
			button2.EventJustPressed -= callback;
		}
	}

	public override Vector2 GetJoystickValue(string joystick)
	{
		JoystickControlInput joystick2 = GetJoystick(joystick);
		if (joystick2 != null)
		{
			return joystick2.GetVec();
		}
		return Vector2.zero;
	}

	public override void RegisterSpecialEvent(TypeSpecialEventPad type, Action callback)
	{
		if (!GamePadIsConnected())
		{
			_callbacksNotRegisteredSpecialEvents[type] = callback;
		}
		else if (type == TypeSpecialEventPad.MENU)
		{
			RegisterEventJustPressed(IPadControlInputManager.kMenu, callback);
		}
	}

	public override void UnregisterSpecialEvent(TypeSpecialEventPad type, Action callback = null)
	{
		_callbacksNotRegisteredSpecialEvents[type] = null;
		if (type == TypeSpecialEventPad.MENU)
		{
			UnRegisterEventJustPressed(IPadControlInputManager.kMenu, callback);
		}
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

	public override bool GamePadIsConnected()
	{
		return base.GamePadConnected;
	}

	protected override void RegisterPendentsEvents()
	{
		foreach (KeyValuePair<TypeSpecialEventPad, Action> callbacksNotRegisteredSpecialEvent in _callbacksNotRegisteredSpecialEvents)
		{
			if (callbacksNotRegisteredSpecialEvent.Value != null)
			{
				RegisterSpecialEvent(callbacksNotRegisteredSpecialEvent.Key, callbacksNotRegisteredSpecialEvent.Value);
			}
		}
		foreach (KeyValuePair<string, Action> callbacksNotRegisteredButton in _callbacksNotRegisteredButtons)
		{
			if (callbacksNotRegisteredButton.Value != null)
			{
				RegisterEventJustPressed(callbacksNotRegisteredButton.Key, callbacksNotRegisteredButton.Value);
			}
		}
	}
}
