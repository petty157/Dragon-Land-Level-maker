using UnityEngine;

public class CameraRail : CameraDragonLand
{
	private Transform _route;

	private Vector3 _firstPoint = Vector3.zero;

	private Transform _previousPointInRail;

	private Transform _currentPointInRail;

	private Transform _nextPointInRail;

	private Transform _dummyEndPosition;

	private Vector3 _endPoint = Vector3.zero;

	private Vector3 _startPositionCamera = Vector3.zero;

	private Quaternion _startRotationCamera = Quaternion.identity;

	private float _elasticityCamera = 0.01f;

	private bool _kinematicActive;

	private float _distanceForward;

	private Vector3 _positionCamera = Vector3.zero;

	private Vector3 _previousPosition = Vector3.zero;

	private float _acumHeight;

	private int _index;

	private bool _applyHeight = true;

	private float _deltaTime;

	private float _maxTime;

	private void Start()
	{
	}

	private Transform GetMinDistance(Transform route)
	{
		float num = 1000f;
		Transform result = null;
		for (int i = 0; i < route.childCount; i++)
		{
			float num2 = Vector3.Magnitude(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position - route.GetChild(i).position);
			if (num2 < num)
			{
				result = route.GetChild(i);
				num = num2;
				_index = i;
			}
		}
		return result;
	}

	public void ConfigureParameters(Transform route, float time, float ElasticityCamera, bool ApplyHeight, Transform dummy, float offsetForward)
	{
		_maxTime = time;
		_deltaTime = 0f;
		_acumHeight = 0f;
		_route = route;
		_startPositionCamera = Camera.main.transform.position;
		_startRotationCamera = Camera.main.transform.rotation;
		_currentPointInRail = GetMinDistance(route);
		if (_index > 0)
		{
			_previousPointInRail = _route.GetChild(_index - 1);
		}
		else
		{
			_previousPointInRail = _currentPointInRail;
		}
		if (_index < _route.childCount - 1)
		{
			_nextPointInRail = _route.GetChild(_index + 1);
		}
		else
		{
			_nextPointInRail = _currentPointInRail;
		}
		_applyHeight = ApplyHeight;
		Vector3 vector = -_currentPointInRail.right;
		Vector3 vector2 = Vector3.Cross(Vector3.up, vector);
		_dummyEndPosition = dummy;
		vector = Quaternion.Euler(dummy.rotation.eulerAngles.x * vector2) * vector;
		Vector3 projectedNext = Vector3.zero;
		Vector3 projectedPrevious = Vector3.zero;
		GetProjectedPosition(ref projectedPrevious, ref projectedNext);
		Vector3 nextPosition = _currentPointInRail.position + projectedNext;
		Vector3 previousPosition = _currentPointInRail.position + projectedPrevious;
		UpdateDistancesBetweenPoints(previousPosition, nextPosition);
		GetProjectedPosition(ref projectedPrevious, ref projectedNext);
		nextPosition = _currentPointInRail.position + projectedNext;
		previousPosition = _currentPointInRail.position + projectedPrevious;
		if (TowardToNextPoint())
		{
			_endPoint = nextPosition;
		}
		else
		{
			_endPoint = previousPosition;
		}
		dummy.position = _endPoint - vector * offsetForward;
		float x = dummy.rotation.eulerAngles.x;
		dummy.LookAt(_endPoint);
		Vector3 eulerAngles = dummy.eulerAngles;
		eulerAngles.x = x;
		dummy.rotation = Quaternion.Euler(eulerAngles);
		_firstPoint = _endPoint;
		_firstPoint.y = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y;
		_elasticityCamera = ElasticityCamera;
		_kinematicActive = true;
		_distanceForward = offsetForward;
	}

	private void DisableKinematic()
	{
		_kinematicActive = false;
		_endPoint = Camera.main.transform.position;
	}

	private void FixedUpdate()
	{
		bool flag = CheckPositionsPlayer();
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (flag && _applyHeight)
		{
			if (Mathf.Abs(_previousPosition.y - dragon.transform.position.y) > 0.25f)
			{
				_acumHeight += dragon.transform.position.y - _previousPosition.y;
			}
			_previousPosition = dragon.transform.position;
		}
		else if (!_applyHeight)
		{
			_acumHeight += dragon.transform.position.y - _previousPosition.y;
			_previousPosition = dragon.transform.position;
		}
		if (_kinematicActive)
		{
			CheckTransitionCamera();
		}
		else
		{
			CheckCameraRail(flag);
		}
	}

