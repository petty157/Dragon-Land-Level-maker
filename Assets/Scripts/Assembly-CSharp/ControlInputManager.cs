using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlInputManager : MonoBehaviour
{
	protected Dictionary<string, ButtonControlInput> _buttonDictionary;

	protected Dictionary<string, JoystickControlInput> _joystickDictionary;

	protected bool _gamePadsConnected;

	protected Action _callbackConnectPad;

	protected Action _callbackDisconnectPad;

	protected string _nameJoystick = string.Empty;

	protected bool GamePadConnected
	{
		get
		{
			return _gamePadsConnected;
		}
	}

	protected void Init()
	{
		InitDictionaries();
	}

	protected void InitDictionaries()
	{
		_buttonDictionary = new Dictionary<string, ButtonControlInput>();
		_joystickDictionary = new Dictionary<string, JoystickControlInput>();
	}

	private void Awake()
	{
		Init();
	}

	public virtual void RegisterEventPadConnected(Action callback)
	{
		_callbackConnectPad = (Action)Delegate.Combine(_callbackConnectPad, callback);
	}

	public virtual void RegisterEventPadDisconnected(Action callback)
	{
		_callbackDisconnectPad = (Action)Delegate.Combine(_callbackDisconnectPad, callback);
	}

	public virtual void UnregisterEventPadConnected(Action callback)
	{
		_callbackConnectPad = (Action)Delegate.Remove(_callbackConnectPad, callback);
	}

	public virtual void UnregisterEventPadDisconnected(Action callback)
	{
		_callbackDisconnectPad = (Action)Delegate.Remove(_callbackDisconnectPad, callback);
	}

	protected virtual void InitButtons()
	{
	}

	protected IEnumerator CheckForControllers()
	{
		while (true)
		{
			string[] controllers = Input.GetJoystickNames();
			if (!_gamePadsConnected && controllers.Length > 0)
			{
				_nameJoystick = controllers[0];
				_gamePadsConnected = true;
				if (_callbackConnectPad != null)
				{
					_callbackConnectPad();
				}
				_nameJoystick = _nameJoystick.ToLower();
				_nameJoystick = _nameJoystick.Replace(" ", "_");
				_nameJoystick = GameData.Instance.GetContainerGamePadData().GetConvertedJoystickStandarName(_nameJoystick);
				InitButtons();
				RegisterPendentsEvents();
			}
			else if (_gamePadsConnected && controllers.Length == 0)
			{
				_gamePadsConnected = false;
				if (_callbackDisconnectPad != null)
				{
					_callbackDisconnectPad();
				}
			}
			yield return new WaitForSeconds(1f);
		}
	}

	protected ButtonControlInput CreateButtonControlInput(string axeName, string key, string keySecondary)
	{
		if (_buttonDictionary.ContainsKey(axeName))
		{
			return _buttonDictionary[axeName];
		}
		if (keySecondary != string.Empty)
		{
			cInput.SetKey(axeName, key, keySecondary);
		}
		else
		{
			cInput.SetKey(axeName, key);
		}
		try
		{
			cInput.GetButton(axeName);
		}
		catch (Exception)
		{
			return null;
		}
		ButtonControlInput buttonControlInput = new ButtonControlInput(axeName);
		_buttonDictionary.Add(axeName, buttonControlInput);
		return buttonControlInput;
	}

	protected JoystickControlInput CreateJoystickControlInput(string joystickName, string axisXName, string axisYName)
	{
		if (_joystickDictionary.ContainsKey(joystickName))
		{
			return _joystickDictionary[joystickName];
		}
		cInput.SetAxis(axisXName, "left", "right");
		cInput.SetAxis(axisYName, "down", "up");
		try
		{
			cInput.GetAxis(axisXName);
			cInput.GetAxis(axisYName);
		}
		catch (Exception)
		{
			return null;
		}
		JoystickControlInput joystickControlInput = new JoystickControlInput(axisXName, axisYName);
		_joystickDictionary.Add(joystickName, joystickControlInput);
		return joystickControlInput;
	}

	protected JoystickControlInput GetJoystick(string name)
	{
		if (!GamePadConnected)
		{
			return null;
		}
		return _joystickDictionary[name];
	}

	protected ButtonControlInput GetButton(string name, bool checkPad = true)
	{
		if (!GamePadConnected && checkPad)
		{
			return null;
		}
		if (_buttonDictionary != null && name != null && _buttonDictionary.ContainsKey(name))
		{
			return _buttonDictionary[name];
		}
		return null;
	}

	public string GetJoystickName()
	{
		return _nameJoystick;
	}

	protected virtual void RegisterPendentsEvents()
	{
	}
}
