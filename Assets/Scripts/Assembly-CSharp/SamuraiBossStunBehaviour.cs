using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class SamuraiBossStunBehaviour : EnemyBehavior
{
	private enum STATE
	{
		NONE = 0,
		STUNNED = 1,
		ROTATING = 2,
		DELAY_BY_HIT = 3,
		DELAY_ANIMATION = 4,
		JUMPING = 5,
		FREEZE_CONSTRAINS = 6
	}

	public delegate void CallbackRecoverStun(bool followPlayer);

	private const float kMaxRotationJump = 360f;

	private const float kTimeToDestroyParticle = 2f;

	private const float kOffsetHeightParticle = 0.1f;

	private const float kHeightParticle = 3.5f;

	private const float kTimeShake = 0.2f;

	private const float kScalarMovementCamera = 0.4f;

	private const float kOffsetMovementLookAt = 2f;

	private const float kRelativeErrorHeight = 0.05f;

	private const float kDelayByHit = 2f;

	private const float kHeight = 5f;

	private const float kDelayAnimation = 0.5f;

	private float _timeStunned = 3f;

	private float _deltaTime;

	private float _timeToJump = 3f;

	private float _timeRotationToPoint = 3f;

	private bool _continueFollowPlayer = true;

	private float _heightInPlane;

	private Vector3 _endPositionLookAt = Vector3.zero;

	private Vector3 _startPositionLookAt = Vector3.zero;

	private Vector3 _endPoint = Vector3.zero;

	private Vector3 _startPoint = Vector3.zero;

	private Quaternion _startRotation = Quaternion.identity;

	private Quaternion _endRotation = Quaternion.identity;

	private STATE _state;

	private Rigidbody _rigidBody;

	private GameObject _particles;

	private CallbackRecoverStun _callbackEndStun;

	private SamuraiBoss.SetInvulnerableCallback _callbackInvulnerable;

	private Action _callbackCheckPlayer;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_rigidBody = GetComponent<Rigidbody>();
	}

	public void SetParameters(float timeStunned, float timeToJump, float timeRotationToPoint, Vector3 endPoint, CallbackRecoverStun callbackEndStun, SamuraiBoss.SetInvulnerableCallback callbackInvulnerable, Action checkPlayerCallback)
	{
		_timeStunned = timeStunned;
		_endPoint = endPoint;
		_callbackEndStun = callbackEndStun;
		_timeToJump = timeToJump;
		_timeRotationToPoint = timeRotationToPoint;
		_callbackInvulnerable = callbackInvulnerable;
		_callbackCheckPlayer = checkPlayerCallback;
	}

	public void ResetState()
	{
		_deltaTime = 0f;
		_startPoint = base.transform.position;
		_state = STATE.STUNNED;
		WakeUp(false);
		if (_particles == null)
		{
			_particles = UnityEngine.Object.Instantiate(Resources.Load("PFX_Stunned"), base.transform.position + base.transform.up * 3.5f, Quaternion.LookRotation(Vector3.up)) as GameObject;
		}
		else
		{
			_particles.gameObject.SetActive(true);
		}
		_particles.transform.parent = base.transform;
		_continueFollowPlayer = true;
		_heightInPlane = base.transform.position.y;
	}

	public void Hit(Vector3 targetPoint)
	{
		_endPoint = targetPoint;
		_continueFollowPlayer = false;
		_startPoint = base.transform.position;
		_deltaTime = 0f;
		_state = STATE.DELAY_BY_HIT;
		HitAnimation();
		if (_particles != null)
		{
			_particles.gameObject.SetActive(false);
		}
	}

	private void HitAnimation()
	{
		_behaviorController.SetTriggerAnimator("Hit");
		_behaviorController.ResetTriggerAnimator("Collide");
		WakeUp(false);
	}

	private void RestoreHitAnimation()
	{
		_behaviorController.SetBoolAnimator("Hit", false);
	}

	private void WakeUp(bool enabled)
	{
		_behaviorController.SetBoolAnimator("WakeUp", enabled);
	}

	private void Update()
	{
		switch (_state)
		{
		case STATE.STUNNED:
			Stunned();
			break;
		case STATE.DELAY_BY_HIT:
			DelayByHit();
			break;
		case STATE.DELAY_ANIMATION:
			DelayJumping();
			break;
		case STATE.FREEZE_CONSTRAINS:
			FreezeContrains();
			break;
		case STATE.ROTATING:
		case STATE.JUMPING:
			break;
		}
	}

	private bool IsDragonAlive()
	{
		return _player.IsValidDragon() && !_player.GetDragon().GetLifePlayer().Dead;
	}

	private void DelayByHit()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 2f)
		{
			RestoreHitAnimation();
			_deltaTime = 0f;
			PrepareToRotate();
		}
	}

	private void LookAtTarget(bool enabled)
	{
		_behaviorController.SetBoolAnimator("LookAt", enabled);
	}

	private void JumpAnimation(bool enabled)
	{
		_behaviorController.SetBoolAnimator("JumpIn", enabled);
	}

	private void FixedUpdate()
	{
		switch (_state)
		{
		case STATE.ROTATING:
			Rotating();
			break;
		case STATE.JUMPING:
			if (IsDragonAlive())
			{
				Jumping();
			}
			break;
		case STATE.DELAY_BY_HIT:
		case STATE.DELAY_ANIMATION:
			break;
		}
	}

	private void FreezeContrains(RigidbodyConstraints constrains)
	{
		_rigidBody.constraints = constrains;
	}

	private void RecoverStunned()
	{
		if (_particles != null)
		{
			_particles.gameObject.SetActive(false);
		}
		PrepareToRotate();
	}

	private void Stunned()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timeStunned)
		{
			if (_callbackInvulnerable != null)
			{
				_callbackInvulnerable(true);
			}
			WakeUp(true);
			RecoverStunned();
		}
	}

	public void UnregisterCallbacks()
	{
		_callbackInvulnerable = null;
		_callbackCheckPlayer = null;
	}

	private void PrepareToRotate()
	{
		if (_callbackInvulnerable != null)
		{
			_callbackInvulnerable(true);
		}
		_state = STATE.ROTATING;
		if (_continueFollowPlayer)
		{
			Finish();
			return;
		}
		LookAtTarget(true);
		_deltaTime = 0f;
		_startRotation = base.transform.rotation;
		Vector3 zero = Vector3.zero;
		MasterAudio.PlaySoundAndForget("BossLookAtPlayer");
		FreezeContrains((RigidbodyConstraints)80);
		zero = _endPoint - base.transform.position;
		_startPositionLookAt = base.transform.position;
		zero.y = 0f;
		zero = zero.normalized;
		_endPositionLookAt = _startPositionLookAt + zero * 2f;
		_endPositionLookAt.y = _startPositionLookAt.y;
		_endRotation = Quaternion.LookRotation(zero);
	}

	private void DelayJumping()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 0.5f)
		{
			_deltaTime = 0f;
			_state = STATE.JUMPING;
			FreezeContrains(RigidbodyConstraints.FreezeRotationZ);
			MasterAudio.PlaySoundAndForget("GPBossJump");
		}
	}

	private void SpawnParticleSpash()
	{
		UnityEngine.Object.Destroy(ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PARTICLE_SMASH, base.transform.position + Vector3.up * 0.1f), 2f);
	}

	private void Jumping()
	{
		_deltaTime += Time.deltaTime;
		Vector3 zero = Vector3.zero;
		if (_deltaTime >= _timeToJump)
		{
			SpawnParticleSpash();
			zero = _endPoint;
			CameraController.Instance.Shake(0.2f, Vector3.one * 0.4f, false);
			MasterAudio.PlaySoundAndForget("GPBossStomp");
			JumpAnimation(false);
			if (_callbackCheckPlayer != null)
			{
				_callbackCheckPlayer();
			}
			UnityEngine.Object.Destroy(ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PARTICLE_SMASH, base.transform.position + Vector3.up * 0.1f), 2f);
			Vector3 eulerAngles = _rigidBody.rotation.eulerAngles;
			eulerAngles.x = (eulerAngles.z = 0f);
			_rigidBody.MoveRotation(Quaternion.Euler(eulerAngles));
			Finish();
		}
		else
		{
			RotationJump();
			zero = Vector3.Lerp(_startPoint, _endPoint, HelperEaseCurves.GetLerpEaseIn(_deltaTime, _timeToJump));
			zero += Mathf.Sin((float)Math.PI * HelperEaseCurves.GetLerpExponential(_deltaTime, _timeToJump)) * 5f * Vector3.up;
		}
		_rigidBody.MovePosition(zero);
	}

	private void RotationJump()
	{
		Quaternion quaternion = Quaternion.Euler(Vector3.right * 360f * Time.deltaTime / _timeToJump);
		_rigidBody.MoveRotation(_rigidBody.rotation * quaternion);
	}

	private void Rotating()
	{
		_deltaTime += Time.deltaTime;
		Vector3 zero = Vector3.zero;
		if (_deltaTime >= _timeRotationToPoint)
		{
			zero = _endPositionLookAt;
			LookAtTarget(false);
			if (_continueFollowPlayer)
			{
				Finish();
			}
			else
			{
				_state = STATE.DELAY_ANIMATION;
				JumpAnimation(true);
			}
			_deltaTime = 0f;
		}
		else
		{
			zero = Vector3.Lerp(_startPositionLookAt, _endPositionLookAt, HelperEaseCurves.GetLerpEaseIn(_deltaTime, _timeRotationToPoint));
			zero += Mathf.Sin((float)Math.PI * HelperEaseCurves.GetLerpExponential(_deltaTime, _timeRotationToPoint)) * 5f * Vector3.up;
			_rigidBody.MoveRotation(Quaternion.Lerp(_startRotation, _endRotation, _deltaTime / _timeRotationToPoint));
		}
		_rigidBody.MovePosition(zero);
	}

	private void CheckCorrectHeight()
	{
		Vector3 position = base.transform.position;
		if (Mathf.Abs(position.y - _heightInPlane) > 0.05f)
		{
			position.y = _heightInPlane;
			base.transform.position = position;
		}
	}

	private void FreezeContrains()
	{
		FreezeContrains((RigidbodyConstraints)84);
		CheckCorrectHeight();
		if (_callbackEndStun != null)
		{
			_callbackEndStun(_continueFollowPlayer);
		}
	}

	private void Finish()
	{
		_state = STATE.FREEZE_CONSTRAINS;
	}
}
