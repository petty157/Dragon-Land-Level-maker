using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyFrog : IEnemy
{
	public float AngryDistance = 10f;

	public float PassiveDistance = 15f;

	public GameObject GuardPoint;

	protected Animator _animator;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		_animator = GetComponentInChildren<Animator>();
	}

	protected override void Update()
	{
		base.Update();
		if (_dead)
		{
			return;
		}
		LookAtDirectionLerp(_behaviorController.GetFrameOrientation(), 0.1f);
		Vector3 position = base.transform.position;
		if (GuardPoint != null)
		{
			position = GuardPoint.transform.position;
		}
		if (_behaviorController.GetCurrentBehavior().CanChangeState())
		{
			float num = Vector3.Distance(position, _player.GetDragon().transform.position);
			if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive && num < AngryDistance)
			{
				_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
			}
			else if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active && num > PassiveDistance)
			{
				_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.FROG;
	}

	public override bool SpecialPhysicsCaseCanBeHit()
	{
		float verticalSpeed = _behaviorController.GetCurrentBehavior().GetVerticalSpeed();
		return verticalSpeed > 0f && base.transform.position.y < _player.GetDragon().transform.position.y;
	}

	public override void PlayerWasHit()
	{
		base.PlayerWasHit();
		if (_behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.None && CanChangeBehaviourState())
		{
			_animator.SetTrigger("Attack");
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	public override void TakesDamage(ProxyPlayer damager, Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == Hit.PHYSIC)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
			if ((bool)EnemyVisual)
			{
				SmashEnemy smashEnemy = EnemyVisual.AddComponent<SmashEnemy>();
				smashEnemy.Smash(0.3f);
			}
		}
	}

	protected override void Death()
	{
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemyWalkerDeath");
		int num = Random.Range(1, 3);
		_animator.SetBool("Death" + num, true);
		StartCoroutine(WaitAndRewardAndDestroy(1f));
	}

	public override string GetEnemyName()
	{
		return "EnemyFrog" + GetTierString();
	}

	private void OnDrawGizmosSelected()
	{
		Vector3 position = base.transform.position;
		if (GuardPoint != null)
		{
			position = GuardPoint.transform.position;
		}
		Gizmos.color = new Color(0f, 255f, 0f, 0.25f);
		Gizmos.DrawSphere(position, AngryDistance);
		Gizmos.color = new Color(255f, 0f, 0f, 0.25f);
		Gizmos.DrawSphere(position, PassiveDistance);
	}
}
