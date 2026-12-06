using UnityEngine;

public class CameraRailBasic : CameraDragonLand
{
	private float _zoomProgresive;

	private float _localZoom;

	private float _endZoom;

	private float _elasticity = 0.1f;

	private float _elasticityHeight = 0.05f;

	private float _deltaTimeTransition;

	private float _maxTimeTransition = 2f;

	private float _xAxisCameraCurrent;

	private float _heightOffsetDragonInGround;

	private float _distanceInHeightCameraDragon;

	private float _xAxisCamera = 33f;

	private Vector3 _forwardToRotate = Vector3.zero;

	private bool _makeTransition;

	private bool _makeTransitionZoom;

	private Transform _previousTrigger;

	private bool _first = true;

	private bool _lockY;

	private bool _lockYHeight;

	private void Start()
	{
		_distanceInHeightCameraDragon = Mathf.Abs(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y - Camera.main.transform.position.y);
	}

	public void ConfigureParameters(float newZoom, float newElasticity, float xAxisCamera, float timeTransition, Transform triggerCamera, bool lockY, float elasticityHeight)
	{
		if (_previousTrigger == triggerCamera)
		{
			return;
		}
		_lockY = lockY;
		_lockYHeight = false;
		_elasticityHeight = elasticityHeight;
		if (triggerCamera.childCount > 0)
		{
			if (_distanceInHeightCameraDragon == 0f)
			{
				_distanceInHeightCameraDragon = Mathf.Abs(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y - Camera.main.transform.position.y);
			}
			_heightOffsetDragonInGround = triggerCamera.GetChild(0).position.y + _distanceInHeightCameraDragon;
		}
		else
		{
			_heightOffsetDragonInGround = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y + _distanceInHeightCameraDragon;
		}
		_makeTransitionZoom = _previousTrigger != triggerCamera;
		_makeTransition = _previousTrigger != triggerCamera;
		_maxTimeTransition = timeTransition;
		_previousTrigger = triggerCamera;
		_forwardToRotate = base.transform.forward;
		float num = xAxisCamera - base.transform.rotation.eulerAngles.x;
		_forwardToRotate = Quaternion.Euler(base.transform.right * num) * _forwardToRotate;
		_deltaTimeTransition = 0f;
		_elasticity = newElasticity;
		_xAxisCameraCurrent = Camera.main.transform.rotation.eulerAngles.x;
		_xAxisCamera = xAxisCamera;
		if (_first)
		{
			_first = false;
			_localZoom = 0f;
		}
		else
		{
			_localZoom = newZoom - _zoomProgresive;
			_endZoom = newZoom;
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
				_zoomProgresive = _endZoom;
			}
			_makeTransition = false;
			_makeTransitionZoom = false;
			Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
			eulerAngles.x = _xAxisCamera;
		}
		else
		{
			float num = _deltaTimeTransition / _maxTimeTransition;
			float t = num * num * (3f - 2f * num);
			_zoomProgresive += _localZoom / _maxTimeTransition * Time.deltaTime;
			float y = base.transform.position.y;
			base.transform.position += _forwardToRotate * (_localZoom / _maxTimeTransition) * Time.deltaTime;
			_distanceInHeightCameraDragon += base.transform.position.y - y;
			Vector3 eulerAngles2 = Camera.main.transform.rotation.eulerAngles;
			eulerAngles2.x = Mathf.Lerp(_xAxisCameraCurrent, _xAxisCamera, t);
			base.transform.rotation = Quaternion.Euler(eulerAngles2);
		}
	}

	private void UpdateCameraFixed()
	{
		float y = base.transform.position.y;
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		Vector3 position2 = Camera.main.transform.position;
		position2.y = position.y;
		Vector3 vector = position - position2;
		Vector3 vector2 = Vector3.Project(vector, Camera.main.transform.right);
		position2 = Camera.main.transform.position;
		Vector3 b = base.transform.position + vector2;
		b.y = _distanceInHeightCameraDragon + position.y;
		Vector3 position3 = Vector3.Lerp(position2, b, _elasticity);
		position3.y = Mathf.Lerp(position2.y, b.y, _elasticityHeight);
		base.transform.position = position3;
		b = base.transform.position;
		if ((_lockY && Mathf.Abs(base.transform.position.y - _heightOffsetDragonInGround) < 0.1f) || _lockYHeight)
		{
			if (!_lockYHeight)
			{
				_lockYHeight = true;
			}
			b.y = y;
			base.transform.position = b;
		}
	}

	private void FixedUpdate()
	{
		if (IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			CheckTransitionZoom();
			UpdateCameraFixed();
		}
	}
}