	private bool CheckPositionsPlayer()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		bool flag = PhysicsHelper.IsCollisionGround(dragon.transform);
		if (flag && _kinematicActive)
		{
			_previousPosition = dragon.transform.position;
		}
		return flag;
	}

	private void CheckTransitionCamera()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _maxTime)
		{
			Camera.main.transform.rotation = _dummyEndPosition.rotation;
			DisableKinematic();
			return;
		}
		Vector3 projectedPrevious = Vector3.zero;
		Vector3 projectedNext = Vector3.zero;
		Vector3 zero = Vector3.zero;
		GetProjectedPosition(ref projectedPrevious, ref projectedNext);
		zero = ((!TowardToNextPoint()) ? projectedPrevious : projectedNext);
		float num = _deltaTime / _maxTime;
		float t = num * num * (3f - 2f * num);
		Camera.main.transform.position = Vector3.Lerp(_startPositionCamera, _dummyEndPosition.position + zero, t);
		Camera.main.transform.rotation = Quaternion.Slerp(_startRotationCamera, _dummyEndPosition.rotation, t);
		Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
		Vector3 position = Camera.main.transform.position;
		if (eulerAngles.x > 0f)
		{
			position.y = Mathf.Max(position.y, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y + 2f);
			Camera.main.transform.position = position;
		}
	}

	private void GetProjectedPosition(ref Vector3 projectedPrevious, ref Vector3 projectedNext)
	{
		Vector3 position = _currentPointInRail.position;
		Vector3 vector = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position - position;
		projectedNext = Vector3.Project(vector, (_nextPointInRail.position - _currentPointInRail.position).normalized);
		projectedPrevious = Vector3.Project(vector, (_currentPointInRail.position - _previousPointInRail.position).normalized);
	}

	private void UpdateDistancesBetweenPoints(Vector3 previousPosition, Vector3 nextPosition)
	{
		float num = Vector3.Magnitude(_nextPointInRail.position - nextPosition);
		float num2 = Vector3.Magnitude(_currentPointInRail.position - nextPosition);
		float num3 = Vector3.Magnitude(_previousPointInRail.position - previousPosition);
		float num4 = Vector3.Magnitude(_currentPointInRail.position - previousPosition);
		if (num < num2)
		{
			_previousPointInRail = _currentPointInRail;
			_currentPointInRail = _nextPointInRail;
			if (_index < _route.childCount - 2)
			{
				_index++;
				_nextPointInRail = _route.GetChild(_index + 1);
			}
		}
		if (num3 < num4)
		{
			_nextPointInRail = _currentPointInRail;
			_currentPointInRail = _previousPointInRail;
			if (_index >= 1)
			{
				_index--;
				_previousPointInRail = _route.GetChild(Mathf.Max(_index - 1, 0));
			}
		}
	}

	private bool TowardToNextPoint()
	{
		return _currentPointInRail.InverseTransformPoint(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position).z >= 0f;
	}

	private void CheckCameraRail(bool collisionWithGround)
	{
		_positionCamera = Camera.main.transform.position;
		Vector3 projectedNext = Vector3.zero;
		Vector3 projectedPrevious = Vector3.zero;
		GetProjectedPosition(ref projectedPrevious, ref projectedNext);
		Vector3 nextPosition = _currentPointInRail.position + projectedNext;
		Vector3 previousPosition = _currentPointInRail.position + projectedPrevious;
		UpdateDistancesBetweenPoints(previousPosition, nextPosition);
		GetProjectedPosition(ref projectedPrevious, ref projectedNext);
		nextPosition = _currentPointInRail.position + projectedNext;
		previousPosition = _currentPointInRail.position + projectedPrevious;
		if (TowardToNextPoint())
		{
			_endPoint = nextPosition;
		}
		else
		{
			_endPoint = previousPosition;
		}
		Quaternion rotation = Camera.main.transform.rotation;
		float x = rotation.eulerAngles.x;
		Vector3 eulerAngles = Quaternion.LookRotation(-_currentPointInRail.right).eulerAngles;
		eulerAngles.x = x;
		Quaternion b = Quaternion.Euler(eulerAngles);
		eulerAngles = Quaternion.Slerp(rotation, b, _elasticityCamera * 0.1f * PrototypeHelper.GetDeltaTimeToLerp()).eulerAngles;
		eulerAngles.x = x;
		rotation = Quaternion.Euler(eulerAngles);
		Camera.main.transform.rotation = rotation;
		float y = Camera.main.transform.position.y;
		float num = 0f - (_endPoint.y - _firstPoint.y);
		if (_applyHeight)
		{
			Camera.main.transform.position = Vector3.Lerp(_positionCamera, _endPoint - Camera.main.transform.forward * _distanceForward + Vector3.up * (_acumHeight + num), _elasticityCamera * PrototypeHelper.GetDeltaTimeToLerp());
			if (!collisionWithGround)
			{
				Vector3 position = Camera.main.transform.position;
				position.y = y;
				Camera.main.transform.position = position;
			}
			return;
		}
		_endPoint.y = _firstPoint.y;
		Camera.main.transform.position = Vector3.Lerp(_positionCamera, _endPoint - Camera.main.transform.forward * _distanceForward + Vector3.up * _acumHeight, _elasticityCamera * PrototypeHelper.GetDeltaTimeToLerp());
		eulerAngles = Camera.main.transform.rotation.eulerAngles;
		Vector3 position2 = Camera.main.transform.position;
		if (eulerAngles.x > 0f)
		{
			position2.y = Mathf.Max(position2.y, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y + 2f);
			Camera.main.transform.position = position2;
		}
	}

	private void OnDrawGizmos()
	{
		if (_nextPointInRail != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(_nextPointInRail.position, 0.5f);
			Gizmos.color = Color.blue;
			Gizmos.DrawSphere(_currentPointInRail.position, 0.5f);
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(_previousPointInRail.position, 0.5f);
			Gizmos.DrawLine(_currentPointInRail.position, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
			Gizmos.DrawLine(_currentPointInRail.position, _endPoint);
			Gizmos.DrawLine(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, _endPoint);
		}
	}
}
