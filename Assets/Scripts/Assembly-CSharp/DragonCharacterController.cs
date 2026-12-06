using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

[RequireComponent(typeof(DragonCollisionController))]
[RequireComponent(typeof(LifePlayer))]
[RequireComponent(typeof(DragonGamePlayController))]
[RequireComponent(typeof(DragonComboController))]
[RequireComponent(typeof(DragonInputsController))]
[RequireComponent(typeof(PowerUpsDragonController))]
public class DragonCharacterController : MonoBehaviour
{
	private CharacterController _charController;

	private PowerUpsDragonController _powerUpDragonController;

	private DragonInputsController _dragonInputsController;

	private PhotonView _dragonPhotonView;

	private DragonComboController _dragonComboController;

	private DragonCollisionController _dragonCollisionController;

	private DragonGamePlayController _dragonGamePlayController;

	private DragonMovementController _dragonMovementController;

	private SafePositionDragon _dragonSafePositionController;

	private LifePlayer _lifePlayerController;

	private Animator _animator;

	private Vector3 _lastSafeZone;

	public int DragonID;

	public int AttackPower = 5;

	public float AttackGrowPerLevel = 0.2f;

	public bool TutorialNoGravity;

	public bool _ignoreActions;

	public TutorialFlyController TutorialFly;

	public TutorialClimbController TutorialClimb;

	public TutorialDoubleJumpController TutorialDoubleJump;

	[HideInInspector]
	public int BreakBoxes;

	[HideInInspector]
	public int GlideAcumNoDying;

	[HideInInspector]
	public float DistanceAcumGlideNoDying;

	[HideInInspector]
	public int NumUsesPowerUpNetwork;

	private GameObject _shadow;

	private Transform _bone;

	private bool _isBot;

	private BotData _botData;

	private float BotMinBoosterTime;

	private float BotMaxBoosterTime;

	public string playerName = "NONE";

	public int playerID;

	private bool _isGrounded = true;

	public PowerUpsDragonController PowerUpDragonController
	{
		get
		{
			return _powerUpDragonController;
		}
	}

	public DragonInputsController DragonInputsController
	{
		get
		{
			return _dragonInputsController;
		}
	}

	public PhotonView DragonPhotonView
	{
		get
		{
			return _dragonPhotonView;
		}
	}

	public DragonComboController DragonComboController
	{
		get
		{
			return _dragonComboController;
		}
	}

	public DragonCollisionController DragonCollisionController
	{
		get
		{
			return _dragonCollisionController;
		}
	}

	public DragonGamePlayController DragonGamePlayController
	{
		get
		{
			return _dragonGamePlayController;
		}
	}

	public DragonMovementController DragonMovementController
	{
		get
		{
			return _dragonMovementController;
		}
	}

	public SafePositionDragon DragonSafePositionController
	{
		get
		{
			return _dragonSafePositionController;
		}
	}

	public Transform Bone
	{
		get
		{
			if (_bone == null)
			{
				_bone = base.transform.GetChildRecursive("Fire");
				if (_bone == null)
				{
					Debug.LogError("Doesn't exist bone Fire");
					GameObject gameObject = new GameObject("Fire");
					gameObject.transform.SetParent(base.transform);
					gameObject.transform.localPosition = Vector3.up * 0.5f + base.transform.forward * 0.5f;
					_bone = gameObject.transform;
				}
			}
			return _bone;
		}
	}

	public bool IsBot
	{
		get
		{
			return _isBot;
		}
		set
		{
			_isBot = value;
			if (_isBot && (bool)_dragonMovementController)
			{
				Object.Destroy(_dragonMovementController);
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerBot>();
			}
		}
	}

	public bool IsLocalPlayer
	{
		get
		{
			return !IsBot && (DragonPhotonView == null || DragonPhotonView.isMine);
		}
	}

	public BotData BotData
	{
		get
		{
			if (_botData == null)
			{
				SetupBotData();
			}
			return _botData;
		}
		set
		{
			_botData = value;
		}
	}

	public Vector3 center
	{
		get
		{
			return base.transform.position + Vector3.up * 0.5f;
		}
	}

	public bool IsGrounded
	{
		get
		{
			return _isGrounded;
		}
	}

	public bool CanThrowCoin { get; set; }

	private bool IsCollidingWithGround()
	{
		return PhysicsHelper.IsCollisionGround(base.transform);
	}

