using UnityEngine;

public class ColumnEnemyPosition : ColumnElementPosition
{
	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		_enemy = current._gameObject.GetComponent<IEnemy>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	public override bool IsWalkable()
	{
		return _enemy != null && _enemy.GetEnemyType() == EnemyType.WALKER && RoamBehaviour != null && _enemy.StackableEnemy.useRoamBehaviour;
	}

	private void SetRigidbody(bool kinematic, bool gravity)
	{
		if (_enemy != null && _enemy.GetComponent<Rigidbody>() != null)
		{
			_enemy.GetComponent<Rigidbody>().WakeUp();
		}
	}

	private void EnableHit(bool enable)
	{
		if (_enemy != null && _enemy.HitByPlayerCollider != null)
		{
			_enemy.HitByPlayerCollider.EnableBeHit(enable);
		}
	}

	private void EnableMagnet(bool enable)
	{
		if (_enemy != null && _enemy.MagnetCollider != null)
		{
			_enemy.MagnetCollider.enabled = enable;
		}
	}

	public override void SetFirstValues()
	{
		if (_enemy != null)
		{
			if (_enemy.GetEnemyType() == EnemyType.WALKER)
			{
				RoamBehaviour = _enemy.GetComponent<RoamBehavior>();
				if (IsWalkable())
				{
					RoamBehaviour.BehaviourRoamType = _stackableEnemy.RoamBehaviourRoamType;
					RoamBehaviour.RoamPositions = _stackableEnemy.RoamRoamPositions;
					RoamBehaviour.RandomPath = _stackableEnemy.RoamRandomPath;
					RoamBehaviour.RoamSpeed = _stackableEnemy.RoamRoamSpeed;
					RoamBehaviour.WaitTime = _stackableEnemy.RoamWaitTime;
					RoamBehaviour.RoamArround = _stackableEnemy.RoamRoamArround;
					RoamBehaviour.RoamRadius = _stackableEnemy.RoamRoamRadius;
					RoamBehaviour._goToFollow = _stackableEnemy.Roam_goToFollow;
					RoamBehaviour.CurrentRoamDest = _stackableEnemy.CurrentRoamDest;
					RoamBehaviour.RefreshRoamLogic();
				}
			}
			SetEnemyBehaviour();
			SetRigidbody(false, true);
			EnableHit(GetIsOnlyOne());
			EnableMagnet(_isOnlyOne);
		}
		base.SetFirstValues();
	}

	public override void SetMiddleValues()
	{
		if (_enemy != null)
		{
			SetEnemyBehaviour();
			SetRigidbody(true, true);
			EnableHit(false);
			EnableMagnet(false);
		}
		base.SetMiddleValues();
	}

	public override void SetLastValues()
	{
		if (_enemy != null)
		{
			SetEnemyBehaviour();
			SetRigidbody(true, false);
			EnableHit(true);
			EnableMagnet(true);
		}
		base.SetLastValues();
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (_enemy != null && (_enemy._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive || _enemy._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.None) && _followBaseOrientation && _stackableEnemy._first != null && _stackableEnemy._first._element != null)
		{
			if (GetComponent<Rigidbody>() != null && !GetComponent<Rigidbody>().isKinematic)
			{
				GetComponent<Rigidbody>().MoveRotation(_stackableEnemy._first._element.transform.rotation);
			}
			else
			{
				base.transform.rotation = _stackableEnemy._first._element.transform.rotation;
			}
		}
	}
}
