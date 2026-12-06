using UnityEngine;

public class FrogBehavior : EnemyBehavior
{
	public float TimeBetweenJumpsMin = 0.5f;

	public float TimeBetweenJumpsMax = 1f;

	public float JumpSpeed = 9f;

	public float Gravity = -15f;

	public float RoamSpeed = 5f;

	protected float _ySpeed;

	protected bool _grounded = true;

	protected float _timeCounter;

	protected float _timeBetweenJump;

	protected Vector3 _direction;

	protected float _currentSpeed;

	protected Animator _animator;

	protected GameObject _goToFollow;

	protected virtual void Start()
	{
		_animator = GetComponentInChildren<Animator>();
	}

	public bool IsQuiet()
	{
		return _grounded;
	}

	public override float GetVerticalSpeed()
	{
		return _ySpeed;
	}

	public override Vector3 GetFrameOrientation()
	{
		return _direction;
	}

	public override void TakesDamage(int damage)
	{
		_currentSpeed = 0f;
		_ySpeed = 0f;
	}

	protected void UpdateDirection()
	{
		_direction = _goToFollow.transform.position - base.transform.position;
		_direction.y = 0f;
		_direction.Normalize();
	}

	protected void CheckCurrentSpeed()
	{
		float num = PrototypeHelper.HorizontalDistance(base.transform.position, _goToFollow.transform.position);
		float num2 = _goToFollow.transform.position.y - base.transform.position.y;
		float jumpTime = GetJumpTime(Gravity / 2f, JumpSpeed, 0f - num2);
		if (RoamSpeed * jumpTime > num)
		{
			_currentSpeed = num / jumpTime;
		}
		else
		{
			_currentSpeed = RoamSpeed;
		}
	}

	protected float GetJumpAverageTime()
	{
		return -2f * JumpSpeed / Gravity;
	}

	protected float GetJumpTime(float a, float b, float c)
	{
		float num = Mathf.Sqrt(b * b - 4f * a * c);
		float a2 = (0f - b + num) / (2f * a);
		float b2 = (0f - b - num) / (2f * a);
		return Mathf.Max(a2, b2);
	}

	protected virtual void GroundedLogic()
	{
		_grounded = true;
		GetComponent<Rigidbody>().velocity = Vector3.zero;
		_ySpeed = 0f;
		_timeCounter = 0f;
		_timeBetweenJump = Random.Range(TimeBetweenJumpsMin, TimeBetweenJumpsMax);
	}

	public override bool CanChangeState()
	{
		return _grounded;
	}

	protected void OnCollisionStay(Collision collision)
	{
		ContactPoint[] contacts = collision.contacts;
		for (int i = 0; i < contacts.Length; i++)
		{
			ContactPoint contactPoint = contacts[i];
			if (collision.collider.isTrigger)
			{
				continue;
			}
			if (contactPoint.normal == Vector3.up && !_grounded && _ySpeed < 0f)
			{
				GroundedLogic();
			}
			float num = Vector3.Angle(_direction, -contactPoint.normal);
			if (num < 90f)
			{
				Vector3 vector = Vector3.Reflect(_direction, contactPoint.normal);
				if (Vector3.Angle(contactPoint.normal, vector) < 90f)
				{
					_direction = vector;
					_direction.y = 0f;
					_direction.Normalize();
				}
			}
		}
	}
}
