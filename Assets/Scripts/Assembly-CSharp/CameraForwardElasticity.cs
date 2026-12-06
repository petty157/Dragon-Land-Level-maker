using UnityEngine;

public class CameraForwardElasticity : CameraDragonLand
{
	private float _zoomStart = 10f;

	private float _zoomEnd = 6.68f;

	private float _localZoom = 10f;

	private float _elasticity = 0.1f;

	private float _elasticityInHeight = 0.05f;

	private float _deltaTimeTransition;

	private float _maxTimeTransition = 2f;

	private float _xAxisCameraCurrent;

	private float _heightOffset = -1f;

	private float _distanceInHeightCameraDragon;

	private float _previousDistanceToRestoreCamera;

	private float _xAxisCamera = 33f;

	private bool _lockZ;

	private bool _lockX;

	private bool _lockY;

	private bool _makeTransition;

	private bool _makeTransitionZoom;

	private bool _restorePosition;

	private Transform _previousTrigger;

	private float _currentElasticity;

	private float _distanceToLockAxisYCameraDragon;

	private float _heightOffsetDragonGround;

	private bool _lockYHeight;

	private void Start()
	{
	}

	public void ConfigureParameters(float newZoom, float newElasticity, float xAxisCamera, float timeTransition, Transform triggerCamera, bool lockZ, float heightOffset, float elasticityInHeight, bool lockX, bool lockY)
	{
		_makeTransitionZoom = _previousTrigger != triggerCamera;
		_lockYHeight = false;
		_lockZ = lockZ;
		_lockX = lockX;
		_lockY = lockY;
		_maxTimeTransition = timeTransition;
		_previousTrigger = triggerCamera;
		_makeTransition = true;
		_elasticityInHeight = elasticityInHeight;
		_deltaTimeTransition = 0f;
		_elasticity = newElasticity;
		_xAxisCameraCurrent = Camera.main.transform.rotation.eulerAngles.x;
		_xAxisCamera = xAxisCamera;
		_zoomStart = _localZoom;
		_zoomEnd = newZoom;
		_heightOffset = heightOffset;
		if (!_lockY)
		{
			return;
		}
		if (triggerCamera.childCount > 0)
		{
			if (_distanceToLockAxisYCameraDragon == 0f)
			{
				_distanceToLockAxisYCameraDragon = Mathf.Abs(GetDragon().transform.position.y - Camera.main.transform.position.y);
			}
			_heightOffsetDragonGround = triggerCamera.GetChild(0).position.y + _distanceToLockAxisYCameraDragon + _heightOffset;
		}
		else
		{
			_heightOffsetDragonGround = GetDragon().transform.position.y + _distanceToLockAxisYCameraDragon + _heightOffset;
		}
	}

	private void CheckTransitionZoom()
	{
		if (!_makeTransition)
		{
			return;
		}
		_deltaTimeTransition += Time.deltaTime;
		if (_deltaTimeTransition > _maxTimeTransition)
		{
			_deltaTimeTransition = 0f;
			if (_makeTransitionZoom)
			{
				_localZoom = _zoomEnd;
			}
			_previousDistanceToRestoreCamera = 0f;
			_makeTransition = false;
			_makeTransitionZoom = false;
			_restorePosition = false;
			Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
			eulerAngles.x = _xAxisCamera;
			return;
		}
		float num = _deltaTimeTransition / _maxTimeTransition;
		float t = num * num * (3f - 2f * num);
		if (_makeTransitionZoom)
		{
			_localZoom = Mathf.Lerp(_zoomStart, _zoomEnd, t);
		}
		if (_restorePosition)
		{
			Camera.main.transform.position += -Camera.main.transform.forward * (_previousDistanceToRestoreCamera / _maxTimeTransition) * Time.deltaTime;
			Vector3 position = GetDragon().transform.position;
			Vector3 position2 = Camera.main.transform.position;
			position2.y = position.y;
			Vector3 vector = position - position2;
			Vector3 vector2 = Vector3.Project(vector, Camera.main.transform.right);
			position2 = Camera.main.transform.position;
			Vector3 vector3 = Camera.main.transform.position + vector2;
			vector3.y = _distanceInHeightCameraDragon + position.y + _heightOffset;
			float y = Mathf.Lerp(position2.y, vector3.y, _elasticity);
			position2.y = y;
			Camera.main.transform.position = position2;
		}
		Vector3 eulerAngles2 = Camera.main.transform.rotation.eulerAngles;
		eulerAngles2.x = Mathf.Lerp(_xAxisCameraCurrent, _xAxisCamera, t);
		Camera.main.transform.rotation = Quaternion.Euler(eulerAngles2);
	}

