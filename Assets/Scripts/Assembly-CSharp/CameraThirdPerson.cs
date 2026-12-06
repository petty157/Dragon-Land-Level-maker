using System;
using UnityEngine;

public class CameraThirdPerson : MonoBehaviour
{
	private struct Disposition
	{
		public Vector3 position;

		public Vector3 orientation;

		public float elasticityFactor;
	}

	private const float kFutureTime = 1f;

	private const float kDefaultDistanceHorizontal = 6f;

	private const float kDefaultDistanceVertical = 3.5f;

	private const float kDefaultThreshold = 0.5f;

	private const float kCameraPositionElasticity = 0.1f;

	private const float kCameraRotationElasticity = 0.1f;

	public bool changeToCameraTrigger = true;

	public bool PanZoomEnabled;

	private Action _loadTutorial;

	private Quaternion _rotation;

	private float _zoom;

	private Vector3 _lastOrientation;

	private bool _reset;

	private bool _initialized;

	private bool _kinematicCamera = true;

	private bool _kinematicCameraAround;

	private bool _playerMoving;

	private bool _accelerating = true;

	private bool _userMovesCamera;

	private bool _userZoomsCamera;

	private Vector2 _movingCameraPivot = Vector2.zero;

	private Vector2 _deltaCameraPivot = Vector2.zero;

	private float _distanceBetweenFingers;

	private float _deltaDistanceFingers;

	private float _accelCameraMovement = 2f;

	private float _deltaTimeCamera;

	private JoystickController _joysticController;

	public Vector3 getLastOrientation()
	{
		return _lastOrientation;
	}

	private void Start()
	{
		if (!base.gameObject.GetComponent<LayerCullDistance>())
		{
			base.gameObject.AddComponent<LayerCullDistance>();
		}
		changeToCameraTrigger = IGameController.IGCInstance != null && !IGameController.IGCInstance.CameraFree;
		Init();
	}

	private void Update()
	{
		if (!_joysticController)
		{
			_joysticController = UnityEngine.Object.FindObjectOfType<JoystickController>();
		}
		if (!_joysticController || !(IGameController.IGCInstance != null) || !IGameController.IGCInstance.PlayerControllerProxyRef.IsValidDragon() || !_joysticController)
		{
			return;
		}
		bool userMovesCamera = _userMovesCamera;
		bool userZoomsCamera = _userZoomsCamera;
		_userMovesCamera = false;
		_userZoomsCamera = false;
		Vector2 vector = Vector3.zero;
		float num = 0f;
		if (PanZoomEnabled)
		{
		}
		if (_userMovesCamera)
		{
			if (!userMovesCamera && (bool)_joysticController)
			{
				_joysticController.DeactivateCurrentJoystick();
			}
			if (userMovesCamera)
			{
				_deltaCameraPivot = vector - _movingCameraPivot;
			}
			else
			{
				_deltaCameraPivot = Vector2.zero;
			}
			if (userZoomsCamera)
			{
				_deltaDistanceFingers = num - _distanceBetweenFingers;
			}
			else
			{
				_deltaDistanceFingers = 0f;
			}
			_movingCameraPivot = vector;
			_distanceBetweenFingers = num;
		}
		else if (userMovesCamera && !_userMovesCamera)
		{
			_joysticController.ActivateCurrentJoystick();
		}
	}

	private void FixedUpdate()
	{
		if (IGameController.IGCInstance == null || IGameController.IGCInstance.PlayerControllerProxyRef == null || !IGameController.IGCInstance.PlayerControllerProxyRef.IsValidDragon())
		{
			return;
		}
		if (!_kinematicCamera)
		{
			Disposition disposition = (_userMovesCamera ? UpdateCameraUserDisposition() : (_reset ? UpdateCameraThirdPersonToDefault() : (_playerMoving ? UpdateCameraThirdPersonIdeal() : TurnArroundToIdealPosition())));
			Disposition disposition2 = LerpDisposition(disposition);
			GameObject gameObject = GameObject.FindGameObjectWithTag("water");
			if (gameObject == null || ((bool)gameObject && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y - gameObject.transform.position.y >= 1.5f))
			{
				base.transform.position = disposition2.position;
			}
			_lastOrientation = disposition2.orientation;
			base.transform.LookAt(disposition2.orientation);
		}
		else if (_kinematicCameraAround)
		{
			rotateAround();
		}
	}

