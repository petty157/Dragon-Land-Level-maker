using System;
using System.Collections;
using UnityEngine;

public class ChestItemThrowPhysics : MonoBehaviour
{
	private const int MaxBounce = 2;

	public float RewardRadius = 4f;

	public float TimeBeforeSpawning;

	public float YDelta;

	private Vector3 InitialPosition;

	private Vector3 FinalPosition;

	private float ThrowTime = 2f;

	private float _timeCount;

	private float Gravity = -10f;

	private float _ySpeed = 5f;

	private int _bounceCount;

	private bool _active;

	private void Start()
	{
		InitialPosition = base.transform.position;
		float f = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
		Vector3 vector = new Vector3(Mathf.Cos(f) * RewardRadius, YDelta, Mathf.Sin(f) * RewardRadius);
		FinalPosition = InitialPosition + vector;
		StartCoroutine(SpawnInTime(TimeBeforeSpawning));
	}

	private void FixedUpdate()
	{
		if (_active)
		{
			Vector3 position = base.transform.position;
			if (_timeCount < ThrowTime)
			{
				position = Vector3.Lerp(InitialPosition, FinalPosition, _timeCount / ThrowTime);
				position.y = base.transform.position.y;
			}
			if (_bounceCount <= 2)
			{
				float num = base.transform.position.y + _ySpeed * Time.fixedDeltaTime;
				if (num < FinalPosition.y)
				{
					num = FinalPosition.y + (FinalPosition.y - num);
					_ySpeed *= 0.5f;
					_ySpeed = 0f - _ySpeed;
					_bounceCount++;
				}
				position.y = num;
			}
			base.transform.position = position;
			_ySpeed += Gravity * Time.fixedDeltaTime;
			_timeCount += Time.fixedDeltaTime;
		}
		if (_timeCount > ThrowTime && _bounceCount > 2)
		{
			_active = false;
		}
	}

	private IEnumerator SpawnInTime(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		_active = true;
	}
}
