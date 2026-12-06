using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

[RequireComponent(typeof(ISpecialProperties))]
public class PowerUpsDragonController : MonoBehaviour
{
	private DragonCharacterController _dragonCharacterController;

	private PowerUpController _powerUpController;

	private PowerUpType _powerUpExist = PowerUpType.NONE;

	private ISpecialProperties _specialProperties;

	private GameObject _speedParticle;

	private GameObject _staminaParticle;

	private GameObject _prefabParticlePowerUp;

	private GameObject _prefabParticleShield;

	private GameObject _particleSlow;

	private PowerUpItem _shieldPowerUp;

	private int _impactsShield;

	private JoystickController _joystickController;

	private Material _materialPlayer;

	private Material _invulnerabilitymat;

	private bool _reloadDragon;

	private bool _textureFailed;

	private int _shieldId;

	public bool IsInvincible
	{
		get
		{
			return _powerUpController != null && _powerUpController.IsInvulnerable;
		}
	}

	public ISpecialProperties SpecialProperties
	{
		get
		{
			return _specialProperties;
		}
	}

	public bool IsShielded { get; set; }

	public PowerUpController PowerUpControllerRef
	{
		get
		{
			return _powerUpController;
		}
	}

	private void Awake()
	{
		_dragonCharacterController = GetComponent<DragonCharacterController>();
	}

	public void LoadMaterial()
	{
		bool flag = _materialPlayer != null && _invulnerabilitymat != null && _invulnerabilitymat.mainTexture != null;
		if (_textureFailed || flag)
		{
			return;
		}
		_materialPlayer = null;
		_materialPlayer = base.transform.GetMaterial();
		_invulnerabilitymat = Object.Instantiate(Resources.Load("invulnerability_mat")) as Material;
		string propertyName = "_DF";
		if (_materialPlayer != null && _invulnerabilitymat != null)
		{
			if (GetComponent<SkinEffect>().LoadDefaultShader && _materialPlayer.mainTexture != null)
			{
				_invulnerabilitymat.mainTexture = _materialPlayer.mainTexture;
			}
			else if (_materialPlayer.HasProperty(propertyName))
			{
				try
				{
					_invulnerabilitymat.mainTexture = _materialPlayer.GetTexture(propertyName);
				}
				catch
				{
					_textureFailed = true;
				}
			}
			else
			{
				_textureFailed = true;
			}
		}
		if (_reloadDragon && !_textureFailed)
		{
			CheckPowerUpEnabled();
		}
	}

