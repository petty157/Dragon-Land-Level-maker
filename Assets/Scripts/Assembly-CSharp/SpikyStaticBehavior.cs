using System.Collections;
using UnityEngine;

public class SpikyStaticBehavior : EnemyBehavior
{
	private bool _spikesOn;

	public float Delay;

	public float TimeSpikesUp = 1f;

	public float TimeSpikesDown = 1f;

	private Animator _animator;

	private bool _started;

	private float _timeCounter;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_animator = GetComponentInChildren<Animator>();
		StartCoroutine(WaitAndStart());
	}

	private void Update()
	{
		if (_started)
		{
			_timeCounter += Time.deltaTime;
			if (_spikesOn && _timeCounter > TimeSpikesUp)
			{
				_spikesOn = false;
				_animator.SetTrigger("Spikes_IN");
				_timeCounter = 0f;
			}
			else if (!_spikesOn && _timeCounter > TimeSpikesDown)
			{
				_spikesOn = true;
				_animator.SetTrigger("Spikes_IDLE_OUT");
				_timeCounter = 0f;
			}
		}
	}

	public override Vector3 GetFrameMovement()
	{
		return Vector3.zero;
	}

	public override bool CanBeHit()
	{
		return !_spikesOn && _timeCounter > 0.5f;
	}

	private IEnumerator WaitAndStart()
	{
		yield return new WaitForSeconds(Delay);
		_started = true;
		_spikesOn = true;
		_animator.SetTrigger("Spikes_IDLE_OUT");
	}
}
