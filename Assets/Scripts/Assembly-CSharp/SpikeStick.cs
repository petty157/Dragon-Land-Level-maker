using UnityEngine;

public class SpikeStick : MonoBehaviour
{
	public float TimeRotation = 3f;

	public float TimeBetweenPoints = 4f;

	public bool UseReverse;

	public Transform Route;

	public Transform StartPoint;

	public float DelayStart;

	public bool FreezeRotation;

	private bool _existDelay;

	private SpikeStickRotation sSR;

	private int _id = 1;

	private int childCount;

	private float _deltaTime;

	private float _velocity;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _endPosition = Vector3.zero;

	private Quaternion _startRotation = Quaternion.identity;

	private Quaternion _endRotation = Quaternion.identity;

	private void Start()
	{
		sSR = GetComponentInChildren<SpikeStickRotation>();
		sSR.TimeRotation = TimeRotation;
		_existDelay = DelayStart > 0f;
		if (UseReverse)
		{
			sSR._signRotation *= -1f;
		}
		if (Route == null || Route.childCount < 2)
		{
			Object.Destroy(this);
			return;
		}
		childCount = Route.childCount;
		if ((bool)StartPoint)
		{
			_startPosition = StartPoint.position;
			_id = GetIdInRoute(StartPoint);
			_startRotation = StartPoint.rotation;
			_endPosition = Route.GetChild(_id).position;
		}
		else
		{
			_startPosition = Route.GetChild(_id - 1).position;
			_endPosition = Route.GetChild(_id).position;
			_startRotation = Route.GetChild(0).rotation;
		}
		float num = Vector3.Distance(_startPosition, _endPosition);
		_velocity = num / TimeBetweenPoints;
		Vector3 normalized = (_endPosition - _startPosition).normalized;
		Quaternion endRotation = Quaternion.LookRotation(normalized);
		_endRotation = endRotation;
		if (Route.childCount > 2)
		{
			normalized = (_startPosition - Route.GetChild(Route.childCount - 1).transform.position).normalized;
			Vector3 eulerAngles = Quaternion.LookRotation(normalized).eulerAngles;
			eulerAngles.z = (eulerAngles.x = 0f);
			_startRotation = Quaternion.Euler(eulerAngles);
		}
		base.transform.position = _startPosition;
		if (!FreezeRotation)
		{
			base.transform.rotation = _startRotation;
		}
	}

	private int GetIdInRoute(Transform children)
	{
		for (int i = 0; i < Route.childCount; i++)
		{
			if (Route.GetChild(i) == children)
			{
				return i + 1;
			}
		}
		return 0;
	}

	private void FixedUpdate()
	{
		_deltaTime += Time.deltaTime;
		if (_existDelay)
		{
			if (_deltaTime < DelayStart)
			{
				return;
			}
			_deltaTime = Time.deltaTime;
			_existDelay = false;
		}
		if (_deltaTime > TimeBetweenPoints)
		{
			_deltaTime = Time.deltaTime;
			base.transform.GetComponent<Rigidbody>().MovePosition(_endPosition);
			if (Route != null && Route.childCount > 2 && !FreezeRotation)
			{
				base.transform.GetComponent<Rigidbody>().MoveRotation(_endRotation);
			}
			_id++;
			_startPosition = base.transform.position;
			_endPosition = Route.GetChild(_id % childCount).position;
			_startRotation = base.transform.rotation;
			Vector3 normalized = (_endPosition - _startPosition).normalized;
			Quaternion endRotation = Quaternion.LookRotation(normalized);
			if (_endPosition.x != _startPosition.x && _endPosition.z != _startPosition.z)
			{
				_endRotation = endRotation;
			}
			Vector3 eulerAngles = _endRotation.eulerAngles;
			eulerAngles.x = (eulerAngles.z = 0f);
			_endRotation = Quaternion.Euler(eulerAngles);
			float num = Vector3.Distance(_startPosition, _endPosition);
			TimeBetweenPoints = num / _velocity;
			TimeBetweenPoints += 0.01f;
			TimeBetweenPoints = Mathf.Round(TimeBetweenPoints * 10f) / 10f;
		}
		else
		{
			base.transform.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(_startPosition, _endPosition, _deltaTime / TimeBetweenPoints));
			if (Route != null && Route.childCount > 2 && !FreezeRotation)
			{
				base.transform.GetComponent<Rigidbody>().MoveRotation(Quaternion.Slerp(_startRotation, _endRotation, _deltaTime / TimeBetweenPoints));
			}
		}
	}
}
