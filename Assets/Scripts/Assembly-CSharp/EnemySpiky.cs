using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemySpiky : IEnemy
{
	private Animator _animator;

	protected override void Start()
	{
		base.Start();
		_animator = EnemyVisual.GetComponent<Animator>();
		UseGravity = true;
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.SPIKY;
	}

	protected override void Update()
	{
		base.Update();
		if (!_dead)
		{
			LookAtDirectionLerp(_behaviorController.GetFrameOrientation(), 0.075f);
			if (Tier == EnemyTier.TBOSS && _behaviorController.ActiveBehavior != null && _behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Active && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().IsGrounded && Vector3.Distance(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, base.transform.position) < 20f)
			{
				_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
			}
		}
	}

	public override void TakesDamage(ProxyPlayer damager, Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == Hit.PHYSIC)
		{
			GetComponent<Collider>().isTrigger = false;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
		}
		SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
		smashEnemy.Smash(0.3f);
	}

	protected override void Death()
	{
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemySpikyDeath");
		if ((bool)_animator)
		{
			_animator.SetTrigger("Death");
		}
		if ((bool)_behaviorController)
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		}
		Object.Destroy(EnemyVisual.GetComponent<Shadow>());
		StartCoroutine(WaitAndRewardAndDestroy(1f));
	}

	public override string GetEnemyName()
	{
		return "EnemySpiky" + GetTierString();
	}
}
