using System;
using UnityEngine;

public class RotateWithElasticity : MonoBehaviour
{
	private enum Phase
	{
		ACCELERATE = 0,
		MAX_VELOCITY = 1,
		DECELERATE = 2,
		CHANGE_DIRECTION = 3
	}

	private static readonly float kvelocity = 30f;

	private static readonly float kTimeToChange = 8f;

	public GameObject firstObject;

	public GameObject secondObject;

	private Vector3 direction;

	private Phase _phase;

	private float _timeToChange = 3f;

	private float _accel;

	private float _time;

	private void Start()
	{
		UpdateChangeDirection();
	}

	private void Update()
	{
		UpdateState();
		firstObject.transform.Rotate(direction * kvelocity * _accel * Time.deltaTime);
		Vector3 vector = direction;
		float x = vector.x;
		vector.x = vector.y;
		vector.y = x;
		secondObject.transform.Rotate(vector * kvelocity * _accel * Time.deltaTime);
	}

	private void UpdateState()
	{
		switch (_phase)
		{
		case Phase.ACCELERATE:
			UpdateAccelerate();
			break;
		case Phase.MAX_VELOCITY:
			UpdateMaxVelocity();
			break;
		case Phase.DECELERATE:
			UpdateDecelerate();
			break;
		case Phase.CHANGE_DIRECTION:
			UpdateChangeDirection();
			break;
		}
	}

	private void UpdateAccelerate()
	{
		_time += Time.deltaTime;
		_accel += Time.deltaTime * _timeToChange;
		_accel = Mathf.Min(_accel, _timeToChange);
		if (_time >= _timeToChange / 3f)
		{
			_time = 0f;
			_phase = Phase.MAX_VELOCITY;
		}
	}

	private void UpdateMaxVelocity()
	{
		_time += Time.deltaTime;
		if (_time >= _timeToChange / 3f)
		{
			_time = 0f;
			_phase = Phase.DECELERATE;
		}
	}

	private void UpdateDecelerate()
	{
		_time += Time.deltaTime;
		_accel -= Time.deltaTime * _timeToChange;
		_accel = Mathf.Max(_accel, 0f);
		if (_time >= _timeToChange / 3f)
		{
			_time = 0f;
			_phase = Phase.CHANGE_DIRECTION;
		}
	}

	private void UpdateChangeDirection()
	{
		_time = 0f;
		_timeToChange = UnityEngine.Random.Range(kTimeToChange * 0.8f, kTimeToChange * 1.2f);
		_phase = Phase.ACCELERATE;
		UnityEngine.Random.seed = TimeEx.GetTimeStamp();
		direction = new Vector3((float)UnityEngine.Random.Range(-1, 1) * Mathf.Sin((float)UnityEngine.Random.Range(121, 240) * (float)Math.PI / 180f), (float)UnityEngine.Random.Range(-1, 1) * Mathf.Sin((float)UnityEngine.Random.Range(0, 120) * (float)Math.PI / 180f), (float)UnityEngine.Random.Range(-1, 1) * Mathf.Sin((float)UnityEngine.Random.Range(241, 360) * (float)Math.PI / 180f));
		Debug.Log("La direction es " + direction);
		direction = direction.normalized;
	}
}