	public float AddOffsetHeight(float height)
	{
		_heightOffset += height;
		return _heightOffset;
	}

	private void CheckLockY(ref Vector3 toPosition)
	{
		if ((_lockY && Mathf.Abs(base.transform.position.y - _heightOffsetDragonGround) < 0.1f) || _lockYHeight)
		{
			if (!_lockYHeight)
			{
				_lockYHeight = true;
			}
			toPosition.y = base.transform.position.y;
		}
	}

	private void UpdateCameraForward()
	{
		float num = ((!ScreenResolution.Instance.IsAspectRatioBaseMobile) ? 1f : 0.7f);
		Vector3 position = Camera.main.transform.position;
		Vector3 toPosition = -Camera.main.transform.forward * _localZoom * num + IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + Vector3.up * (1f / num) + _heightOffset * Vector3.up;
		CheckLockY(ref toPosition);
		Camera.main.transform.position = Vector3.Lerp(position, toPosition, _currentElasticity);
	}

	private void UpdateCameraFixed()
	{
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		Vector3 position2 = Camera.main.transform.position;
		position2.y = position.y;
		Vector3 vector = position - position2;
		Vector3 zero = Vector3.zero;
		if (_lockX)
		{
			zero = Vector3.Project(vector, _previousTrigger.transform.forward);
			zero += -base.transform.forward * _localZoom;
		}
		else
		{
			zero = Vector3.Project(vector, base.transform.right);
		}
		position2 = Camera.main.transform.position;
		Vector3 toPosition = Camera.main.transform.position + zero;
		toPosition.y = _distanceInHeightCameraDragon + position.y;
		if (_lockZ || _lockX)
		{
			toPosition.y += _heightOffset;
		}
		CheckLockY(ref toPosition);
		Vector3 position3 = Vector3.Lerp(position2, toPosition, _elasticity);
		position3.y = Mathf.Lerp(position2.y, toPosition.y, _elasticityInHeight);
		base.transform.position = position3;
	}

	public void RotationXAxis(float timeTransition, float xAxis)
	{
		_makeTransition = true;
		_maxTimeTransition = timeTransition;
		_deltaTimeTransition = 0f;
		_xAxisCamera = xAxis;
		_xAxisCameraCurrent = Camera.main.transform.rotation.eulerAngles.x;
	}

	public void SetDistanceInHeightCameraDragon()
	{
		Vector3 vector = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position - Camera.main.transform.position;
		_distanceInHeightCameraDragon = Vector3.Project(vector, Vector3.down).magnitude;
	}

	public void ResetCurrentElasticity()
	{
		_currentElasticity = 0f;
	}

	public void RestoreCamera(float timeTransition, float xAxis, float zoom, Transform trigger)
	{
		if (!(trigger == _previousTrigger))
		{
			_restorePosition = true;
			_makeTransition = true;
			_maxTimeTransition = timeTransition;
			_deltaTimeTransition = 0f;
			_xAxisCamera = xAxis;
			_xAxisCameraCurrent = Camera.main.transform.rotation.eulerAngles.x;
			_previousDistanceToRestoreCamera = zoom;
		}
	}

	public Vector3 GetPointForwardToPlayer()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
	}

	private void FixedUpdate()
	{
		if (IGameController.IGCInstance.PlayerControllerProxyRef == null)
		{
			return;
		}
		CheckTransitionZoom();
		if (CameraController.Instance.DragonIsInside() && !_lockZ && !_lockX)
		{
			if (_currentElasticity < _elasticity)
			{
				_currentElasticity += Time.deltaTime * _elasticity * 4f;
			}
			else
			{
				_currentElasticity = _elasticity;
			}
			UpdateCameraForward();
		}
		else if (_currentElasticity > 0.25f)
		{
			_currentElasticity -= Time.deltaTime * _elasticity * 4f;
			UpdateCameraForward();
		}
		else
		{
			_currentElasticity = 0f;
			UpdateCameraFixed();
		}
	}
}
