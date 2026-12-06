using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class ShurikenSamuraiBossBehaviour : EnemyBehavior
{
	private enum STATE
	{
		NONE = 0,
		DELAY_BEFORE_ROTATION = 1,
		LOOK_AT_PLAYER = 2,
		FREEZE_CONSTRAINS = 3,
		PRE_THROW_SHURIKEN = 4,
		ROTATION_UP = 5,
		ROTATION_DELAY = 6,
		THROW_SHURIKEN = 7,
		ROTATION_DELAY_BETWEEN_SHURIKEN = 8,
		ROTATION_DOWN = 9,
		ROTATION_DELAY_WAVES = 10
	}

	public enum TYPE_SHURIKEN
	{
		CIRCLE = 0,
		CONSECUTIVE = 1
	}

	private const float kFactorTimeToThrowAnimationShoot = 0.8f;

	private const float kFactorTimeParticle = 4f;

	private const float kOffsetHeightParticle = 1.75f;

	private const float kSpeedWalking = 0.5f;

	private const float kDelayPrepareThrowShuriken = 0.5f;

	private const float kOffsetMovementLookAt = 2f;

	private const float kRotatingTime = 0.5f;

	private const float kHeight = 2f;

	private const float kDegrees = 360f;

	private const float kMaxAngularVelocity = 720f;

	private const float kMaxAngularVelocityShurikens = 720f;

	private const float kTimeMaxAngularAccel = 0.5f;

	private const float kMaxAngularAccel = 1f;

	private const float kMinAngularAccel = 0f;

	private const float kTimeFrame = 0.016f;

	private const float kForwardOffsetPrediction = 1.5f;

	private const float kOffsetHeight = 0.4f;

	public ParticleSystem Particle;

	private float _angularAccel;

	private float _delayBeforeRotation;

	private float _timeRotatingBeforeThrowShuriken;

	private float _delayBetweenWaves;

	private float _delayBetweenShurikens;

	private float _delayBetweenShurikensFollowingPlayer;

	private float _delayBetweenWavesFollowingPlayer;

	private float _delayWaves;

	private float _delayShurikens;

	private float _velocityShurikens;

	private float _lifeTimeShuriken;

	private float _deltaTime;

	private float _heightPlayer;

	private int _waves;

	private int _numberShuriken;

	private int _wavesFollowingPlayer;

	private int _numberShurikenFollowingPlayer;

	private int _maxWaves;

	private int _maxShurikens;

	private int _currentWaves;

	private int _currentNumShurikenSpawned;

	private string _nameProjectile = string.Empty;

	private bool _animationTriggered;

	private Vector3 _forwardDirection = Vector3.zero;

	private Vector3 _startPositionLookAt = Vector3.zero;

	private Vector3 _endPositionLookAt = Vector3.zero;

	private TYPE_SHURIKEN _type;

	private STATE _state;

	private List<GenericProjectile> _projectilesInUse = new List<GenericProjectile>();

	private List<GenericProjectile> _projectilesUnused = new List<GenericProjectile>();

	private Rigidbody _rigidBody;

	private Action _callbackEndState;

	private void Start()
	{
		_rigidBody = GetComponent<Rigidbody>();
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
	}

	public void SetParameters(float delayBeforeRotation, float timeRotatingBeforeThrowShuriken, float delayBetweenWaves, float delayBetweenShurikens, float delayBetweenWavesFollowingPlayer, float delayBetweenShurikenFollowingPlayer, int waves, int numberShuriken, int wavesFollowingPlayer, int numberShurikenFollowingPlayer, bool aimPlayer, string nameProjectile, float velocityShuriken, float lifeTimeShuriken, Action callback)
	{
		_delayBeforeRotation = delayBeforeRotation;
		_timeRotatingBeforeThrowShuriken = timeRotatingBeforeThrowShuriken;
		_delayBetweenWaves = delayBetweenWaves;
		_delayBetweenShurikens = delayBetweenShurikens;
		_velocityShurikens = velocityShuriken;
		_lifeTimeShuriken = lifeTimeShuriken;
		_delayBetweenShurikensFollowingPlayer = delayBetweenShurikenFollowingPlayer;
		_delayBetweenWavesFollowingPlayer = delayBetweenWavesFollowingPlayer;
		_wavesFollowingPlayer = wavesFollowingPlayer;
		_numberShurikenFollowingPlayer = numberShurikenFollowingPlayer;
		_state = STATE.DELAY_BEFORE_ROTATION;
		_waves = waves;
		_numberShuriken = numberShuriken;
		_nameProjectile = nameProjectile;
		_currentWaves = 0;
		_deltaTime = 0f;
		_callbackEndState = callback;
	}

	public void ResetState()
	{
		_deltaTime = 0f;
		_currentWaves = 0;
		_currentNumShurikenSpawned = 0;
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector = vector.normalized;
		_startPositionLookAt = base.transform.position;
		_endPositionLookAt = _startPositionLookAt + vector * 2f;
		_endPositionLookAt.y = _startPositionLookAt.y;
		_state = ((_type == TYPE_SHURIKEN.CIRCLE) ? STATE.DELAY_BEFORE_ROTATION : STATE.LOOK_AT_PLAYER);
		if (_state == STATE.DELAY_BEFORE_ROTATION)
		{
			PreTwistterAnimation();
			return;
		}
		FreezeContrains((RigidbodyConstraints)80);
		MasterAudio.PlaySoundAndForget("GPBossJump");
	}

	public void SetHeightPlayer(float height)
	{
		_heightPlayer = height;
	}

	public void ChangeThrowShurikens(TYPE_SHURIKEN type)
	{
		_type = type;
	}

	private void PreTwistterAnimation()
	{
		_behaviorController.SetTriggerAnimator("PreTwistter");
	}

	private void PrepareAttackTargetAnimation()
	{
		_behaviorController.SetTriggerAnimator("ShootingShuriken");
	}

	private void ResetChargeAttackAnimation()
	{
		_behaviorController.ResetTriggerAnimator("ShootingShuriken");
	}

	private void Update()
	{
		if (IsDragonAlive())
		{
			switch (_state)
			{
			case STATE.DELAY_BEFORE_ROTATION:
				DelayBeforeRotation();
				break;
			case STATE.FREEZE_CONSTRAINS:
				FreezeConstrainsFrame();
				break;
			case STATE.LOOK_AT_PLAYER:
				break;
			}
		}
	}

	private void LoadParticleCharge(bool enabledParticle, float lifeTime)
	{
		if (enabledParticle)
		{
			Particle.startLifetime = lifeTime;
			Particle.Simulate(0f, true, true);
			Particle.Stop(true);
			Particle.Clear(true);
			Particle.Play(true);
		}
		else
		{
			Particle.Stop();
		}
	}

	private bool IsDragonAlive()
	{
		return _player.IsValidDragon() && !_player.GetDragon().GetLifePlayer().Dead;
	}

	private void FixedUpdate()
	{
		switch (_state)
		{
		case STATE.LOOK_AT_PLAYER:
			LookAtPlayer();
			break;
		case STATE.PRE_THROW_SHURIKEN:
			DelayBeforeThrowShurikenLookAtPlayer();
			break;
		case STATE.ROTATION_UP:
			RotationAccel();
			break;
		case STATE.ROTATION_DELAY:
			RotationWaitingThrowShuriken();
			break;
		case STATE.THROW_SHURIKEN:
			if (IsDragonAlive())
			{
				ThrowShurikens();
			}
			break;
		case STATE.ROTATION_DELAY_BETWEEN_SHURIKEN:
			if (IsDragonAlive())
			{
				RotationDelayBetweenShuriken();
			}
			break;
		case STATE.ROTATION_DOWN:
			RotationBrake();
			break;
		case STATE.ROTATION_DELAY_WAVES:
			if (IsDragonAlive())
			{
				DelayBetweenWaves();
			}
			break;
		case STATE.FREEZE_CONSTRAINS:
			break;
		}
	}

	private void LookAtPlayer()
	{
		_deltaTime += Time.deltaTime;
		Rotating(0.5f);
		if (_deltaTime >= 0.5f)
		{
			_rigidBody.MovePosition(_endPositionLookAt);
			_deltaTime = 0f;
			_state = STATE.FREEZE_CONSTRAINS;
			_maxWaves = ((_type != TYPE_SHURIKEN.CIRCLE) ? _wavesFollowingPlayer : _waves);
			_maxShurikens = ((_type != TYPE_SHURIKEN.CIRCLE) ? _numberShurikenFollowingPlayer : _numberShuriken);
			_delayShurikens = ((_type != TYPE_SHURIKEN.CIRCLE) ? _delayBetweenShurikensFollowingPlayer : _delayBetweenShurikens);
		}
		else
		{
			Vector3 position = Vector3.Lerp(_startPositionLookAt, _endPositionLookAt, HelperEaseCurves.GetLerpEaseIn(_deltaTime, 0.5f));
			position += Mathf.Sin((float)Math.PI * HelperEaseCurves.GetLerpExponential(_deltaTime, 0.5f)) * 2f * Vector3.up;
			_rigidBody.MovePosition(position);
		}
	}

	private void FreezeConstrainsFrame()
	{
		_state = STATE.DELAY_BEFORE_ROTATION;
		LookAtPlayerShurikenAnimation(true);
		FreezeContrains((RigidbodyConstraints)84);
	}

	private void FreezeContrains(RigidbodyConstraints constrains)
	{
		if (_rigidBody != null)
		{
			_rigidBody.constraints = constrains;
		}
	}

	private void Rotating(float maxTime)
	{
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector = vector.normalized;
		Vector3 eulerAngles = Quaternion.Lerp(_rigidBody.rotation, Quaternion.LookRotation(vector), _deltaTime / maxTime).eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		_rigidBody.MoveRotation(Quaternion.Euler(eulerAngles));
	}

	private void CheckAnimationTrigger(float maxTime)
	{
		if (!_animationTriggered && _deltaTime >= maxTime * 0.8f)
		{
			_animationTriggered = true;
			PrepareAttackTargetAnimation();
		}
	}

	private void ResetAnimationTriggerPreShoot()
	{
		_animationTriggered = false;
	}

	private void DelayBeforeRotation()
	{
		_deltaTime += Time.deltaTime;
		CheckAnimationTrigger(_delayBeforeRotation);
		if (_deltaTime >= _delayBeforeRotation)
		{
			TwisterAnimation(true);
			ResetAnimationTriggerPreShoot();
			_state = ((_type != TYPE_SHURIKEN.CIRCLE) ? STATE.PRE_THROW_SHURIKEN : STATE.ROTATION_UP);
			_deltaTime = 0f;
			_animationTriggered = false;
			if (_state == STATE.ROTATION_UP)
			{
				LoadParticleCharge(true, _timeRotatingBeforeThrowShuriken + _timeRotatingBeforeThrowShuriken / 4f);
				MasterAudio.PlaySoundAndForget("BossShuriknWhirl");
			}
		}
		if (_type == TYPE_SHURIKEN.CONSECUTIVE)
		{
			LookAtPlayerWalking();
		}
	}

	private void DelayBeforeThrowShurikenLookAtPlayer()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 0.5f)
		{
			_deltaTime = 0f;
			_state = STATE.THROW_SHURIKEN;
			CalculateForward();
			ResetChargeAttackAnimation();
		}
	}

	private void LookAtPlayerWalking()
	{
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector = vector.normalized;
		_rigidBody.MoveRotation(Quaternion.Lerp(_rigidBody.rotation, Quaternion.LookRotation(vector), 0.9f));
	}

	private void TwisterAnimation(bool enabledAnimation)
	{
		_behaviorController.SetBoolAnimator("twistter", enabledAnimation);
	}

	private void LookAtPlayerShurikenAnimation(bool enabledAnimation)
	{
		_behaviorController.SetBoolAnimator("LookAtShooting", enabledAnimation);
	}

	private void RotationAccel()
	{
		if (_angularAccel < 1f)
		{
			_angularAccel += Time.deltaTime * 2f;
			_angularAccel = Mathf.Min(_angularAccel, 1f);
		}
		Rotation();
		if (_angularAccel >= 1f)
		{
			_state = STATE.ROTATION_DELAY;
		}
	}

	private void RotationWaitingThrowShuriken()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timeRotatingBeforeThrowShuriken)
		{
			_deltaTime = 0f;
			_state = STATE.THROW_SHURIKEN;
			CalculateForward();
			LoadParticleCharge(false, 0f);
			_maxWaves = ((_type != TYPE_SHURIKEN.CIRCLE) ? _wavesFollowingPlayer : _waves);
			_maxShurikens = ((_type != TYPE_SHURIKEN.CIRCLE) ? _numberShurikenFollowingPlayer : _numberShuriken);
			_delayShurikens = ((_type != TYPE_SHURIKEN.CIRCLE) ? _delayBetweenShurikensFollowingPlayer : _delayBetweenShurikens);
		}
		Rotation();
	}

	private void CalculateForward()
	{
		Vector3 vector = ((!_player.GetDragon().IsGrounded || !(_player.GetDragon().DragonMovementController.GetMovementVector().magnitude > 0f)) ? _player.GetDragon().transform.position : (_player.GetDragon().transform.position + _player.GetDragon().transform.forward * 1.5f));
		_forwardDirection = vector - base.transform.position;
		_forwardDirection.y = 0f;
		_forwardDirection = _forwardDirection.normalized;
	}

	private void ThrowShurikens()
	{
		_deltaTime = 0f;
		if (_delayShurikens == 0f)
		{
			ThrowAllShurikens();
		}
		else
		{
			MasterAudio.PlaySoundAndForget("GPEShuriknSpawn");
			ThrowShuriken();
		}
		_deltaTime = 0f;
		_currentNumShurikenSpawned++;
		if (_currentNumShurikenSpawned >= _maxShurikens)
		{
			_currentWaves++;
			_currentNumShurikenSpawned = 0;
			if (_currentWaves >= _maxWaves)
			{
				_state = STATE.ROTATION_DOWN;
				LookAtPlayerShurikenAnimation(false);
			}
			else
			{
				_state = STATE.ROTATION_DELAY_WAVES;
				_delayWaves = ((_type != TYPE_SHURIKEN.CIRCLE) ? _delayBetweenWavesFollowingPlayer : _delayBetweenWaves);
				if (_type == TYPE_SHURIKEN.CIRCLE)
				{
					LoadParticleCharge(true, _delayBetweenWaves);
				}
			}
		}
		else
		{
			_state = STATE.ROTATION_DELAY_BETWEEN_SHURIKEN;
		}
		if (_type == TYPE_SHURIKEN.CIRCLE)
		{
			Rotation();
		}
		else
		{
			LookAtPlayerWalking();
		}
	}

	public bool SpawnShuriken(int maxShurikens, string nameProjectile)
	{
		nameProjectile = ResourcesFolderPathHelper.GetFullPath(nameProjectile, ResourcesFolderPathHelper.PROJECTILES);
		GenericProjectile component = (UnityEngine.Object.Instantiate(Resources.Load(nameProjectile), base.transform.position - Vector3.up * 1000f, Quaternion.identity) as GameObject).GetComponent<GenericProjectile>();
		component.gameObject.SetActive(false);
		_projectilesUnused.Add(component);
		return _projectilesUnused.Count < maxShurikens;
	}

	private void DelayBetweenWaves()
	{
		_deltaTime += Time.deltaTime;
		CheckAnimationTrigger(_delayWaves);
		if (_deltaTime >= _delayWaves)
		{
			_deltaTime = 0f;
			_state = ((_type != TYPE_SHURIKEN.CIRCLE) ? STATE.PRE_THROW_SHURIKEN : STATE.THROW_SHURIKEN);
			ResetAnimationTriggerPreShoot();
			if (_type == TYPE_SHURIKEN.CIRCLE)
			{
				LoadParticleCharge(false, 0f);
			}
			_currentNumShurikenSpawned = 0;
			CalculateForward();
		}
		if (_type == TYPE_SHURIKEN.CIRCLE)
		{
			Rotation();
		}
		else
		{
			LookAtPlayerWalking();
		}
	}

	private GenericProjectile GetShuriken()
	{
		GenericProjectile genericProjectile = null;
		if (_projectilesUnused.Count > 0)
		{
			genericProjectile = _projectilesUnused[0];
			_projectilesUnused.Remove(genericProjectile);
			genericProjectile.gameObject.SetActive(true);
		}
		else
		{
			string fullPath = ResourcesFolderPathHelper.GetFullPath(_nameProjectile, ResourcesFolderPathHelper.PROJECTILES);
			genericProjectile = (UnityEngine.Object.Instantiate(Resources.Load(fullPath)) as GameObject).GetComponent<GenericProjectile>();
		}
		_projectilesInUse.Add(genericProjectile);
		return genericProjectile;
	}

	private void UnusedShuriken(GenericProjectile projectile)
	{
		_projectilesUnused.Add(projectile);
		projectile.gameObject.SetActive(false);
	}

	private void ThrowShuriken()
	{
		GenericProjectile shuriken = GetShuriken();
		Vector3 position = base.transform.position;
		position.y = _heightPlayer + 0.4f;
		shuriken.SetPosition(Quaternion.identity, position);
		shuriken.AliveTime = _lifeTimeShuriken;
		shuriken.Speed = _velocityShurikens;
		shuriken.SetCallbackFinish(UnusedShuriken);
		shuriken.EulerRotation = Vector3.up * 720f;
		shuriken.DelayToAppearShadow = 0.01f;
		if (_type == TYPE_SHURIKEN.CIRCLE)
		{
			float angle = 360f * ((float)_currentNumShurikenSpawned / (float)_numberShuriken);
			shuriken.Direction = Quaternion.AngleAxis(angle, Vector3.up) * _forwardDirection;
			return;
		}
		Vector3 vector = ((!_player.GetDragon().IsGrounded || !(_player.GetDragon().DragonMovementController.GetMovementVector().magnitude > 0f)) ? _player.GetDragon().transform.position : (_player.GetDragon().transform.position + _player.GetDragon().transform.forward * 1.5f));
		Vector3 vector2 = vector - base.transform.position;
		vector2.y = 0f;
		vector2 = vector2.normalized;
		shuriken.Direction = vector2;
	}

	private void ThrowAllShurikens()
	{
		MasterAudio.PlaySoundAndForget("GPEShuriknSpawn");
		for (int i = 0; i < _numberShuriken; i++)
		{
			ThrowShuriken();
			_currentNumShurikenSpawned++;
		}
	}

	private void Rotation()
	{
		Quaternion quaternion = Quaternion.Euler(Vector3.down * 720f * _angularAccel * Time.deltaTime);
		_rigidBody.MoveRotation(_rigidBody.rotation * quaternion);
	}

	private void RotationDelayBetweenShuriken()
	{
		_deltaTime += Time.deltaTime;
		CheckAnimationTrigger(_delayShurikens);
		if (_deltaTime >= _delayShurikens)
		{
			_deltaTime = 0f;
			_state = ((_type != TYPE_SHURIKEN.CIRCLE) ? STATE.PRE_THROW_SHURIKEN : STATE.THROW_SHURIKEN);
			ResetAnimationTriggerPreShoot();
		}
		if (_type == TYPE_SHURIKEN.CIRCLE)
		{
			Rotation();
		}
		else
		{
			LookAtPlayerWalking();
		}
	}

	private void RotationBrake()
	{
		_deltaTime += Time.deltaTime;
		if (_angularAccel > 0f)
		{
			_angularAccel -= Time.deltaTime * 2f;
			_angularAccel = Mathf.Max(_angularAccel, 0f);
		}
		Rotation();
		if (_angularAccel <= 0f)
		{
			TwisterAnimation(false);
			ConfigureLookAtPlayer();
		}
	}

	private void ConfigureLookAtPlayer()
	{
		_state = STATE.NONE;
		_deltaTime = 0f;
		if (_callbackEndState != null)
		{
			_callbackEndState();
		}
	}
}