	private void Start()
	{
		if (!_dragonCharacterController.IsBot)
		{
			_joystickController = Object.FindObjectOfType<JoystickController>();
			EnableParticleSpeed();
			_specialProperties = GetComponent<ISpecialProperties>();
		}
		_reloadDragon = _powerUpController != null;
		if (!_reloadDragon)
		{
			_powerUpController = new PowerUpController();
		}
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.GYRO, Attack);
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameAttackname, Attack);
	}

	public bool ChangeDragon(PowerUpsDragonController powerUpsDragonController)
	{
		_powerUpController = powerUpsDragonController.PowerUpControllerRef;
		_powerUpController.UpdateDragonOwned(_dragonCharacterController);
		IsShielded = powerUpsDragonController.IsShielded;
		_shieldPowerUp = powerUpsDragonController.GetShield();
		return powerUpsDragonController.PowerUpControllerRef.CurrentActivePowerup != null && powerUpsDragonController.PowerUpControllerRef.CurrentActivePowerup.RemainingUses > 0f;
	}

	public PowerUpItem GetShield()
	{
		return _shieldPowerUp;
	}

	private void CheckPowerUpEnabled()
	{
		if (_powerUpController.HasActivePowerupEnabled || _powerUpController.HasPassivePowerupEnabled)
		{
			if (_powerUpController.IsInvulnerable)
			{
				EnableParticlePowerUp(_powerUpController.CurrentPassivePowerup);
			}
			else if (_powerUpController.HasTurbo)
			{
				ApplyParticleTurbo();
			}
			if ((bool)GameController.instance && _powerUpController.HasActivePowerupEnabled)
			{
				int numUses = _powerUpController.CurrentActivePowerup.GetNumUses();
				_powerUpController.CurrentActivePowerup.Init();
				_powerUpController.CurrentActivePowerup.ForceNumUses(numUses);
			}
		}
		if (IsShielded)
		{
			EnableShieldPowerUp(_shieldPowerUp, true);
		}
	}

	private void Update()
	{
		if ((bool)_dragonCharacterController && _dragonCharacterController.GetLifePlayer() != null && !_dragonCharacterController.GetLifePlayer().Dead && (!_dragonCharacterController.DragonPhotonView || _dragonCharacterController.DragonPhotonView.isMine) && (_powerUpController != null && (_powerUpController.HasActivePowerupEnabled || _powerUpController.HasPassivePowerupEnabled)))
		{
			_powerUpController.Update(Time.deltaTime);
			if (!_powerUpController.IsInvulnerable && _powerUpExist == PowerUpType.INVULNERABLE)
			{
				base.transform.changeMaterial(_materialPlayer);
				DisableParticlePowerUp(false);
				_powerUpExist = PowerUpType.NONE;
				GameController.instance.GameMode.PlayLevelMusic();
			}
			else if (!_powerUpController.HasTurbo && _powerUpExist == PowerUpType.TURBO)
			{
				_powerUpExist = PowerUpType.NONE;
				ApplyParticleNormalSpeed();
			}
			else if (!_powerUpController.HasInfiniteStamina && _powerUpExist == PowerUpType.STAMINA)
			{
				_powerUpExist = PowerUpType.NONE;
				_staminaParticle.GetComponent<ParticleSystem>().enableEmission = false;
			}
			else if (!_powerUpController.HasExtraJump && _powerUpExist == PowerUpType.EXTRA_JUMP)
			{
				_powerUpExist = PowerUpType.NONE;
				_dragonCharacterController.DragonGamePlayController.EnableThirdJump(false);
			}
			if ((bool)GameController.instance && GameController.instance.CurrentTutorial == TutorialType.ATTACK && _powerUpController.HasActivePowerupEnabled)
			{
				_powerUpController.CurrentActivePowerup.ReloadBaseTime();
			}
			if (MultiplayerGameController.instance == null && GameController.instance != null && _joystickController != null && !_powerUpController.HasActivePowerupEnabled)
			{
				_joystickController.DisableAttackButton();
			}
		}
	}

	public void SetJoystick(JoystickController js)
	{
		_joystickController = js;
	}

	public void PickedUpPowerUpWithId(PowerUpItem powerup, bool level)
	{
		_powerUpController.PickedUpPowerUp(_dragonCharacterController, powerup, level);
		ProcessPickedUpPowerUp(powerup, level);
		GameObject gameObject = ResourcesEx.Load<GameObject>("ItemPickedParticle").Instantiate();
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = base.transform.up;
		int num = 0;
		switch (powerup.ItemType)
		{
		case PowerUpType.TURBO:
			ApplyParticleTurbo();
			num = 1;
			break;
		case PowerUpType.SHIELD:
			EnableShieldPowerUp(powerup);
			num = -1;
			break;
		case PowerUpType.INVULNERABLE:
			EnableParticlePowerUp(powerup);
			num = 1;
			break;
		case PowerUpType.EXTRA_JUMP:
			ApplyExtraJumpPowerUp();
			num = -1;
			break;
		case PowerUpType.STAMINA:
			ApplyParticleStamina();
			_dragonCharacterController.DragonMovementController.SetEnergyToMax();
			num = 1;
			break;
		}
		if (num != -1 && MultiplayerGameController.instance == null && _dragonCharacterController == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			GameController.instance.GuiMain.InfoBooster[num].alpha = 1f;
			GameController.instance.GuiMain.InfoBooster[num].gameObject.SetActive(true);
			GameController.instance.GuiMain.InfoBooster[num].SetKey(getNameId(powerup));
		}
	}

	public void ProcessPickedUpPowerUp(PowerUpItem powerUp, bool isLevel)
	{
		if (!isLevel)
		{
			return;
		}
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			FunnelController funnelController = Object.FindObjectOfType<FunnelController>();
			int checkpointId = 0;
			if ((bool)funnelController)
			{
				checkpointId = funnelController.FunnelCheckpointRaw;
			}
			EventTrackerHelper.BoosterUsed(levelById.Name, levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, checkpointId, powerUp.Name, powerUp.Id, true);
		}
	}

	private string getNameId(PowerUpItem powerUp)
	{
		string result = string.Empty;
		switch (powerUp.Id)
		{
		case 0:
			result = "Attack_info";
			break;
		case 1:
			result = "Special_attack_info";
			break;
		case 2:
			result = "Shield_info";
			break;
		case 3:
			result = "Turbo_info";
			break;
		case 5:
			result = "Invulnerable_info";
			break;
		case 9:
			result = "Stamina_info";
			break;
		}
		return result;
	}

	private void EnableParticleSpeed()
	{
		DestroyPreviousParticle();
		EnableParticleMaxVelocity();
	}

	private void EnableParticleMaxVelocity()
	{
		if ((bool)IGameController.IGCInstance)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(base.transform.GetComponent<DragonCharacterController>());
			_speedParticle = Object.Instantiate(ResourcesEx.Load("Particle_Max_Velocity")) as GameObject;
			_speedParticle.GetComponent<ParticleSpeedDragon>().Dragon = proxyPlayer;
			_speedParticle.transform.parent = base.transform;
			_speedParticle.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
			_speedParticle.transform.localPosition = Vector3.up * 0.5f;
			_speedParticle.transform.localRotation = Quaternion.identity;
			_speedParticle.transform.Rotate(Vector3.up * 180f);
		}
	}

	private void EnableParticlePowerUp(PowerUpItem powerUpItem)
	{
		if (_powerUpExist == PowerUpType.INVULNERABLE || _powerUpExist == PowerUpType.TURBO || _powerUpExist == PowerUpType.EXTRA_JUMP || _powerUpExist == PowerUpType.STAMINA)
		{
			if (powerUpItem.ItemType != PowerUpType.SHIELD)
			{
				DestroyPreviousParticle();
				ApplyParticleNormalSpeed();
			}
			Material sharedMaterial = GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial;
			if (sharedMaterial != _materialPlayer)
			{
				sharedMaterial = _materialPlayer;
			}
		}
		if (powerUpItem.ItemType != PowerUpType.SHIELD)
		{
			string pathToResource = powerUpItem.PrefabName.Split('_')[1];
			_prefabParticlePowerUp = ResourcesEx.Load<GameObject>(pathToResource).Instantiate();
			_prefabParticlePowerUp.transform.parent = base.transform;
			_prefabParticlePowerUp.transform.localPosition = Vector3.zero;
			_prefabParticlePowerUp.transform.localScale = Vector3.one;
			_prefabParticlePowerUp.transform.localRotation = Quaternion.identity;
			if (powerUpItem.ItemType == PowerUpType.INVULNERABLE)
			{
				if ((_invulnerabilitymat == null || _invulnerabilitymat.mainTexture == null) && !_textureFailed)
				{
					LoadMaterial();
				}
				base.transform.changeMaterial(_invulnerabilitymat);
				MasterAudio.StopAllPlaylists();
				MasterAudio.StartPlaylist("StarPowerUp");
			}
			_powerUpExist = powerUpItem.ItemType;
		}
		else
		{
			string pathToResource2 = powerUpItem.PrefabName.Split('_')[1];
			_prefabParticleShield = ResourcesEx.Load<GameObject>(pathToResource2).Instantiate();
			_prefabParticleShield.transform.parent = base.transform;
			_prefabParticleShield.transform.localPosition = Vector3.zero + Vector3.up * 0.35f;
			_prefabParticleShield.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
			_prefabParticleShield.transform.localRotation = Quaternion.identity;
			_shieldPowerUp = powerUpItem;
		}
	}

	private void EnableShieldPowerUp(PowerUpItem powerUpItem, bool forceShield = false)
	{
		if (!IsShielded || forceShield)
		{
			EnableParticlePowerUp(powerUpItem);
		}
		IsShielded = true;
	}

	private void ApplyExtraJumpPowerUp()
	{
		_powerUpExist = PowerUpType.EXTRA_JUMP;
		_dragonCharacterController.DragonGamePlayController.EnableThirdJump(true);
	}

	public void DisableShieldPowerUp()
	{
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterShieldOff", base.transform.position);
		IsShielded = false;
		_shieldPowerUp = null;
		DisableParticlePowerUp(true);
	}

	public void DisablePassivePowerUp(bool restartSound = true)
	{
		if (_powerUpController.DisablePassivePowerUp())
		{
			base.transform.changeMaterial(_materialPlayer);
			DisableParticlePowerUp(false);
			_powerUpExist = PowerUpType.NONE;
			if (restartSound)
			{
				MasterAudio.StopAllPlaylists();
				GameController.instance.GameMode.PlayLevelMusic();
			}
			GUIMain.Instance.SetPassivePowerupUIEnabled(false);
		}
	}

	public void DisableActivePowerUp()
	{
		_powerUpController.DisableActivePowerUp();
		_joystickController.DisableAttackButton();
		GameController.instance.GuiMain.InfoBooster[0].gameObject.SetActive(false);
		GameController.instance.GuiMain.InfoBooster[0].alpha = 0f;
	}

	public void ImpactShieldPowerUp()
	{
		_impactsShield++;
		if ((float)_impactsShield >= _shieldPowerUp.Duration)
		{
			DisableShieldPowerUp();
			_impactsShield = 0;
		}
	}

	public bool HasPowerUpAttack()
	{
		return _powerUpController.CurrentActivePowerup != null;
	}

	public bool HasShield()
	{
		bool result = false;
		if (IsShielded)
		{
			DisableShieldPowerUp();
			result = true;
		}
		return result;
	}

	public void RemoveShieldAfter(float seconds)
	{
		_shieldId++;
		_prefabParticleShield.GetComponent<ShieldVisualController>().Init(seconds);
		StartCoroutine(CRRemoveShieldAfter(seconds, _shieldId));
	}

	private IEnumerator CRRemoveShieldAfter(float seconds, int shieldId)
	{
		yield return new WaitForSeconds(seconds);
		if (IsShielded && shieldId == _shieldId)
		{
			DisableShieldPowerUp();
		}
	}

	public Vector3 ApplyModifiersItems(Vector3 finalMove)
	{
		Vector3 result = finalMove;
		if (_powerUpController != null)
		{
			result.x *= _powerUpController.SpeedModifier;
			result.z *= _powerUpController.SpeedModifier;
			if (result.y > 0f)
			{
				result.y *= _powerUpController.JumpModifier;
			}
		}
		return result;
	}

	public void DisableParticlePowerUp(bool isShield)
	{
		if (isShield)
		{
			if ((bool)_prefabParticleShield)
			{
				Object.Destroy(_prefabParticleShield);
			}
		}
		else if ((bool)_prefabParticlePowerUp)
		{
			_prefabParticlePowerUp.GetComponent<ParticleSystem>().Stop();
			DestroyPreviousParticle(0.5f);
		}
	}

	public void Attack()
	{
		if (MultiplayerGameController.instance != null && IGameController.IGCInstance != null)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().UseNetworkPowerUp();
		}
		else if (_powerUpController.UseActivePowerup())
		{
			switch (_powerUpController.CurrentActivePowerup.ItemType)
			{
			case PowerUpType.ATTACK:
				_specialProperties.PerformSpecialAttack();
				break;
			case PowerUpType.SPECIAL_ATTACK:
				_specialProperties.PerformAttackFireball();
				break;
			default:
				Debug.LogError("Not current active power up");
				break;
			}
			TutorialAttackController tutorialAttackController = Object.FindObjectOfType<TutorialAttackController>();
			if ((bool)tutorialAttackController)
			{
				tutorialAttackController.DragonAttacks();
			}
		}
	}

	private void DestroyPreviousParticle(float delay = 0f)
	{
		if ((bool)_speedParticle)
		{
			GameObject speedParticle = _speedParticle;
			GameObject prefabParticlePowerUp = _prefabParticlePowerUp;
			_speedParticle = null;
			_prefabParticlePowerUp = null;
			Object.Destroy(speedParticle);
			Object.Destroy(prefabParticlePowerUp, delay);
		}
		if ((bool)_staminaParticle)
		{
			GameObject staminaParticle = _staminaParticle;
			GameObject prefabParticlePowerUp2 = _prefabParticlePowerUp;
			_staminaParticle = null;
			_prefabParticlePowerUp = null;
			Object.Destroy(staminaParticle);
			Object.Destroy(prefabParticlePowerUp2, delay);
		}
	}

	public void ApplyParticleTurbo()
	{
		if (_powerUpExist == PowerUpType.INVULNERABLE)
		{
			base.transform.changeMaterial(_materialPlayer);
		}
		DestroyPreviousParticle();
		ApplyParticleNormalSpeed();
		_powerUpExist = PowerUpType.TURBO;
		EnableParticleTurbo();
	}

	private void ApplyParticleStamina()
	{
		if (_powerUpExist == PowerUpType.INVULNERABLE)
		{
			base.transform.changeMaterial(_materialPlayer);
		}
		DestroyPreviousParticle();
		ApplyParticleNormalSpeed();
		_powerUpExist = PowerUpType.STAMINA;
		EnableParticleStamina();
	}

	private void EnableParticleTurbo()
	{
		_speedParticle = Object.Instantiate(Resources.Load("Particle_Turbo")) as GameObject;
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(base.transform.GetComponent<DragonCharacterController>());
		_speedParticle.GetComponent<ParticleTurbo>().Dragon = proxyPlayer;
		_speedParticle.transform.parent = base.transform;
		_speedParticle.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
		_speedParticle.transform.localPosition = Vector3.up * 0.5f;
		_speedParticle.transform.localRotation = Quaternion.identity;
		_speedParticle.transform.Rotate(Vector3.up * 180f);
	}

	private void EnableParticleStamina()
	{
		if ((bool)_staminaParticle)
		{
			Object.Destroy(_staminaParticle);
		}
		_staminaParticle = Object.Instantiate(Resources.Load("PFX_StaminaUp_01")) as GameObject;
		_staminaParticle.transform.parent = base.transform;
		_staminaParticle.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
		_staminaParticle.transform.localPosition = Vector3.up * 0.5f;
		_staminaParticle.transform.rotation = Quaternion.LookRotation(Vector3.up);
	}

	public void ApplyParticleNormalSpeed()
	{
		EnableParticleSpeed();
	}

	public void ForceMaxVelocityParticle()
	{
		EnableParticleSpeed();
		_speedParticle.GetComponent<ParticleSpeedDragon>().ForceMaxVelocity = true;
	}

	public void DisableForceMaxVelocityParticle()
	{
		if ((bool)_speedParticle)
		{
			_speedParticle.GetComponent<ParticleSpeedDragon>().ForceMaxVelocity = false;
		}
	}

	public void SlowMovementParticle(bool isActive)
	{
		if (isActive)
		{
			if (_particleSlow == null)
			{
				_particleSlow = ResourcesEx.Load<GameObject>("ParticleSlowMovement").Instantiate();
				_particleSlow.transform.parent = base.transform;
				_particleSlow.transform.localPosition = Vector3.zero + Vector3.up * 0.35f;
				_particleSlow.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
				_particleSlow.transform.localRotation = Quaternion.identity;
			}
			else
			{
				_particleSlow.SetActive(true);
			}
		}
		else if (_particleSlow != null)
		{
			_particleSlow.SetActive(false);
		}
	}
}
