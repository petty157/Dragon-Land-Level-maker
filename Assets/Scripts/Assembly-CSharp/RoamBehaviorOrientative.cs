using UnityEngine;

public class RoamBehaviorOrientative : RoamBehavior
{
	private GameObject _previouosPathPoint;

	private GameObject _currentPathPoint;

	private float _distanceBetweenPathPoints;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_previouosPathPoint = CopyGameObjectTransform(base.gameObject);
		_currentPathPoint = CopyGameObjectTransform(base.gameObject);
		_distanceBetweenPathPoints = 0f;
	}

	public override Vector3 GetFrameOrientation()
	{
		if (_goToFollow != null && _goToFollow != _currentPathPoint)
		{
			Object.Destroy(_previouosPathPoint);
			_previouosPathPoint = CopyGameObjectTransform(_currentPathPoint);
			Object.Destroy(_currentPathPoint);
			_currentPathPoint = CopyGameObjectTransform(_goToFollow);
		}
		if (_distanceBetweenPathPoints > 0f)
		{
			float num = Vector3.Distance(base.transform.position, _currentPathPoint.transform.position);
			float t = num / _distanceBetweenPathPoints;
			return Vector3.Lerp(_currentPathPoint.transform.forward, _previouosPathPoint.transform.forward, t);
		}
		if (_previouosPathPoint != null)
		{
			return _previouosPathPoint.transform.forward;
		}
		return _movement;
	}

	private GameObject CopyGameObjectTransform(GameObject go)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = go.transform.position;
		gameObject.transform.rotation = go.transform.rotation;
		gameObject.transform.localScale = go.transform.localScale;
		return gameObject;
	}
}
