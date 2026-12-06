using System;
using UnityEngine;

public class MoonBossActive : EnemyBehavior
{
	private enum STATE
	{
		NONE = 0,
		HIT = 1,
		DELAY = 2,
		PUT_ARM = 3,
		PREPARE_DASH = 4,
		DASHING = 5,
		FINISH_DASH = 6,
		CHECK_BOOLEAN_DASH = 7,
		WAIT = 8,
		LOOK_AT = 9,
		THROW_SWORD = 10
	}

	private const float kOffsetBoneHand = 0.78f;

	private const float kTimePutWeapon = 0.5f;

	private const float kFactorLerp = 6.25f;

	private const float kTimeToThrowSword = 1f;

	private const float kNormalSpeed = 1f;

	private const float kTimeAnimationAttack = 5.6f;

	private const float kHitTime = 2f;

	private const float kHeightSword = 20f;

	private const float kTimeInitAnimationStick = 0.5f;

	private const float kMaxDistanceContinueDragon = 5f;

	private const float kLookAtCenter = 1.2f;

	private const float kMaxDegreesRotation = 45f;

	public GameObject Weapon;

	public GameObject BoneHead;

	public GameObject BoneHand;

	private bool _forceCleanAction;

	private float _timeDash;

	private int _numberDashes = 1;

	private float _timeBetweenDashes = 1f;

	private float _delayDash;

	private float _deltaTime;

	private int _currentDashes;

	private STATE _state;

	private Action _changeStateToPassiveCallback;

	private Rigidbody _rigidBody;

	private Quaternion _initRotation = Quaternion.identity;

	private Quaternion _startRotation = Quaternion.identity;

	private Collider _weaponCollider;

	private bool _firstSet = true;

	private void Start()
	{
		if (!_rigidBody)
		{
			_rigidBody = GetComponent<Rigidbody>();
		}
		_weaponCollider = GetComponentInChildren<BoxCollider>();
	}

	public void InitParameters(float timeDash, int numberDashes, float timeBetweenDashes, float delayDash, Action changeStateToPassiveCallback)
	{
		_changeStateToPassiveCallback = changeStateToPassiveCallback;
		_timeDash = timeDash;
		_numberDashes = numberDashes;
		_timeBetweenDashes = timeBetweenDashes;
		_delayDash = delayDash;
		if (_firstSet)
		{
			_firstSet = false;
			_initRotation = base.transform.rotation;
		}
	}

	public void DisableCollider()
	{
		if (_weaponCollider != null)
		{
			_weaponCollider.enabled = false;
		}
	}

	public void EnableCollider()
	{
		if (_weaponCollider != null)
		{
			_weaponCollider.enabled = true;
		}
	}

	public void ResetState(bool hit)
	{
		ResetAsteroid();
		if (hit)
		{
			_state = STATE.HIT;
		}
		else
		{
			_state = STATE.PUT_ARM;
			SetAnimatorInitAttack();
			_startRotation = base.transform.rotation;
		}
		_currentDashes = 0;
		_deltaTime = 0f;
	}

	private void SetAnimatorInitAttack()
	{
		_behaviorController.SetBoolAnimator("DASHING", true);
		_behaviorController.SetTriggerAnimator("STICK_START");
	}

	private void DeattachWeapon()
	{
		_behaviorController.SetBoolAnimator("DASHING", false);
		_behaviorController.SetTriggerAnimator("FORCE_IDLE");
		Weapon.transform.SetParent(null);
	}

	public void PutWeaponInHand()
	{
		Weapon.transform.SetParent(BoneHand.transform);
		Weapon.transform.localPosition = Vector3.zero + Vector3.right * 0.78f;
		Weapon.transform.localRotation = Quaternion.identity;
	}

	public void PutWeaponInHead()
	{
		Weapon.transform.SetParent(BoneHead.transform);
		Weapon.transform.localPosition = Vector3.zero;
		Weapon.transform.localRotation = Quaternion.identity;
	}

	private void ResetAsteroid()
	{
		_behaviorController.ResetTriggerAnimator("ASTEROIDS");
	}

	public void CleanAction()
	{
		_state = STATE.FINISH_DASH;
		_currentDashes = _numberDashes;
		_forceCleanAction = true;
	}

	private void Update()
	{
		UpdateStates();
	}

