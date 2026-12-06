using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngrySpikyBehaviorBOSS : EnemyBehavior
{
	public float WaitTIme = 3f;

	public float ChaseSpeed = 8f;

	public float ChaseTime = 10f;

	public float AccelTime = 2f;

	private Vector3 _direction;

	public float JumpPreparation = 1f;

	public float JumpDuration = 3f;

	public float JumpHeight = 5f;

	private Vector3 _jumpStart;

	private Vector3 _jumpEnd;

	private bool _preparingJump = true;

	protected float _timeCounter;

	private int _currentHP;

	private bool _waiting = true;

	private bool _spikesOn;

	private bool _animatorSpikes;

	private Animator _animator;

	private Vector3 _startScale;

	private GameObject _dustParticles;

	private void Start()
	{
		_startScale = base.transform.localScale;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_timeCounter = 0f;
		_animator = GetComponentInChildren<Animator>();
		MasterAudio.PlaySoundAndForget("GPEnemyAlert");
		StartCoroutine(PrepareToChase());
		_currentHP = _baseEnemy.HP;
		GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-spiky");
	}

	public override bool CanBeHit()
	{
		return !_spikesOn;
	}

	private void Update()
	{
		if (!GetComponent<Rigidbody>().isKinematic)
		{
			GetComponent<Rigidbody>().isKinematic = true;
		}
		if (_player.GetDragon().GetLifePlayer().Dead || Vector3.Distance(base.transform.position, _player.GetDragon().transform.position) > 30f)
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
		if (_waiting && _currentHP > _baseEnemy.HP)
		{
			_currentHP = _baseEnemy.HP;
			StartCoroutine(PrepareToChase());
		}
	}

	private void FixedUpdate()
	{
		if (_waiting)
		{
			return;
		}
		_timeCounter += Time.fixedDeltaTime;
		if (_currentHP > _baseEnemy.MaxHP / 2)
		{
			float num = 1f;
			if (_timeCounter < AccelTime)
			{
				num = Mathf.InverseLerp(0f, AccelTime, _timeCounter / AccelTime);
			}
			else if (_timeCounter > ChaseTime - AccelTime)
			{
				num = Mathf.InverseLerp(AccelTime, 0f, (_timeCounter - (ChaseTime - AccelTime)) / AccelTime);
			}
			UpdateDirection();
			GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + _direction * Time.deltaTime * ChaseSpeed * num * _baseEnemy.GetSpeedModifierFactor());
			if (_timeCounter > ChaseTime || PhysicsHelper.HaveTurnAround(base.transform, false))
			{
				StartCoroutine(WaitAndChaseAgain(WaitTIme));
			}
			return;
		}
		if (_preparingJump)
		{
			Vector3 startScale = _startScale;
			startScale.y = Mathf.Lerp(_startScale.y, _startScale.y / 2f, _timeCounter / JumpPreparation);
			base.transform.localScale = startScale;
			if (_timeCounter > JumpPreparation)
			{
				_timeCounter = 0f;
				_preparingJump = false;
				base.transform.localScale = _startScale;
				MasterAudio.PlaySoundAndForget("GPBossJump");
			}
			return;
		}
		_jumpEnd = Vector3.Lerp(_jumpEnd, PhysicsHelper.GetGroundCollision(_player.GetDragon().transform.position), 2f * Time.fixedDeltaTime);
		Vector3 position = Vector3.Lerp(_jumpStart, _jumpEnd, _timeCounter / JumpDuration);
		float num2 = 0f;
		if (_timeCounter < JumpDuration / 2f)
		{
			float f = _timeCounter / (JumpDuration / 2f);
			num2 = Mathf.Lerp(0f, 1f, Mathf.Pow(f, 1f / 3f));
		}
		else
		{
			float num3 = (_timeCounter - JumpDuration / 2f) / (JumpDuration / 2f);
			num2 = Mathf.Lerp(1f, 0f, num3 * num3 * num3);
		}
		position.y += num2 * JumpHeight;
		GetComponent<Rigidbody>().MovePosition(position);
		if (_timeCounter > JumpDuration)
		{
			MasterAudio.PlaySoundAndForget("GPBossStomp");
			Object.Destroy(Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, base.transform.rotation), 2f);
			StartCoroutine(WaitAndChaseAgain(WaitTIme));
		}
	}

	private void UpdateDirection()
	{
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector.Normalize();
		float num = Vector3.Angle(vector, _direction);
		int num2 = ((!(Vector3.Cross(vector, _direction).y > 0f)) ? 1 : (-1));
		_direction = Quaternion.AngleAxis(num * (float)num2 * Time.fixedDeltaTime * 2f, Vector3.up) * _direction;
		_movement = _direction;
	}

	private IEnumerator PrepareToChase()
	{
		_animator.SetTrigger("Spikes_OUT");
		_animatorSpikes = true;
		_direction = _player.GetDragon().transform.position - base.transform.position;
		_direction.y = 0f;
		_direction.Normalize();
		_movement = _direction;
		yield return new WaitForSeconds(0.5f);
		_spikesOn = true;
		_timeCounter = 0f;
		_preparingJump = true;
		_waiting = false;
		_jumpStart = base.transform.position;
		_jumpEnd = PhysicsHelper.GetGroundCollision(_player.GetDragon().transform.position);
		_animator.speed = 2f;
	}

	private IEnumerator WaitAndChaseAgain(float seconds)
	{
		_animator.speed = 1f;
		_waiting = true;
		_animator.SetTrigger("Spikes_IN");
		_animatorSpikes = false;
		yield return new WaitForSeconds(0.5f);
		_spikesOn = false;
		yield return new WaitForSeconds(seconds);
		if (!_animatorSpikes)
		{
			_animator.SetTrigger("Spikes_OUT");
			_animatorSpikes = true;
			_direction = _player.GetDragon().transform.position - base.transform.position;
			_direction.y = 0f;
			_direction.Normalize();
			_movement = _direction;
			_jumpStart = base.transform.position;
			_jumpEnd = PhysicsHelper.GetGroundCollision(_player.GetDragon().transform.position);
			yield return new WaitForSeconds(0.5f);
			_animator.speed = 2f;
			_spikesOn = true;
			_timeCounter = 0f;
			_preparingJump = true;
			_waiting = false;
		}
	}

	private void SpawnAccelParticles()
	{
		_dustParticles = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("dustEnemy", ResourcesFolderPathHelper.ENEMY_PARTICLES)), base.transform.position - base.transform.forward * 0.5f, Quaternion.LookRotation(-base.transform.forward)) as GameObject;
		_dustParticles.transform.parent = base.transform;
		StartCoroutine(StopParticlesAfter(_dustParticles.GetComponent<ParticleSystem>(), AccelTime + ChaseTime));
	}

	private IEnumerator StopParticlesAfter(ParticleSystem emitter, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		emitter.Stop();
	}
}
