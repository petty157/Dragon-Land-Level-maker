using DarkTonic.MasterAudio;
using UnityEngine;

public class Tentacle : MonoBehaviour
{
	private enum PhaseTentacle
	{
		IDLE = 0,
		ATTACK_DOWN = 1,
		DOWN_TENTACLE = 2,
		ATTACK_UP = 3
	}

	public delegate bool CanAttack();

	public float Speed = 1f;

	public float IdleTimeDown = 3f;

	public float IdleTimeUp = 1f;

	public bool HaveToAppear;

	private bool _throwParticle;

	private float _delta;

	private PhaseTentacle _phase;

	private TentacleCollision _tentacleScript;

	private bool _speedChanged;

	private bool _canApplyDamage;

	private Animator _animator;

	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.TENTACLES);
		_animator = GetComponent<Animator>();
		if (!HaveToAppear)
		{
			_animator.SetTrigger("Appear");
			ChangeSpeed();
		}
		_tentacleScript = PrototypeHelper.GetComponentInChildrenRecursive<TentacleCollision>(base.transform);
		_tentacleScript.SetCallback(CanAttackTentacle);
	}

	private bool CanAttackTentacle()
	{
		return _canApplyDamage;
	}

	public void ChangeSpeed()
	{
		_speedChanged = true;
		_animator.speed = Speed;
	}

	public void SpawnTentacleParticle()
	{
		GameObject g = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.TENTACLE_EMERGE, base.transform.position);
		g.transform.parent = _tentacleScript.transform;
		g.transform.localPosition = Vector3.zero;
		WaitForSecondsUpdate waitForSecondsUpdate = g.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 5f;
		waitForSecondsUpdate.Callback = delegate
		{
			g.GetComponent<ParticleSystem>().Stop();
		};
	}

	public void SpawnTentacle()
	{
		_animator.SetTrigger("Appear");
		ChangeSpeed();
	}

	public void EnableDamage()
	{
		_canApplyDamage = true;
	}

	public void DisableDamage()
	{
		_throwParticle = false;
		_phase = PhaseTentacle.IDLE;
		_canApplyDamage = false;
	}

	private void Update()
	{
		if (_phase == PhaseTentacle.ATTACK_DOWN)
		{
			_delta += Time.deltaTime;
			if (_delta >= IdleTimeDown * (1f / Speed))
			{
				_delta = 0f;
				_animator.SetTrigger("Attack_Up");
				_phase = PhaseTentacle.ATTACK_UP;
			}
		}
		else if (_phase == PhaseTentacle.IDLE)
		{
			_delta += Time.deltaTime;
			if (_delta >= IdleTimeUp * (1f / Speed))
			{
				_phase = PhaseTentacle.DOWN_TENTACLE;
				_animator.SetTrigger("Attack_Down");
				_delta = 0f;
			}
		}
		if (_speedChanged)
		{
			Speed = Mathf.Min(Mathf.Max(Speed, 0.8f), 1.2f);
			_animator.speed = Speed;
		}
	}

	public void SpawnParticle()
	{
		if (!_throwParticle && _canApplyDamage)
		{
			_phase = PhaseTentacle.ATTACK_DOWN;
			MasterAudio.PlaySound3DAtTransform("GPTentacleImpact", base.transform);
			_throwParticle = true;
			GameObject g = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.TENTACLE_HIT, _tentacleScript.transform.position);
			WaitForSecondsUpdate waitForSecondsUpdate = g.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 2f;
			waitForSecondsUpdate.Callback = delegate
			{
				g.GetComponent<ParticleSystem>().Stop();
			};
		}
	}
}
