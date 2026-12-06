using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GameModeMicro : IGameMode
{
	[HideInInspector]
	public int HitsToRespawn = 1;

	[HideInInspector]
	public int Respawns = 1;

	public GameObject GameplayArea;

	private int _respawnsLeft;

	private bool _spawnGhost;

	private float _timeSpawnGhsot = 5f;

	private float _timeCoutnerStart;

	private DragonData _currentDragon;

	private int _skinId = -1;

	private bool _guiPortraitUpdated;

	private List<int> _waypointsToGO;

	private string _deathSource;

	private EnemyGhostMicroChallenge _egmc;

	public void Awake()
	{
		GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
		Respawns = 1;
	}

	public void Start()
	{
		_spawnGhost = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_active").AsBool;
		if (_spawnGhost && UserState.Instance.MicroSeriesPlayed)
		{
			float asFloat = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_time_to_spawm").AsFloat;
			float asFloat2 = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_time_spawn_per_level").AsFloat;
			_timeSpawnGhsot = asFloat - asFloat2 * (float)UserState.Instance.GetCurrentMicroSerie().LevelsCompleted;
			if (UserState.Instance.IsMicroSerieActive())
			{
				float asFloat3 = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_min_spawn_time").AsFloat;
				if (_timeSpawnGhsot < asFloat3)
				{
					_timeSpawnGhsot = asFloat3;
				}
			}
		}
		else
		{
			_spawnGhost = false;
		}
		if (UserState.Instance.IsMicroSerieActive())
		{
			_waypointsToGO = UserState.Instance.GetMicroLevelWaypointsNotCleared();
		}
		else
		{
			_waypointsToGO = new List<int>();
		}
		StartCoroutine(WaitForLoadAndStart());
	}

	private void OnDisable()
	{
		if ((bool)GameplayArea)
		{
			GameplayArea.gameObject.SetActive(false);
		}
	}

	private IEnumerator WaitForLoadAndStart()
	{
		while (!GameController.instance || !GameController.instance.ReadyToStart)
		{
			yield return null;
		}
		IGameController.IGCInstance.ForceRespawnWithoutOffset = true;
		GameObject player = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
		if (!TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.FAST_TRACK_INGAME, StartLevel))
		{
			StartLevel();
		}
	}

	private void StartLevel()
	{
		if ((bool)Camera.main.GetComponent<CameraThirdPerson>() && !Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			GameController.instance.LevelStart();
		}
		GameController.instance.AddJoystick();
		if ((bool)Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			Camera.main.transform.GetComponent<CameraThirdPerson>().setKinematicAround(true, showInterface);
		}
		else
		{
			if ((bool)CameraController.Instance)
			{
				CameraHelper.UpdateTriggersCamera(true);
			}
			showInterface();
		}
		if (!UserState.Instance.IsMicroSerieActive() || UserState.Instance.GetCurrentMicroSerie().CurrentLevel == 1)
		{
			MasterAudio.StopAllPlaylists();
			MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
			PlayLevelMusic();
		}
	}

	private void showInterface()
	{
		GameController.instance.ShowGUIScene();
		GameController.instance.LevelStart();
		GameController.instance.GuiMain.HighScoreCoinsUpdate(GetTotalCoins());
	}

	public void Update()
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.JoystickControllerRef != null && IGameController.IGCInstance.JoystickControllerRef.FlyButton != null)
		{
			bool activeSelf = IGameController.IGCInstance.JoystickControllerRef.FlyButton.gameObject.activeSelf;
			if (!activeSelf && !IGameController.IGCInstance.LevelEnded)
			{
				IGameController.IGCInstance.JoystickControllerRef.FlyButton.gameObject.SetActive(true);
			}
			else if (activeSelf && IGameController.IGCInstance.LevelEnded)
			{
				IGameController.IGCInstance.JoystickControllerRef.FlyButton.gameObject.SetActive(false);
			}
		}
		if (_spawnGhost && IGameController.IGCInstance.LevelStarted && !IGameController.IGCInstance.LevelEnded && _egmc == null)
		{
			_timeCoutnerStart += Time.deltaTime;
			if (_timeCoutnerStart > _timeSpawnGhsot)
			{
				DestroyGhost();
				Transform transform = GameObject.Find("SpawnPlayer").transform;
				if (transform != null)
				{
					_egmc = ((GameObject)Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Enemy_Ghost_Flyer", ResourcesFolderPathHelper.ENEMY)), transform.position + Vector3.up * 5f, transform.rotation)).GetComponent<EnemyGhostMicroChallenge>();
				}
			}
		}
		if (MicroSeriesUserState.AdminAutomaticDebug && IGameController.IGCInstance != null && IGameController.IGCInstance.LevelStarted && Object.FindObjectOfType<FinalCoin>() != null)
		{
			GameObject gameObject = Object.FindObjectOfType<FinalCoin>().gameObject;
			DragonCharacterController dragon = GameController.instance.PlayerControllerProxyRef.GetDragon();
			if (Vector3.Distance(gameObject.transform.position, dragon.transform.position) > 5f)
			{
				dragon.transform.position = gameObject.transform.position + Vector3.up;
			}
		}
	}

	public override void PrepareLevel()
	{
		base.PrepareLevel();
		RemoveItemsInGameplay();
		_respawnsLeft = Respawns;
		StartCoroutine(CreateGameplay());
	}

	public override void CoinPicked()
	{
		int totalCoins = GetTotalCoins();
		if (!GameController.instance.LevelEnded && UserState.Instance.IsMicroSerieActive() && _waypointsToGO.Count > 0 && totalCoins >= _waypointsToGO[0])
		{
			UserState.Instance.GetCurrentMicroSerie().WaypointCleared(_waypointsToGO[0]);
			SpawnReward(_waypointsToGO[0]);
			_waypointsToGO.RemoveAt(0);
		}
		GameController.instance.GuiMain.HighScoreCoinsUpdate(totalCoins);
	}

	public override int GetTotalCoins()
	{
		int num = UserState.Instance.MicroSeriesMaxCoinsPerSession;
		if (UserState.Instance.IsMicroSerieActive())
		{
			num += UserState.Instance.GetCurrentMicroSerie().CoinsCollected;
		}
		return num + GameController.instance.GetCoins();
	}

	private void SpawnReward(int wayPoint)
	{
		MicroRewardData microWayPointByWayPoint = GameData.Instance.GetMicroWayPointByWayPoint(wayPoint);
		if (microWayPointByWayPoint != null && GameController.instance != null && GameController.instance.GuiManager != null)
		{
			DLPrefabHelper.InstantiatePanelFeedRewardExtended(GameController.instance.GuiManager.containerAppearCollectedGem.gameObject, microWayPointByWayPoint.Reward, 3f);
		}
	}

	private void RemoveItemsInGameplay()
	{
		PrototypeHelper.FindAndRemoveRecursive<LevelResourceSpawnPoint>(GameplayArea.transform);
	}

	private IEnumerator CreateGameplay()
	{
		yield return new WaitForEndOfFrame();
		GUIMicroChallenge.Instance.DestroyGamePlayElements();
		if (IGameController.IGCInstance != null)
		{
			List<ProxyPlayer> players = IGameController.IGCInstance.ProxyPlayers;
			for (int i = 0; i < players.Count; i++)
			{
				DragonCharacterController dragonCharacterController = players[i].GetDragon();
				if ((bool)dragonCharacterController)
				{
					SafePositionDragon safePositionDragon = dragonCharacterController.DragonSafePositionController;
					if (safePositionDragon != null)
					{
						safePositionDragon.ClearUnsafeZones();
					}
				}
			}
		}
		GUIMicroChallenge.Instance.InstantiateEndLevelItem();
		GUIMicroChallenge.Instance.InstantiateCurrentGamePlayArea(GameplayArea);
	}

	public override void UpdateGUI()
	{
		if (IGameController.IGCInstance == null)
		{
			return;
		}
		if (UserState.Instance.IsMicroSerieActive())
		{
			MicroSeriesUserState currentMicroSerie = UserState.Instance.GetCurrentMicroSerie();
			if (currentMicroSerie != null)
			{
				GUI.SetMicroChallengeScore(GetTotalCoins());
			}
			if (!_guiPortraitUpdated && _currentDragon != null)
			{
				GUI.UpdateDragonSkin(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(_currentDragon.Id, _skinId));
			}
		}
		else
		{
			GUI.SetMicroChallengeScore(GameController.instance.GetCoins());
		}
		GUI.SetCoins(GameController.instance.GetCoins());
	}

	public override GameModeType GetGameMode()
	{
		return GameModeType.MICROLEVEL;
	}

	public void ResetLevel()
	{
		StartCoroutine(CreateGameplay());
		ProxyPlayer playerControllerProxyRef = IGameController.IGCInstance.PlayerControllerProxyRef;
		playerControllerProxyRef.GetDragon().GetLifePlayer().Restart();
		IGameController.IGCInstance.RestartController.Revive(playerControllerProxyRef);
		IGameController.IGCInstance.JoystickControllerRef.ForceActivateCurrentJoystick();
		playerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		Continue();
	}

	public void DragonHasDied()
	{
		_respawnsLeft--;
		UpdateGUI();
	}

	public bool HasRespawnsLeft()
	{
		return _respawnsLeft > 0;
	}

	public void SetDeathSource(string deathSource)
	{
		_deathSource = deathSource;
	}

	public override void GameLose()
	{
		Lose();
		if (UseContinues())
		{
			ShowPopUpRevive();
		}
		else
		{
			ShowElementsLooseScreen();
		}
	}

	private void Lose()
	{
		IGameController.IGCInstance.LevelEnd(false);
		IGameController.IGCInstance.LevelEnded = true;
		GameController.instance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().Dead();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().InfiniteInmune(true);
		DestroyGhost();
		MasterAudio.PlaySoundAndForget("GPDragonDeath");
		SetJoystickEnabled(false);
	}

	private void DestroyGhost()
	{
		_timeCoutnerStart = 0f;
		if (_egmc != null)
		{
			Object.Destroy(_egmc.gameObject);
			_egmc = null;
		}
	}

	public void Exit()
	{
		Lose();
		ShowElementsLooseScreen();
	}

	private bool UseContinues()
	{
		return GameData.Instance.GetGlobalByKey("use_continues").AsBool && UserState.Instance.GetCurrentMicroSerie().LevelsCompleted >= (int)GameData.Instance.GetGlobalSettingsByKey("need_levels_completed_to_appear_revive_fast_track");
	}

	public override void Continue()
	{
		if ((bool)GUIManager.instance)
		{
			GUIManager.instance.ForceDisableInfoMessage();
		}
		DestroyGhost();
		IGameController.IGCInstance.LevelEnded = false;
		IGameController.IGCInstance.StartLevel();
		base.Continue();
	}

	private void ShowPopUpRevive()
	{
		StartCoroutine(OnShowPopupRevive());
	}

	private IEnumerator OnShowPopupRevive()
	{
		yield return new WaitForSeconds(1f);
		PopupRevive pER = UIController.Instance.Push(POPUP_TYPE.POPUP_REVIVE, false) as PopupRevive;
		pER.SetCallbacks(EnableElementsAfterPopUpRevive, ContinueButton);
		UIController.Instance.EnableBlockScreen(true, false);
	}

	private void EnableElementsAfterPopUpRevive()
	{
		ShowElementsLooseScreen();
	}

	private void ContinueButton()
	{
		ResetLevel();
	}

	public void ShowElementsLooseScreen()
	{
		if (UserState.Instance.IsMicroSerieActive())
		{
			UserState.Instance.GetCurrentMicroSerie().SetDeathSource(_deathSource);
			UserState.Instance.GetCurrentMicroSerie().LifeLost(GameController.instance.GetCoins());
			GameController.instance.ResetCoins();
			StartCoroutine(WaitAndShowMicroChallengeScene());
		}
		else
		{
			ServiceLocator.Instance.LoadInitScreen(true);
		}
	}

	public override void GameLose(bool diePlayer)
	{
		GameLose();
	}

	public override void GameWins(float time)
	{
		IGameController.IGCInstance.LevelEnd(true);
		IGameController.IGCInstance.LevelEnded = true;
		DragonCharacterController dragon = GameController.instance.PlayerControllerProxyRef.GetDragon();
		dragon.PowerUpDragonController.DisableActivePowerUp();
		dragon.PowerUpDragonController.DisablePassivePowerUp();
		dragon.DragonMovementController.DisablePad();
		dragon.GetComponent<ISpecialProperties>().ReleaseAttack();
		SetJoystickEnabled(false);
		if (UserState.Instance.IsMicroSerieActive())
		{
			UserState.Instance.GetCurrentMicroSerie().LevelCompleted(GameController.instance.GetCoins());
			GameController.instance.ResetCoins();
			StartCoroutine(WaitAndShowMicroChallengeScene());
		}
		else
		{
			ServiceLocator.Instance.LoadInitScreen(true);
		}
	}

	private void SetJoystickEnabled(bool enabled)
	{
		if (IGameController.IGCInstance.JoystickControllerRef != null)
		{
			IGameController.IGCInstance.ActivateJoystick(enabled);
		}
	}

	public override DragonData GetLevelDragonData()
	{
		if (_currentDragon == null)
		{
			InitDragonData();
		}
		return _currentDragon;
	}

	private void InitDragonData()
	{
		if (UserState.Instance.IsMicroSerieActive())
		{
			int dragonId = UserState.Instance.GetCurrentMicroSerie().GetCurrentDragonData().Id;
			int skinId = UserState.Instance.GetCurrentMicroSerie().GetCurrentSkinData().SkinID;
			DragonPrefabReferenceHelper.SetupDragonAndSkin(ref dragonId, ref skinId);
			_currentDragon = GameData.Instance.GetDragonById(dragonId);
			_skinId = skinId;
		}
		else
		{
			_currentDragon = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
		}
	}

	public override int GetForcedSkin()
	{
		return _skinId;
	}

	private IEnumerator WaitAndShowMicroChallengeScene()
	{
		yield return new WaitForSeconds(1f);
		GUIMicroChallenge.Instance.Transition();
	}
}