	public void Init()
	{
		if (!_initialized && IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && IGameController.IGCInstance.PlayerControllerProxyRef.IsValidDragon())
		{
			GameObject gameObject = GameObject.Find("SpawnPlayer");
			if ((bool)GameController.instance && IGameController.IGCInstance.Is2DLevel)
			{
				base.transform.position = gameObject.transform.position + gameObject.transform.right * 10f + Vector3.up * 4f;
			}
			else
			{
				base.transform.position = GetCameraIdealPositionQuietKinematic();
			}
			base.transform.LookAt(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
			_lastOrientation = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
			_playerMoving = false;
			_initialized = true;
		}
	}

	public void ResetCamera()
	{
		_reset = true;
	}

	public void SetPlayerMoving(bool moving)
	{
		_playerMoving = moving;
	}

	private Vector3 GetCameraIdealPositionMoving()
	{
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		Vector3 vector = base.transform.position - position;
		Vector3 vector2 = Vector3.Normalize(new Vector3(vector.x, 0f, vector.z));
		Vector3 vector3 = position;
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		vector3.y = Mathf.Min(dragon.transform.position.y, Mathf.Lerp(dragon.DragonMovementController.GetLastGroundedHeight().y, dragon.transform.position.y, 0.5f));
		return vector3 + vector2 * 6f + Vector3.up * 3.5f;
	}

	public Vector3 GetCameraIdealPositionQuiet()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 position = dragon.transform.position;
		position += -dragon.transform.forward * 6f;
		return position + Vector3.up * 3.5f;
	}

