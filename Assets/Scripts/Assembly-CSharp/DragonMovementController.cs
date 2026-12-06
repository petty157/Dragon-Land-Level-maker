using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonMovementController : MonoBehaviour
{
	public static bool AdminEndlessEnergy;

	protected DragonCharacterController _dcc;

	protected CharacterController _charController;

	protected Animator _animator;

	protected readonly float kRotationSmooth = 0.3f;

	protected readonly float kIdleMaxTime;

	protected readonly float kMovementElasticity = 1f;

	protected readonly float kMovementElasticityJump = 0.1f;

	protected readonly float kMovementElasticityFly = 0.5f;

	protected readonly float kLapseJumpTime = 0.2f;

	protected readonly float kMovementFactorY = 7f;

	protected readonly float kBonusTimeOnAirToJump = 0.15f;

	protected readonly float kRotateDragonElasticity = 0.05f;

	protected readonly float kStepDistance = 1f;

	protected readonly float kMagnetSpeedThreshold;

	public float kJumpSpeedMax = 1.75f;

	public float kJumpSpeedMin = 1.3f;

	public float kJumpSpeedInstant = 1.75f;

	public bool Apply2DMovementInDepth = true;

	protected float kMovementFactor = 7f;

	protected float _currentElasticityJump;

	protected float _stepCounter;

	protected bool _freeze;

	public bool MagnetDisablesJoystick = true;

	protected List<MagnetBehavior> _magnetList;

	protected List<SpeedModifierVolume> _speedModifiers;

	protected List<Vector3> _repelDirs;

	protected Vector3 _movementVector;

	protected Vector3 _desiredDirection;

	protected float _lastGroundedHeight;

	protected int _jumpCount;

	protected int _lastJumpFrame = -1;

	protected bool _onAir;

	protected bool _jumpSpring;

	protected bool _pressJumping;

	protected float _lastTimeOnGround;

	protected bool _doubleJumpScheduled;

	protected bool _flyingScheduled;

	private float _repulsiveForce = 10f;

	private List<PhysicForce> _physicForces = new List<PhysicForce>();

	private GUIEnergyDragon _guiEnergy;

	private int _energy;

	private int _maxEnergy;

	private int _refillRate;

	private float _refillCounter;

	public float AbilityCost;

	public bool OnAir
	{
		get
		{
			return _onAir;
		}
	}

	public bool JumpPressed
	{
		get
		{
			return _pressJumping;
		}
	}

	private GUIEnergyDragon GUIEnergy
	{
		get
		{
			if (_guiEnergy == null)
			{
				_guiEnergy = Object.FindObjectOfType<GUIEnergyDragon>();
			}
			return _guiEnergy;
		}
	}

	public int Energy
	{
		get
		{
			return _energy;
		}
		protected set
		{
			if ((_dcc != null && _dcc.PowerUpDragonController != null && _dcc.PowerUpDragonController.PowerUpControllerRef != null && _dcc.PowerUpDragonController.PowerUpControllerRef.HasInfiniteStamina) || (IGameController.IGCInstance != null && IGameController.IGCInstance.IsMicroLevel()))
			{
				_energy = _maxEnergy;
			}
			else
			{
				_energy = value;
			}
		}
	}

	public int MaxEnergy
	{
		get
		{
			return _maxEnergy;
		}
		private set
		{
			_maxEnergy = value;
		}
	}

	public int RefillRate
	{
		get
		{
			return _refillRate;
		}
		private set
		{
			_refillRate = value;
		}
	}

	public virtual bool IsFlying()
	{
		return false;
	}

	public virtual void Start()
	{
		_dcc = GetComponent<DragonCharacterController>();
		_charController = GetComponent<CharacterController>();
		_lastGroundedHeight = base.transform.position.y;
		_onAir = false;
		_jumpCount = 0;
		_jumpSpring = false;
		_magnetList = new List<MagnetBehavior>();
		_speedModifiers = new List<SpeedModifierVolume>();
		_repelDirs = new List<Vector3>();
		_currentElasticityJump = kMovementElasticityJump;
		AbilityCost = GetSpecialSkillData().EnergyCost;
		DragonData dragonById = GameData.Instance.GetDragonById(_dcc.DragonID);
		float num = dragonById.CalcSpeedForDragon(1);
		if (_dcc.IsBot)
		{
			if (MultiplayerGameController.instance != null)
			{
				num = ((!MultiplayerGameController.instance.IsNetWorkedGame()) ? dragonById.CalcSpeedForDragon(UserState.Instance.GetDragonLevel(_dcc.DragonID)) : dragonById.CalcSpeedForDragon(NetworkGameInfo.Instance.Levels[_dcc.playerID]));
			}
		}
		else
		{
			num = dragonById.CalcSpeedForDragon(UserState.Instance.GetDragonLevel(_dcc.DragonID));
		}
		kMovementFactor = num;
		SetEnergyLevelsBasedOnSkill();
		if ((bool)IGameController.IGCInstance && IGameController.IGCInstance.DragonChangedEF)
		{
			Energy = IGameController.IGCInstance.EnergyBeforeChange;
		}
		_repulsiveForce = GameData.Instance.GetGlobalSettingsByKeyFloat("repulsive_force", _repulsiveForce);
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameJumpname, Jump);
	}

	public virtual void Update()
	{
		if (!_dcc.DragonPhotonView || _dcc.DragonPhotonView.isMine)
		{
			_desiredDirection = _dcc.DragonInputsController.GetMovementVectorByInput() + _dcc.DragonGamePlayController.DesiredMovementGamePlay;
			if (_dcc.IsGrounded)
			{
				_lastTimeOnGround = Time.fixedTime;
				_lastGroundedHeight = base.transform.position.y;
				_movementVector.y = Mathf.Max(_movementVector.y, 0f);
				SetDragonRotationX(0f, true);
				SetDragonRotationZ(0f, true);
				_dcc.DragonComboController.CheckBonusCombo();
				_repelDirs.Clear();
			}
			CheckEnergyLevels();
		}
		UpdateCharacterAnimation();
	}

	public SpecialSkillData GetSpecialSkillData()
	{
		if (_dcc != null)
		{
			return _dcc.GetSpecialSkillData();
		}
		return null;
	}

	public virtual bool OverrideJump()
	{
		return false;
	}

	public virtual float IncrementAttack()
	{
		return 1f;
	}

	protected void CheckEnergyLevels()
	{
		if (Energy < MaxEnergy && ShouldRecoverEnergy())
		{
			float num = 1f / (float)RefillRate;
			_refillCounter += Time.deltaTime;
			if (_refillCounter > num)
			{
				Energy++;
				_refillCounter -= num;
			}
		}
	}

	public virtual void FixedUpdate()
	{
		if (!_dcc.DragonPhotonView || _dcc.DragonPhotonView.isMine)
		{
			CheckDragonStates();
			ApplyInputForcesStandard();
		}
	}

	public virtual void LateUpdate()
	{
	}

	public virtual bool IsClimbing()
	{
		return false;
	}

	private void SetEnergyLevelsBasedOnSkill()
	{
		SpecialSkillData specialSkillData = GetSpecialSkillData();
		_maxEnergy = specialSkillData.MaxEnergy;
		_energy = MaxEnergy;
		_refillRate = specialSkillData.RefillRateSec;
	}

	public virtual bool ShouldRecoverEnergy()
	{
		return true;
	}

	public virtual void TriggerSpecialAbility()
	{
	}

	protected void ProcessEditorPlayerActionsByInput()
	{
	}

	protected virtual void ApplyInputForcesStandard()
	{
		_desiredDirection.y = GetHeightDesiredDirection(_desiredDirection.y);
		if (!_onAir && !_dcc.DragonCollisionController.GetRecoil())
		{
			if (_dcc.DragonGamePlayController.ForceJumpApply)
			{
				_movementVector = GetForceInGamePlay();
			}
			else
			{
				_movementVector = PrototypeHelper.GetVectorForceStandard(_movementVector, _desiredDirection, kMovementElasticity);
			}
		}
		else if (_onAir && !_dcc.DragonCollisionController.GetRecoil())
		{
			if (_dcc.DragonGamePlayController.ForceJumpApply)
			{
				_movementVector = GetForceInGamePlay();
			}
			else
			{
				_movementVector = PrototypeHelper.GetVectorForceStandard(_movementVector, _desiredDirection, _currentElasticityJump);
			}
		}
		if (RenderData.FixedStepMult == 0f)
		{
			RenderData.FixedStepMult = 1f;
		}
		if (!_dcc.IsGrounded)
		{
			_movementVector.y += ((!_dcc.DragonGamePlayController.ForceJumpApply) ? (-4f) : (_dcc.DragonGamePlayController.gravity * RenderData.FixedStepMult)) * Time.deltaTime;
			if (_dcc.TutorialNoGravity)
			{
				_movementVector.y = Mathf.Max(_movementVector.y, 0f);
			}
		}
		if (!_freeze)
		{
			Move();
		}
	}

	public void SetFreeze(bool freeze)
	{
		_freeze = freeze;
	}

	public void ResetMovement()
	{
		_lastTimeOnGround = Time.fixedTime;
		_lastGroundedHeight = base.transform.position.y;
		_movementVector.y = Mathf.Max(_movementVector.y, 0f);
		SetDragonRotationX(0f, true);
		SetDragonRotationZ(0f, true);
	}

	protected void Move()
	{
		if (_charController == null)
		{
			_charController = GetComponent<CharacterController>();
			if (_charController == null) return;
		}

		Vector3 vector = _movementVector * HorizontalSpeed() * Time.deltaTime;
		vector.y = _movementVector.y * VerticalSpeed() * Time.deltaTime;
		if (_dcc != null && _dcc.PowerUpDragonController != null && _dcc.DragonGamePlayController != null && !_dcc.DragonGamePlayController.ForceJumpApply)
		{
			vector = _dcc.PowerUpDragonController.ApplyModifiersItems(vector);
		}
		if (MagnetDisablesJoystick)
		{
			float globalSettingsByKey = (GameData.Instance != null) ? GameData.Instance.GetGlobalSettingsByKey("joystick_disable_coef", 1f) : 1f;
			float num = Mathf.Lerp(1f, globalSettingsByKey, GetMagnetCoeficient());
			vector.x *= num;
			vector.z *= num;
		}
		if (_dcc != null && _dcc.DragonInputsController != null)
		{
			vector.x *= _dcc.DragonInputsController.GetMovementIn2D().x;
			if (Apply2DMovementInDepth)
			{
				vector.z *= _dcc.DragonInputsController.GetMovementIn2D().z;
			}
		}
		_charController.Move(vector * GetSpeedModifierFactor() + Vector3.up * 1E-05f);
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && _dcc != null && _dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() && _dcc.IsGrounded)
		{
			_stepCounter += vector.magnitude;
			if (_stepCounter > kStepDistance)
			{
				_stepCounter -= kStepDistance;
				
			}
		}
	}

	public void MoveDragonToPosition(Vector3 pos)
	{
		Vector3 motion = pos - base.transform.position;
		_charController.Move(motion);
	}

	protected float HorizontalSpeed()
	{
		return (!_dcc.DragonGamePlayController.ForceJumpApply) ? kMovementFactor : (_dcc.DragonGamePlayController.velocityDragon * RenderData.FixedStepMult);
	}

	protected float VerticalSpeed()
	{
		return (!_dcc.DragonGamePlayController.ForceJumpApply) ? kMovementFactorY : (_dcc.DragonGamePlayController.velocityDragon * RenderData.FixedStepMult);
	}

	protected float GetHeightDesiredDirection(float height)
	{
		float result = height;
		if (!_dcc.DragonGamePlayController.ForceJumpApply || _dcc.DragonGamePlayController.typeEffectGamePlay == DragonGamePlayController.TypeEffectGamePlay.Spring)
		{
			result = _movementVector.y;
		}
		if (!_dcc.DragonInputsController.IgnoreJump && _dcc.DragonGamePlayController.ForceJumpApply && _dcc.DragonGamePlayController.typeEffectGamePlay == DragonGamePlayController.TypeEffectGamePlay.Cannon)
		{
			_desiredDirection += _dcc.DragonInputsController.GetMovementVectorByInput();
		}
		return result;
	}

	public virtual void Jump()
	{
		if (Time.frameCount == _lastJumpFrame)
		{
			return;
		}
		_lastJumpFrame = Time.frameCount;

		if (GameController.instance != null && !GameController.instance.LevelStarted)
		{
			return;
		}
		StartCoroutine(resetJumpPressed());
		if (_dcc.DragonGamePlayController.ForceJumpApply)
		{
			_dcc.DragonGamePlayController.ForceJumpApply = false;
			_currentElasticityJump = kMovementElasticityJump;
			_movementVector.x = (_movementVector.y = 0f);
		}
		if (_dcc.DragonCollisionController.GetRecoil() || _dcc.DragonInputsController.IgnoreInput || _dcc.DragonInputsController.IgnoreJump)
		{
			return;
		}

		if (_jumpCount == 0 && (_dcc.IsGrounded || (_charController != null && _charController.isGrounded) || Time.fixedTime - _lastTimeOnGround < kBonusTimeOnAirToJump))
		{
			if (TutorialController.instance != null && TutorialController.instance.IsTutorialJumpOrDoubleEnabled())
			{
				_movementVector.y = kJumpSpeedMax;
				TutorialController.instance.TutorialEventComplete();
				if (TutorialController.instance.IsTutorialDoubleJumpExtendedEnabled())
				{
					TutorialController.instance.OnDissapearScreen();
				}
			}
			else
			{
				_movementVector.y = kJumpSpeedMin;
				_jumpSpring = true;
				StartCoroutine(DisableJumpSpring());
			}
			_currentElasticityJump = kMovementElasticityJump;
			_dcc.SetAnimatorTrigger("Jump");
			_jumpCount = 1;
			if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == _dcc)
			{
				MasterAudio.PlaySoundAndForget("GPJump");
				MasterAudio.PlaySoundAndForget("GPDragonVoice");
			}
			if ((bool)_dcc.TutorialFly)
			{
				_dcc.TutorialFly.DragonJumps();
			}
			if ((bool)_dcc.TutorialClimb)
			{
				_dcc.TutorialClimb.DragonJumps();
			}
			if ((bool)_dcc.TutorialDoubleJump)
			{
				_dcc.TutorialDoubleJump.DragonJumps();
			}
		}
		else if ((_jumpCount < 2 || (_jumpCount < 3 && _dcc.DragonGamePlayController.ApplyThirdJump)) && PhysicsHelper.IsCollisionTrapGround(base.transform))
		{
			if (TutorialController.instance != null && TutorialController.instance.IsTutorialDoubleJumpOrDoubleJumpExtended())
			{
				_movementVector.y = (_dcc.DragonGamePlayController.ForceJumpApply ? (_movementVector.y + kJumpSpeedMax) : kJumpSpeedMax);
				TutorialController.instance.TutorialEventComplete();
			}
			else
			{
				_movementVector.y = (_dcc.DragonGamePlayController.ForceJumpApply ? (_movementVector.y + kJumpSpeedMax) : kJumpSpeedMax);
			}
			_dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.DoubleJump);
			_dcc.SetAnimatorTrigger("DoubleJump");
			if (_jumpCount == 2 && _dcc.DragonGamePlayController.ApplyThirdJump)
			{
				_jumpCount = 3;
			}
			else
			{
				_jumpCount = 2;
			}
			if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == _dcc)
			{
				MasterAudio.PlaySoundAndForget("GPDoubleJump");
				MasterAudio.PlaySoundAndForget("GPDragonVoice");
			}
			if ((bool)_dcc.TutorialDoubleJump)
			{
				_dcc.TutorialDoubleJump.DragonJumps();
			}
		}
	}

	public virtual void JumpInstant(float intensity)
	{
		if (_dcc.DragonCollisionController.GetRecoil() || _dcc.DragonInputsController.IgnoreInput)
		{
			return;
		}
		if (_jumpCount == 0 && (_dcc.IsGrounded || Time.fixedTime - _lastTimeOnGround < kBonusTimeOnAirToJump))
		{
			_movementVector.y = intensity;
			_currentElasticityJump = kMovementElasticityJump;
			_dcc.SetAnimatorTrigger("Jump");
			_dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.Jump);
			_jumpCount = 1;
			if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == _dcc)
			{
				MasterAudio.PlaySoundAndForget("GPJump");
				MasterAudio.PlaySoundAndForget("GPDragonVoice");
			}
		}
		else if (_jumpCount < 2)
		{
			_movementVector.y = intensity;
			_jumpCount = 2;
			_dcc.SetAnimatorTrigger("DoubleJump");
			_dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.DoubleJump);
			if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == _dcc)
			{
				MasterAudio.PlaySoundAndForget("GPDoubleJump");
				MasterAudio.PlaySoundAndForget("GPDragonVoice");
			}
		}
		else if (_jumpCount < 3 && _dcc.DragonGamePlayController.ApplyThirdJump)
		{
			_movementVector.y = intensity;
			_jumpCount = 3;
			_dcc.SetAnimatorTrigger("DoubleJump");
			_dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.DoubleJump);
			if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == _dcc)
			{
				MasterAudio.PlaySoundAndForget("GPDoubleJump");
				MasterAudio.PlaySoundAndForget("GPDragonVoice");
			}
		}
	}

	protected virtual void ApplyExternalForces()
	{
		Vector3 vector = Vector3.zero;
		float num = float.MaxValue;
		foreach (MagnetBehavior magnet in _magnetList)
		{
			if (magnet == null)
			{
				continue;
			}
			float magnitude = _movementVector.magnitude;
			if (magnet.EffectGround && _dcc.IsGrounded && magnitude > 0f)
			{
				Vector3 b = new Vector3(magnet.transform.position.x - base.transform.position.x, 0f, magnet.transform.position.z - base.transform.position.z);
				float magnitude2 = b.magnitude;
				float t = 1f - magnitude2 / magnet.MagnetRadius;
				Vector3 vector2 = Vector3.Lerp(Vector3.zero, b, t) * magnitude * Time.deltaTime * 7f;
				_charController.Move(vector2);
				Camera.main.transform.position = Camera.main.transform.position + vector2;
			}
			if (_dcc.IsGrounded || ((!magnet.EffectAirDown || !(GetYSpeed() < kMagnetSpeedThreshold)) && (!magnet.EffectAirUp || !(GetYSpeed() > kMagnetSpeedThreshold))))
			{
				continue;
			}
			float num2 = Vector3.SqrMagnitude(base.transform.position - magnet.transform.position);
			if (num2 < num)
			{
				Vector3 vector3 = new Vector3(magnet.transform.position.x - base.transform.position.x, 0f, magnet.transform.position.z - base.transform.position.z);
				float magnitude3 = vector3.magnitude;
				float t2 = 1f - magnitude3 / magnet.MagnetRadius;
				vector = Vector3.Lerp(Vector3.zero, vector3, t2) * Time.deltaTime * magnet.MagnetForce;
				if (vector.sqrMagnitude > vector3.sqrMagnitude)
				{
					vector = vector3;
				}
				num = num2;
			}
		}
		if (vector != Vector3.zero)
		{
			_charController.Move(vector);
		}
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _repelDirs.Count; i++)
		{
			_repelDirs[i] *= 1f - Time.deltaTime * 2.5f;
			zero += _repelDirs[i];
			if (_repelDirs[i].magnitude < 0.1f)
			{
				_repelDirs.RemoveAt(i);
				i--;
			}
		}
		if (zero != Vector3.zero)
		{
			_charController.Move(zero * Time.deltaTime);
		}
	}

	protected virtual void ApplyPhysicForces()
	{
		if (_physicForces.Count <= 0)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _physicForces.Count; i++)
		{
			PhysicForce physicForce = _physicForces[i];
			if (_dcc.IsGrounded)
			{
				float num = Mathf.Min(physicForce.GroundDrag * Time.deltaTime, 1f);
				physicForce.Force.x -= physicForce.Force.x * num;
				physicForce.Force.z -= physicForce.Force.z * num;
			}
			else
			{
				float num2 = Mathf.Min(physicForce.AirDrag * Time.deltaTime, 1f);
				physicForce.Force.x -= physicForce.Force.x * num2;
				physicForce.Force.z -= physicForce.Force.z * num2;
			}
			physicForce.Force.y = 0f;
			zero += physicForce.Force;
		}
		_charController.Move(zero * HorizontalSpeed() * Time.deltaTime);
		for (int j = 0; j < _physicForces.Count; j++)
		{
			PhysicForce physicForce2 = _physicForces[j];
			if (physicForce2.Force.sqrMagnitude < 0.5f)
			{
				_physicForces.RemoveAt(j);
				j--;
			}
		}
	}

	private float GetMagnetCoeficient()
	{
		float result = 0f;
		float num = 1000f;
		foreach (MagnetBehavior magnet in _magnetList)
		{
			if ((bool)magnet && !_dcc.IsGrounded && ((magnet.EffectAirDown && GetYSpeed() < kMagnetSpeedThreshold) || (magnet.EffectAirUp && GetYSpeed() > kMagnetSpeedThreshold) || magnet.DisableJoystickAlways))
			{
				float num2 = Vector3.SqrMagnitude(base.transform.position - magnet.transform.position);
				if (num2 < num)
				{
					Vector3 vector = new Vector3(magnet.transform.position.x - base.transform.position.x, 0f, magnet.transform.position.z - base.transform.position.z);
					float magnitude = vector.magnitude;
					float num3 = 1f - magnitude / magnet.MagnetRadius;
					result = num3;
					num = num2;
				}
			}
		}
		return result;
	}

	public virtual void DisablePad()
	{
		StopCoroutine(resetJumpPressed());
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameJumpname, Jump);
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameFlyname, TriggerSpecialAbility);
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameAttackname, _dcc.PowerUpDragonController.Attack);
	}

	protected virtual void CheckDragonStates()
	{
		if (!_onAir && !_dcc.IsGrounded)
		{
			_onAir = true;
			_dcc.ChangeAnimationGrounded(false);
		}
		if (_onAir && _dcc.IsGrounded && _movementVector.y <= 0f)
		{
			_onAir = false;
			_jumpCount = 0;
			_dcc.ChangeAnimationGrounded(true);
		}
		if (!_dcc.IsBot && _dcc.DragonInputsController.JumpButtonPressed() && _jumpSpring)
		{
			_movementVector.y += Time.deltaTime / kLapseJumpTime * (kJumpSpeedMax - kJumpSpeedMin);
		}
	}

	protected virtual void UpdateCharacterAnimation()
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(_movementVector.x, _movementVector.z);
		float num = 0f;
		if (_dcc.DragonInputsController.Is2DLevel() && Mathf.Abs(_dcc.DragonInputsController.GetUserDirectionalInput().x) > 0f)
		{
			base.transform.rotation = Quaternion.Euler(Vector3.up * 90f * Mathf.Sign(_dcc.DragonInputsController.GetUserDirectionalInput().x));
		}
		else if (!_dcc.DragonInputsController.Is2DLevel())
		{
			if (_onAir)
			{
				num = Mathf.Lerp(eulerAngles.y, PrototypeHelper.GetDesiredYRotation(movementVector, eulerAngles), kMovementElasticityJump / 5f * PrototypeHelper.GetDeltaTimeToLerp());
				base.transform.rotation = Quaternion.Euler(eulerAngles.x, num, eulerAngles.z);
			}
			else
			{
				num = Mathf.Lerp(eulerAngles.y, PrototypeHelper.GetDesiredYRotation(movementVector, eulerAngles), kRotationSmooth * movementVector.magnitude * PrototypeHelper.GetDeltaTimeToLerp());
				base.transform.rotation = Quaternion.Euler(eulerAngles.x, num, eulerAngles.z);
			}
		}
		if (!_dcc.DragonPhotonView || _dcc.DragonPhotonView.isMine)
		{
			_dcc.SetAnimatorFloat("DeltaOrientation", num - eulerAngles.y);
			float value = movementVector.magnitude * kMovementFactor;
			_dcc.SetAnimatorFloat("Speed", value);
			_dcc.SetAnimatorFloat("SpeedVertical", _movementVector.y * kMovementFactor);
			if (!_onAir)
			{
				_dcc.SetAnimationSpeed(Mathf.Lerp(1f, 1.5f, (_movementVector.magnitude - 0.5f) * 2f));
			}
			else
			{
				_dcc.SetAnimationSpeed(1f);
			}
		}
	}

	protected void SetDragonRotationX(float angle, bool inmediate = false)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		if (eulerAngles.x != angle)
		{
			if (eulerAngles.x > 180f)
			{
				eulerAngles.x -= 360f;
			}
			float num = angle - eulerAngles.x;
			if (inmediate && !_dcc.DragonInputsController.Is2DLevel())
			{
				base.transform.Rotate(Vector3.right * num);
			}
			else if (!_dcc.DragonInputsController.Is2DLevel())
			{
				base.transform.Rotate(Vector3.right * num * kRotateDragonElasticity);
			}
		}
	}

	protected void SetDragonRotationZ(float angle, bool inmediate = false)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		if (eulerAngles.z != angle)
		{
			if (eulerAngles.z > 180f)
			{
				eulerAngles.z -= 360f;
			}
			float num = angle - eulerAngles.z;
			if (inmediate && !_dcc.DragonInputsController.Is2DLevel())
			{
				base.transform.Rotate(Vector3.forward * num);
			}
			else if (!_dcc.DragonInputsController.Is2DLevel())
			{
				base.transform.Rotate(Vector3.forward * num * kRotateDragonElasticity);
			}
		}
	}

	public void ChangeElasticityJump(float elasticity)
	{
		_currentElasticityJump = elasticity;
	}

	public Vector3 GetExpectedPositionInTime(float time)
	{
		return base.transform.position + _movementVector * time;
	}

	public Vector3 GetLastGroundedHeight()
	{
		return Vector3.up * _lastGroundedHeight;
	}

	private IEnumerator resetJumpPressed()
	{
		_pressJumping = true;
		yield return new WaitForSeconds(0.5f);
		_pressJumping = false;
	}

	public virtual Vector3 GetAnimatorSpeedParams()
	{
		Vector2 vector = new Vector2(_movementVector.x, _movementVector.z);
		float z = 1f;
		if (!_onAir)
		{
			z = Mathf.Lerp(1f, 1.5f, (_movementVector.magnitude - 0.5f) * 2f);
		}
		return new Vector3(vector.magnitude * kMovementFactor, _movementVector.y * kMovementFactor, z);
	}

	public virtual bool HitEnemy(IEnemy enemy)
	{
		if (enemy.ShouldJumpAfterHit())
		{
			ResetJumpCounterAir();
			SetYSpeed(1f);
		}
		return false;
	}

	public void JumpOverride(float speedY)
	{
		ResetJumpCounterAir();
		SetYSpeed(speedY);
	}

	public virtual bool HitByEnemy(IEnemy enemy)
	{
		return false;
	}

	public Vector3 GetMovementVector()
	{
		return _movementVector;
	}

	public float GetMovementSpeed()
	{
		return kMovementFactor;
	}

	public float GetYSpeed()
	{
		return _movementVector.y;
	}

	public void SetYSpeed(float speed)
	{
		_movementVector.y = kJumpSpeedMax * speed;
	}

	public void AddMagnet(MagnetBehavior magnet)
	{
		_magnetList.Add(magnet);
	}

	public void RemovesMagnets()
	{
		_magnetList.Clear();
	}

	public void RemoveMagnet(MagnetBehavior magnet)
	{
		if (_magnetList.Contains(magnet))
		{
			_magnetList.Remove(magnet);
		}
	}

	public void AddPhysicForce(PhysicForce pf)
	{
		if (!_physicForces.Contains(pf))
		{
			_physicForces.Add(pf);
			_movementVector.y = pf.Force.y;
		}
	}

	public void ClearPhysicsForce()
	{
		_physicForces.Clear();
	}

	public void AddSpeedModifier(SpeedModifierVolume smv)
	{
		_speedModifiers.Add(smv);
	}

	public void RemoveSpeedModifier(SpeedModifierVolume smv)
	{
		if (_speedModifiers.Contains(smv))
		{
			_speedModifiers.Remove(smv);
		}
	}

	public void AddRepelDirection(Vector3 repelDir)
	{
		_repelDirs.Add(repelDir);
	}

	protected float GetSpeedModifierFactor()
	{
		List<int> list = new List<int>();
		float num = 1f;
		foreach (SpeedModifierVolume speedModifier in _speedModifiers)
		{
			if (!list.Contains(speedModifier.ModifierId))
			{
				num *= speedModifier.SpeedFactor;
				list.Add(speedModifier.ModifierId);
			}
		}
		return num;
	}

	protected IEnumerator DisableJumpSpring()
	{
		yield return new WaitForSeconds(kLapseJumpTime);
		_jumpSpring = false;
	}

	public int GetJumpCount()
	{
		return _jumpCount;
	}

	public virtual void ResetSpecialAbilities()
	{
	}

	public void ResetMovementVector()
	{
		_movementVector = Vector3.zero;
	}

	protected Vector3 GetForceInGamePlay()
	{
		return PrototypeHelper.GetVectorForceStandard(_movementVector, _desiredDirection, _currentElasticityJump);
	}

	public void ResetJumpCounterAir()
	{
		_jumpCount = 1;
	}

	public void ForceMaxJumpCount()
	{
		_jumpCount = 2;
	}

	public Vector3 ImpactForce(Vector3 force)
	{
		_movementVector = force;
		return _movementVector;
	}

	public Vector3 OverrideImpactForce(Vector3 force)
	{
		_movementVector = force;
		return _movementVector;
	}

	public void ImpactForceHeight(float height, bool IsDownHeight)
	{
		if (IsDownHeight)
		{
			_movementVector.y = Mathf.Min(height, _movementVector.y);
		}
		else
		{
			_movementVector.y = height;
		}
	}

	public void ResetForceHeight(float height)
	{
		_movementVector.y = Mathf.Max(height, _movementVector.y);
	}

	public float GetEnergyPercent()
	{
		return Mathf.Clamp01(((float)Energy + _refillCounter * (float)_refillRate) / (float)MaxEnergy);
	}

	public void SetEnergyToMax()
	{
		Energy = MaxEnergy;
	}

	protected void NoEnergyEffect()
	{
		if (GUIEnergy != null)
		{
			GUIEnergy.ScaleEffect();
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.gameObject != null && LayerMask.LayerToName(hit.gameObject.layer).Contains("CharacterControllerHit"))
		{
			Vector3 vector = base.transform.position - hit.point;
			vector.y = 0f;
			vector = vector.normalized;
			AddRepelDirection(vector * _repulsiveForce);
		}
	}
}
