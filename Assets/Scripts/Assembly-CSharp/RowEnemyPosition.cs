using UnityEngine;

public class RowEnemyPosition : RowElementPosition
{
	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		_enemy = current._gameObject.GetComponent<IEnemy>();
		_animator = current._gameObject.GetComponentInChildren<Animator>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	public override bool IsWalkable()
	{
		return _enemy != null && _enemy.GetEnemyType() == EnemyType.WALKER && RoamBehaviour != null && _enemy.StackableEnemy.useRoamBehaviour;
	}

	public override void SetFirstValues()
	{
		if (_enemy != null && _enemy._behaviorController != null)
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
				_enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			}
			else
			{
				_enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
		base.SetFirstValues();
	}

	public override void SetMiddleValues()
	{
		if (_enemy != null)
		{
			if (_enemy.GetEnemyType() == EnemyType.WALKER)
			{
				_enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			}
			else
			{
				_enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
		base.SetMiddleValues();
	}

	public override void SetLastValues()
	{
		if (_enemy != null)
		{
			if (_enemy.GetEnemyType() == EnemyType.WALKER)
			{
				_enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			}
			else
			{
				_enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
		base.SetLastValues();
	}
}
