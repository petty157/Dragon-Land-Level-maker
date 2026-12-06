using UnityEngine;

public class RoamJumpBehavior : FrogBehavior
{
	public bool RandomRoam = true;

	[Tooltip("This is the pivot of roam. Can be null")]
	public Transform RoamPivot;

	public float RoamRadius = 5f;

	[Tooltip("This is the parent of the Path: PathPoints can NOT be NULL and MUST have at LEAST 2 Childs")]
	public Transform PathPoints;

	[Tooltip("This is the starting path point. Must be one of the childs of PathPoints attribute.")]
	public Transform StartPoint;

	private int _currentRoamNode;

	private int _randNodeIterations;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_currentSpeed = RoamSpeed;
		if (RandomRoam)
		{
			GetRandomNode();
		}
		else
		{
			if (StartPoint != null)
			{
				_currentRoamNode = PrototypeHelper.GetIndexOfChild(PathPoints, StartPoint);
			}
			else
			{
				_currentRoamNode = 0;
			}
			GetNextRoamNode();
		}
		UpdateDirection();
		_grounded = true;
		_timeBetweenJump = 0.75f;
	}

	private void FixedUpdate()
	{
		if (!_grounded && _ySpeed <= 0f && PhysicsHelper.IsCollisionGround(base.transform))
		{
			GroundedLogic();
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
					_direction = _goToFollow.transform.position - base.transform.position;
					_direction.y = 0f;
					_direction.Normalize();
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

	protected override void GroundedLogic()
	{
		base.GroundedLogic();
		if (Vector3.Distance(base.transform.position, _goToFollow.transform.position) < 0.5f)
		{
			if (RandomRoam)
			{
				GetRandomNode();
				return;
			}
			_currentRoamNode = (_currentRoamNode + 1) % PathPoints.childCount;
			GetNextRoamNode();
		}
	}

	private void GetRandomNode()
	{
		Vector3 pivotPosition = GetPivotPosition();
		pivotPosition.x += Random.Range(0f - RoamRadius, RoamRadius);
		if (IGameController.IGCInstance != null && !IGameController.IGCInstance.Is2DLevel)
		{
			pivotPosition.z += Random.Range(0f - RoamRadius, RoamRadius);
		}
		pivotPosition.y += 5f;
		Vector3 groundCollision = PhysicsHelper.GetGroundCollision(pivotPosition);
		if (groundCollision != pivotPosition)
		{
			if ((bool)_goToFollow)
			{
				Object.Destroy(_goToFollow);
			}
			_goToFollow = new GameObject("Roam Position");
			_goToFollow.transform.position = groundCollision;
			return;
		}
		_randNodeIterations++;
		if (_randNodeIterations > 5)
		{
			Debug.LogError("Could not find situable random node for jumper enemy, potentially dangerous in  performance");
			_goToFollow = new GameObject("Roam Position");
			pivotPosition.y += 5f;
			_goToFollow.transform.position = pivotPosition;
		}
		else
		{
			GetRandomNode();
		}
	}

	private void GetNextRoamNode()
	{
		if (_goToFollow != null)
		{
			Object.Destroy(_goToFollow);
		}
		_goToFollow = new GameObject();
		_goToFollow.name = "RoamPosition";
		_goToFollow.transform.position = PathPoints.GetChild(_currentRoamNode).position;
		_goToFollow.transform.rotation = PathPoints.GetChild(_currentRoamNode).rotation;
	}

	private Vector3 GetPivotPosition()
	{
		if (RoamPivot != null)
		{
			return RoamPivot.transform.position;
		}
		return base.transform.position;
	}

	private void OnDrawGizmosSelected()
	{
	}
}
