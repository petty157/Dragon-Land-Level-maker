using System.Collections.Generic;
using UnityEngine;

public class DebugJoystickPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	private JoystickController _joystickController;

	private TouchController _touchController;

	private int _joystickStickId;

	private DebugButtonInfo limitXButton;

	private DebugButtonInfo limitYButton;

	public DebugJoystickPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Joystick Last Position Active", Color.white, LastPositionActive));
		_buttons.Add(new DebugButtonInfo("Joystick Hat 1.0", Color.white, JoystickHat10));
		_buttons.Add(new DebugButtonInfo("Joystick Hat 1.5", Color.white, JoystickHat15));
		_buttons.Add(new DebugButtonInfo("Joystick Big", Color.white, JoystickBig));
		_buttons.Add(new DebugButtonInfo("Joystick Medium", Color.white, JoystickMedium));
		_buttons.Add(new DebugButtonInfo("Joystick Small", Color.white, JoystickSmall));
		_buttons.Add(new DebugButtonInfo("Joystick Visible", Color.white, JoystickVisible));
		_buttons.Add(new DebugButtonInfo("Joystick Opacity", Color.white, JoystickOpacity));
		_buttons.Add(new DebugButtonInfo("Joystick Anchored", Color.white, JoystickAnchored));
		_buttons.Add(new DebugButtonInfo("Joystick Disappear", Color.white, JoystickDisappear));
		_buttons.Add(new DebugButtonInfo("Joystick Follow Delay", Color.white, JoystickFollowDelay));
		_buttons.Add(new DebugButtonInfo("Joystick Limits", Color.white, JoystickLimits));
		limitXButton = new DebugButtonInfo("Joystick Limit X", Color.white, JoystickIncreaseX);
		limitYButton = new DebugButtonInfo("Joystick Limit Y", Color.white, JoystickIncreaseY);
		_buttons.Add(limitXButton);
		_buttons.Add(limitYButton);
		_buttons.Add(new DebugButtonInfo("Joystick Magnet", Color.white, JoystickMagnet));
		_buttons.Add(new DebugButtonInfo("Joystick Static", Color.white, JoystickStatic));
		_buttons.Add(new DebugButtonInfo("Joystick Dinamic", Color.white, JoystickDinamic));
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			limitXButton.Text = "Limit X " + touchController.GetStick(_joystickStickId).DLScreenLimitX;
			limitYButton.Text = "Limit Y " + touchController.GetStick(_joystickStickId).DLScreenLimitY;
		}
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}

	private JoystickController GetJoystickController()
	{
		if (_joystickController == null)
		{
			GameObject gameObject = GameObject.Find("JoystickController");
			if (gameObject != null)
			{
				_joystickController = gameObject.GetComponent<JoystickController>();
			}
		}
		return _joystickController;
	}

	private TouchController GetTouchController()
	{
		if (_touchController == null)
		{
			JoystickController joystickController = GetJoystickController();
			if ((bool)joystickController)
			{
				_touchController = joystickController.GetCurrentJoystic();
				_joystickStickId = _touchController.GetStickId("STICK");
			}
		}
		return _touchController;
	}

	private void LastPositionActive(DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		if (gameObject != null)
		{
			DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
			if (component != null)
			{
				component.GetInputController()._rememberLastJoystickPosition = !component.GetInputController()._rememberLastJoystickPosition;
			}
		}
	}

	private void JoystickHat10(DebugButtonInfo buttonInfo)
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(_joystickStickId).hatMoveScale = 0.8f;
		}
	}

	private void JoystickHat15(DebugButtonInfo buttonInfo)
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(_joystickStickId).hatMoveScale = 1.15f;
		}
	}

	private void JoystickBig(DebugButtonInfo buttonInfo)
	{
		JoystickController joystickController = GetJoystickController();
		if ((bool)joystickController)
		{
			joystickController.ChangeIPhoneJoystickBig();
		}
	}

	private void JoystickMedium(DebugButtonInfo buttonInfo)
	{
		JoystickController joystickController = GetJoystickController();
		if ((bool)joystickController)
		{
			joystickController.ChangeIPhoneJoystickMedium();
		}
	}

	private void JoystickSmall(DebugButtonInfo buttonInfo)
	{
		JoystickController joystickController = GetJoystickController();
		if ((bool)joystickController)
		{
			joystickController.ChangeIPhoneJoystickSmall();
		}
	}

	private void JoystickVisible(DebugButtonInfo buttonInfo)
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			if (touchController.GetStick(_joystickStickId).DefaultGUIEnabled())
			{
				touchController.GetStick(_joystickStickId).DisableGUI();
			}
			else
			{
				touchController.GetStick(_joystickStickId).EnableGUI();
			}
		}
	}

	private void JoystickOpacity(DebugButtonInfo buttonInfo)
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(_joystickStickId).DLFadeOutGradual = !touchController.GetStick(_joystickStickId).DLFadeOutGradual;
		}
	}

	private void JoystickAnchored(DebugButtonInfo buttonInfo)
	{
		JoystickController.DLAnchored = !JoystickController.DLAnchored;
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(_joystickStickId).DLAnchored = !touchController.GetStick(_joystickStickId).DLAnchored;
		}
	}

	private void JoystickDisappear(DebugButtonInfo buttonInfo)
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(_joystickStickId).DLDisappear = !touchController.GetStick(_joystickStickId).DLDisappear;
		}
	}

	private void JoystickFollowDelay(DebugButtonInfo buttonInfo)
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(_joystickStickId).DLFollowDelay = !touchController.GetStick(_joystickStickId).DLFollowDelay;
		}
	}

	private void JoystickLimits(DebugButtonInfo buttonInfo)
	{
		JoystickController.DLLimits = !JoystickController.DLLimits;
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(_joystickStickId).DLScreenLimit = !touchController.GetStick(_joystickStickId).DLScreenLimit;
		}
	}

	private void JoystickIncreaseX(DebugButtonInfo buttonInfo)
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			float dLScreenLimitX = touchController.GetStick(_joystickStickId).DLScreenLimitX;
			dLScreenLimitX += 0.1f;
			if (dLScreenLimitX > 1f)
			{
				dLScreenLimitX = 0f;
			}
			touchController.GetStick(_joystickStickId).DLScreenLimitX = dLScreenLimitX;
		}
	}

	private void JoystickIncreaseY(DebugButtonInfo buttonInfo)
	{
		TouchController touchController = GetTouchController();
		if (touchController != null)
		{
			float dLScreenLimitY = touchController.GetStick(_joystickStickId).DLScreenLimitY;
			dLScreenLimitY += 0.1f;
			if (dLScreenLimitY > 1f)
			{
				dLScreenLimitY = 0f;
			}
			touchController.GetStick(_joystickStickId).DLScreenLimitY = dLScreenLimitY;
		}
	}

	private void JoystickMagnet(DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		if (gameObject != null)
		{
			DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
			if (component != null)
			{
				component.DragonMovementController.MagnetDisablesJoystick = !component.DragonMovementController.MagnetDisablesJoystick;
			}
		}
	}

	private void JoystickStatic(DebugButtonInfo buttonInfo)
	{
		JoystickController.Dynamic = false;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = GetJoystickController().ActivateStaticJoystick();
	}

	private void JoystickDinamic(DebugButtonInfo buttonInfo)
	{
		JoystickController.Dynamic = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = GetJoystickController().ActivateDynamicJoystick();
	}
}
