using UnityEngine;

public class DragonMovementControllerWallJump : DragonMovementController
{
	private const float kWallHoldTime = 1f;

	private const float kWallJumpSpeed = 2.2f;

	private const float kWallJumpBlockTIme = 1f;

	private int kWallJumpCost = 25;

	private Vector3 _wallNormal;

	private bool _holding;

	private float _holdTime;

	private bool _wallJump;

	private float _wallJumpTime;

	public override void Start()
	{
		base.Start();
		kWallJumpCost = GetSpecialSkillData().EnergyCost;
	}

	public override void Update()
	{
		base.Update();
		if (!_dcc.DragonPhotonView || _dcc.DragonPhotonView.isMine)
		{
			_desiredDirection = _dcc.DragonInputsController.GetMovementVectorByInput() + _dcc.DragonGamePlayController.DesiredMovementGamePlay;
			if (!_holding && _dcc.IsGrounded)
			{
				_lastTimeOnGround = Time.fixedTime;
				_lastGroundedHeight = base.transform.position.y;
				_movementVector.y = Mathf.Max(_movementVector.y, 0f);
				SetDragonRotationX(0f, true);
				SetDragonRotationZ(0f, true);
				_dcc.DragonComboController.CheckBonusCombo();
			}
		}
		UpdateCharacterAnimation();
		CheckEnergyLevels();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void Jump()
	{
		if (_holding && base.Energy >= kWallJumpCost)
		{
			_jumpCount = 0;
			StopHolding(true, true);
			StopClimbingJump(false, 2.2f);
		}
		else if (_holding && base.Energy < kWallJumpCost)
		{
			NoEnergyEffect();
		}
		else
		{
			base.Jump();
		}
	}

	public override bool IsClimbing()
	{
		return _holding;
	}

	public override void JumpInstant(float intensity)
	{
		if (_holding && base.Energy >= kWallJumpCost)
		{
			_jumpCount = 0;
			StopHolding(true, true);
			StopClimbingJump(false, 2.2f);
		}
		else if (_holding && base.Energy < kWallJumpCost)
		{
			NoEnergyEffect();
		}
		else
		{
			base.JumpInstant(intensity);
		}
	}

	protected override void ApplyInputForcesStandard()
	{
		if (_holding && !_dcc.DragonCollisionController.GetRecoil())
		{
			_charController.Move(Vector3.zero);
			return;
		}
		if (_wallJump)
		{
			_wallJumpTime += Time.deltaTime;
			if (_wallJumpTime < 1f)
			{
				_desiredDirection = Vector3.Lerp(_wallNormal * 1.5f, _desiredDirection, _wallJumpTime / 1f);
				_desiredDirection.y = 0f;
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
		if (!_holding)
		{
			base.ApplyExternalForces();
		}
	}

	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (!_holding && !_wallJump)
		{
			RaycastHit hitInfo;
			if (_movementVector.y < 0f && Physics.Raycast(base.transform.position + Vector3.up * 0.5f, base.transform.forward, out hitInfo, 0.75f, PhysicsHelper.GetDefaultGroundCollision()) && Mathf.Abs(hitInfo.normal.y) < 0.01f)
			{
				SetHolding(hitInfo.point, hitInfo.normal);
			}
		}
		else if (_holding)
		{
			_holdTime += Time.deltaTime;
			if (_holdTime > 1f)
			{
				StopHolding(false, false);
				StopClimbingJump(false, 0.1f);
			}
		}
	}

	private void SetHolding(Vector3 position, Vector3 wallNormal)
	{
		if (!_holding)
		{
			_wallNormal = wallNormal.normalized;
			_holding = true;
			_holdTime = 0f;
			base.transform.LookAt(base.transform.position - wallNormal);
			base.transform.Rotate(-90f, 0f, 0f);
			base.transform.position = position + _wallNormal * 0.15f;
			_movementVector = Vector3.zero;
			_dcc.DisableShadow();
		}
	}

	private void StopHolding(bool directionDragon, bool jumping)
	{
		if (_holding)
		{
			if (jumping)
			{
				_wallJump = true;
				_wallJumpTime = 0f;
				base.Energy -= kWallJumpCost;
			}
			else
			{
				_movementVector.y = 0f;
			}
			_holding = false;
			base.transform.LookAt(base.transform.position + _wallNormal);
			_dcc.EnableShadow();
		}
	}

	private void StopClimbingJump(bool doubleJump, float intensity)
	{
		base.JumpInstant(intensity);
		_jumpCount = ((!doubleJump) ? 1 : 2);
	}

	protected override void UpdateCharacterAnimation()
	{
		if (!_holding)
		{
			base.UpdateCharacterAnimation();
		}
		else if (!_dcc.DragonPhotonView || _dcc.DragonPhotonView.isMine)
		{
			_dcc.SetAnimatorFloat("Speed", 0f);
			_dcc.SetAnimatorFloat("SpeedVertical", 0f);
			_dcc.SetAnimationSpeed(1f);
		}
	}

	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		StopHolding(false, false);
		ResetJumpCounterAir();
		return false;
	}

	public override void ResetSpecialAbilities()
	{
		StopHolding(false, false);
	}
}
