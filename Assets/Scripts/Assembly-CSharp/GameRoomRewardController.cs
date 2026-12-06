using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GameRoomRewardController : IGameController
{
	private int _rewardsToOpen;

	private int _rewardsOpened;

	private RewardRoomData _rD;

	public static GameRoomRewardController instance;

	[HideInInspector]
	public GUIMainRewardRoom GUIMain;

	private bool _levelEnd;

	private float _timeCounter;

	public RewardRoomData RewardRoom
	{
		get
		{
			return _rD;
		}
	}

	public int RewardToOpen
	{
		get
		{
			return _rewardsToOpen;
		}
	}

	public int RewardOpened
	{
		get
		{
			return _rewardsOpened;
		}
	}

	public ResourceData CurrentReward
	{
		get
		{
			return _rD.GetResourceById(_rewardsOpened);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		Object.Instantiate(Resources.Load("DynamicSoundGroupLevel"));
		Object.Instantiate(Resources.Load("DynamicSoundGroupLevelEnd"));
		UserState.Instance.LevelStart(GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel));
	}

	private void SpawnPlayer()
	{
		Transform transform = base.transform.Find("SpawnPlayer");
		if (transform != null)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
			GameObject gameObject = Object.Instantiate(ResourcesEx.Load(dragonById.PrefabName)) as GameObject;
			gameObject.transform.position = transform.position;
			gameObject.transform.rotation = transform.rotation;
			gameObject.transform.setPositionInGround();
			base.PlayerControllerProxyRef = new ProxyPlayer(gameObject.GetComponent<DragonCharacterController>());
			ProxyPlayers.Add(base.PlayerControllerProxyRef);
		}
	}

	private IEnumerator OnLevelComplete()
	{
		yield return new WaitForSeconds(2f);
		MasterAudio.PlaySoundAndForget("EpisodeComplete");
		GUIMain.AppearRewards();
	}

	public void BreakBox(Vector3 position)
	{
		ResourceData rD = _rD.GetResourceById(_rewardsOpened);
		string gachaPrefab = GameResourcesManager.GetGachaPrefab(rD.TypeResource, rD.Type);
		GameObject gameObject = Object.Instantiate(Resources.Load(gachaPrefab), position, Quaternion.identity) as GameObject;
		RewardMagnet rewardMagnet = gameObject.AddComponent<RewardMagnet>();
		_rewardsOpened++;
		GUIMain.UpdateNumReward();
		if (_rewardsOpened == _rewardsToOpen)
		{
			instance.GUIMain.HideTitle();
			base.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		}
		rewardMagnet.CallbackEnd = delegate
		{
			MasterAudio.PlaySoundAndForget("EFGatchaPrize");
			instance.GUIMain.InstantiateParticleReward(rD);
			if (_rewardsOpened == _rewardsToOpen && !_levelEnd)
			{
				_levelEnd = true;
				base.JoystickControllerRef.DeactivateCurrentJoystick();
				StartCoroutine(OnLevelComplete());
			}
		};
	}

	protected override void Start()
	{
		UIController.Instance.HideTopBlockScreen();
		base.Start();
		ServiceLocator.Instance.AllowSync(false);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			_rD = GameData.Instance.GetRewardRoomByLevel(levelById.Id);
			if (_rD != null)
			{
				_rewardsToOpen = _rD.LengthResources;
			}
		}
		if (_rD == null)
		{
			ServiceLocator.Instance.LoadInitScreen();
			return;
		}
		GameObject gameObject = GameObject.Find("Room");
		if ((bool)gameObject)
		{
			int numChestAvailable = _rD.NumChestAvailable;
			gameObject.transform.GetChild(numChestAvailable).gameObject.SetActive(true);
			Transform child = gameObject.transform.GetChild(numChestAvailable);
			for (int i = 0; i < child.childCount; i++)
			{
				DynamicBoxRewardRoom componentInChildren = child.GetChild(i).GetComponentInChildren<DynamicBoxRewardRoom>();
				componentInChildren.InitAnimation(i);
			}
		}
		base.JoystickControllerRef = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnJoystickPrefab();
		ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnGUIPrefab();
		SpawnPlayer();
		StartCoroutine(OnLoadJoystick());
		StartCoroutine(EnableRewardRoomMusic());
	}

	private IEnumerator EnableRewardRoomMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist("SecretChamber");
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
	}

	private IEnumerator OnLoadJoystick()
	{
		yield return new WaitForSeconds(0.5f);
		base.JoystickControllerRef.SetPlayer(base.PlayerControllerProxyRef);
		base.JoystickControllerRef.FireButton.gameObject.SetActive(false);
		base.JoystickControllerRef.FlyButton.gameObject.SetActive(false);
	}

	protected override void OnDisable()
	{
		base.JoystickControllerRef = null;
		GUIMain = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseObjects();
		}
		base.OnDisable();
	}

	private void Update()
	{
		_timeCounter += Time.deltaTime;
	}

	public float GetTime()
	{
		return _timeCounter;
	}
}
