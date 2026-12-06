using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonMovementControllerGlide : DragonMovementController
{
	private float kGlideCostSec = 8f;

	private float _costCounter;

	protected bool _flying;

	protected float _flyingCounter;

	protected float _distanceAcumGlide;

	protected readonly float kFlyYSpeedY = -0.6f;

	public float FlyingCounter
	{
		get
		{
			return _flyingCounter;
		}
	}

	public override bool IsFlying()
	{
		return _flying;
	}

	public override void Start()
	{
		base.Start();
		kGlideCostSec = GetSpecialSkillData().EnergyCost;
		_flying = false;
	}

	public override void Update()
	{
		base.Update();
		if (_dcc.IsGrounded)
		{
			_dcc.DistanceAcumGlideNoDying = 0f;
		}
		if (_flying)
		{
			_flyingCounter += Time.deltaTime;
			_distanceAcumGlide += Time.deltaTime * kMovementFactor;
			_dcc.DistanceAcumGlideNoDying += Time.deltaTime * kMovementFactor;
			_costCounter += Time.deltaTime;
			float num = 1f / kGlideCostSec;
			if (_costCounter > num)
			{
				base.Energy--;
				_costCounter -= num;
			}
		}
		else if (!_onAir)
		{
			_flyingCounter = 0f;
		}
	}

	public override void LateUpdate()
	{
		_dcc.SetAnimatorBool("Fly", _flying);
	}

	public override void Jump()
	{
		_flying = false;
		base.Jump();
	}

	public override void JumpInstant(float intensity)
	{
		_flying = false;
		base.JumpInstant(intensity);
	}

	protected override void ApplyInputForcesStandard()
	{
		if (_flying && !_dcc.DragonCollisionController.GetRecoil())
		{
			_desiredDirection.x *= 7f / kMovementFactor;
			_desiredDirection.z *= 7f / kMovementFactor;
			_movementVector = Vector3.Lerp(_movementVector, _desiredDirection, kMovementElasticityFly);
			_movementVector.y = kFlyYSpeedY;
			if (!_freeze)
			{
				Move();
			}
		}
		else
		{
			base.ApplyInputForcesStandard();
		}
	}

	protected override void ApplyExternalForces()
	{
		if (!_flying)
		{
			base.ApplyExternalForces();
		}
	}

	public override bool ShouldRecoverEnergy()
	{
		return !_flying;
	}

	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (_flying && (!_onAir || base.Energy <= 0))
		{
			ResetGlide();
			if (base.Energy <= 0)
			{
				NoEnergyEffect();
			}
		}
		if (!_dcc.IsBot && _repelDirs.Count == 0)
		{
			if (_dcc.DragonInputsController.FlyButtonPressed())
			{
				if (_dcc.DragonGamePlayController.ForceJumpApply)
				{
					_dcc.DragonGamePlayController.ForceJumpApply = false;
					_currentElasticityJump = kMovementElasticityJump;
					_movementVector.x = (_movementVector.y = 0f);
				}
				if (!_flying && _onAir && _movementVector.y <= 0f)
				{
					if ((float)base.Energy >= kGlideCostSec)
					{
						_flying = true;
						_costCounter = 0f;
						MasterAudio.PlaySoundAndForget("GPFly");
					}
					else
					{
						NoEnergyEffect();
					}
				}
			}
			bool flag = false;
			bool isPadConn = false;
			if (ProxyPadController.Instance != null && ProxyPadController.Instance.PadControlManager != null)
			{
				isPadConn = ProxyPadController.Instance.PadControlManager.GamePadIsConnected();
			}
			bool flyBtn = (_dcc != null && _dcc.DragonInputsController != null) && _dcc.DragonInputsController.FlyButtonPressed(false);
			bool jumpBtn = (_dcc != null && _dcc.DragonInputsController != null) && _dcc.DragonInputsController.JumpButtonPressed();
			bool igcFlyPressed = (IGameController.IGCInstance != null) && IGameController.IGCInstance.IsFlyPressed;
			bool isAutoFly = (IGameController.IGCInstance != null) && IGameController.IGCInstance.IsAutoFlyEnabled;
			bool joystickGlide = (GameData.Instance != null) && GameData.Instance.GetGlobalSettingsByKeyBool("joystick_click_glide", false);

			if (!isPadConn ? (!flyBtn && !jumpBtn && _flying) : (((!isAutoFly && joystickGlide) || (!joystickGlide && !igcFlyPressed)) && !flyBtn && !jumpBtn && _flying))
			{
				ResetGlide();
				if (_dcc != null && _dcc.DragonGamePlayController != null)
				{
					_dcc.DragonGamePlayController.PauseParticleDust();
				}
			}
		}
		else if (_dcc.IsBot && _flyingScheduled && !_doubleJumpScheduled && !_dcc.IsGrounded && GetYSpeed() < 0f && (float)base.Energy >= kGlideCostSec)
		{
			_flying = true;
			_flyingScheduled = false;
			_costCounter = 0f;
		}
	}

	protected override void UpdateCharacterAnimation()
	{
		if (!_flying)
		{
			base.UpdateCharacterAnimation();
			return;
		}
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(_movementVector.x, _movementVector.z);
		float num = 0f;
		if (_dcc.DragonInputsController.Is2DLevel() && Mathf.Abs(_dcc.DragonInputsController.GetUserDirectionalInput().x) > 0f)
		{
			base.transform.rotation = Quaternion.Euler(Vector3.up * 90f * Mathf.Sign(_dcc.DragonInputsController.GetUserDirectionalInput().x));
		}
		else if (!_dcc.DragonInputsController.Is2DLevel())
		{
			num = Mathf.Lerp(eulerAngles.y, PrototypeHelper.GetDesiredYRotation(movementVector, eulerAngles), kMovementElasticityJump / 5f * PrototypeHelper.GetDeltaTimeToLerp());
			base.transform.rotation = Quaternion.Euler(eulerAngles.x, num, eulerAngles.z);
		}
		if (!_dcc.DragonPhotonView || _dcc.DragonPhotonView.isMine)
		{
			float value = movementVector.magnitude * kMovementFactor;
			_dcc.SetAnimatorFloat("DeltaOrientation", num - eulerAngles.y);
			_dcc.SetAnimatorFloat("Speed", value);
			_dcc.SetAnimatorFloat("SpeedVertical", _movementVector.y * kMovementFactor);
			_dcc.SetAnimationSpeed(1f);
		}
	}

	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		_flying = false;
		MasterAudio.StopAllOfSound("GPFly");
		ResetJumpCounterAir();
		return false;
	}

	public override Vector3 GetAnimatorSpeedParams()
	{
		Vector2 vector = new Vector2(_movementVector.x, _movementVector.z);
		float z = 1f;
		if (!_onAir && !_flying)
		{
			z = Mathf.Lerp(1f, 1.5f, (_movementVector.magnitude - 0.5f) * 2f);
		}
		return new Vector3(vector.magnitude * kMovementFactor, _movementVector.y * kMovementFactor, z);
	}

	public override void ResetSpecialAbilities()
	{
		_dcc.SetAnimatorBool("Fly", false);
		MasterAudio.StopAllOfSound("GPFly");
		_flying = false;
	}

	public void ResetFlyingCount()
	{
		_flying = false;
		ResetJumpCounterAir();
		SetYSpeed(1f);
	}

	private void ResetGlide()
	{
		IGameController.IGCInstance.IsAutoFlyEnabled = false;
		_dcc.GlideAcumNoDying = (int)Mathf.Max(_dcc.GlideAcumNoDying, _dcc.DistanceAcumGlideNoDying);
		_distanceAcumGlide = 0f;
		_dcc.DistanceAcumGlideNoDying = 0f;
		_flying = false;
		MasterAudio.StopAllOfSound("GPFly");
	}
}
