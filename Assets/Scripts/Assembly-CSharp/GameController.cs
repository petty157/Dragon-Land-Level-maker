using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : IGameController
{
	public const float GravityForce = -4f;

	public static GameController instance;

	[HideInInspector]
	public int MaxNumberOfItemsPerRun = 3;

	public IGameMode GameMode;

	[HideInInspector]
	public bool autoHelp = true;

	[HideInInspector]
	public bool CoinMagnetEnabled = true;

	[HideInInspector]
	public bool ApplyTimeCounter = true;

	[HideInInspector]
	public GUIGameSceneController GUISceneController;

	[HideInInspector]
	public Dictionary<int, List<int>> collectedItemsCatched = new Dictionary<int, List<int>>();

	[HideInInspector]
	public Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>> collectedItemsGenericCatched = new Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>>();

	[HideInInspector]
	public Dictionary<int, int> collectedBrick = new Dictionary<int, int>();

	private int _coinCoutner;

	[HideInInspector]
	public int _enemyKilledCounter;

	[HideInInspector]
	public int _enemyDamageAmount;

	[HideInInspector]
	public int _itemPickedCounter;

	[HideInInspector]
	public int _itemPickedPotionHpCounter;

	[HideInInspector]
	public int _piecesLostCounter;

	[HideInInspector]
	public int _lifePickedCounter;

	[HideInInspector]
	public GameObject containerFireball;

	private float _timeCounter;

	private ThrowEventPlayMaker _throwEventPlayMaker;

	private int _numberOfItemsUsed;

	public TutorialType CurrentTutorial { get; set; }

	public GUIMain GuiMain
	{
		get
		{
			if (GUISceneController != null)
			{
				return GUISceneController.GUIScene;
			}
			return null;
		}
	}

	public GUIManager GuiManager
	{
		get
		{
			if (GUISceneController != null)
			{
				return GUISceneController.GUIManager;
			}
			return null;
		}
	}

	public bool ReadyToStart
	{
		get
		{
			return base.JoystickControllerRef != null;
		}
	}

	public bool IsBossMusic { get; set; }

	public GamePlayExperienceController GamePlayExperienceController { get; set; }

	public int NumberOfItemsUsed
	{
		get
		{
			return _numberOfItemsUsed;
		}
		private set
		{
			if (value >= _numberOfItemsUsed)
			{
			}
		}
	}

	public bool CanUserUseMoreItems
	{
		get
		{
			return NumberOfItemsUsed < MaxNumberOfItemsPerRun;
		}
	}

	public int GetItemsPickedCount(GameResourcesManager.ResourceType type)
	{
		if (collectedItemsGenericCatched.Count > 0)
		{
			List<ItemCollected> value = new List<ItemCollected>();
			if (collectedItemsGenericCatched.TryGetValue(type, out value))
			{
				return value.Count;
			}
		}
		return 0;
	}

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		GamePlayExperienceController = new GamePlayExperienceController();
		if (GameMode == null)
		{
			GameObject gameObject = new GameObject("Missing-GameMode");
			if (GameData.Instance.GameMode == GAMEMODE.MICRO_SERIES)
			{
				GameMode = gameObject.AddComponent<GameModeMicro>();
			}
			else
			{
				GameMode = gameObject.AddComponent<GameModeNormal>();
			}
			gameObject.transform.parent = base.transform;
		}
		SpawnPlayer();
		CurrentTutorial = TutorialType.NONE;
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null && levelById.LevelGameType == LevelData.GameType.MULTIPLAYER_GRINDING)
		{
			StartCoroutine(WaitAndLoadGameObject(Resources.LoadAsync("DynamicSoundGroupLevel_MP"), "DynamicSoundGroupLevel_MP", _yieldFramesCount, base.AudioResourceLoaded));
		}
		else if ((bool)GameObject.Find("DynamicSoundGroupLevel"))
		{
			AudioResourceLoaded();
		}
		else
		{
			StartCoroutine(WaitAndLoadGameObject(Resources.LoadAsync("DynamicSoundGroupLevel"), "DynamicSoundGroupLevel", _yieldFramesCount, base.AudioResourceLoaded));
		}
		if (GameData.Instance.GameMode != GAMEMODE.MICRO_SERIES)
		{
			UserState.Instance.LevelStart(GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel));
			UpdateIdentifiersCollectedItems.UpdateCollectedItems();
		}
	}

	protected override void Start()
	{
		base.Start();
		CameraHelper.UpdateTriggersCamera(false);
		GameMode.PrepareLevel();
		base.JoystickControllerRef = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnJoystickPrefab();
		GUISceneController = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnGUIPrefab();
		NumberOfItemsUsed = 0;
		if (base.PlayerControllerProxyRef.GetDragon() != null)
		{
			ISpecialProperties component = base.PlayerControllerProxyRef.GetDragon().GetComponent<ISpecialProperties>();
			if (component != null)
			{
				component.SetParticles();
			}
		}
	}

	private void Update()
	{
		if (!LevelStarted)
		{
			return;
		}
		if (ApplyTimeCounter)
		{
			_timeCounter += Time.deltaTime;
		}
		if ((bool)GuiMain)
		{
			if (GameMode.GUI == null)
			{
				GameMode.GUI = GuiMain;
			}
			else
			{
				GameMode.UpdateGUI();
			}
		}
	}

	public bool IsGameMode(IGameMode.GameModeType GameModeType)
	{
		return GameMode.GetGameMode() == GameModeType;
	}

	private void SpawnPlayer()
	{
		if (MultiplayerGameController.instance != null)
		{
			SpawnNetworkPlayer[] array = Object.FindObjectsOfType<SpawnNetworkPlayer>();
			if (array.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].PlayerIndex == 1)
				{
					DragonData dragonById = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
					GameObject gameObject = Object.Instantiate(ResourcesEx.Load(dragonById.PrefabName)) as GameObject;
					gameObject.transform.position = array[i].transform.position;
					gameObject.transform.rotation = array[i].transform.rotation;
					if (IGameController.IGCInstance.Is2DLevel)
					{
						gameObject.transform.localScale = gameObject.transform.localScale * dragonById.Scale2D;
						gameObject.transform.forward = Vector3.right;
					}
					gameObject.transform.setPositionInGround();
					base.PlayerControllerProxyRef = new ProxyPlayer(gameObject.GetComponent<DragonCharacterController>());
					ProxyPlayers.Add(base.PlayerControllerProxyRef);
				}
			}
			return;
		}
		SpawnPlayer spawnPlayer = Object.FindObjectOfType<SpawnPlayer>();
		if (!(spawnPlayer != null))
		{
			return;
		}
		DragonData levelDragonData = GameMode.GetLevelDragonData();
		int forcedSkin = GameMode.GetForcedSkin();
		GameObject gameObject2 = Object.Instantiate(ResourcesEx.Load(levelDragonData.PrefabName)) as GameObject;
		if (forcedSkin >= 0)
		{
			SkinEffect componentInChildren = gameObject2.GetComponentInChildren<SkinEffect>();
			if (componentInChildren != null)
			{
				componentInChildren.ForceSkinId = forcedSkin;
			}
		}
		gameObject2.transform.position = spawnPlayer.transform.position;
		gameObject2.transform.rotation = spawnPlayer.transform.rotation;
		if (IGameController.IGCInstance.Is2DLevel)
		{
			gameObject2.transform.localScale = gameObject2.transform.localScale * levelDragonData.Scale2D;
			gameObject2.transform.forward = Vector3.right;
		}
		gameObject2.transform.setPositionInGround();
		base.PlayerControllerProxyRef = new ProxyPlayer(gameObject2.GetComponent<DragonCharacterController>());
		ProxyPlayers.Add(base.PlayerControllerProxyRef);
		SetPlayerToPlayMaker();
	}

	public float GetLevelTimeCounter()
	{
		return _timeCounter;
	}

	public void ResetTimeCounter()
	{
		_timeCounter = 0f;
	}

	public void StartTutorial()
	{
		TutorialController.instance.CreateTutorialScreen();
		Object.Instantiate(Resources.Load("Popups/ScreenInputTutorial"), Vector3.zero, Quaternion.identity);
	}

	public void AddJoystick()
	{
		base.JoystickControllerRef.SetPlayer(base.PlayerControllerProxyRef);
	}

	public bool PlayerUsedItem(ItemData itemData)
	{
		if (!CanPlayerUseItems())
		{
			return false;
		}
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(itemData.ItemType, itemData.ItemCategory);
		if (powerUpItem != null && powerUpItem.UsePowerUp())
		{
			if (!SharedDataDragon.Instance.EnableTutorialBooster && !SharedDataDragon.Instance.EnableTutorialChest)
			{
				NumberOfItemsUsed++;
			}
			SpawnPowerUpItem(powerUpItem);
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			if (levelById != null)
			{
				FunnelController funnelController = Object.FindObjectOfType<FunnelController>();
				int checkpointId = 0;
				if ((bool)funnelController)
				{
					checkpointId = funnelController.FunnelCheckpointRaw;
				}
				EventTrackerHelper.BoosterSpending(levelById.Name, levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, checkpointId, powerUpItem.Name, powerUpItem.Id, true);
			}
			return true;
		}
		return false;
	}

	public void ResetCoins()
	{
		_coinCoutner = 0;
	}

	public int GetCoins()
	{
		return _coinCoutner;
	}

	public float GetTime()
	{
		return _timeCounter;
	}

	public void ResetLevel()
	{
		ServiceLocator.Instance.LoadingManager.LoadLevelBundle(SceneManager.GetActiveScene().name);
	}

	public void CoinPicked()
	{
		AddExperience(GAMEPLAY_ITEM.COIN);
		_coinCoutner++;
		GameMode.CoinPicked();
	}

	public void AddExperience(GAMEPLAY_ITEM item)
	{
		GamePlayExperienceController.AddXP(UserState.Instance.CurrentDragonID, item);
	}

	public void CoinsPicked(int num)
	{
		_coinCoutner += num;
	}

	public void LevelStart()
	{
		StartLevel();
		GameMode.GameStarts();
		base.PlayerControllerProxyRef.GetDragon().gameObject.AddComponent<SkillEffect>();
		if (!IGameController.IGCInstance.IsMicroLevel())
		{
			MasterAudio.StopAllPlaylists();
			MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
			GameMode.PlayLevelMusic();
		}
	}

	public void ReviveSoundMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		if (!IsBossMusic)
		{
			GameMode.PlayLevelMusic();
		}
		else
		{
			MasterAudio.StartPlaylist("BossPlaylist");
		}
	}

	public void LevelComplete()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		if ((bool)CameraController.Instance)
		{
			CameraController.Instance.DisableCamera();
		}
		LevelEnd(true);
		if (base.PlayerControllerProxyRef != null)
		{
			base.PlayerControllerProxyRef.GetDragon().DragonCollisionController.IsInmune = true;
		}
		DisableGUI();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().SetAnimatorTrigger("LevelUp");
	}

	public void ShowEndLevel()
	{
		GUISceneController.ShowCompleteLevel();
	}

	public void LevelComplete(float secondsToWait)
	{
		LevelEnd(true);
		if (base.PlayerControllerProxyRef != null)
		{
			base.PlayerControllerProxyRef.GetDragon().DragonCollisionController.IsInmune = true;
		}
		DisableGUI();
		StartCoroutine(WaitAndShowResults(secondsToWait));
		if (!IGameController.IGCInstance.IsMicroLevel())
		{
			MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		}
		MasterAudio.PlaySoundAndForget("ANDragonFinish");
	}

	public void LevelFailedWithDead()
	{
		LevelEnd(false);
		ShowDragonDeathAnimation();
		float globalSettingsByKey = GameData.Instance.GetGlobalSettingsByKey("time_appear_popup_revive", 2f);
		StartCoroutine(WaitAndShowGUIDeath(globalSettingsByKey));
	}

	public void LevelFailedWithoutDead()
	{
		LevelEnd(false);
		ShowDragonDeathAnimation();
		StartCoroutine(WaitAndShowGUIDeath(2f));
	}

	private void ShowDragonDeathAnimation()
	{
		if ((bool)CameraController.Instance && CameraController.Instance.IsCameraScroll())
		{
			CameraController.Instance.StopCameraScroll();
		}
		base.PlayerControllerProxyRef.GetDragon().Dead();
		base.PlayerControllerProxyRef.GetDragon().ResetAnimatorTrigger("Hit");
		base.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		MasterAudio.PlaySoundAndForget("GPDragonDeath");
	}

	public void DisableGUI()
	{
		base.JoystickControllerRef.HideAllArrows();
		GUITutorial gUITutorial = Object.FindObjectOfType<GUITutorial>();
		if ((bool)gUITutorial)
		{
			Object.Destroy(gUITutorial.gameObject);
		}
		GUISceneController.HideGameGUI();
	}

	public void ShowGUIDialogBoss()
	{
		if (ServiceLocator.IsValid)
		{
			GUISceneController.GUIDialogBossScreen = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnDialogBossPrefab();
		}
	}

	public void HideGUIDialogBoss()
	{
		GUISceneController.GUIDialogBossScreen = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseDialogBoss();
		}
	}

	public void ShowGUIScene()
	{
		GUISceneController.ShowGameGUI();
	}

	public void ForceAttackButton()
	{
		base.JoystickControllerRef.EnableAttackButton();
	}

	public void ContinuePlaying(ProxyPlayer dragon)
	{
		dragon.GetDragon().Dead();
		base.RestartController.Revive(dragon);
		ActivateJoystick(true);
		dragon.GetDragon().GetInputController().IgnoreInput = false;
		dragon.GetDragon().GetCollisionController().TemporallyInmuneInGUIScene(3f);
		StartLevel();
	}

	private void SpawnPowerUpItem(PowerUpItem item)
	{
		DragonCharacterController dragon = base.PlayerControllerProxyRef.GetDragon();
		Vector3 position = dragon.gameObject.transform.position;
		position += 3f * dragon.gameObject.transform.up;
		GameObject gameObject = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(item.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), position, dragon.gameObject.transform.rotation) as GameObject;
		Booster componentInChildren = gameObject.GetComponentInChildren<Booster>();
		if (componentInChildren != null)
		{
			Shadow component = componentInChildren.GetComponent<Shadow>();
			if ((bool)component)
			{
				Object.Destroy(component);
			}
			componentInChildren.PlayerCreatedPowerupWithId(item);
			componentInChildren.SetInLevel(false);
		}
	}

	private IEnumerator hideContainerFireball()
	{
		yield return new WaitForSeconds(0.1f);
		if (!containerFireball)
		{
			containerFireball = GameObject.FindGameObjectWithTag("ContainerFireball");
		}
		if ((bool)containerFireball)
		{
			containerFireball.SetActive(false);
		}
	}

	private IEnumerator restoreValues()
	{
		yield return new WaitForSeconds(0.001f);
		GameObject labelObject = GameObject.FindGameObjectWithTag("LabelFireball");
		if ((bool)containerFireball && (bool)labelObject)
		{
			labelObject.GetComponent<UILabel>().alpha = 1f;
			labelObject.transform.localScale = Vector3.one;
		}
	}

	private IEnumerator WaitAndShowGUIDeath(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (!GameData.Instance.GetGlobalSettingsByKeyBool("use_continues") || !GameMode.CanContinue)
		{
			DisableGUI();
		}
		else
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		}
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		if (GuiMain != null && GuiMain.SpriteFadePanel != null)
		{
			GuiMain.SpriteFadePanel.alpha = 0f;
		}
		GUISceneController.ShowLevelLoose(true);
	}

	private IEnumerator WaitAndShowResults(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		DisableGUI();
		GUISceneController.ShowCompleteLevel();
	}

	public bool CanPlayerUseItems()
	{
		return NumberOfItemsUsed < MaxNumberOfItemsPerRun;
	}

	protected override void OnDisable()
	{
		base.JoystickControllerRef = null;
		GUISceneController = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseObjects();
		}
		base.OnDisable();
		instance = null;
	}

	public int GetCurrentItemsPicked(GameResourcesManager.ResourceType type)
	{
		if (collectedItemsGenericCatched.ContainsKey(type))
		{
			return collectedItemsGenericCatched[type].Count;
		}
		return 0;
	}

	public void ChangeDragon(int id, Vector3 positionSpawn, Quaternion rotation)
	{
		StopAllCoroutines();
		RestoreIgnoreInput(id, positionSpawn, rotation);
	}

	private void SetPlayerToPlayMaker()
	{
		FsmGameObject fsmGameObject = FsmVariables.GlobalVariables.GetFsmGameObject("Player");
		if (fsmGameObject != null)
		{
			fsmGameObject.Value = base.PlayerControllerProxyRef.GetDragon().gameObject;
		}
		_throwEventPlayMaker = GetComponent<ThrowEventPlayMaker>();
	}

	public void ThrowEventPMaker(string name)
	{
		if ((bool)_throwEventPlayMaker)
		{
			_throwEventPlayMaker.ThrowEventPMaker(name);
		}
	}

	private void RestoreIgnoreInput(int id, Vector3 positionSpawn, Quaternion rotation)
	{
		bool flag = false;
		DragonChangedEF = true;
		EnergyBeforeChange = base.PlayerControllerProxyRef.GetDragon().DragonMovementController.Energy;
		base.RestartController.LastSafePosition = base.PlayerControllerProxyRef.GetDragon().DragonSafePositionController.GetSafePosition();
		base.RestartController.LastSafeRotation = base.PlayerControllerProxyRef.GetDragon().DragonSafePositionController.GetSafeRotation();
		GameObject gameObject = Object.Instantiate(ResourcesEx.Load(GameData.Instance.GetDragonById(id).PrefabName), base.PlayerControllerProxyRef.GetDragon().transform.position, base.PlayerControllerProxyRef.GetDragon().transform.rotation) as GameObject;
		base.PlayerControllerProxyRef.GetDragon().gameObject.tag = "Untagged";
		GameObject gameObject2 = base.PlayerControllerProxyRef.GetDragon().gameObject;
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameJumpname, base.PlayerControllerProxyRef.GetDragon().DragonMovementController.Jump);
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGameAttackname, base.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.Attack);
		flag = gameObject.GetComponent<DragonCharacterController>().PowerUpDragonController.ChangeDragon(gameObject2.GetComponent<DragonCharacterController>().PowerUpDragonController);
		Object.DestroyImmediate(gameObject2);
		DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
		base.PlayerControllerProxyRef.ChangeDragon(component);
		base.PlayerControllerProxyRef.GetDragon().gameObject.AddComponent<SkillEffect>();
		ProxyPlayers[0] = base.PlayerControllerProxyRef;
		SetPlayerToPlayMaker();
		GameMode.CreateObjectPool();
		GUIMain.Instance.LifeDragon.Reload();
		UserState.Instance.ChangeDragon(id, false);
		if (!TutorialManager.Instance.IsTutorialActive())
		{
			UIController.Instance.HideTopBlockScreen();
		}
		else
		{
			gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			gameObject.GetComponent<DragonCharacterController>().GetInputController()._ignoreMovement = true;
		}
		gameObject.GetComponent<DragonCharacterController>().GetCollisionController().TemporallyInmuneInGUIScene(1f);
		MasterAudio.PlaySoundAndForget("EFChangeDragon");
		AddJoystick();
		if (base.JoystickControllerRef != null)
		{
			base.JoystickControllerRef.ForceActivateCurrentJoystick();
			if (flag)
			{
				base.JoystickControllerRef.EnableAttackButton();
			}
		}
	}
}
