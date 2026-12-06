using System.Collections.Generic;
using UnityEngine;

public class SpikyWormBossMinionBehavior : EnemyBehavior
{
	[HideInInspector]
	public AngryWalkerWormBehavior WormHead;

	private float _speed = 1f;

	private Animator _animator;

	private IEnemy _enemyToFollow;

	private List<Vector3> _roamPositions;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		if (_roamPositions == null)
		{
			_roamPositions = new List<Vector3>();
		}
		_animator = GetComponentInChildren<Animator>();
		_animator.SetTrigger("Spikes_OUT");
	}

	public void FollowEnemy(IEnemy enemy)
	{
		_enemyToFollow = enemy;
	}

	public void AddRoamPoint(Vector3 roamPos)
	{
		_roamPositions.Add(roamPos);
	}

	public override bool CanBeHit()
	{
		return false;
	}

	private void FixedUpdate()
	{
		_speed = WormHead.GetSpeed();
		Vector3 destination = GetDestination();
		_movement = destination - base.transform.position;
		_movement.y = 0f;
		_movement.Normalize();
		float num = Mathf.Lerp(_speed, _speed + 0.1f, Vector3.Distance(base.transform.position, destination) - 1f);
		_movement *= num;
		GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + _movement * Time.deltaTime * _baseEnemy.GetSpeedModifierFactor());
	}

	public Vector3 GetDestination()
	{
		if (_enemyToFollow != null)
		{
			Vector3 vector = base.transform.position - _enemyToFollow.transform.position;
			if (vector.magnitude > 2f)
			{
				vector = vector.normalized * 2f;
			}
			if (_roamPositions.Count > 0)
			{
				SpikyWormBossMinionBehavior component = _enemyToFollow.GetComponent<SpikyWormBossMinionBehavior>();
				if ((bool)component && component.GetRoamPositions().Count > 0 && component.GetRoamPositions()[0] == _roamPositions[0])
				{
					return _enemyToFollow.transform.position + vector;
				}
				if (Vector3.SqrMagnitude(base.transform.position - _roamPositions[0]) < 0.2f)
				{
					_roamPositions.RemoveAt(0);
				}
				if (_roamPositions.Count > 0)
				{
					return _roamPositions[0];
				}
			}
			return _enemyToFollow.transform.position + vector;
		}
		return base.transform.position;
	}

	public List<Vector3> GetRoamPositions()
	{
		return _roamPositions;
	}

	public void SetRoamPositions(List<Vector3> roamPositions)
	{
		_roamPositions = new List<Vector3>(roamPositions);
	}
}
