using System;
using UnityEngine;

public class MovementObstacle : Obstacle
{
	public Transform pathObject;

	public float TimeM = 1f;

	public float delay = 1f;

	private int _idPathObject;

	private bool _canMove;

	private float _fixedDeltaTime;

	private Vector3 _startPosition;

	private bool _waitToNextPoint;

	private float _deltaTime;

	private float _maxTimeWaiting;

	private Action _callback;

	private void Start()
	{
		_startPosition = base.transform.position;
		_canMove = true;
		if ((bool)pathObject)
		{
			if (delay > 0f)
			{
				_maxTimeWaiting = delay;
				_callback = StartConfiguration;
				_waitToNextPoint = true;
				_canMove = false;
			}
			else
			{
				StartConfiguration();
			}
		}
	}

	private void FixedUpdate()
	{
		if (_canMove && (bool)pathObject)
		{
			_fixedDeltaTime += Time.deltaTime;
			Vector3 position = Vector3.Lerp(_startPosition, pathObject.GetChild(_idPathObject % pathObject.childCount).position, _fixedDeltaTime / TimeM);
			base.transform.GetComponent<Rigidbody>().MovePosition(position);
			if (_fixedDeltaTime >= TimeM)
			{
				base.transform.GetComponent<Rigidbody>().MovePosition(pathObject.GetChild(_idPathObject % pathObject.childCount).position);
				NextPoint();
			}
		}
	}

	private void Update()
	{
		CheckNextPoint();
	}

	private void CheckNextPoint()
	{
		if (!_waitToNextPoint)
		{
			return;
		}
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _maxTimeWaiting)
		{
			_waitToNextPoint = false;
			_deltaTime = 0f;
			if (_callback != null)
			{
				_callback();
			}
		}
	}

	private void StartConfiguration()
	{
		_canMove = true;
		NextPoint(true);
	}

	private void NextPoint(bool firstPoint = false)
	{
		if (!firstPoint)
		{
			_idPathObject++;
		}
		int index = _idPathObject % pathObject.childCount;
		float time = pathObject.GetChild(index).GetComponent<PlatformPathNode>().Time;
		if (time != -1f)
		{
			TimeM = time;
		}
		float waitingTime = pathObject.GetChild(index).GetComponent<PlatformPathNode>().WaitingTime;
		if (waitingTime != -1f)
		{
			delay = waitingTime;
		}
		_canMove = false;
		_waitToNextPoint = true;
		_maxTimeWaiting = delay;
		_deltaTime = 0f;
		_callback = delegate
		{
			_canMove = true;
			_fixedDeltaTime = 0f;
			_startPosition = base.transform.position;
		};
	}

	protected void OnDrawGizmosPlatform()
	{
		if ((bool)pathObject && pathObject.childCount > 1)
		{
			bool flag = true;
			Transform transform = null;
			foreach (Transform item in pathObject)
			{
				if (flag)
				{
					transform = item;
					flag = false;
					continue;
				}
				Gizmos.color = Color.blue;
				if (transform != null && item != null)
				{
					Gizmos.color = Color.blue;
					Gizmos.DrawLine(transform.transform.position, item.position);
					transform = item;
				}
			}
		}
		if (pathObject != null && pathObject.childCount >= 3)
		{
			Gizmos.color = Color.red;
			Transform child = pathObject.GetChild(pathObject.childCount - 1);
			Gizmos.DrawLine(child.position, pathObject.GetChild(0).position);
		}
	}
}