	private void UpdateStates()
	{
		switch (_state)
		{
		case STATE.HIT:
			HitState();
			break;
		case STATE.PUT_ARM:
			DelayPuttingArm();
			break;
		case STATE.DELAY:
			DelayState();
			break;
		case STATE.DASHING:
			DashingState();
			break;
		case STATE.FINISH_DASH:
			FinishDashState();
			break;
		case STATE.PREPARE_DASH:
			PrepareDashState();
			break;
		case STATE.WAIT:
			WaitState();
			break;
		case STATE.LOOK_AT:
			LookAt();
			break;
		case STATE.THROW_SWORD:
			ThrowingSword();
			break;
		case STATE.CHECK_BOOLEAN_DASH:
			break;
		}
	}

	private void DelayPuttingArm()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 0.5f)
		{
			_state = STATE.DELAY;
		}
		else
		{
			_rigidBody.MoveRotation(Quaternion.Slerp(_startRotation, _initRotation, HelperEaseCurves.GetLerpEaseOut(_deltaTime, _delayDash)));
		}
	}

	private void ThrowingSword()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime > 1f)
		{
			_state = STATE.LOOK_AT;
			_deltaTime = 0f;
			PutWeaponInHead();
		}
		else
		{
			Weapon.transform.position = Vector3.Lerp(BoneHand.transform.position, BoneHead.transform.position, HelperEaseCurves.GetLerpEaseOut(_deltaTime, 1f)) + Mathf.Sin((float)Math.PI * HelperEaseCurves.GetLerpEaseOut(_deltaTime, 1f)) * 20f * Vector3.up;
			Weapon.transform.rotation = Quaternion.Slerp(Weapon.transform.rotation, BoneHead.transform.rotation, 6.25f * Time.deltaTime);
		}
	}

	private void LookAt()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 1.2f)
		{
			_deltaTime = 0f;
			_state = STATE.NONE;
			if (_changeStateToPassiveCallback != null)
			{
				_changeStateToPassiveCallback();
			}
		}
		_rigidBody.MoveRotation(Quaternion.Slerp(_rigidBody.rotation, _initRotation, 0.9f));
	}

	private void HitState()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 2f)
		{
			_deltaTime = 0f;
			_state = STATE.PUT_ARM;
			SetAnimatorInitAttack();
		}
		_startRotation = base.transform.rotation;
	}

	public void SetSpeed()
	{
		_behaviorController.SetSpeedAnimator(5.6f / (_timeDash - 0.5f));
	}

	public void SetInitSpeed()
	{
		_behaviorController.SetSpeedAnimator(1f);
	}

	public void FinishAnimation()
	{
		_behaviorController.SetBoolAnimator("DASHING", false);
	}

	public bool CanFinishAnimation()
	{
		return _behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active && _currentDashes >= _numberDashes;
	}

	public void IncrementDash()
	{
		_currentDashes++;
	}

	private void DelayState()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _delayDash)
		{
			_deltaTime = 0f;
			_state = STATE.PREPARE_DASH;
			_rigidBody.MoveRotation(_initRotation);
		}
		else
		{
			_rigidBody.MoveRotation(Quaternion.Slerp(_startRotation, _initRotation, HelperEaseCurves.GetLerpEaseOut(_deltaTime, _delayDash)));
		}
	}

	private void DashingState()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timeDash - 0.5f)
		{
			_deltaTime = 0f;
			_state = STATE.FINISH_DASH;
		}
	}

	private void FinishDashState()
	{
		if (_currentDashes >= _numberDashes)
		{
			_currentDashes = 0;
			if (!_forceCleanAction)
			{
				_state = STATE.LOOK_AT;
			}
			else
			{
				_state = STATE.THROW_SWORD;
				DeattachWeapon();
			}
			_forceCleanAction = false;
		}
		else if (_timeBetweenDashes > 0f)
		{
			_state = STATE.WAIT;
		}
		else
		{
			_deltaTime = 0f;
			_state = STATE.PREPARE_DASH;
		}
		_deltaTime = 0f;
	}

	private void PrepareDashState()
	{
		_state = STATE.DASHING;
	}

	private void WaitState()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timeBetweenDashes)
		{
			_deltaTime = 0f;
			_state = STATE.PREPARE_DASH;
		}
	}
}
