using System;
using UnityEngine;

public class RoamCircularBehavior : EnemyBehavior
{
	public RoamCircularDirection direction;

	public GameObject Center;

	public float radius = 3f;

	public float InitialAngle;

	public float AngularSpeed = 360f;

	private float _timeCount;

	private Vector3 _orientation;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_timeCount = 0f;
		if (Center == null)
		{
			Center = new GameObject();
			Center.transform.position = base.transform.position;
		}
	}

	public override Vector3 GetFrameOrientation()
	{
		return _orientation;
	}

	protected void UpdateMovement()
	{
		if ((bool)Center)
		{
			_timeCount += Time.fixedDeltaTime * _baseEnemy.GetSpeedModifierFactor();
			float f = (InitialAngle + _timeCount * AngularSpeed) * ((float)Math.PI / 180f);
			Vector3 zero = Vector3.zero;
			if (direction == RoamCircularDirection.HORIZONTAL)
			{
				zero = Center.transform.position + Center.transform.right * Mathf.Sin(f) * radius + Center.transform.forward * Mathf.Cos(f) * radius;
				_orientation = zero - base.transform.position;
			}
			else
			{
				zero = Center.transform.position + base.transform.up * Mathf.Sin(f) * radius + -base.transform.forward * Mathf.Cos(f) * radius;
				_orientation = base.transform.forward;
			}
			GetComponent<Rigidbody>().MovePosition(zero);
		}
	}

	private void FixedUpdate()
	{
		UpdateMovement();
	}

	protected void DrawGizmosSelect()
	{
		Gizmos.color = Color.yellow;
		for (int i = 0; i < 360; i += 10)
		{
			if ((bool)Center)
			{
				if (direction == RoamCircularDirection.HORIZONTAL)
				{
					float f = (float)i * ((float)Math.PI / 180f);
					Vector3 position = Center.transform.position;
					position += Center.transform.right * Mathf.Sin(f) * radius;
					position += Center.transform.forward * Mathf.Cos(f) * radius;
					Gizmos.DrawSphere(position, 0.2f);
				}
				else
				{
					float f2 = (float)i * ((float)Math.PI / 180f);
					Vector3 position2 = Center.transform.position;
					position2 += Center.transform.up * Mathf.Sin(f2) * radius;
					position2 += -Center.transform.forward * Mathf.Cos(f2) * radius;
					Gizmos.DrawSphere(position2, 0.2f);
				}
			}
			else if (direction == RoamCircularDirection.HORIZONTAL)
			{
				float f3 = (float)i * ((float)Math.PI / 180f);
				Vector3 position3 = base.transform.position;
				position3 += base.transform.right * Mathf.Sin(f3) * radius;
				position3 += base.transform.forward * Mathf.Cos(f3) * radius;
				Gizmos.DrawSphere(position3, 0.2f);
			}
			else
			{
				float f4 = (float)i * ((float)Math.PI / 180f);
				Vector3 position4 = base.transform.position;
				position4 += base.transform.up * Mathf.Sin(f4) * radius;
				position4 += -base.transform.forward * Mathf.Cos(f4) * radius;
				Gizmos.DrawSphere(position4, 0.2f);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		DrawGizmosSelect();
	}
}
