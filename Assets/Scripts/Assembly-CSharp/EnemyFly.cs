using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyFly : IEnemy
{
	private Animator _animator;

	private PlaySoundResult _soundResult;

	public bool ExpensiveShadow;

	public bool AttachShadow = true;

	protected override void Start()
	{
		base.Start();
		_animator = GetComponentInChildren<Animator>();
		Shadow shadow = base.gameObject.AddComponent<Shadow>();
		shadow.AttachToParent = AttachShadow;
		shadow.HaveToUpdateFloor = ExpensiveShadow;
		shadow.Scale = 0.35f;
		if (IGameController.IGCInstance != null)
		{
			if (IGameController.IGCInstance.AudioLoaded)
			{
				PlaySound();
			}
			else
			{
				IGameController.IGCInstance.RegisterAudioLoaded(PlaySound);
			}
		}
	}

	private void PlaySound()
	{
		_soundResult = MasterAudio.PlaySound3DAtTransform("GPEnemyFlying", base.transform);
	}

	protected override void Update()
	{
		base.Update();
		LookAtDirecetion(_behaviorController.GetFrameOrientation());
	}

	public override void TakesDamage(ProxyPlayer damager, Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == Hit.PHYSIC)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
			SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
			smashEnemy.Smash(0.3f);
		}
	}

	public override void PlayerWasHit()
	{
		_animator.SetTrigger("Hit");
	}

	protected override void Death()
	{
		base.Death();
		if (_soundResult != null && _soundResult.ActingVariation.IsPlaying)
		{
			_soundResult.ActingVariation.Stop();
		}
		MasterAudio.PlaySoundAndForget("GPEnemyFlyDeath");
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		_animator.SetTrigger("Death");
		Shadow component = GetComponent<Shadow>();
		if ((bool)component)
		{
			component.DetachShadow();
		}
		StartCoroutine(WaitAndRewardAndDestroy(1f));
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.FLYER;
	}

	public override string GetEnemyName()
	{
		return "EnemyFly" + GetTierString();
	}

	public void OnDestroy()
	{
		if (IGameController.IGCInstance != null)
		{
			IGameController.IGCInstance.UnregisterAudioLoaded(PlaySound);
		}
	}
}
