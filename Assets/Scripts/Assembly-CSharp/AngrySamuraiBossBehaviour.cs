using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngrySamuraiBossBehaviour : EnemyBehavior
{
	private enum STATE
	{
		NONE = 0,
		LOOK_AT_PLAYER = 1,
		FREEZE_CONSTRAINS = 2,
		CHARGING = 3,
		CHARGE = 4
	}

	private const float kTimeToDestroyParticle = 2f;

	private const float kOffsetHeightParticle = 0.1f;

	private const float kHeight = 2f;

	private const float kOffsetRaycastFloor = 2f;

	private const float kElasticityLookAt = 6.2f;

	private const float kTimeShake = 0.2f;

	private const float kScalarMovementCamera = 0.4f;

	private const float kOffsetMovementLookAt = 0f;

	private const float kMaxTimeAudioSteps = 0.33f;

	private const float kMinSpeedToMakeSound = 0.5f;

	private float _accelTime;

	private float _chaseSpeed = 2f;

	private float _prechargeTime = 2f;

	private float _timeToLookAtPlayer = 2f;

	private float _maxRotation = 5f;

	private float _timeFollowPlayer = 3f;

	private float _deltaTimeFollowingPlayer;

	private float _deltaTime;

	private float _deltaTimeStepsAudio;

	private Vector3 _startPositionLookAt = Vector3.zero;

	private Vector3 _endPositionLookAt = Vector3.zero;

	protected float _timeCounter;

	private Rigidbody _rigidBody;

	private Action _callbackHitWall;

	private STATE _state;

	private bool IsEnemyPaused
	{
		get
		{
			return IGameController.GameTimeScale == 0f;
		}
	}

	private void Start()
	{
		if (!_rigidBody)
		{
			_rigidBody = GetComponent<Rigidbody>();
		}
	}

	public void SetParameters(float accelTime, float chaseSpeed, float maxRotation, float timeFollowPlayer, float prechargeTime, float timeToLookAtPlayer, Action callbackHitWall)
	{
		_accelTime = accelTime;
		_chaseSpeed = chaseSpeed;
		_maxRotation = maxRotation;
		_timeFollowPlayer = timeFollowPlayer;
		_callbackHitWall = callbackHitWall;
		_timeToLookAtPlayer = timeToLookAtPlayer;
		_prechargeTime = prechargeTime;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_timeCounter = 0f;
		if (_baseEnemy.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-ninja");
		}
		Idle();
	}

	public void SetParameters(float accelTime, float chaseSpeed)
	{
		_accelTime = accelTime;
		_chaseSpeed = chaseSpeed;
	}

	public void ResetState()
	{
		if (!_rigidBody)
		{
			_rigidBody = GetComponent<Rigidbody>();
		}
		_timeCounter = 0f;
		_deltaTimeFollowingPlayer = 0f;
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector = vector.normalized;
		_movement = vector * CurrentSpeed();
		_state = STATE.LOOK_AT_PLAYER;
		LookAtTarget(true);
		MasterAudio.PlaySoundAndForget("BossLookAtPlayer");
		Vector3 vector2 = _player.GetDragon().transform.position - base.transform.position;
		vector2.y = 0f;
		vector2 = vector2.normalized;
		_startPositionLookAt = base.transform.position;
		_endPositionLookAt = _startPositionLookAt + vector2 * 0f;
		_endPositionLookAt.y = _startPositionLookAt.y;
		FreezeContrains((RigidbodyConstraints)80);
	}

	public override float GetSpeed()
	{
		return CurrentSpeed();
	}

	protected float CurrentSpeed()
	{
		float num = 1f;
		if (_timeCounter < _accelTime)
		{
			num = Mathf.Lerp(0f, 1f, _timeCounter / _accelTime * (_timeCounter / _accelTime));
		}
		return _chaseSpeed * num;
	}

	private void UpdateMovement()
	{
		if (_player != null && !(_player.GetDragon() == null))
		{
			_deltaTimeFollowingPlayer += Time.deltaTime;
			if (_deltaTimeFollowingPlayer >= _timeFollowPlayer)
			{
				UpdateRotationForward();
			}
			else
			{
				UpdateRotationFollowPlayer();
			}
		}
	}

	private bool IsDragonAlive()
	{
		return _player.IsValidDragon() && !_player.GetDragon().GetLifePlayer().Dead;
	}

	private void UpdateRotationForward()
	{
		Vector3 forward = base.transform.forward;
		_movement = forward * CurrentSpeed();
	}

	private void UpdateRotationFollowPlayer()
	{
		Vector3 movement = _movement;
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector.Normalize();
		float num = Vector3.Angle(movement, vector);
		if (num > _maxRotation)
		{
			_movement = Vector3.Lerp(movement.normalized, vector, _maxRotation / num).normalized * CurrentSpeed();
		}
		else
		{
			_movement = vector * CurrentSpeed();
		}
	}

	private void ForceRotation()
	{
		Vector3 eulerAngles = _rigidBody.transform.rotation.eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		_rigidBody.MoveRotation(Quaternion.Euler(eulerAngles));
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

	private void FixedUpdate()
	{
		switch (_state)
		{
		case STATE.CHARGE:
			Following();
			ForceRotation();
			break;
		case STATE.LOOK_AT_PLAYER:
			LookAtPlayer();
			break;
		case STATE.FREEZE_CONSTRAINS:
			FreezeConstrainsFrame();
			break;
		case STATE.CHARGING:
			Charging();
			break;
		}
	}

	private void Idle()
	{
		_behaviorController.SetFloatAnimator("speed", 0f);
	}

	private void Charge()
	{
		_behaviorController.SetFloatAnimator("speed", _behaviorController.GetSpeed());
	}

	private void ChargingAnimation()
	{
		_behaviorController.SetTriggerAnimator("PreCharge");
	}

	private void LookAtTarget(bool enabled)
	{
		_behaviorController.SetBoolAnimator("LookAt", enabled);
	}

	private void CollideWall()
	{
		_behaviorController.SetTriggerAnimator("Collide");
	}

	private void Update()
	{
		STATE state = _state;
		if (state == STATE.CHARGE)
		{
			UpdateAudioSteps();
		}
	}

	private void UpdateAudioSteps()
	{
		_deltaTimeStepsAudio += Time.deltaTime;
		if (_deltaTimeStepsAudio >= 0.33f && GetSpeed() > 0.5f)
		{
			_deltaTimeStepsAudio = 0f;
			MasterAudio.PlaySoundAndForget("BossWalk");
		}
	}

	private void LookAtPlayer()
	{
		_deltaTime += Time.deltaTime;
		Rotating(_timeToLookAtPlayer);
		if (_deltaTime >= _timeToLookAtPlayer)
		{
			_rigidBody.MovePosition(_endPositionLookAt);
			_deltaTime = 0f;
			_state = STATE.FREEZE_CONSTRAINS;
		}
		else
		{
			Vector3 position = Vector3.Lerp(_startPositionLookAt, _endPositionLookAt, HelperEaseCurves.GetLerpEaseIn(_deltaTime, _timeToLookAtPlayer));
			position += Mathf.Sin((float)Math.PI * HelperEaseCurves.GetLerpExponential(_deltaTime, _timeToLookAtPlayer)) * 2f * Vector3.up;
			_rigidBody.MovePosition(position);
		}
	}

	private void FreezeConstrainsFrame()
	{
		FreezeContrains((RigidbodyConstraints)84);
		_state = STATE.CHARGING;
		LookAtTarget(false);
		ChargingAnimation();
	}

	private void FreezeContrains(RigidbodyConstraints constrains)
	{
		_rigidBody.constraints = constrains;
	}

	private void Charging()
	{
		_deltaTime += Time.deltaTime;
		Rotating(_prechargeTime);
		if (_deltaTime >= _prechargeTime)
		{
			_deltaTime = 0f;
			_state = STATE.CHARGE;
		}
	}

	private void SpawnParticleSpash()
	{
		UnityEngine.Object.Destroy(ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PARTICLE_SMASH, base.transform.position + Vector3.up * 0.1f), 2f);
	}

	private void Following()
	{
		if (_baseEnemy == null) _baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		Vector3 andResetExternalMovement = (_baseEnemy != null) ? _baseEnemy.GetAndResetExternalMovement() : Vector3.zero;
		Charge();
		if (!IsEnemyPaused)
		{
			UpdateMovement();
			andResetExternalMovement += _movement * Time.deltaTime * _baseEnemy.GetSpeedModifierFactor();
			_timeCounter += Time.deltaTime;
			if (PhysicsHelper.HaveTurnAroundByWall(base.transform, 2f))
			{
				SpawnParticleSpash();
				MasterAudio.PlaySoundAndForget("BossDizzy");
				MasterAudio.PlaySoundAndForget("BossEp9Stampede");
				CollideWall();
				if ((bool)CameraController.Instance)
				{
					CameraController.Instance.Shake(0.2f, Vector3.one * 0.4f, false);
				}
				Idle();
				if (_callbackHitWall != null)
				{
					_callbackHitWall();
				}
			}
		}
		_baseEnemy.LookAtDirectionLerp(_behaviorController.GetFrameOrientation(), Time.deltaTime * 6.2f);
		_rigidBody.MovePosition(_rigidBody.position + andResetExternalMovement);
	}
}
