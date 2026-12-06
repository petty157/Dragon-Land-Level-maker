using UnityEngine;

public class ColumnElementPosition : IElementPosition
{
	private float _timeToStartFalling = 0.4f;

	private float _actualTime;

	private void SetBehaviour(BehaviorController.BehaviorState state)
	{
		if (_enemy != null && _enemy._behaviorController != null && !_withLerp)
		{
			_enemy._behaviorController.SetBehavior(state);
		}
	}

	public void SetEnemyBehaviour()
	{
		if (_enemy != null)
		{
			if (_elementPosition == ElementPosition.FIRST)
			{
				SetBehaviour(BehaviorController.BehaviorState.Passive);
			}
			else if (_enemy.GetEnemyType() == EnemyType.WALKER)
			{
				SetBehaviour(BehaviorController.BehaviorState.None);
			}
			else
			{
				SetBehaviour(BehaviorController.BehaviorState.Passive);
			}
		}
	}

	public override void InitializeFirstPosition()
	{
		if (_elementPosition == ElementPosition.FIRST)
		{
			if (_stackableEnemy.useRoamBehaviour && _stackableEnemy.RoamRoamPositions != null && _stackableEnemy.RoamRoamPositions.childCount > 0)
			{
				base.transform.position = _stackableEnemy.RoamRoamPositions.GetChild(0).position;
				if (_stackableEnemy.RoamRoamPositions.childCount > 1)
				{
					base.transform.LookAt(_stackableEnemy.RoamRoamPositions.GetChild(1).position);
				}
			}
		}
		else if (_elementPosition != ElementPosition.FIRST && _previous._element != null)
		{
			base.transform.position = _previous._position.GetTopPosition() + _current._position.GetBottomOffset() + _current._position.GetFrontMiddleOffset();
		}
	}

	public override void SetValues()
	{
		switch (_elementPosition)
		{
		case ElementPosition.FIRST:
			if (_withLerp)
			{
				int layerMask = (1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Platform"));
				RaycastHit hitInfo;
				if (Physics.Raycast(base.transform.position + Vector3.up * 0.5f, Vector3.down, out hitInfo, 30f, layerMask))
				{
					Dest = hitInfo.point + 0.01f * Vector3.up;
				}
			}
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

	protected virtual void FixedUpdate()
	{
		if (!(_current._element != null))
		{
			return;
		}
		if (_withLerp)
		{
			_actualTime += Time.deltaTime;
			if (_actualTime >= _timeToStartFalling)
			{
				Vector3 zero = Vector3.zero;
				zero = ((_elementPosition != ElementPosition.FIRST) ? (_previous._position.GetTopPosition() + _current._position.GetBottomOffset() + _current._position.GetFrontMiddleOffset()) : (Dest + _current._position.GetBottomOffset() + _current._position.GetFrontMiddleOffset()));
				Vector3 position = Vector3.MoveTowards(base.transform.position, zero, (0f - Physics.gravity.y) * Time.deltaTime);
				if (GetComponent<Rigidbody>() != null && !GetComponent<Rigidbody>().isKinematic)
				{
					GetComponent<Rigidbody>().MovePosition(position);
				}
				else
				{
					base.transform.position = position;
				}
				if (Vector3.Distance(base.transform.position, zero) < 0.1f)
				{
					_actualTime = 0f;
					_withLerp = false;
					Dest = Vector3.zero;
					SetEnemyBehaviour();
				}
			}
		}
		else if (_elementPosition != ElementPosition.FIRST && _previous._element != null)
		{
			base.transform.position = _previous._position.GetTopPosition() + _current._position.GetBottomOffset() + _current._position.GetFrontMiddleOffset();
		}
	}
}