	private Vector3 GetCameraIdealPositionQuietKinematic()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		GameObject gameObject = dragon.gameObject;
		Vector3 position = dragon.transform.position;
		if ((bool)GameController.instance && IGameController.IGCInstance.Is2DLevel)
		{
			position += gameObject.transform.right * 6f;
		}
		else
		{
			position += gameObject.transform.forward * 6f;
		}
		return position + Vector3.up * 3.5f;
	}

	private Disposition LerpDisposition(Disposition disposition)
	{
		return new Disposition
		{
			position = Vector3.Lerp(base.transform.position, disposition.position, 0.1f / disposition.elasticityFactor),
			orientation = Vector3.Lerp(_lastOrientation, disposition.orientation, 0.1f / disposition.elasticityFactor)
		};
	}

	private Vector3 LookAtPlayer()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 position = dragon.transform.position;
		position.y = dragon.transform.position.y + Vector3.up.y;
		return position;
	}

	private Vector3 RotatePointAround(Vector3 point, Vector3 center, Vector3 axis, float angle)
	{
		Quaternion quaternion = Quaternion.AngleAxis(angle, axis);
		Vector3 vector = point - center;
		vector = quaternion * vector;
		return center + vector;
	}

	private Disposition UpdateCameraUserDisposition()
	{
		Disposition result = default(Disposition);
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (base.transform.position.y < dragon.transform.position.y + 1f)
		{
			_deltaCameraPivot.y = Mathf.Min(_deltaCameraPivot.y, 0f);
		}
		float num = Vector3.Angle(base.transform.position - dragon.transform.position, dragon.transform.up);
		if (num < 5f)
		{
			_deltaCameraPivot.y = Mathf.Max(_deltaCameraPivot.y, 0f);
		}
		Vector3 axis = base.transform.right * (0f - _deltaCameraPivot.y) + base.transform.up * _deltaCameraPivot.x;
		Vector3 desiredPosition = RotatePointAround(base.transform.position, dragon.transform.position, axis, _deltaCameraPivot.magnitude * 0.1f);
		if (Vector3.Distance(base.transform.position, dragon.transform.position) < 3f)
		{
			_deltaDistanceFingers = Mathf.Min(_deltaDistanceFingers, 0f);
		}
		desiredPosition += base.transform.forward * _deltaDistanceFingers * 0.02f;
		result.position = CheckFreeWay(desiredPosition);
		result.orientation = LookAtPlayer();
		result.elasticityFactor = 0f;
		return result;
	}

	private Disposition TurnArroundToIdealPosition()
	{
		Disposition result = default(Disposition);
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 vector = -dragon.transform.forward;
		vector.y = 0f;
		Vector3 vector2 = base.transform.position - dragon.transform.position;
		vector2.y = 0f;
		float num = Vector3.Angle(vector, vector2);
		if (num > 1f)
		{
			float num2 = ((!(Vector3.Cross(vector2, vector).y > 0f)) ? (-1f) : 1f);
			float num3 = 1f;
			if (num < 30f)
			{
				num3 = num / 30f;
			}
			result.position = RotatePointAround(base.transform.position, dragon.transform.position, Vector3.up, Mathf.Min(num, 60f * Time.deltaTime * num3 / 0.1f) * num2);
		}
		else
		{
			result.position = base.transform.position;
		}
		Vector3 vector3 = PrototypeHelper.HorizontalComponents(dragon.transform.position);
		Vector3 vector4 = CheckFreeWay(GetCameraIdealPositionQuiet());
		Vector3 b = PrototypeHelper.HorizontalComponents(vector4);
		Vector3 vector5 = PrototypeHelper.HorizontalComponents(result.position);
		float num4 = Vector3.Distance(vector3, b) / Vector3.Distance(vector3, vector5);
		result.position = vector3 + (vector5 - vector3) * num4;
		result.position.y = Mathf.Lerp(dragon.transform.position.y + 1f, vector4.y, Vector3.Distance(vector3, result.position) / 6f);
		result.position = CheckFreeWay(result.position);
		result.orientation = LookAtPlayer();
		result.elasticityFactor = 1f;
		return result;
	}

	private Vector3 CheckFreeWay(Vector3 desiredPosition)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 direction = desiredPosition - dragon.center;
		int defaultCollisionLayer = PhysicsHelper.GetDefaultCollisionLayer();
		RaycastHit hitInfo;
		if (Physics.Raycast(dragon.center, direction, out hitInfo, Vector3.Distance(dragon.center, desiredPosition), defaultCollisionLayer))
		{
			Vector3 result = hitInfo.point + hitInfo.normal.normalized;
			result.y = desiredPosition.y;
			return result;
		}
		return desiredPosition;
	}

	private Disposition UpdateCameraThirdPersonIdeal()
	{
		Vector3 cameraIdealPositionMoving = GetCameraIdealPositionMoving();
		Vector3 vector = CheckFreeWay(cameraIdealPositionMoving);
		Disposition result = default(Disposition);
		if (vector != cameraIdealPositionMoving)
		{
			result.elasticityFactor = 3f;
		}
		else
		{
			result.elasticityFactor = 1f;
		}
		result.position = vector;
		result.orientation = LookAtPlayer();
		return result;
	}

	private Vector3 GetCameraDefaultPosition()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 position = dragon.transform.position;
		position.y = dragon.DragonMovementController.GetLastGroundedHeight().y;
		return position + dragon.transform.forward * -6f + Vector3.up * 3.5f;
	}

	private Disposition UpdateCameraThirdPersonToDefault()
	{
		Disposition result = default(Disposition);
		Vector3 cameraDefaultPosition = GetCameraDefaultPosition();
		if (Vector3.Distance(cameraDefaultPosition, base.transform.position) < 0.5f)
		{
			result.position = cameraDefaultPosition;
			_reset = false;
		}
		else
		{
			Vector3 normalized = (cameraDefaultPosition - base.transform.position).normalized;
			normalized *= 0.5f;
			result.position = base.transform.position + normalized;
		}
		result.orientation = LookAtPlayer();
		return result;
	}

	private void rotateAround()
	{
		if (!_kinematicCameraAround)
		{
			return;
		}
		if ((bool)GameController.instance && IGameController.IGCInstance.Is2DLevel)
		{
			StartTriggerCamera();
			return;
		}
		if (_accelerating)
		{
			_accelCameraMovement -= Time.fixedDeltaTime;
			_accelCameraMovement = Mathf.Max(_accelCameraMovement, 0.75f);
			if (_accelCameraMovement == 0.75f)
			{
				_accelerating = false;
			}
		}
		else
		{
			_accelCameraMovement += Time.fixedDeltaTime;
			_accelCameraMovement = Mathf.Min(_accelCameraMovement, 5f);
		}
		_deltaTimeCamera += Time.fixedDeltaTime / _accelCameraMovement;
		if (_deltaTimeCamera >= 2f)
		{
			StartTriggerCamera();
		}
		else
		{
			base.transform.RotateAround(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, Vector3.up, 180f / (2f * _accelCameraMovement) * Time.deltaTime);
			if (base.transform.rotation.eulerAngles.x > 22f)
			{
				base.transform.Rotate(-Vector3.right * 7f / 1.5f * Time.fixedDeltaTime);
				Vector3 eulerAngles = base.transform.rotation.eulerAngles;
				if (eulerAngles.x < 22.61f)
				{
					eulerAngles.x = 22.61f;
					base.transform.rotation = Quaternion.Euler(eulerAngles);
				}
			}
		}
		_lastOrientation = LookAtPlayer();
	}

	private void StartTriggerCamera()
	{
		_kinematicCameraAround = false;
		_kinematicCamera = false;
		if (GameController.instance != null && GameController.instance.GameMode.GetGameMode() != IGameMode.GameModeType.RACE && GameController.instance.GameMode.GetGameMode() != IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE)
		{
			GameController.instance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		}
		if ((bool)Camera.main.GetComponent<CameraOrientativeTrigger>() && changeToCameraTrigger)
		{
			changeCameraToOrientativeTrigger();
		}
		if ((bool)Camera.main.GetComponent<CameraRail>() && changeToCameraTrigger)
		{
			ChangeCameraToBlockedForwardTrigger();
		}
		if (_loadTutorial != null)
		{
			_loadTutorial();
		}
	}

	public void changeCameraToOrientativeTrigger()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		CameraHelper.UpdateTriggersCamera(true);
	}

	public void ChangeCameraToBlockedForwardTrigger()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		CameraHelper.UpdateTriggersCamera(true);
	}

	public void setKinematic(bool isKinematic)
	{
		_kinematicCamera = isKinematic;
	}

	public bool getKinematicAround()
	{
		return _kinematicCameraAround;
	}

	public void setKinematicAround(bool isKinematicAround, Action load)
	{
		_kinematicCameraAround = isKinematicAround;
		if (_kinematicCameraAround)
		{
			if (IGameController.IGCInstance.PlayerControllerProxyRef.IsValidDragon())
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			}
			_loadTutorial = load;
		}
	}
}
