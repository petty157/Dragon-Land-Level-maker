using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryPenguinBossBehaviour : EnemyBehavior
{
	public enum State
	{
		NONE = 0,
		FOLLOWING = 1,
		LOOK_AT = 2,
		LOSE_FOCUS = 3,
		STUNNED = 4,
		JUMPING_PREPARING = 5,
		JUMPING_UP = 6,
		JUMPING_DOWN = 7,
		IDLE = 8,
		WAITING = 9
	}

	private const int kFirstStepBoss = 0;

	private const float kPercentageUsingJump = 0.75f;

	private const float kTimeWaitingBeforeSpawnEggs = 1f;

	private const float kLooseFocus = 0.5f;

	private const float kOffsetRaycastFloor = 0.5f;

	private const float kAngleTurnAround = 180f;

	private const float kAccelSpeedDefault = 5f;

	private const float kMaxTimePreparingJump = 1f;

	private const float kMaxTimeJumping = 0.75f;

	private const float kMaxHeightJumping = 3f;

	private const float kTimeShake = 0.2f;

	private const float kScalarMovementCamera = 0.4f;

	private const float kElasticityLookAt = 6.2f;

	private const float kMaxTimeAudioSteps = 0.33f;

	private const float kMinSpeedToMakeSound = 0.5f;

	private const float kMaxTimeIdle = 0.5f;

	private Action _callbackAfterJumping;

	private float _accelTime;

	private float _chaseSpeed = 2f;

	private float _maxRotation = 5f;

	private float _maxTimeStunned = 2f;

	protected float _timeCounter;

	private bool _resetAnimator;

	private bool _resetShake;

	private Vector3 _startPoint = Vector3.zero;

	private Vector3 _endPoint = Vector3.zero;

	private Animator _animator;

	private float _deltaTimeStepsAudio;

	private float _deltaTime;

	private Rigidbody _rigidyBody;

	private int _stepEnemy;

	private State _state;

	private State _nextState;

	private bool IsEnemyPaused
	{
		get
		{
			return IGameController.GameTimeScale == 0f;
		}
	}

	private State GetStateByStep
	{
		get
		{
			return (_stepEnemy != 0 || _chaseSpeed != 0f) ? State.FOLLOWING : State.LOOK_AT;
		}
	}

	public bool CanDestroyEggs
	{
		get
		{
			return _state == State.FOLLOWING;
		}
	}

	public State StateBoss
	{
		get
		{
			return _state;
		}
	}

	private void Start()
	{
		_rigidyBody = GetComponent<Rigidbody>();
	}

	public void SetParameters(float accelTime, float chaseSpeed, float maxRotation, float maxTimeStunned, int stepEnemy)
	{
		_accelTime = accelTime;
		_chaseSpeed = chaseSpeed;
		_maxRotation = maxRotation;
		_maxTimeStunned = maxTimeStunned;
		_stepEnemy = stepEnemy;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_timeCounter = 0f;
		_animator = GetComponentInChildren<Animator>();
		if (_baseEnemy.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-penguin");
		}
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
	}

	public void ChangeAnimation(string animation)
	{
		_animator.SetTrigger(animation);
	}

	public void ChangeStateWaiting(State newState, bool changeState)
	{
		_nextState = newState;
		_deltaTime = 0f;
		_state = State.WAITING;
	}

	private void Waiting()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 1f)
		{
			_state = _nextState;
			_deltaTime = 0f;
			_nextState = State.NONE;
			if (_state == State.JUMPING_PREPARING)
			{
				_animator.ResetTrigger("Search");
				_animator.ResetTrigger("Alive");
				_animator.SetTrigger("Jump");
			}
		}
	}

	public void SetCallbackAfterJumping(Action callbackAfterJumping)
	{
		_callbackAfterJumping = callbackAfterJumping;
	}

	private void ForceRotation()
	{
		Vector3 eulerAngles = _rigidyBody.transform.rotation.eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		_rigidyBody.MoveRotation(Quaternion.Euler(eulerAngles));
	}

	private void FixedUpdate()
	{
		switch (_state)
		{
		case State.FOLLOWING:
			Following();
			UpdateAudioSteps();
			break;
		case State.JUMPING_UP:
			UpdateJumping(true);
			break;
		case State.JUMPING_DOWN:
			UpdateJumping(false);
			break;
		case State.LOSE_FOCUS:
			LooseFocus();
			break;
		case State.LOOK_AT:
			LookAt();
			UpdateAudioSteps();
			break;
		}
		ForceRotation();
	}

	private void Update()
	{
		switch (_state)
		{
		case State.STUNNED:
			UpdateStunned();
			break;
		case State.WAITING:
			Waiting();
			break;
		case State.JUMPING_PREPARING:
			PreparingJump();
			break;
		case State.IDLE:
			Idle();
			break;
		case State.JUMPING_UP:
		case State.JUMPING_DOWN:
			break;
		}
	}

	private void Idle()
	{
		_animator.SetFloat("speed", 0f);
		_state = State.NONE;
	}

	private void LookAt()
	{
		Vector3 position = _player.GetDragon().transform.position;
		Vector3 position2 = base.transform.position;
		position.y = position2.y;
		Vector3 forward = position - position2;
		Quaternion b = Quaternion.LookRotation(forward);
		_rigidyBody.MoveRotation(Quaternion.Lerp(_rigidyBody.rotation, b, Time.deltaTime * 6.2f));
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

	private void LooseFocus()
	{
		if (_baseEnemy == null) _baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		Vector3 andResetExternalMovement = (_baseEnemy != null) ? _baseEnemy.GetAndResetExternalMovement() : Vector3.zero;
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 0.5f)
		{
			_deltaTime = 0f;
			_state = State.FOLLOWING;
		}
		else
		{
			andResetExternalMovement += _movement * Time.deltaTime * _baseEnemy.GetSpeedModifierFactor();
		}
		_baseEnemy.LookAtDirectionLerp(_behaviorController.GetFrameOrientation(), Time.deltaTime * 6.2f);
		_rigidyBody.MovePosition(_rigidyBody.position + andResetExternalMovement);
	}

	private void Following()
	{
		if (_baseEnemy == null) _baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		Vector3 andResetExternalMovement = (_baseEnemy != null) ? _baseEnemy.GetAndResetExternalMovement() : Vector3.zero;
		_animator.SetFloat("speed", _behaviorController.GetSpeed());
		if (!IsEnemyPaused)
		{
			UpdateMovement();
			andResetExternalMovement += _movement * Time.deltaTime * _baseEnemy.GetSpeedModifierFactor();
			_timeCounter += Time.deltaTime;
			if (PhysicsHelper.HaveTurnAroundBoss(base.transform))
			{
				base.transform.Rotate(Vector3.up * 180f);
				_state = State.LOSE_FOCUS;
				_deltaTime = 0f;
				_movement = -_movement;
			}
		}
		_baseEnemy.LookAtDirectionLerp(_behaviorController.GetFrameOrientation(), Time.deltaTime * 6.2f);
		_rigidyBody.MovePosition(_rigidyBody.position + andResetExternalMovement);
	}

	private void UpdateStunned()
	{
		_deltaTime += Time.deltaTime;
		if (_resetAnimator && _deltaTime >= _maxTimeStunned * 0.25f)
		{
			_resetAnimator = false;
			Shake();
		}
		else if (_resetShake && _deltaTime >= _maxTimeStunned * 0.5f)
		{
			_resetShake = false;
			Alive();
		}
		if (_deltaTime >= _maxTimeStunned)
		{
			ChangeState(State.JUMPING_PREPARING);
			_animator.SetFloat("speed", 0f);
			_deltaTime = 0f;
		}
	}

	public void Stunned()
	{
		_resetAnimator = true;
		_resetShake = true;
		_animator.SetFloat("speed", 0f);
		_animator.SetTrigger("Death");
		_deltaTime = 0f;
		ChangeState(State.STUNNED);
	}

	private void Shake()
	{
		_animator.SetTrigger("Shake");
	}

	public void Alive()
	{
		_animator.ResetTrigger("Search");
		_animator.SetTrigger("Alive");
	}

	public void ChangeState(State state)
	{
		_deltaTime = 0f;
		_state = state;
		_startPoint = _rigidyBody.position;
		_endPoint = _rigidyBody.position + Vector3.up * 3f;
		if (state == State.JUMPING_PREPARING)
		{
			_animator.SetTrigger("Jump");
		}
	}

	private void PreparingJump()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 1f)
		{
			_deltaTime = 0f;
			_state = State.JUMPING_UP;
			FreezeContrains((RigidbodyConstraints)80);
		}
	}

	private void FreezeContrains(RigidbodyConstraints constrains)
	{
		_rigidyBody.constraints = constrains;
	}

	private void UpdateJumping(bool isJumping)
	{
		_deltaTime += Time.deltaTime;
		float num = ((!isJumping) ? 0.1875f : 0.5625f);
		if (_deltaTime >= num)
		{
			if (isJumping)
			{
				_state = State.JUMPING_DOWN;
				_rigidyBody.MovePosition(_endPoint);
			}
			else
			{
				_rigidyBody.MovePosition(_startPoint);
				ChangeStateWaiting(GetStateByStep, false);
				_animator.SetTrigger("Jump_down");
				CameraController.Instance.Shake(0.2f, Vector3.one * 0.4f, false);
				MasterAudio.PlaySoundAndForget("GPBossStomp");
				UnityEngine.Object.Destroy(ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PARTICLE_SMASH, base.transform.position + Vector3.up * 0.1f), 2f);
				FreezeContrains((RigidbodyConstraints)84);
				if (_callbackAfterJumping != null)
				{
					_callbackAfterJumping();
				}
			}
			_deltaTime = 0f;
		}
		else
		{
			float t = ((!isJumping) ? HelperEaseCurves.GetLerpExponential(1f - _deltaTime / num) : HelperEaseCurves.GetLerpEaseOut(_deltaTime / num));
			_rigidyBody.MovePosition(Vector3.Lerp(_startPoint, _endPoint, t));
		}
	}
}
