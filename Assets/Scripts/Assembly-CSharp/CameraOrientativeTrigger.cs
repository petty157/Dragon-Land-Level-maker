using System;
using UnityEngine;

public class CameraOrientativeTrigger : CameraDragonLand
{
	private const float kThresholdBackward = 0.1f;

	private const float kVelocityIncrement = 0.5f;

	private const float kVelocityDecrement = 1f;

	private const float kMaxVelocityIncrement = 1.2f;

	private const float kMaxOffsetBackward = 2f;

	private const float kMinAngleCameraDragon = 135f;

	private const float kMaxAngleCameraDragon = 180f;

	[HideInInspector]
	public Vector3 StartOffsetCamera = Vector3.zero;

	private float _zoomStart = 6.68f;

	private float _zoomEnd = 6.68f;

	private float _localZoom = 6.68f;

	private bool _firstTrigger = true;

	private float _localElasticity = 0.15f;

	private float _currentElasticity;

	private float _offsetDistanceBackward;

	private float _elasticityAfterTransition = 0.1f;

	private float _angle;

	private float _acceleration;

	private float _accelerationX;

	private float _deltaTimeLerp;

	private float _deltaTimeVelocity;

	private float _deltaTimeVelocitySpeedX;

	private float _deltaTimeTransitionZoom;

	private float _relativeError = 0.1f;

	private float _speed = 0.5f;

	private float _speedX = 4f;

	private float _maxTimeZoom = 2f;

	private bool _canApplyKinematic = true;

	private bool _kinematicActive;

	private bool _activateTriggers;

	private Vector3 _offsetCameraEnd = Vector3.zero;

	private Vector3 _localOffsetCamera = Vector3.zero;

	private Transform _triggerCamera;

	private Transform _cameraVolume;

	private bool _makeTransition;

	private GameObject _pivot;

	private Vector3 _pivotOffset;

	private Vector3 _currentOrientation;

	private bool _waterCamera;

	private Vector3 _waterDeadPos;

	private bool _freezeCamera;

	public bool ActivateTriggers
	{
		get
		{
			return _activateTriggers;
		}
		set
		{
			_activateTriggers = value;
		}
	}

	public bool CanApplyKinematic
	{
		get
		{
			return _canApplyKinematic;
		}
		set
		{
			_canApplyKinematic = value;
		}
	}

	public Transform CameraVolume
	{
		get
		{
			return _cameraVolume;
		}
	}

