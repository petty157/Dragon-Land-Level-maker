using UnityEngine;

public class SecondCameraThirdPerson : CameraDragonLand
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

	private Quaternion _rotation;

	private float _zoom;

	private Vector3 _lastOrientation;

	private bool _reset;

	private bool _initialized;

	private bool _kinematicCamera;

	private bool _playerMoving;

	private bool _userMovesCamera;

	private bool _userZoomsCamera;

	private Vector2 _movingCameraPivot = Vector2.zero;

	private Vector2 _deltaCameraPivot = Vector2.zero;

	private float _distanceBetweenFingers;

	private float _deltaDistanceFingers;

	private JoystickController _joysticController;

	public Vector3 getLastOrientation()
	{
		return _lastOrientation;
	}

	private void Start()
	{
		Init();
	}

	private void Update()
	{
		if (!_joysticController)
		{
			_joysticController = Object.FindObjectOfType<JoystickController>();
		}
		if (!_joysticController)
		{
			return;
		}
		bool userMovesCamera = _userMovesCamera;
		bool userZoomsCamera = _userZoomsCamera;
		_userMovesCamera = false;
		_userZoomsCamera = false;
		Vector2 vector = Vector3.zero;
		float num = 0f;
		if (Input.touchCount == 2 && !_joysticController.IsAnyButtonPressed() && Input.GetTouch(0).phase != TouchPhase.Began && Input.GetTouch(0).phase != TouchPhase.Ended && Input.GetTouch(1).phase != TouchPhase.Began && Input.GetTouch(1).phase != TouchPhase.Ended)
		{
			_userMovesCamera = true;
			_userZoomsCamera = true;
			vector = (Input.GetTouch(0).position + Input.GetTouch(1).position) / 2f;
			num = Vector2.Distance(Input.GetTouch(0).position, Input.GetTouch(1).position);
		}
		if (_userMovesCamera)
		{
			_joysticController.DeactivateCurrentJoystick();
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
		else
		{
			_joysticController.ActivateCurrentJoystick();
		}
	}

	private void FixedUpdate()
	{
		if (!_kinematicCamera)
		{
			Disposition disposition = (_userMovesCamera ? UpdateCameraUserDisposition() : (_reset ? UpdateCameraThirdPersonToDefault() : (_playerMoving ? UpdateCameraThirdPersonIdeal() : TurnArroundToIdealPosition())));
			Disposition disposition2 = LerpDisposition(disposition);
			base.transform.position = disposition2.position;
			base.transform.LookAt(disposition2.orientation);
			_lastOrientation = disposition2.orientation;
		}
	}

	public void Init()
	{
		if (!_initialized)
		{
			base.transform.position = GetCameraIdealPositionQuiet();
			base.transform.LookAt(GetDragon().transform.position);
			_lastOrientation = GetDragon().transform.position;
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
		DragonCharacterController dragon = GetDragon();
		Vector3 position = dragon.transform.position;
		Vector3 vector = base.transform.position - position;
		Vector3 vector2 = Vector3.Normalize(new Vector3(vector.x, 0f, vector.z));
		Vector3 vector3 = position;
		vector3.y = Mathf.Min(dragon.transform.position.y, Mathf.Lerp(dragon.DragonMovementController.GetLastGroundedHeight().y, dragon.transform.position.y, 0.5f));
		Vector3 vector4 = vector3 + vector2 * 6f + Vector3.up * 3.5f;
		Vector3 vector5 = -dragon.transform.forward;
		vector5.y = 0f;
		Vector3 vector6 = vector4 - dragon.transform.position;
		vector6.y = 0f;
		float num = Vector3.Angle(vector5, vector6);
		if (num > 1f)
		{
			float num2 = ((!(Vector3.Cross(vector6, vector5).y > 0f)) ? (-1f) : 1f);
			float num3 = 1f;
			if (num < 30f)
			{
				num3 = num / 30f;
			}
			vector4 = RotatePointAround(vector4, dragon.transform.position, Vector3.up, Mathf.Min(num, 15f * Time.fixedDeltaTime * num3 / 0.1f) * num2);
		}
		return vector4;
	}

	private Vector3 GetCameraIdealPositionQuiet()
	{
		DragonCharacterController dragon = GetDragon();
		Vector3 position = dragon.transform.position;
		position += -dragon.transform.forward * 6f;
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
		DragonCharacterController dragon = GetDragon();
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
		DragonCharacterController dragon = GetDragon();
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
		DragonCharacterController dragon = GetDragon();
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
			result.position = RotatePointAround(base.transform.position, dragon.transform.position, Vector3.up, Mathf.Min(num, 60f * Time.fixedDeltaTime * num3 / 0.1f) * num2);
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
		DragonCharacterController dragon = GetDragon();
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
		DragonCharacterController dragon = GetDragon();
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

	public void setKinematic(bool isKinematic)
	{
		_kinematicCamera = isKinematic;
	}
}
