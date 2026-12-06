using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class IGameController : MonoBehaviour
{
	public delegate void LevelStartDelegate();

	public delegate void LevelEndDelegate();

	public const string IngameUILayer = "UI";

	public const string IngameUIEffectsLayer = "InGameUIEffects";

	public const int DefaultLifeValue = int.MaxValue;

	public const int DefaultEnergyValue = int.MaxValue;

	public static IGameController IGCInstance = null;

	public bool Is2DLevel;

	public bool ForceRespawnWithoutOffset;

	[HideInInspector]
	public int CurrentLife = int.MaxValue;

	[HideInInspector]
	public float CurrentLifePercent = 1f;

	[HideInInspector]
	public bool DragonChangedEF;

	[HideInInspector]
	public int EnergyBeforeChange = int.MaxValue;

	protected Action _audioLoadedCallback;

	[HideInInspector]
	public bool CameraFree;

	[HideInInspector]
	public bool LevelStarted;

	[HideInInspector]
	public bool LevelEnded;

	[HideInInspector]
	public ComboCoinsReward ComboRewards;

	[HideInInspector]
	public Camera InGameUIEffectsCamera;

	private JoystickController _joystickController;

	private bool _isAutoFlyEnabled;

	private ProxyPlayer _playerControllerProxyBot;

	private ProxyPlayer _playerControllerProxy;

	public List<ProxyPlayer> ProxyPlayers = new List<ProxyPlayer>();

	private List<IEnemy> _enemies;

	private List<Box> _boxes;

	private List<Egg> _eggs;

	private List<BreakableBlock> _breakableBlocks;

	private List<PlatformDisappear> _platformsDisappear;

	private List<SwitchGenericButton> _switchButtons;

	public IEnemy CurrentBoss;

	private Dictionary<int, GamePlayDragonData> usedDragonIDs = new Dictionary<int, GamePlayDragonData>();

	[HideInInspector]
	public int _skinsUsed;

	protected int _yieldFramesCount = 2;

	public int ReviveGems { get; set; }

	[HideInInspector]
	public bool AudioLoaded { get; private set; }

	public IRestartController RestartController { get; set; }

	public JoystickController JoystickControllerRef
	{
		get
		{
			if (_joystickController == null)
			{
				_joystickController = UnityEngine.Object.FindObjectOfType<JoystickController>();
			}
			return _joystickController;
		}
		set
		{
			_joystickController = value;
		}
	}

	public bool IsAutoFlyEnabled
	{
		get
		{
			return _isAutoFlyEnabled;
		}
		set
		{
			_isAutoFlyEnabled = value;
		}
	}

	public bool IsFlyPressed
	{
		get
		{
			if (GameData.Instance.GetGlobalSettingsByKeyBool("joystick_click_glide", false))
			{
				if (ProxyPadController.Instance.PadControlManager.ButtonJustPressed(IPadControlInputManager.kGameFlyname))
				{
					_isAutoFlyEnabled = !_isAutoFlyEnabled;
				}
				return _isAutoFlyEnabled;
			}
			return ProxyPadController.Instance.PadControlManager.ButtonPressed(IPadControlInputManager.kGameFlyname) || ProxyPadController.Instance.PadControlManager.ButtonPressed(IPadControlInputManager.kGameJumpname);
		}
	}

	public static float GameTimeScale { get; private set; }

	public ProxyPlayer PlayerControllerProxyRef
	{
		get
		{
			return _playerControllerProxy;
		}
		set
		{
			_playerControllerProxy = value;
		}
	}

	public ProxyPlayer PlayerControllerProxyBotRef
	{
		get
		{
			return _playerControllerProxyBot;
		}
		set
		{
			_playerControllerProxyBot = value;
		}
	}

	public static event LevelStartDelegate LevelStartEvent;

	public static event LevelEndDelegate LevelEndEvent;

	static IGameController()
	{
		IGameController.LevelStartEvent = delegate
		{
		};
		IGameController.LevelEndEvent = delegate
		{
		};
	}

	public static void SetPause(bool isPaused)
	{
		if (isPaused)
		{
			GameTimeScale = 0f;
		}
		else
		{
			GameTimeScale = 1f;
		}
	}

	public void UseDragon(int id)
	{
		if (!usedDragonIDs.ContainsKey(id))
		{
			DragonData dragonById = GameData.Instance.GetDragonById(id);
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(id);
			usedDragonIDs.Add(id, new GamePlayDragonData(id, dragonById.Name, dragonOwnedById.Level, (int)(dragonOwnedById.MaxHealth() * CurrentLifePercent), dragonOwnedById.SelectedSkin));
			if (dragonOwnedById.SelectedSkin != 0)
			{
				_skinsUsed++;
			}
		}
	}

	public Dictionary<int, GamePlayDragonData> GetUsedDragons()
	{
		return usedDragonIDs;
	}

	public int GetUsedDragonsCount()
	{
		return usedDragonIDs.Count;
	}

	private void LoadAdminPanel()
	{
		AdminController adminController = SharedDataDragon.Instance.adminController;
		if (adminController == null)
		{
			ServiceLocator.Instance.LoadingManager.LoadLevelAdditive("GUIAdminPanel");
		}
	}

	protected virtual void Awake()
	{
		if (this is NetworkGameController)
		{
			RestartController = base.gameObject.AddComponent<RestartControllerMultiplayer>();
		}
		else if (UserState.Instance.IsMicroSerieActive())
		{
			RestartController = base.gameObject.AddComponent<RestartControllerFastTrack>();
		}
		else
		{
			RestartController = base.gameObject.AddComponent<RestartControllerSinglePlayer>();
		}
		RestartController.Init();
		IGCInstance = this;
		GameTimeScale = Time.timeScale;
		PrepareRenderSettings();
		_enemies = new List<IEnemy>();
		_boxes = new List<Box>();
		_eggs = new List<Egg>();
		_breakableBlocks = new List<BreakableBlock>();
		_platformsDisappear = new List<PlatformDisappear>();
		_switchButtons = new List<SwitchGenericButton>();
		PrototypeHelper.AddPerformanceInfo();
		GameObject gameObject = this.gameObject;
		CoordsHudOverlay component = gameObject.GetComponent<CoordsHudOverlay>();
		if ((object)component == null)
		{
			gameObject.AddComponent<CoordsHudOverlay>();
		}
	}

	private void PrepareRenderSettings()
	{
		RenderData.ApplySettings();
		RenderData.SetupCameraCulling(Camera.main);
#if UNITY_EDITOR || DL_PC_RESTORE
		DL_RuntimeVisualFix.FixLighting();
		DL_RuntimeVisualFix.FixRenderers();
#endif
	}

	private IEnumerator StartFpsRequlatorWithDelay(float time)
	{
		yield return new WaitForSeconds(time);
		base.gameObject.AddComponent<FPSRegulator>().Init(0.16f, 20f, 30);
	}

	protected virtual void Start()
	{
		ProxyPadController.Instance.PadNavigation.DisableFocus();
		ProxyPadController.Instance.PadNavigation.LooseFocus();
		InGameUIEffectsCamera = PrototypeHelper.InstantiateResource<Camera>(ResourcesFolderPathHelper.GetFullPath("CameraInGameUIEffects", ResourcesFolderPathHelper.CAMERAS));
		InGameUIEffectsCamera.fieldOfView = Camera.main.fieldOfView;
		InGameUIEffectsCamera.transform.parent = Camera.main.transform;
		InGameUIEffectsCamera.transform.localPosition = Vector3.zero;
		InGameUIEffectsCamera.transform.localRotation = Quaternion.identity;
		InGameUIEffectsCamera.useOcclusionCulling = false;
		if (ComboRewards == null)
		{
			GameObject gameObject = new GameObject("ComboRewards");
			gameObject.transform.parent = base.gameObject.transform;
			ComboRewards = gameObject.AddComponent<ComboCoinsReward>();
		}
		usedDragonIDs = new Dictionary<int, GamePlayDragonData>();
		UseDragon(UserState.Instance.CurrentDragonID);
	}

	protected IEnumerator WaitAndLoadGameObject(ResourceRequest request, string name, int yieldFramesCount, Action callback)
	{
		if (request != null)
		{
			while (!request.isDone)
			{
				yield return null;
			}
		}
		for (int i = 0; i < yieldFramesCount; i++)
		{
			yield return null;
		}
		if (request != null && request.asset != null)
		{
			GameObject go = UnityEngine.Object.Instantiate(request.asset) as GameObject;
			if (go != null)
			{
				go.name = name;
			}
		}
		if (callback != null)
		{
			callback();
		}
	}

	protected void AudioResourceLoaded()
	{
		AudioLoaded = true;
		MasterAudio.PlaySoundAndForget("LVLAmbient");
		if (_audioLoadedCallback != null)
		{
			_audioLoadedCallback();
			_audioLoadedCallback = null;
		}
	}

	public void RegisterAudioLoaded(Action action)
	{
		_audioLoadedCallback = (Action)Delegate.Combine(_audioLoadedCallback, action);
	}

	public void UnregisterAudioLoaded(Action action)
	{
		_audioLoadedCallback = (Action)Delegate.Remove(_audioLoadedCallback, action);
	}

	protected virtual void OnDisable()
	{
		IGCInstance = null;
	}

	public void ActivateJoystick(bool activate, bool onlyJoystick = false)
	{
		if (activate)
		{
			JoystickControllerRef.ActivateCurrentJoystick(onlyJoystick);
		}
		else
		{
			JoystickControllerRef.DeactivateCurrentJoystick(onlyJoystick);
		}
	}

	public void PlaySoundCoin()
	{
		MasterAudio.PlaySoundAndForget("GPCoinPicked");
	}

	public ProxyPlayer GetProxyPlayer(DragonCharacterController dragon)
	{
		for (int i = 0; i < ProxyPlayers.Count; i++)
		{
			if (ProxyPlayers[i].GetDragon() == dragon)
			{
				return ProxyPlayers[i];
			}
		}
		return null;
	}

	public List<IEnemy> GetEnemies()
	{
		return new List<IEnemy>(_enemies);
	}

	public List<Box> GetBoxes()
	{
		return new List<Box>(_boxes);
	}

	public List<Egg> GetEggs()
	{
		return new List<Egg>(_eggs);
	}

	public List<BreakableBlock> GetBreakableBlocks()
	{
		return new List<BreakableBlock>(_breakableBlocks);
	}

	public void AddSwitchButton(SwitchGenericButton switchButton)
	{
		if (!_switchButtons.Contains(switchButton))
		{
			_switchButtons.Add(switchButton);
		}
	}

	public void RemoveSwitchButton(SwitchGenericButton switchButton)
	{
		if (_switchButtons.Contains(switchButton))
		{
			_switchButtons.Remove(switchButton);
		}
	}

	public void CheckEnemyInSwitchButton(GameObject enemy)
	{
		for (int i = 0; i < _switchButtons.Count; i++)
		{
			_switchButtons[i].CheckEnemyInButton(enemy);
		}
	}

	public void AddEnemy(IEnemy enemy)
	{
		if (!_enemies.Contains(enemy))
		{
			_enemies.Add(enemy);
		}
	}

	public void RemoveEnemy(IEnemy enemy)
	{
		if (_enemies.Contains(enemy))
		{
			CheckEnemyInSwitchButton(enemy.gameObject);
			_enemies.Remove(enemy);
		}
	}

	public List<PlatformDisappear> GetPlatformsDisappear()
	{
		return new List<PlatformDisappear>(_platformsDisappear);
	}

	public void AddPlatform(PlatformDisappear platform)
	{
		if (!_platformsDisappear.Contains(platform))
		{
			_platformsDisappear.Add(platform);
		}
	}

	public void RemovePlatform(PlatformDisappear platform)
	{
		if (_platformsDisappear.Contains(platform))
		{
			_platformsDisappear.Remove(platform);
		}
	}

	public void AddBox(Box box)
	{
		if (!_boxes.Contains(box))
		{
			_boxes.Add(box);
		}
	}

	public void RemoveBox(Box box)
	{
		if (_boxes.Contains(box))
		{
			_boxes.Remove(box);
		}
	}

	public void AddEgg(Egg egg)
	{
		if (!_eggs.Contains(egg))
		{
			_eggs.Add(egg);
		}
	}

	public void RemoveEgg(Egg egg)
	{
		if (_eggs.Contains(egg))
		{
			_eggs.Remove(egg);
		}
	}

	public void AddBreakableBlock(BreakableBlock bb)
	{
		if (!_breakableBlocks.Contains(bb))
		{
			_breakableBlocks.Add(bb);
		}
	}

	public void RemoveBreakableBlock(BreakableBlock bb)
	{
		if (_breakableBlocks.Contains(bb))
		{
			_breakableBlocks.Remove(bb);
		}
	}

	public void AddDamageTaken(int dragonId, int hp, int damage)
	{
		if (usedDragonIDs.ContainsKey(dragonId))
		{
			usedDragonIDs[dragonId].UpdateDamageTaken(hp, damage);
		}
	}

	public void AddDamageDealt(int dragonId, int damage)
	{
		if (usedDragonIDs.ContainsKey(dragonId))
		{
			usedDragonIDs[dragonId].UpdateDamageDealt(damage);
		}
	}

	public void EnemyKilled(int dragonId, EnemyType enemyType)
	{
		if (usedDragonIDs.ContainsKey(dragonId))
		{
			usedDragonIDs[dragonId].EnemyKilled(enemyType);
		}
	}

	public bool IsMicroLevel()
	{
		return GameController.instance != null && GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.MICROLEVEL;
	}

	public void StartLevel()
	{
		LevelStarted = true;
		// Private sessions omit backend performance telemetry; gameplay and events stay authentic.
#if UNITY_EDITOR
		if (!DL_LocalGameplayData.Active)
#endif
		if (GameData.Instance.GetGlobalBackendByKey("quality_stats_track_performance").AsBool)
		{
			PerformanceTracker component = GetComponent<PerformanceTracker>();
			if (component == null)
			{
				base.gameObject.AddComponent<PerformanceTracker>();
			}
		}
		if (IGameController.LevelStartEvent != null)
		{
			IGameController.LevelStartEvent();
		}
	}

	public void LevelEnd(bool succeed)
	{
		LevelStarted = false;
		if (GameData.Instance.HeartSpentOnFail && succeed && GameData.Instance.GameMode != GAMEMODE.MICRO_SERIES)
		{
			ResourceData resource = new ResourceData(GameResourcesManager.ResourceType.LIVES, 1);
			UserState.Instance.AddResource(resource, "Stage_win", EventTrackerHelper.GetStageSessionUID());
		}
		PerformanceTracker component = GetComponent<PerformanceTracker>();
		if (component != null)
		{
			component.SendReport();
		}
		if (IGameController.LevelEndEvent != null)
		{
			IGameController.LevelEndEvent();
		}
	}
}
