using UnityEngine;

public class RowElementPosition : IElementPosition
{
	protected int nextRoamPoint = -1;

	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		_rigidBody = current._gameObject.GetComponent<Rigidbody>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	public override void SetValues()
	{
		switch (_elementPosition)
		{
		case ElementPosition.FIRST:
			SetFirstValues();
			break;
		case ElementPosition.MIDDLE:
			SetMiddleValues();
			break;
		case ElementPosition.LAST:
			SetLastValues();
			break;
		}
	}

	public override void InitializeFirstPosition()
	{
		if (_elementPosition == ElementPosition.FIRST)
		{
			if (_stackableEnemy.useRoamBehaviour)
			{
				if (_stackableEnemy.RoamRoamPositions != null && _stackableEnemy.RoamRoamPositions.childCount > 0)
				{
					Vector3 positionForSnakePosition = _stackableEnemy.GetPositionForSnakePosition(0);
					positionForSnakePosition.y = base.transform.position.y;
					base.transform.position = positionForSnakePosition;
				}
				else
				{
					LogWarning("Horizontal stackable enemy has no RoamPosition attached");
				}
			}
			else
			{
				LogWarning("Horizontal stackable enemy is not using roam");
			}
		}
		else if (_elementPosition != ElementPosition.FIRST && _previous._element != null)
		{
			Vector3 positionForSnakePosition2 = _stackableEnemy.GetPositionForSnakePosition(InitialPos);
			positionForSnakePosition2.y = base.transform.position.y;
			base.transform.position = positionForSnakePosition2;
		}
	}

	public override void SetFirstValues()
	{
		base.SetFirstValues();
	}

	protected bool IsWalkableWaiting()
	{
		return _stackableEnemy._first._element != null && _stackableEnemy._first._element.IsWalkable() && _stackableEnemy._first._element.RoamBehaviour.State == BehaviourRoamState.WAITING;
	}

	protected bool IsWalkableMoving()
	{
		return _stackableEnemy._first._element != null && _stackableEnemy._first._element.IsWalkable() && _stackableEnemy._first._element.RoamBehaviour.State == BehaviourRoamState.MOVING;
	}

	private void FixedUpdate()
	{
		if (Dest == Vector3.zero)
		{
			GetNextRoamPoint();
		}
		Vector3 zero = Vector3.zero;
		Quaternion identity = Quaternion.identity;
		Vector3 forward = Dest - base.transform.position;
		forward.y = 0f;
		identity = Quaternion.LookRotation(forward);
		float num = _stackableEnemy.RoamRoamSpeed;
		if (_previous != null && _previous._element != null && Vector3.SqrMagnitude(base.transform.position - _previous._element.transform.position) > 4f)
		{
			num *= 1.5f;
		}
		if (_enemy != null)
		{
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, identity, 0.15f);
		}
		if (_previous != null && (bool)_previous._element && _previous._element.Dest == Dest)
		{
			Vector3 target = _previous._element.transform.position + (base.transform.position - _previous._element.transform.position).normalized * 1.5f;
			target.y = base.transform.position.y;
			zero = Vector3.MoveTowards(base.transform.position, target, num * Time.deltaTime * 1.5f);
		}
		else
		{
			Vector3 dest = Dest;
			dest.y = base.transform.position.y;
			zero = Vector3.MoveTowards(base.transform.position, dest, num * Time.deltaTime);
		}
		if (_rigidBody != null)
		{
			_rigidBody.MovePosition(zero);
		}
		else
		{
			base.transform.position = zero;
		}
		if (PrototypeHelper.HorizontalDistance(base.transform.position, Dest) < 0.05f)
		{
			GetNextRoamPoint();
		}
		if (_enemy != null && _animator != null)
		{
			_animator.SetFloat("speed", _stackableEnemy.RoamRoamSpeed);
		}
	}

	private void GetNextRoamPoint()
	{
		int childCount = _stackableEnemy.RoamRoamPositions.childCount;
		nextRoamPoint++;
		if (nextRoamPoint >= childCount)
		{
			nextRoamPoint = 0;
		}
		Dest = _stackableEnemy.RoamRoamPositions.GetChild(nextRoamPoint).transform.position;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.black;
		Gizmos.DrawSphere(Dest, 0.6f);
	}

	private void LogWarning(object message)
	{
	}
}
