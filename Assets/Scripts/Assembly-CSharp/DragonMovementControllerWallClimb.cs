using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonMovementControllerWallClimb : DragonMovementController
{
	private const float kWallHoldTime = 0.5f;

	private const float kWallClimbMultiplierSpeed = 0.7f;

	private const float kFallSpeed = 4f;

	private const float kWallJumpBlockTIme = 0.5f;

	private float kClimbCostSec = 10f;

	private float _costCounter;

	private Vector3 _wallNormal;

	private bool _climbing;

	private bool _holding;

	private float _holdTime;

	private bool _wallJump;

	private float _wallJumpTime;

	private float _climbingCounter;

	private bool _directionDragon;

	private float _noClimbTime;

	private ParticleSystem _dustParticles;

	public float ClimbingCounter
	{
		get
		{
			return _climbingCounter;
		}
	}

	public bool Climbing
	{
		get
		{
			return _climbing;
		}
	}

	public override void Start()
	{
		base.Start();
		kClimbCostSec = GetSpecialSkillData().EnergyCost;
		_dustParticles = (Object.Instantiate(Resources.Load("PFX_Climb_Smoke"), base.transform.position + base.transform.up * 0.25f, base.transform.rotation) as GameObject).GetComponent<ParticleSystem>();
		_dustParticles.transform.parent = base.transform;
		_dustParticles.emissionRate = 0f;
	}

	public override void Update()
	{
		if (!_dcc.DragonPhotonView || _dcc.DragonPhotonView.isMine)
		{
			_desiredDirection = _dcc.DragonInputsController.GetMovementVectorByInput() + _dcc.DragonGamePlayController.DesiredMovementGamePlay;
			if (!_climbing && _dcc.IsGrounded)
			{
				_climbingCounter = 0f;
				_lastTimeOnGround = Time.fixedTime;
				_lastGroundedHeight = base.transform.position.y;
				_movementVector.y = Mathf.Max(_movementVector.y, 0f);
				SetDragonRotationX(0f, true);
				SetDragonRotationZ(0f, true);
				_dcc.DragonComboController.CheckBonusCombo();
			}
		}
		if (_climbing)
		{
			_climbingCounter += Time.deltaTime;
			_costCounter += Time.deltaTime;
			float num = 1f / kClimbCostSec;
			if (_costCounter > num)
			{
				if (base.Energy > 0)
				{
					base.Energy--;
				}
				_costCounter -= num;
			}
			if (_stepCounter > kStepDistance / 2f)
			{
				_stepCounter -= kStepDistance / 2f;
				MasterAudio.PlaySoundAndForget("GPFootStep");
			}
		}
		UpdateCharacterAnimation();
		CheckEnergyLevels();
	}

	public override bool IsClimbing()
	{
		return _climbing;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override bool ShouldRecoverEnergy()
	{
		return !_climbing;
	}

	public override void Jump()
	{
		if (!(_dcc.TutorialClimb != null) || !_dcc.TutorialClimb.BlockJump)
		{
			if (_climbing)
			{
				StopClimbing(true, true);
				_jumpCount = 1;
			}
			base.Jump();
		}
	}

	public override void JumpInstant(float intensity)
	{
		if (!(_dcc.TutorialClimb != null) || !_dcc.TutorialClimb.BlockJump)
		{
			if (_climbing)
			{
				StopClimbing(true, true);
				_jumpCount = 1;
			}
			base.JumpInstant(intensity);
		}
	}

	protected override void ApplyInputForcesStandard()
	{
		if (_climbing && !_dcc.DragonCollisionController.GetRecoil())
		{
			if (_holding)
			{
				_currentElasticityJump = kMovementElasticity;
				_movementVector = GetForceInGamePlay();
				_movementVector.y = 0f;
				Vector3 vector = _movementVector * ((!_dcc.DragonGamePlayController.ForceJumpApply) ? kMovementFactor : (_dcc.DragonGamePlayController.velocityDragon * RenderData.FixedStepMult)) * Time.deltaTime;
				if ((bool)_dcc.PowerUpDragonController && !_dcc.DragonGamePlayController.ForceJumpApply)
				{
					vector = _dcc.PowerUpDragonController.ApplyModifiersItems(vector);
				}
				vector.x *= _dcc.DragonInputsController.GetMovementIn2D().x;
				vector.z *= _dcc.DragonInputsController.GetMovementIn2D().z;
				vector *= GetSpeedModifierFactor();
				vector = Quaternion.AngleAxis(-90f, base.transform.right) * vector;
				if (_dcc.DragonInputsController.Is2DLevel())
				{
					float y = _dcc.DragonInputsController.GetProcessJoystick2DLevels().y;
					if (y < 0f)
					{
						vector.y = Mathf.Min(vector.y, y);
					}
					else
					{
						vector.y = Mathf.Max(vector.y, y);
					}
				}
				if (base.Energy > 0 && (float)base.Energy < kClimbCostSec)
				{
					vector = Vector3.Lerp(Vector3.zero, vector, (float)base.Energy / kClimbCostSec);
				}
				else if (base.Energy <= 0 && _holding)
				{
					_holdTime += Time.deltaTime;
					if (_holdTime < 0.5f)
					{
						vector = Vector3.zero;
						NoEnergyEffect();
					}
					else
					{
						_holding = false;
						NoEnergyEffect();
					}
				}
				vector *= 0.7f;
				_charController.Move(vector);
				_stepCounter += vector.magnitude;
			}
			else
			{
				_charController.Move(Vector3.down * Time.deltaTime * 4f);
			}
			return;
		}
		if (_wallJump)
		{
			_wallJumpTime += Time.deltaTime;
			if (_wallJumpTime < 0.5f && _directionDragon)
			{
				_desiredDirection = Vector3.Lerp(_wallNormal, _desiredDirection, _wallJumpTime / 0.5f);
				_desiredDirection.y = 0f;
				_desiredDirection.Normalize();
			}
			else
			{
				_wallJump = false;
			}
		}
		base.ApplyInputForcesStandard();
	}

	protected override void ApplyExternalForces()
	{
		if (!_climbing)
		{
			base.ApplyExternalForces();
		}
	}

	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (!_climbing)
		{
			_noClimbTime += Time.deltaTime;
		}
		if (!_climbing && !_wallJump)
		{
			if ((_dcc.DragonInputsController.FlyButtonPressed() || ProxyPadController.Instance.PadControlManager.GamePadIsConnected()) && _noClimbTime > 0.5f)
			{
				for (int i = 0; i < 4; i++)
				{
					if (_climbing)
					{
						break;
					}
					RaycastHit hitInfo;
					if (Physics.Raycast(base.transform.position + Vector3.up * 0.5f, Quaternion.Euler(0f, 90f * (float)i, 0f) * Vector3.forward, out hitInfo, 0.75f, PhysicsHelper.GetDefaultGroundCollision()) && Mathf.Abs(hitInfo.normal.y) < 0.01f && !hitInfo.collider.isTrigger)
					{
						SetClimbing(hitInfo.point, hitInfo.normal);
					}
				}
			}
		}
		else if (_climbing)
		{
			RaycastHit hitInfo2;
			if (!_dcc.DragonInputsController.FlyButtonPressed() && !ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				StopClimbing(false, true);
				StopClimbingJump(false, 0.1f);
			}
			else if (!_dcc.IsGrounded)
			{
				StopClimbing(false, false);
				StopClimbingJump(true, kJumpSpeedMin);
			}
			else if (!_holding && Physics.Raycast(base.transform.position + base.transform.up * 0.5f, Vector3.down, out hitInfo2, 0.75f, PhysicsHelper.GetDefaultGroundCollision()) && !hitInfo2.collider.isTrigger)
			{
				StopClimbing(false, true);
			}
		}
		if (_climbing)
		{
			_dustParticles.emissionRate = Mathf.Lerp(0f, 10f, _desiredDirection.magnitude * 2f);
		}
		else
		{
			_dustParticles.emissionRate = 0f;
		}
	}

	private void SetClimbing(Vector3 position, Vector3 wallNormal)
	{
		if (!_climbing)
		{
			_wallNormal = wallNormal.normalized;
			_climbing = true;
			_holding = true;
			_holdTime = 0f;
			base.transform.LookAt(base.transform.position - wallNormal);
			base.transform.Rotate(-90f, 0f, 0f);
			base.transform.position = position;
			_costCounter = 0f;
			_dcc.SetAnimatorBool("Climb", true);
			_dcc.DisableShadow();
		}
	}

	private void StopClimbing(bool directionDragon, bool lookBackwards)
	{
		if (!_climbing)
		{
			return;
		}
		_wallJump = true;
		_wallJumpTime = 0f;
		_directionDragon = directionDragon;
		_climbing = false;
		_holding = false;
		_noClimbTime = 0f;
		_dcc.SetAnimatorBool("Climb", false);
		_dcc.SetAnimationSpeed(1f);
		_dcc.EnableShadow();
		if (lookBackwards)
		{
			base.transform.LookAt(base.transform.position + _wallNormal);
			return;
		}
		if (_dcc.TutorialClimb != null)
		{
			_dcc.TutorialClimb.DragonClimb();
		}
		base.transform.LookAt(base.transform.position - _wallNormal);
	}

	private void StopClimbingJump(bool doubleJump, float intensity)
	{
		_jumpCount = (doubleJump ? 1 : 0);
		base.JumpInstant(intensity);
		_dcc.RefreshGrounded();
		_dcc.ResetAnimatorTrigger("Jump");
	}

	protected override void UpdateCharacterAnimation()
	{
		if (!_climbing)
		{
			base.UpdateCharacterAnimation();
		}
		else if (!_dcc.DragonPhotonView || _dcc.DragonPhotonView.isMine)
		{
			if (_holding && (float)base.Energy < kClimbCostSec)
			{
				_dcc.SetAnimationSpeed(5f);
			}
			else if (base.Energy <= 0)
			{
				_dcc.SetAnimationSpeed(0f);
			}
			else
			{
				_dcc.SetAnimationSpeed(_desiredDirection.magnitude * 5f * 0.7f);
			}
			_dcc.SetAnimatorFloat("SpeedVertical", 0f);
		}
	}

	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		StopClimbing(false, true);
		ResetJumpCounterAir();
		return false;
	}

	public override void ResetSpecialAbilities()
	{
		StopClimbing(false, true);
	}
}
