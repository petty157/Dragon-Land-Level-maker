using UnityEngine;

public class SpikyBehaviorSpikesUP : EnemyBehavior
{
	private bool _spikesOn;

	private Animator _animator;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_spikesOn = true;
		_animator = GetComponentInChildren<Animator>();
		_animator.SetTrigger("Spikes_OUT");
	}

	public override bool CanBeHit()
	{
		return !_spikesOn;
	}
}
