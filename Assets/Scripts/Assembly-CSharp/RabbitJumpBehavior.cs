using UnityEngine;

public class RabbitJumpBehavior : FrogBehavior
{
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_currentSpeed = RoamSpeed;
		GetNewDestination();
		UpdateDirection();
		_grounded = true;
		_timeBetweenJump = 0.75f;
	}

	private void FixedUpdate()
	{
		if (!_grounded && _ySpeed <= 0f && PhysicsHelper.IsCollisionGround(base.transform))
		{
			GroundedLogic();
			GetNewDestination();
		}
		bool flag = true;
		if ((bool)_goToFollow)
		{
			_timeCounter += Time.deltaTime;
			if (_grounded)
			{
				if (_timeCounter < _timeBetweenJump)
				{
					flag = false;
				}
				else
				{
					_grounded = false;
					_ySpeed = JumpSpeed;
					_animator.SetTrigger("Jump");
					UpdateDirection();
					CheckCurrentSpeed();
				}
			}
			if (flag)
			{
				_ySpeed += Gravity * Time.deltaTime;
				_movement = _direction * _currentSpeed;
				_movement.y = _ySpeed;
				float num = ((!(_baseEnemy != null)) ? 1f : _baseEnemy.GetSpeedModifierFactor());
				GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + _movement * Time.deltaTime * num);
			}
		}
		_animator.SetBool("Grounded", _grounded);
		_animator.SetFloat("VerticalSpeed", _ySpeed);
	}

	private void GetNewDestination()
	{
		if ((bool)_goToFollow)
		{
			Object.Destroy(_goToFollow);
		}
		_goToFollow = new GameObject();
		Vector3 vector = base.transform.position - _player.GetDragon().transform.position;
		vector.y = 0f;
		vector.Normalize();
		Vector3 vector2 = vector * RoamSpeed * GetJumpAverageTime();
		Vector3 pos = base.transform.position + Quaternion.AngleAxis(Random.Range(-30, 30), Vector3.up) * vector2;
		_goToFollow.transform.position = PhysicsHelper.GetGroundCollision(pos);
	}
}
