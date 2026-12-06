using UnityEngine;

public class QuietBehavior : EnemyBehavior
{
	private Vector3 _initialOrientation;

	public override Vector3 GetFrameOrientation()
	{
		return _initialOrientation;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
	}

	private void FixedUpdate()
	{
		PerformBaseExternalMotion();
	}

	private void Start()
	{
		_initialOrientation = base.transform.forward;
	}
}
