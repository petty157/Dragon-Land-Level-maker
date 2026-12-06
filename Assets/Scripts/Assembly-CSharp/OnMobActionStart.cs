using System;

public class OnMobActionStart : EventArgs
{
	public BehaviorController.BehaviorState _state { get; set; }

	public ProxyPlayer _dragon { get; set; }

	public OnMobActionStart(BehaviorController.BehaviorState state, ProxyPlayer dragon)
	{
		_state = state;
		_dragon = dragon;
	}
}
