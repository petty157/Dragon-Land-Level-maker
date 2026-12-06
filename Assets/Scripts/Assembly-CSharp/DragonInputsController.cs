using UnityEngine;

public class DragonInputsController : MonoBehaviour
{
	private const float kMovementVertical2DLevel = 0.2f;

	private const float kJoystickLimitThreshold = 0.5f;

	private const float kMovementHorizontalFactor = 1f;

	private const float kFlyRotateFactor = 0.03f;

	private bool _ignoreInput;

	private bool _ignoreJump;

	private DragonCharacterController _dragonCharacterController;

	private GameObject _clickDestTargetImage;

	private BotPathPoint _clickDest;

	private Vector2 _lastJoystickMovement;

	private float _slowMovementFactor = 1f;

	private bool _level2d;

	private Vector3 _movement2D = Vector3.one;

	private JoystickController _joystickController;

	public TouchController _joystick;

	public int _joystickStickId;

	public GameObject PointToGoPrefab;

	public bool _ignoreMovement;

	public bool _clickAndGoEnabled;

	public float _walkingCounter;

	public bool _rememberLastJoystickPosition;

	public float kDirectionalInoutAngleThreshold = 3f;

	public bool IgnoreInput
	{
		get
		{
			return _ignoreInput;
		}
		set
		{
			_ignoreInput = value;
			if (value && (bool)_dragonCharacterController)
			{
				_dragonCharacterController.DragonMovementController.ResetMovementVector();
			}
		}
	}

	public bool IgnoreInputInAction
	{
		set
		{
			_ignoreInput = value;
		}
	}

	public bool IgnoreJump
	{
		get
		{
			return _ignoreJump;
		}
		set
		{
			_ignoreJump = value;
		}
	}

	private void Awake()
	{
		_dragonCharacterController = GetComponent<DragonCharacterController>();
	}

	private void Start()
	{
		if (PointToGoPrefab != null)
		{
			_clickDestTargetImage = Object.Instantiate(PointToGoPrefab);
			_clickDestTargetImage.SetActive(false);
		}
		_lastJoystickMovement = Vector2.zero;
		_level2d = (bool)GameController.instance && IGameController.IGCInstance.Is2DLevel;
		if (_level2d)
		{
			_movement2D = Vector3.right;
		}
	}

	public Vector3 GetMovementIn2D()
	{
		return _movement2D;
	}

	public bool Is2DLevel()
	{
		return _level2d;
	}

	public Vector3 GetMovementVectorByInput()
	{
		bool isBot = _dragonCharacterController != null && _dragonCharacterController.IsBot;
		bool flag = _dragonCharacterController != null && _dragonCharacterController.DragonMovementController != null && _dragonCharacterController.DragonMovementController.IsFlying();
		Vector3 zero = Vector3.zero;
		if (!_ignoreInput && (GameController.instance == null || GameController.instance.LevelStarted))
		{
			if (!isBot)
			{
				if (!flag)
				{
					if (!_ignoreMovement)
					{
						zero += ProcessStickMovementWalking();
					}
				}
				else if (flag)
				{
					zero += ProcessStickMovementFlying();
				}
			}
			else if (isBot)
			{
				zero += GetMovementVectorBot();
			}
		}
		return zero;
	}

	private Vector3 GetMovementVectorBot()
	{
		Vector3 result = Vector3.zero;
		DragonMovementControllerBot dragonMovementControllerBot = (DragonMovementControllerBot)_dragonCharacterController.DragonMovementController;
		if ((bool)_clickDest)
		{
			float num = Vector3.Distance(base.transform.position, _clickDest.transform.position);
			float num2 = Vector3.Distance(PrototypeHelper.HorizontalComponents(base.transform.position), PrototypeHelper.HorizontalComponents(_clickDest.transform.position));
			if (num < _clickDest.Radius)
			{
				dragonMovementControllerBot.PerformPathPointAction(_clickDest);
				_clickDest = dragonMovementControllerBot.GetNextPointBot();
			}
			else if (_clickDest.CollisionUp && num2 < _clickDest.Radius && base.transform.position.y > _clickDest.transform.position.y)
			{
				dragonMovementControllerBot.PerformPathPointAction(_clickDest);
				_clickDest = dragonMovementControllerBot.GetNextPointBot();
			}
			else if (_clickDest.CollisionDown && num2 < _clickDest.Radius && base.transform.position.y < _clickDest.transform.position.y)
			{
				dragonMovementControllerBot.PerformPathPointAction(_clickDest);
				_clickDest = dragonMovementControllerBot.GetNextPointBot();
			}
			else if (_dragonCharacterController.DragonMovementController.IsFlying() && num2 < _clickDest.Radius)
			{
				dragonMovementControllerBot.PerformPathPointAction(_clickDest);
				_clickDest = dragonMovementControllerBot.GetNextPointBot();
			}
			if ((bool)_clickDest && (!_clickDest.UnsafeElement || _clickDest.UnsafeElement.IsSafe()))
			{
				result = _clickDest.transform.position - base.transform.position;
				result.y = 0f;
				result.Normalize();
				Vector3 b = PrototypeHelper.HorizontalComponents(_clickDest.transform.position);
				Vector3 a = PrototypeHelper.HorizontalComponents(base.transform.position);
				float num3 = Vector3.Distance(a, b);
				result *= Mathf.Lerp(0f, 1f, num3 * 3f);
				result *= GetBotSpeedModifier();
			}
		}
		return result;
	}

