using UnityEngine;

public class StunBehavior : EnemyBehavior
{
	private Vector3 _orientation;

	private float _stunTime = 2f;

	private float _timeCounter;

	private GameObject _particles;

	private bool _usePlayMaker;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_timeCounter = 0f;
		_movement = Vector3.zero;
		_orientation = base.transform.forward;
		_usePlayMaker = (bool)GetComponent<PlayMakerFSM>() && _behaviorController.ActiveBehavior == null && _behaviorController.PassiveBehavior == null;
		if (!_usePlayMaker)
		{
			_particles = Object.Instantiate(Resources.Load("PFX_Stunned"), base.transform.position + base.transform.up * 1.5f, Quaternion.LookRotation(Vector3.up)) as GameObject;
			_particles.transform.parent = base.transform;
		}
	}

	private void OnDisable()
	{
		if ((bool)_particles)
		{
			Object.Destroy(_particles);
		}
	}

	private void Update()
	{
		if ((bool)IGameController.IGCInstance && IGameController.IGCInstance.LevelStarted)
		{
			_timeCounter += Time.deltaTime;
			if (_timeCounter > _stunTime)
			{
				_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
	}

	private void FixedUpdate()
	{
		PerformBaseExternalMotion();
	}

	public virtual void SetStunTime(float stunTime)
	{
		_stunTime = stunTime;
	}

	public override Vector3 GetFrameOrientation()
	{
		return _orientation;
	}
}
