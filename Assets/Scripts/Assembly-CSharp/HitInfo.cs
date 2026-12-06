using System;
using UnityEngine;

[RequireComponent(typeof(BehaviorController))]
[RequireComponent(typeof(EnemyKillReward))]
public class HitInfo : EventArgs
{
	public ProxyPlayer _hitBy { get; set; }

	public bool _isPhisical { get; set; }

	public HitInfo(ProxyPlayer dragon, bool phisical)
	{
		_hitBy = dragon;
		_isPhisical = phisical;
	}
}