	public void SetNextDestination(BotPathPoint dest)
	{
		_clickDest = dest;
	}

	public BotPathPoint GetNextClickDestination()
	{
		return _clickDest;
	}

	public void DestroyClickDest()
	{
		Object.Destroy(_clickDest);
		_clickDest = null;
	}

	public void SetStartPath(BotPathPoint startPointPath)
	{
		_clickAndGoEnabled = true;
		_clickDest = startPointPath;
	}

	public void SetNewParentToTarget(Transform parent)
	{
		if (_clickDestTargetImage != null)
		{
			_clickDestTargetImage.transform.parent = parent;
		}
	}

	private float GetBotSpeedModifier()
	{
		if (MultiplayerGameController.instance != null)
		{
			return _slowMovementFactor;
		}
		GameModeRace gameModeRace = GameController.instance.GameMode as GameModeRace;
		if (!gameModeRace)
		{
			return 1f;
		}
		float result = 1f;
		float distanceBetweenDragons = gameModeRace.DistanceBetweenDragons;
		if (distanceBetweenDragons < 0f)
		{
			float num = Mathf.Min((0f - distanceBetweenDragons) / 5f, 1f);
			result = 1f - num * 0.15f;
		}
		return result;
	}

			private Vector2 GetDirectionalInputByHardward()
	{
		Vector2 result = Vector2.zero;
		if (ProxyPadController.Instance != null && ProxyPadController.Instance.PadControlManager != null && ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			result = ProxyPadController.Instance.PadControlManager.GetJoystickValue(ProxyPadController.Instance.PadControlManager.GetJoystickName());
		}

		Vector2 kb = DL_KeyboardLayout.GetMovementVector();
		result += kb;
		return result;
	}

	private void CheckTutorialInput(float magnitude)
	{
		if ((bool)TutorialController.instance && TutorialController.instance.IsTutorialEnabled(TutorialController.TutorialEvent.TutorialEventJoystickMove))
		{
			_walkingCounter += Time.deltaTime * magnitude;
			if (_walkingCounter > 0.75f)
			{
				TutorialController.instance.TutorialEventComplete();
			}
		}
	}

	private Vector2 UpdateDirectionalInputHardware()
	{
		Vector2 normalized = GetDirectionalInputByHardward().normalized;
		CheckTutorialInput(normalized.magnitude);
		return normalized;
	}

	private Vector2 UpdateDirectionalInputMobile()
	{
		if ((bool)_joystick)
		{
			TouchStick stick = _joystick.GetStick(_joystickStickId);
			Vector2 vector = Vector2.zero;
			if (stick.Pressed())
			{
				vector = stick.GetVec();
				if (vector.magnitude < 0.5f)
				{
					vector *= 2f;
				}
				else
				{
					vector.Normalize();
				}
				CheckTutorialInput(vector.magnitude);
				_lastJoystickMovement = vector;
			}
			else if (_rememberLastJoystickPosition)
			{
				vector = _lastJoystickMovement;
			}
			return vector;
		}
		return Vector2.zero;
	}

	public static bool InputControlsPatch_IsMultiplayer()
	{
		if (NetworkGameController.instance != null)
		{
			return true;
		}
		if (MultiplayerGameController.instance != null && MultiplayerGameController.instance.IsMultiplayerGame())
		{
			return true;
		}
		return false;
	}

