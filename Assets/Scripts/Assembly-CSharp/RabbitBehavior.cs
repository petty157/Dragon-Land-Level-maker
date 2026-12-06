using UnityEngine;

public class RabbitBehavior : EnemyBehavior
{
	public float RunSpeed = 5f;

	public float AccelTime = 0.5f;

	public float FleeTime = 10f;

	public float FleeDistance = 10f;

	public bool ShowGizmos;

	private Vector3 _escapeDirection;

	private float _timeCounter;

	private float _directionTimeCounter;

	private float _nextDirectionChangeTime = 4f;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_escapeDirection = FindEscapeFleePosition();
		_timeCounter = 0f;
	}

	public override float GetSpeed()
	{
		if (_timeCounter < AccelTime)
		{
			return 5f;
		}
		return CurrentSpeed();
	}

	protected float CurrentSpeed()
	{
		float num = 1f;
		if (_timeCounter < AccelTime)
		{
			num = Mathf.Lerp(0f, 1f, _timeCounter / AccelTime * (_timeCounter / AccelTime));
		}
		return RunSpeed * num;
	}

	private void FixedUpdate()
	{
		_directionTimeCounter += Time.deltaTime;
		if (_directionTimeCounter > _nextDirectionChangeTime || !CanMoveDirection(_escapeDirection))
		{
			_escapeDirection = FindEscapeFleePosition();
			_directionTimeCounter = 0f;
			_nextDirectionChangeTime = Random.Range(0.5f, 2f);
		}
		_movement = _escapeDirection * CurrentSpeed();
		if (_baseEnemy == null) _baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		Vector3 andResetExternalMovement = (_baseEnemy != null) ? _baseEnemy.GetAndResetExternalMovement() : Vector3.zero;
		GetComponent<Rigidbody>().MovePosition(base.transform.position + _escapeDirection * CurrentSpeed() * Time.deltaTime + andResetExternalMovement);
		_timeCounter += Time.deltaTime;
		if (_timeCounter > FleeTime)
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	private bool CanMoveDirection(Vector3 direction)
	{
		RaycastHit hitInfo;
		if (!Physics.Raycast(base.transform.position + direction + Vector3.up * 0.1f, Vector3.down, out hitInfo, 0.5f, PhysicsHelper.GetDefaultGroundAndPlatformCollision()) || hitInfo.collider.isTrigger)
		{
			return false;
		}
		return true;
	}

	private Vector3 FindEscapeFleePosition()
	{
		if (IGameController.IGCInstance == null)
		{
			return Vector3.zero;
		}
		if (IGameController.IGCInstance.Is2DLevel)
		{
			if (base.transform.forward.x < 0f)
			{
				return base.transform.position + Vector3.right * FleeDistance;
			}
			return base.transform.position + Vector3.left * FleeDistance;
		}
		return Quaternion.Euler(0f, Random.Range(-120f, 120f), 0f) * -base.transform.forward;
	}

	public override bool ShouldPlaySurpriseAnimation()
	{
		return false;
	}
}
