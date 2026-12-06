using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryChainedBehavior : EnemyBehavior
{
	public float FocusTime = 1f;

	public float AngryTime = 2f;

	public float ChaseSpeed = 10f;

	private GameObject House;

	private float MaxDistance;

	private bool _canMoveByDistance;

	private bool _dirSet;

	private Vector3 AngryDirection;

	private float _timeCounter;

	public override Vector3 GetFrameOrientation()
	{
		return (_player.GetDragon().transform.position - base.transform.position).normalized;
	}

	public override float GetSpeed()
	{
		if (!_canMoveByDistance)
		{
			return 0f;
		}
		return _movement.magnitude;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_player = player;
		_timeCounter = 0f;
		AngryDirection = Vector3.zero;
		EnemyChained component = GetComponent<EnemyChained>();
		House = component.House;
		MaxDistance = component.MaxDistance;
		_dirSet = false;
		EffectAngry();
	}

	private void FixedUpdate()
	{
		_timeCounter += Time.fixedDeltaTime;
		if (_timeCounter > FocusTime)
		{
			if (!_dirSet)
			{
				SetAngryDirection();
			}
			_canMoveByDistance = (GetComponent<Rigidbody>().position - House.transform.position).sqrMagnitude < MaxDistance * MaxDistance;
			if (_canMoveByDistance)
			{
				_movement = AngryDirection * ChaseSpeed;
				GetComponent<Rigidbody>().MovePosition(base.transform.position + _movement * Time.fixedDeltaTime * _baseEnemy.GetSpeedModifierFactor());
			}
		}
		if (_timeCounter > FocusTime + AngryTime)
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	private void SetAngryDirection()
	{
		AngryDirection = _player.GetDragon().transform.position - base.transform.position;
		AngryDirection.y = 0f;
		AngryDirection.Normalize();
		MasterAudio.PlaySoundAndForget("GPEnemyDogCharge");
		_dirSet = true;
	}

	private void EffectAngry()
	{
		MasterAudio.PlaySoundAndForget("GPEnemyAlert");
	}
}