	private void Start()
	{
		_offsetCameraEnd = StartOffsetCamera;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void ConfigureParameters(float newZoom, float newElasticity, float elasticityTransition, Vector3 offsetCamera, float speed, float speedX, Transform triggerCamera, float timeZoom, GameObject pivot, Vector3 pivotOffset, CameraOrientativeThirdPerson cameraObject)
	{
		_kinematicActive = !GameController.instance || !GameController.instance.Is2DLevel;
		_maxTimeZoom = timeZoom;
		if (triggerCamera.childCount > 0)
		{
			_triggerCamera = triggerCamera.GetChild(0);
		}
		else if (triggerCamera.parent != null)
		{
			_triggerCamera = triggerCamera.parent;
		}
		else
		{
			_triggerCamera = triggerCamera;
		}
		_speed = speed;
		_speedX = speedX;
		StartOffsetCamera = _localOffsetCamera;
		_offsetCameraEnd = offsetCamera;
		_makeTransition = true;
		if (((bool)GameController.instance && IGameController.IGCInstance.Is2DLevel) || (bool)NetworkGameController.instance)
		{
			_localOffsetCamera = _offsetCameraEnd;
		}
		_localElasticity = elasticityTransition;
		_elasticityAfterTransition = newElasticity;
		if (_firstTrigger)
		{
			_localZoom = newZoom;
			_firstTrigger = false;
		}
		_deltaTimeVelocity = (_deltaTimeVelocitySpeedX = 0f);
		_zoomStart = _localZoom;
		_zoomEnd = newZoom;
		int num = ((!(Vector3.Cross(base.transform.forward, _triggerCamera.forward).y < 0f)) ? 1 : (-1));
		_angle = Vector2.Angle(new Vector2(_triggerCamera.forward.x, _triggerCamera.forward.z), new Vector2(base.transform.forward.x, base.transform.forward.z)) * (float)num;
		_pivot = pivot;
		_pivotOffset = pivotOffset;
		if ((bool)_pivot)
		{
			_currentOrientation = _pivot.transform.position + _pivotOffset;
		}
		_cameraVolume = cameraObject.transform;
	}

	private void UpdateAccelerationRotate()
	{
		if (_deltaTimeVelocity / (1f / _speed) < 0.7f)
		{
			_acceleration += Time.deltaTime * _speed;
			_acceleration = Mathf.Min(_acceleration, _speed);
		}
		else
		{
			_acceleration -= Time.deltaTime * _speed;
			_acceleration = Mathf.Max(_acceleration, 0.1f);
		}
		_deltaTimeVelocity += Time.deltaTime * (_acceleration / _speed);
	}

	private void UpdateRotationX()
	{
		if (_deltaTimeVelocitySpeedX / (1f / _speedX) < 0.7f)
		{
			_accelerationX += Time.deltaTime * _speedX;
			_accelerationX = Mathf.Min(_accelerationX, _speedX);
		}
		else
		{
			_accelerationX -= Time.deltaTime * _speedX;
			_accelerationX = Mathf.Max(_accelerationX, 0.1f);
		}
		_deltaTimeVelocitySpeedX += Time.deltaTime * (_accelerationX / _speedX);
	}

	private void UpdateRotationCamera()
	{
		if ((bool)_triggerCamera && !(GetDragon() == null))
		{
			float num = 0f;
			num = Vector2.Angle(new Vector2(_triggerCamera.forward.x, _triggerCamera.forward.z), new Vector2(base.transform.forward.x, base.transform.forward.z));
			float relativeError = _relativeError;
			if (num > relativeError)
			{
				UpdateAccelerationRotate();
				base.transform.RotateAround(GetDragon().transform.position, Vector3.up, _angle * Time.deltaTime * _acceleration);
				_localOffsetCamera = Vector3.Lerp(StartOffsetCamera, _offsetCameraEnd, _deltaTimeVelocity / (_speed * 10f));
			}
			Vector3 eulerAngles = base.transform.rotation.eulerAngles;
			float num2 = 0f;
			UpdateRotationX();
			num2 = (eulerAngles.x = Mathf.Lerp(eulerAngles.x, _triggerCamera.rotation.eulerAngles.x, _deltaTimeVelocitySpeedX / _speedX));
			base.transform.rotation = Quaternion.Euler(eulerAngles);
			int num3 = ((!(Vector3.Cross(base.transform.forward, _triggerCamera.forward).y < 0f)) ? 1 : (-1));
			bool flag = Mathf.Sign(num3) == Mathf.Sign(_angle);
			if ((num <= relativeError || !flag) && Mathf.Abs(num2 - _triggerCamera.rotation.eulerAngles.x) < 0.61f)
			{
				Vector3 eulerAngles2 = base.transform.rotation.eulerAngles;
				eulerAngles2.y = _triggerCamera.rotation.eulerAngles.y;
				base.transform.rotation = Quaternion.Euler(eulerAngles2);
				_kinematicActive = false;
				_localElasticity = _elasticityAfterTransition;
				_acceleration = (_deltaTimeLerp = (_deltaTimeVelocity = (_accelerationX = (_deltaTimeVelocitySpeedX = 0f))));
			}
		}
	}

	private void UpdateRotationCameraPivot()
	{
		if ((bool)_triggerCamera && !(GetDragon() == null))
		{
			Vector3 target = _pivot.transform.position + _pivotOffset;
			_currentOrientation = Vector3.MoveTowards(_currentOrientation, target, _speed * Time.deltaTime);
			base.transform.LookAt(_currentOrientation);
		}
	}

	public override void ForceEndPosition(ref Vector3 outPosition, ref Quaternion rotation)
	{
		if (_triggerCamera != null)
		{
			_kinematicActive = false;
			_localZoom = _zoomEnd;
			_localElasticity = _elasticityAfterTransition;
			_acceleration = (_deltaTimeLerp = (_deltaTimeVelocity = (_accelerationX = (_deltaTimeVelocitySpeedX = 0f))));
			outPosition = GetDragon().transform.position + -_triggerCamera.forward * _localZoom + Vector3.up;
			rotation = _triggerCamera.rotation;
		}
		if (_pivot != null)
		{
			Vector3 forward = _pivot.transform.position + _pivotOffset - outPosition;
			rotation = Quaternion.LookRotation(forward);
		}
	}

	public void SetElasticity(float elasticity)
	{
		_localElasticity = elasticity;
	}

	public float GetElasticity()
	{
		return _localElasticity;
	}

	private void Update()
	{
		if (!_pivot && _kinematicActive && _canApplyKinematic)
		{
			_deltaTimeLerp += Time.deltaTime;
			UpdateRotationCamera();
		}
		else if ((bool)_pivot)
		{
			_deltaTimeLerp += Time.deltaTime;
			UpdateRotationCameraPivot();
		}
	}

	private void CheckTransitionZoom()
	{
		if (_makeTransition)
		{
			_deltaTimeTransitionZoom += Time.deltaTime;
			if (_deltaTimeTransitionZoom > _maxTimeZoom)
			{
				_deltaTimeTransitionZoom = 0f;
				_localZoom = _zoomEnd;
				_makeTransition = false;
			}
			else
			{
				_localZoom = Mathf.Lerp(_zoomStart, _zoomEnd, _deltaTimeTransitionZoom / _maxTimeZoom);
			}
		}
	}

	public void SetFreezeCamera(bool freezeCamera)
	{
		_freezeCamera = freezeCamera;
	}

	private void FixedUpdate()
	{
		if (_freezeCamera || !GetDragon())
		{
			return;
		}
		CheckTransitionZoom();
		float num = ((!ScreenResolution.Instance.IsAspectRatioBaseMobile) ? 1f : 0.7f);
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		if (!_pivot)
		{
			zero += _localOffsetCamera.x * base.transform.right;
			zero += _localOffsetCamera.y * base.transform.up;
			zero += _localOffsetCamera.z * base.transform.forward;
			zero2 = base.transform.position - zero;
			Vector3 forward = base.transform.forward;
			zero3 = -base.transform.forward * _localZoom * num + GetDragon().transform.position + Vector3.up * (1f / num) - forward * _offsetDistanceBackward;
			float num2 = Vector3.Distance(GetDragon().transform.position, zero2 + forward * _offsetDistanceBackward - Vector3.up * (1f / num));
			if (num2 + 0.1f < (_localZoom * num * base.transform.forward).magnitude)
			{
				float num3 = Vector2.Angle(new Vector2(GetDragon().transform.forward.x, GetDragon().transform.forward.z), new Vector2(base.transform.forward.x, base.transform.forward.z));
				float globalSettingsByKey = GameData.Instance.GetGlobalSettingsByKey("max_angle_camera_backward_dragon", 180f);
				float globalSettingsByKey2 = GameData.Instance.GetGlobalSettingsByKey("min_angle_camera_backward_dragon", 135f);
				num3 = (num3 - globalSettingsByKey2) / (globalSettingsByKey - globalSettingsByKey2);
				num3 = Mathf.Clamp(num3, 0.05f, 1f);
				num3 *= num3;
				_currentElasticity = Mathf.Min(_currentElasticity + Time.deltaTime * GameData.Instance.GetGlobalSettingsByKey("velocity_increment_backward_camera", 0.5f) * num3, GameData.Instance.GetGlobalSettingsByKey("max_velocity_increment_backward_camera", 1.2f) * num3);
				_offsetDistanceBackward += Time.deltaTime * GameData.Instance.GetGlobalSettingsByKey("velocity_increment_backward_camera", 0.5f) * num3;
				_offsetDistanceBackward = Mathf.Min(_offsetDistanceBackward, GameData.Instance.GetGlobalSettingsByKey("max_offset_backward_camera", 2f));
			}
			else
			{
				_currentElasticity = Mathf.Max(_currentElasticity - Time.deltaTime * 1f, 0f);
				_offsetDistanceBackward -= Time.deltaTime * GameData.Instance.GetGlobalSettingsByKey("velocity_decrement_backward_camera");
				_offsetDistanceBackward = Mathf.Max(_offsetDistanceBackward, 0f);
			}
			if (GetDragon().DragonMovementController.IsClimbing())
			{
				float num4 = Vector3.Angle(base.transform.forward, GetDragon().transform.up);
				if (num4 > 80f && num4 < 100f)
				{
					zero3 += GetDragon().transform.up * 1f;
				}
			}
			if (_waterCamera && !IGameController.IGCInstance.Is2DLevel)
			{
				zero3 = _waterDeadPos + PrototypeHelper.HorizontalComponents(-base.transform.forward).normalized * 7f + Vector3.up * 3f;
			}
			else if (_waterCamera && IGameController.IGCInstance.Is2DLevel)
			{
				zero3 = zero2;
			}
			base.transform.position = Vector3.Lerp(zero2, zero3, Mathf.Min(_localElasticity + _currentElasticity, 1f)) + zero;
		}
		else
		{
			zero2 = base.transform.position;
			Vector3 vector = GetDragon().transform.position - (_pivot.transform.position + _pivotOffset);
			vector.y = 0f;
			vector.Normalize();
			float num5;
			for (num5 = _triggerCamera.localEulerAngles.x; num5 < 0f; num5 += 360f)
			{
			}
			zero3 = GetDragon().transform.position + vector * _localZoom * num + Vector3.up * _localZoom * num * Mathf.Tan(num5 * ((float)Math.PI / 180f));
			base.transform.position = Vector3.Lerp(zero2, zero3, _localElasticity) + zero;
		}
	}

	public void SetWaterCamera(ProxyPlayer player, bool enabled)
	{
		if ((bool)IGameController.IGCInstance && player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			_waterCamera = enabled;
			if (enabled)
			{
				_waterDeadPos = player.GetDragon().transform.position;
			}
		}
	}
}
