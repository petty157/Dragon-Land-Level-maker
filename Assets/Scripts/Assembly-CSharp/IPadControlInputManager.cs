using System;
using System.Collections.Generic;
using UnityEngine;

public class IPadControlInputManager : ControlInputManager
{
	public enum TypeSpecialEventPad
	{
		SWIPE = 0,
		TAP = 1,
		GYRO = 2,
		MENU = 3,
		ADMINPANEL = 4,
		BACK = 5
	}

	public static string kGameJumpname = "a_button";

	public static string kGameFlyname = "b_button";

	public static string kGameAttackname = "x_button";

	public static string kGamePadLeft = "dpad_left";

	public static string kGamePadRight = "dpad_right";

	public static string kGamePadUp = "dpad_up";

	public static string kGamePadDown = "dpad_down";

	public static string kGamePadSubmit = "a_button";

	public static string kBackButtonAndroid = "BackAndroid";

	public static string kMenu = "start_button";

	protected bool _lockPressed;

	protected bool _lockMovement;

	protected Dictionary<TypeSpecialEventPad, Action> _callbacksNotRegisteredSpecialEvents = new Dictionary<TypeSpecialEventPad, Action>();

	protected Dictionary<string, Action> _callbacksNotRegisteredButtons = new Dictionary<string, Action>();

	public void LockPressed()
	{
		_lockPressed = true;
	}

	public void UnlockPressed()
	{
		_lockPressed = false;
	}

	public void LockMovement()
	{
		_lockMovement = true;
	}

	public void UnlockMovement()
	{
		_lockMovement = false;
	}

	public virtual bool ButtonJustPressed(string button, bool checkPad = true)
	{
		return false;
	}

	public virtual void RegisterEventJustPressed(string button, Action callback)
	{
	}

	public virtual void UnRegisterEventJustPressed(string button, Action callback)
	{
	}

	public virtual Vector2 GetJoystickValue(string joystick)
	{
		return Vector2.zero;
	}

	public virtual void RegisterSpecialEvent(TypeSpecialEventPad type, Action callback)
	{
	}

	public virtual void UnregisterSpecialEvent(TypeSpecialEventPad type, Action callback = null)
	{
	}

	public virtual bool ButtonPressed(string button, bool checkPad = true)
	{
		return false;
	}

	public virtual bool GamePadIsConnected()
	{
		return false;
	}

	public virtual void EnableTouchesPad(bool enabled)
	{
	}

	public virtual void CheckPads()
	{
	}
}