	public static void InputControlsPatch_v13()
	{
	}

	public Vector2 GetUserDirectionalInput()
	{
		Vector2 vector = UpdateDirectionalInputHardware() + UpdateDirectionalInputMobile();
		if (InputControlsPatch_IsMultiplayer() && vector.magnitude > 1f)
		{
			return vector.normalized;
		}
		return vector;
	}

		private Vector3 GetDragonMovement(Vector3 userInput)
	{
		if (userInput != Vector3.zero)
		{
			Vector3 zero = Vector3.zero;
			Camera cam = Camera.main;
			if (cam == null) cam = Camera.current;
			if (cam == null)
			{
				Camera[] allCams = Camera.allCameras;
				for (int i = 0; i < allCams.Length; i++)
				{
					if (allCams[i] != null && allCams[i].enabled && !allCams[i].name.Contains("UI") && !allCams[i].name.Contains("2D"))
					{
						cam = allCams[i];
						break;
					}
				}
			}
			Vector3 forward = (cam != null) ? cam.transform.forward : Vector3.forward;
			forward.y = 0f;
			Vector3 right = (cam != null) ? cam.transform.right : Vector3.right;
			right.y = 0f;
			zero += forward.normalized * userInput.y * 1f * _slowMovementFactor;
			return zero + right.normalized * userInput.x * 1f * _slowMovementFactor;
		}
		return Vector3.zero;
	}

	public Vector2 GetProcessJoystick2DLevels()
	{
		return GetUserDirectionalInput() * 0.2f;
	}

	private Vector3 ProcessStickMovementWalking()
	{
		Vector2 userDirectionalInput = GetUserDirectionalInput();
		return GetDragonMovement(userDirectionalInput);
	}

	private Vector3 ProcessStickMovementFlying()
	{
		Vector3 zero = Vector3.zero;
		Vector2 userDirectionalInput = GetUserDirectionalInput();
		zero = GetDragonMovement(userDirectionalInput);
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		float y = Mathf.Lerp(eulerAngles.y, PrototypeHelper.GetDesiredYRotation(new Vector2(zero.x, zero.z), eulerAngles), 0.03f * PrototypeHelper.GetDeltaTimeToLerp());
		base.transform.rotation = Quaternion.Euler(new Vector3(0f, y, 0f));
		zero = base.transform.forward;
		zero.y = 0f;
		zero = zero.normalized * 1f;
		zero.y = _dragonCharacterController.DragonMovementController.GetYSpeed();
		return zero;
	}

	public JoystickController GetJoystickController()
	{
		PrototypeHelper.GetInstanceIfNull(ref _joystickController);
		return _joystickController;
	}

	public void DestroyJoystick()
	{
		Object.Destroy(_joystick);
		_joystick = null;
	}

			public bool JumpButtonPressed()
	{
		if (IgnoreJump) return false;
		if (DL_KeyboardLayout.IsJumpPressed() || Apk03SettingsRuntime.IsJumpKey()) return true;
		if ((bool)_joystickController && (bool)_joystickController.JumpButton)
		{
			return _joystickController.JumpButton.isPressed();
		}
		return false;
	}

			public bool FlyButtonPressed(bool checkJoystick = true)
	{
		if (IgnoreJump) return false;
		bool kbFly = DL_KeyboardLayout.IsSpecialPressed() || Apk03SettingsRuntime.IsBoostKey();
		bool flag = (IGameController.IGCInstance != null) && IGameController.IGCInstance.IsFlyPressed;
		if ((bool)_joystickController && (bool)_joystickController.FlyButton)
		{
			return (_joystickController.FlyButton.isPressed() || kbFly || flag);
		}
		return (kbFly || flag);
	}

	public void SetJoystick(JoystickController jc)
	{
		_joystickController = jc;
		if ((bool)GetComponent<PowerUpsDragonController>())
		{
			GetComponent<PowerUpsDragonController>().SetJoystick(jc);
		}
	}

	public bool IsSlowed()
	{
		return _slowMovementFactor < 1f;
	}

	public void SlowMovement(bool value)
	{
		_slowMovementFactor = ((!value) ? 1f : 0.2f);
		IgnoreJump = value;
	}

	public void EnableIgnoreInput(bool enabled)
	{
		IgnoreInput = enabled;
	}

	private void Update()
	{
		DragonLandFreeCam.Tick();
		Apk03SettingsRuntime.TickDragonKeyboardAttack(this);
	}
}