	private void Awake()
	{
		PrefabReferenceComponent componentInChildren = GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += OnPrefabLoaded;
		}
		_dragonSafePositionController = base.gameObject.AddComponent<SafePositionDragon>();
		_powerUpDragonController = GetComponent<PowerUpsDragonController>();
		_dragonInputsController = GetComponent<DragonInputsController>();
		_dragonComboController = GetComponent<DragonComboController>();
		_dragonCollisionController = GetComponent<DragonCollisionController>();
		_lifePlayerController = GetComponent<LifePlayer>();
		AddMovementController();
		_dragonPhotonView = GetComponent<PhotonView>();
		if (PhotonNetwork.connected && _dragonPhotonView != null && _dragonPhotonView.instantiationData != null)
		{
			playerID = (int)_dragonPhotonView.instantiationData[0];
			playerName = (string)_dragonPhotonView.instantiationData[1];
		}
		_dragonGamePlayController = GetComponent<DragonGamePlayController>();
		if (!_dragonGamePlayController)
		{
			_dragonGamePlayController = base.gameObject.AddComponent<DragonGamePlayController>();
		}
	}

	private void Start()
	{
		_charController = GetComponent<CharacterController>();
		_lastSafeZone = base.transform.position;
		LoadAnimator();
		DragonPrefabReferenceHelper.PrepareDefaultDragon(base.gameObject);
		if (IsLocalPlayer && UserState.Instance.IsDragonOwned(DragonID))
		{
			AttackPower += (int)((float)UserState.Instance.GetDragonLevel(DragonID) * AttackGrowPerLevel);
		}
		_shadow = Object.Instantiate(Resources.Load("ShadowDragon")) as GameObject;
		_shadow.transform.SetParent(base.transform);
		_shadow.transform.localPosition = Vector3.zero;
		_shadow.transform.localRotation = Quaternion.Euler(Vector3.left * 90f);
		_shadow.transform.localScale = Vector3.one;
	}

	public void SetupBotData()
	{
		if (IsBot && MultiplayerGameController.instance != null && MultiplayerGameController.instance.IsNetWorkedGame())
		{
			BotData botData = NetworkGameInfo.Instance.GetBotData(playerID);
			if (botData != null)
			{
				BotData = botData;
			}
			else
			{
				BotData = GameData.Instance.GetRandomBotData(NetworkGameInfo.Instance.Category);
			}
			SetMinBoosterTime(BotData.MinBoosterTime);
			SetMaxBoosterTime(BotData.MaxBoosterTime);
		}
	}

	public void SetMinBoosterTime(float boosterTime)
	{
		BotMinBoosterTime = boosterTime;
	}

	public void SetMaxBoosterTime(float boosterTime)
	{
		BotMaxBoosterTime = boosterTime;
	}

	private void Update()
	{
		if (IsBot) return;
		if (GameController.instance != null && !GameController.instance.LevelStarted) return;

		// Input and abilities (Jump, Special, Attack) are handled exclusively by DragonMovementController / DragonInputsController
	}

	private void FixedUpdate()
	{
		RefreshGrounded();
	}

	public void RefreshGrounded()
	{
		if (!DragonPhotonView || DragonPhotonView.isMine)
		{
			_isGrounded = _charController.isGrounded || IsCollidingWithGround();
		}
	}

	public void EnableShadow()
	{
		if (_shadow != null)
		{
			_shadow.SetActive(true);
		}
	}

	public void DisableShadow()
	{
		if (_shadow != null)
		{
			_shadow.SetActive(false);
		}
	}

	public bool IsEnabledShadow()
	{
		if (_shadow != null)
		{
			return _shadow.activeSelf;
		}
		return false;
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(_lastSafeZone, 1f);
	}

	private void AddMovementController()
	{
		if (!_dragonMovementController)
		{
			switch (GameData.Instance.GetDragonById(DragonID).SpecialSkillId)
			{
			case 0:
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerGlide>();
				break;
			case 1:
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerWallClimb>();
				break;
			case 2:
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerWallJump>();
				break;
			case 3:
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerFlapWings>();
				break;
			case 4:
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerClaw>();
				break;
			case 5:
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerStomp>();
				break;
			case 6:
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerDash>();
				break;
			default:
				_dragonMovementController = base.gameObject.AddComponent<DragonMovementController>();
				break;
			}
		}
	}

	private void OnPrefabLoaded()
	{
		LoadAnimator();
		DragonPrefabReferenceHelper.PrepareDefaultDragon(base.gameObject);
	}

	private void LoadAnimator()
	{
		_animator = GetComponentInChildren<Animator>();
		InitAnimator();
	}

	private void InitAnimator()
	{
		if (_animator != null && _animator.isInitialized)
		{
			_animator.SetBool("live", true);
		}
	}

	public void ShoutReadyToStart()
	{
		if (_dragonPhotonView != null)
		{
			_dragonPhotonView.RPC("ReadyToStart", PhotonTargets.Others, PhotonNetwork.player.customProperties["DL_ID"]);
		}
	}

	public void CommandTeleport(Vector3 position, bool isVictim)
	{
		if (_dragonPhotonView != null)
		{
			_dragonPhotonView.RPC("TeleportTo", PhotonTargets.All, position, isVictim);
		}
	}

	[PunRPC]
	private void ReadyToStart(int id)
	{
		Object.FindObjectOfType<NetworkManager>().OpponentReady(id);
	}

	[PunRPC]
	private void TeleportTo(Vector3 position, bool isVictim)
	{
		if (_dragonPhotonView.isMine)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_TELEPORT_START, base.transform.position, base.transform.rotation);
			base.transform.position = position;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_TELEPORT_END, base.transform.position, base.transform.rotation, base.transform);
			if (IsBot)
			{
				GetComponent<DragonMovementControllerBot>().ResetPathInPosition();
			}
			if (!IsBot && isVictim)
			{
				GUIMultiplayerMessages.instance.ShowBadNotification("tid_teleported_back");
			}
		}
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterTeleport", base.transform.position);
	}

	public void TeleportToPosition(Vector3 position, bool isVictim)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_TELEPORT_START, base.transform.position, base.transform.rotation);
		base.transform.position = position;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_TELEPORT_END, base.transform.position, base.transform.rotation, base.transform);
		if (IsBot)
		{
			GetComponent<DragonMovementControllerBot>().ResetPathInPosition();
		}
		if (!IsBot && isVictim)
		{
			GUIMultiplayerMessages.instance.ShowBadNotification("tid_teleported_back");
		}
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterTeleport", base.transform.position);
	}

	public int GetAttackPower()
	{
		return AttackPower;
	}

	public void SetSafeZone(Vector3 position)
	{
		_lastSafeZone = position;
	}

	public void ChangeAnimationGrounded(bool grounded)
	{
		SetAnimatorBool("Grounded", grounded);
	}

	public void SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation type)
	{
		if ((bool)GetComponent<NetworkDragon>())
		{
			GetComponent<NetworkDragon>().setTriggerAnimation(type);
		}
	}

	public void NetworkPowerUpPicked(NetworkPowerUp networkPowerUp)
	{
		PowerUpDragonController.PowerUpControllerRef.NetworlPowerUpPicked(networkPowerUp);
		if (this == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			if (MultiplayerGameController.instance.IsNetWorkedGame())
			{
				GUIMainMultiplayer.Instance.SetCurrentPowerUp(networkPowerUp);
			}
			else
			{
				GUIMain.Instance.SetMultiplayerCurrentPowerUp(networkPowerUp);
			}
			GetComponent<DragonInputsController>().GetJoystickController().EnableAttackButtonMultiplayer(networkPowerUp);
		}
		if (CanUseBoosters())
		{
			StartCoroutine(UseNetworkPowerUpIn(Random.Range(BotMinBoosterTime, BotMaxBoosterTime)));
		}
	}

	private bool CanUseBoosters()
	{
		return IsBot && ((PhotonNetwork.connected && PhotonNetwork.isMasterClient) || MultiplayerGameController.instance != null);
	}

	public void UseNetworkPowerUp()
	{
		if (!PowerUpDragonController.PowerUpControllerRef.HasNetworkPowerUp() || GetInputController().IgnoreInput)
		{
			return;
		}
		NetworkPowerUp networkPowerUp = PowerUpDragonController.PowerUpControllerRef.GetNetworkPowerUp();
		if (IGameController.IGCInstance != null)
		{
			if (MultiplayerGameController.instance.IsNetWorkedGame())
			{
				DragonPhotonView.RPC("UseBooster", PhotonTargets.All, (int)networkPowerUp.GetBoosterType());
			}
			else
			{
				NetworkPowerUp networkPowerUp2 = new NetworkPowerUp(networkPowerUp.GetBoosterType());
				networkPowerUp2.UsePowerUp(IGameController.IGCInstance.GetProxyPlayer(this));
			}
		}
		PowerUpDragonController.PowerUpControllerRef.NetworkPowerUpUsed();
		if (!(IGameController.IGCInstance != null) || !(this == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon()))
		{
			return;
		}
		bool flag = false;
		if (MultiplayerGameController.instance != null && MultiplayerGameController.instance.IsNetWorkedGame() && NetworkGameInfo.Instance != null)
		{
			foreach (KeyValuePair<string, MPTournamentGoalData> goalsDatum in GameData.Instance.GetTournamentsGoals().GetGoalsData())
			{
				if (goalsDatum.Value.IsActive && (goalsDatum.Value.TypeGoal == TypeTournamentGoal.USE_BOOSTER || goalsDatum.Value.TypeGoal == TypeTournamentGoal.USE_SPEC_BOOSTER))
				{
					flag = true;
					GameData.Instance.UpdateTournamentGoalProgress(goalsDatum.Key, 1, networkPowerUp.GetBoosterType());
				}
			}
			if (flag)
			{
				GameData.Instance.GetTournamentsGoals().SendTournamentGoalsProgressToBackend();
			}
		}
		DragonInputsController.GetJoystickController().DisableAttackButtonMultiplayer();
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			GUIMainMultiplayer.Instance.SetCurrentPowerUpEmpty();
		}
		else
		{
			GUIMain.Instance.SetMultiplayerCurrentPowerUpEmpty();
		}
	}

	private IEnumerator UseNetworkPowerUpIn(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (GetInputController().IgnoreInput)
		{
			StartCoroutine(UseNetworkPowerUpIn(1f));
		}
		else
		{
			UseNetworkPowerUp();
		}
	}

	public void DropBomb()
	{
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			PhotonNetwork.Instantiate("NetworkBomb", base.transform.position + Vector3.up * 0.5f - base.transform.forward, Quaternion.identity, 0);
		}
		else
		{
			Object.Instantiate(Resources.Load("NetworkBomb"), base.transform.position + Vector3.up * 0.5f - base.transform.forward, Quaternion.identity);
		}
	}

	public void DropSpikeBall()
	{
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			PhotonNetwork.Instantiate("NetworkSpikeBall", base.transform.position + Vector3.up - base.transform.forward * 2.5f, Quaternion.identity, 0);
		}
		else
		{
			Object.Instantiate(Resources.Load("NetworkSpikeBall"), base.transform.position + Vector3.up - base.transform.forward * 2.5f, Quaternion.identity);
		}
	}

	public DragonInputsController GetInputController()
	{
		return _dragonInputsController;
	}

	public DragonComboController GetComboController()
	{
		return _dragonComboController;
	}

	public DragonCollisionController GetCollisionController()
	{
		return _dragonCollisionController;
	}

	public LifePlayer GetLifePlayer()
	{
		return _lifePlayerController;
	}

	public DragonGamePlayController GetGamePlayController()
	{
		return _dragonGamePlayController;
	}

	public void SetAnimatorBool(string name, bool value)
	{
		if (_animator != null)
		{
			_animator.SetBool(name, value);
		}
	}

	public void SetAnimatorFloat(string name, float value)
	{
		if (_animator != null)
		{
			_animator.SetFloat(name, value);
		}
	}

	public void SetAnimationSpeed(float value)
	{
		if (_animator != null)
		{
			_animator.speed = value;
		}
	}

	public void SetAnimatorTrigger(string name)
	{
		if (_animator != null)
		{
			_animator.SetTrigger(name);
		}
	}

	public void ResetAnimatorTrigger(string name)
	{
		if (_animator != null)
		{
			_animator.ResetTrigger(name);
		}
	}

	public void Dead()
	{
		SetAnimatorTrigger("Death");
		SetAnimatorBool("live", false);
	}

	public float GetTimeAnimation()
	{
		if (_animator != null)
		{
			AnimationClip clip = _animator.GetCurrentAnimatorClipInfo(0)[0].clip;
			return Mathf.Max(1.5f, clip.length);
		}
		return 0f;
	}

	public void ThrowGreenShell()
	{
		PhotonNetwork.Instantiate("NetworkGreenShell", base.transform.position + Vector3.up * 0.5f + base.transform.forward * 1.5f, base.transform.rotation, 0);
	}

	public SpecialSkillData GetSpecialSkillData()
	{
		return GameData.Instance.GetSpecialSkillByDragonId(DragonID);
	}
}
