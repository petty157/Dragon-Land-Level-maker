using UnityEngine;

public class SpikyStunBehavior : StunBehavior
{
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		GetComponentInChildren<Animator>().SetTrigger("Spikes_IN");
	}
}
