using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TVOSPadControlInputManager : IPadControlInputManager
{
	private Action _callbackSwipe;

	public CallbackTapCorners CallbackTap;

	private Action _callbackGyro;

	private Action _callbackMenu;

	private Action _callbackAdminPanel;

	private static readonly float kMaxLengthToSwipe = 200f;

	private static readonly float kMaxAccelGyro = 1f;

	private static readonly float kMaxTimeToApplyTap = 2f;

	private static readonly float kMaxTimeToPress = 0.5f;

	private static readonly float kMaxTimeSwipe = 0.5f;

	private bool _multipleTouch;

	private int _tapsPressMenu;

	private float _timePress = -1f;

	private float _timeSwipe;

	private float _maxAccel = -1000f;

	private float _timeToChangeDragon = -1f;

	private List<ButtonControlInput> _buttonSwipes = new List<ButtonControlInput>();

	private TouchPhase _phase = TouchPhase.Canceled;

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
	}

	private void Update()
	{
		if (!_gamePadsConnected)
		{
			return;
		}
		if (_timeToChangeDragon >= 0f)
		{
			_timeToChangeDragon += Time.deltaTime;
			if (_timeToChangeDragon >= kMaxTimeToApplyTap)
			{
				_timeToChangeDragon = -1f;
			}
		}
		CheckGyro();
		CheckTap();
		foreach (KeyValuePair<string, ButtonControlInput> item in _buttonDictionary)
		{
			item.Value.Update();
		}
		CheckSwipe();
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

	private bool CanApplyTap()
	{
		return _timeToChangeDragon == -1f;
	}

	private void CheckTap()
	{
		if (Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase == TouchPhase.Began)
			{
				_phase = TouchPhase.Began;
			}
			else if (Input.GetTouch(0).phase == TouchPhase.Moved || Input.GetTouch(0).phase == TouchPhase.Canceled || (GetButton(IPadControlInputManager.kGameFlyname) != null && GetButton(IPadControlInputManager.kGameFlyname).Pressed))
			{
				_phase = TouchPhase.Canceled;
			}
			else if (Input.GetTouch(0).phase == TouchPhase.Ended && _phase == TouchPhase.Began)
			{
				_phase = TouchPhase.Canceled;
			}
		}
	}

	private void CheckGyro()
	{
		if (Input.gyro.userAcceleration.magnitude >= kMaxAccelGyro && _callbackGyro != null)
		{
			_callbackGyro();
		}
	}

	private void CheckMenuButton()
	{
		if (_multipleTouch)
		{
			return;
		}
		if (GetButton(IPadControlInputManager.kMenu).JustPressed || _timePress > -1f)
		{
			if (_timePress == -1f)
			{
				_timePress = 0f;
			}
			_timePress += Time.fixedDeltaTime;
			if (GetButton(IPadControlInputManager.kMenu).JustPressed)
			{
				_tapsPressMenu++;
			}
			else if (_timePress >= kMaxTimeToPress)
			{
				if (_tapsPressMenu == 1)
				{
					if (_callbackMenu != null)
					{
						_callbackMenu();
					}
				}
				else if (_tapsPressMenu > 1 && _callbackAdminPanel != null)
				{
					_callbackAdminPanel();
				}
				StartCoroutine(OnFreezeTapsMenu());
				_timePress = -1f;
				_tapsPressMenu = 0;
			}
		}
		if (GetButton(IPadControlInputManager.kMenu).JustReleased && _tapsPressMenu == 2)
		{
			if (_callbackAdminPanel != null)
			{
				_callbackAdminPanel();
			}
			StartCoroutine(OnFreezeTapsMenu());
			_timePress = -1f;
			_tapsPressMenu = 0;
		}
	}

	private IEnumerator OnFreezeTapsMenu()
	{
		_multipleTouch = true;
		yield return new WaitForSeconds(0.2f);
		_multipleTouch = false;
	}

	private void CheckSwipe()
	{
		if (GetButton(IPadControlInputManager.kGamePadUp) != null && GetButton(IPadControlInputManager.kGamePadUp).Pressed && !_buttonSwipes.Contains(GetButton(IPadControlInputManager.kGamePadUp)))
		{
			_buttonSwipes.Add(GetButton(IPadControlInputManager.kGamePadUp));
		}
		if (GetButton(IPadControlInputManager.kGamePadRight) != null && GetButton(IPadControlInputManager.kGamePadRight).Pressed && !_buttonSwipes.Contains(GetButton(IPadControlInputManager.kGamePadRight)))
		{
			_buttonSwipes.Add(GetButton(IPadControlInputManager.kGamePadRight));
		}
		if (GetButton(IPadControlInputManager.kGamePadLeft) != null && GetButton(IPadControlInputManager.kGamePadLeft).Pressed && !_buttonSwipes.Contains(GetButton(IPadControlInputManager.kGamePadLeft)))
		{
			_buttonSwipes.Add(GetButton(IPadControlInputManager.kGamePadLeft));
		}
		if (GetButton(IPadControlInputManager.kGamePadDown) != null && GetButton(IPadControlInputManager.kGamePadDown).Pressed && !_buttonSwipes.Contains(GetButton(IPadControlInputManager.kGamePadDown)))
		{
			_buttonSwipes.Add(GetButton(IPadControlInputManager.kGamePadDown));
		}
		if (_buttonSwipes.Count <= 0)
		{
			return;
		}
		_timeSwipe += Time.deltaTime;
		if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
		{
			_maxAccel = Mathf.Max(Input.GetTouch(0).deltaPosition.magnitude);
		}
		if (_timeSwipe >= kMaxTimeSwipe)
		{
			_timeSwipe = 0f;
			_maxAccel = 0f;
			_buttonSwipes.Clear();
		}
		else
		{
			if (_buttonSwipes.Count < 2 || Input.touchCount != 0)
			{
				return;
			}
			if (_maxAccel >= kMaxLengthToSwipe && CallbackTap != null)
			{
				if (GetButton(IPadControlInputManager.kGamePadUp).Pressed)
				{
					CallbackTap(true);
				}
				else
				{
					CallbackTap(false);
				}
			}
			_maxAccel = 0f;
			_timeSwipe = 0f;
			_buttonSwipes.Clear();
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
		ButtonControlInput button2 = GetButton(button);
		if (button2 != null)
		{
			button2.EventJustPressed += callback;
		}
	}

	public override void UnRegisterEventJustPressed(string button, Action callback)
	{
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
			Vector2 vec = joystick2.GetVec();
			float x = vec.x;
			float x2 = 0f - vec.y;
			vec.x = x2;
			vec.y = x;
			return vec;
		}
		return Vector2.zero;
	}

	public override void RegisterSpecialEvent(TypeSpecialEventPad type, Action callback)
	{
		switch (type)
		{
		case TypeSpecialEventPad.ADMINPANEL:
			_callbackAdminPanel = (Action)Delegate.Combine(_callbackAdminPanel, callback);
			break;
		case TypeSpecialEventPad.GYRO:
			_callbackGyro = (Action)Delegate.Combine(_callbackGyro, callback);
			break;
		case TypeSpecialEventPad.MENU:
			_callbackMenu = callback;
			break;
		case TypeSpecialEventPad.SWIPE:
			_callbackSwipe = (Action)Delegate.Combine(_callbackSwipe, callback);
			break;
		case TypeSpecialEventPad.TAP:
			break;
		}
	}

	public override void UnregisterSpecialEvent(TypeSpecialEventPad type, Action callback = null)
	{
		switch (type)
		{
		case TypeSpecialEventPad.ADMINPANEL:
			_callbackAdminPanel = null;
			break;
		case TypeSpecialEventPad.GYRO:
			_callbackGyro = null;
			break;
		case TypeSpecialEventPad.MENU:
			_callbackMenu = null;
			break;
		case TypeSpecialEventPad.SWIPE:
			_callbackSwipe = null;
			break;
		case TypeSpecialEventPad.TAP:
			break;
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

	public override void EnableTouchesPad(bool enabled)
	{
	}
}
