using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkGameController : IGameController
{
	private const float CooldownTimeOffset = 4f;

	public static NetworkGameController instance;

	[HideInInspector]
	public GUIMultiplayerSceneController GUISceneController;

	private GUIMainMultiplayer _mainGUI;

	private bool _startCooldown;

	private float _serverStartTime;

	private float _localStartTime;

	private float _timeLeft;

	private int _playersFinished;

	public bool gameStarted;

	private bool _raceFinished;

	private bool _finished;

	private List<CheckPointId> _checkpoints;

	private int[] _playerCheckpoints = new int[4];

	private int _hitCount;

	[HideInInspector]
	public List<ProxyPlayer> CurrentRanking;

	[HideInInspector]
	public List<int> FinalRanking;

	[HideInInspector]
	public List<int> LocalFinalRanking;

	public static readonly int EndPlayersForPodium = 4;

	public static readonly float WaitTimeForPodium = 5f;

	public int CurrentPosition
	{
		get
		{
			for (int i = 0; i < CurrentRanking.Count; i++)
			{
				if (CurrentRanking[i] == base.PlayerControllerProxyRef)
				{
					return i;
				}
			}
			return 0;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		StartCoroutine(WaitAndLoadGameObject(Resources.LoadAsync("DynamicSoundGroupLevel_MP"), "DynamicSoundGroupLevel_MP", _yieldFramesCount, base.AudioResourceLoaded));
		_timeLeft = GameData.Instance.GetGlobalSettingsByKeyInt("multiplayer_time", 120);
		_playersFinished = 0;
		FinalRanking = new List<int>();
		LocalFinalRanking = new List<int>();
		CurrentRanking = new List<ProxyPlayer>();
		UserState.Instance.LevelStartMultiplayer(NetworkGameInfo.Instance.BotCount());
	}

	public void ResetTimer()
	{
		_timeLeft = 12000f;
	}

	protected override void Start()
	{
		base.Start();
		base.JoystickControllerRef = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnJoystickPrefab();
		GUISceneController = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnGUIMultiplayerPrefab();
		DragonCharacterController[] array = UnityEngine.Object.FindObjectsOfType<DragonCharacterController>();
		DragonCharacterController[] array2 = array;
		foreach (DragonCharacterController dragonCharacterController in array2)
		{
			dragonCharacterController.GetInputController().IgnoreInput = true;
		}
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Combine(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnEventHandler));
		CheckPointId[] collection = UnityEngine.Object.FindObjectsOfType<CheckPointId>();
		_checkpoints = new List<CheckPointId>(collection);
		_checkpoints.Sort((CheckPointId cp1, CheckPointId cp2) => cp1.idCheckPoint.CompareTo(cp2.idCheckPoint));
		CreateObjectPool();
	}

	private void Update()
	{
		if (!_mainGUI)
		{
			_mainGUI = UnityEngine.Object.FindObjectOfType<GUIMainMultiplayer>();
		}
		if (!LevelStarted && _startCooldown)
		{
			float a = _serverStartTime - (float)PhotonNetwork.time;
			float b = _localStartTime - Time.realtimeSinceStartup;
			float num = Mathf.Min(a, b);
			if (num <= 0f)
			{
				StartRunning();
			}
		}
		if (LevelStarted)
		{
			RecalculatePlayerPositions();
			if (!LevelEnded && (bool)_mainGUI)
			{
				_mainGUI.SetCurrentPosition(CurrentPosition + 1);
			}
			_timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);
			if ((bool)_mainGUI)
			{
				_mainGUI.SetTimeLeft(_timeLeft);
			}
			if (!_raceFinished && PhotonNetwork.isMasterClient && _timeLeft <= 0f)
			{
				PhotonNetwork.RaiseEvent(12, null, true, RaiseEventOptions.Default);
				OnEventHandler(12, null, base.PlayerControllerProxyRef.GetDragon().playerID);
				StartCoroutine(WaitAndPreparePodium(2f));
				_raceFinished = true;
			}
		}
	}

	private void OnDestroy()
	{
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Remove(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnEventHandler));
	}

	public void OnEventHandler(byte eventCode, object content, int sender)
	{
		switch ((NetworkEvents.ENetCode)eventCode)
		{
		case NetworkEvents.ENetCode.DATA_PREPARE_TO_START:
			StartGame((float)content);
			break;
		case NetworkEvents.ENetCode.DATA_ENTER_GOALZONE:
			OnEnterGoalZone(content);
			break;
		case NetworkEvents.ENetCode.DATA_RACE_FINISHED:
			StopPlayerAndShowFinish();
			break;
		case NetworkEvents.ENetCode.DATA_UPDATE_FINAL_RANK:
			OnUpdateRanking(content, sender);
			break;
		case NetworkEvents.ENetCode.DATA_START_PODIUM:
			OnStartPodium();
			break;
		case NetworkEvents.ENetCode.DATA_GET_GEM:
			OnPlayerGotGem(content, sender);
			break;
		}
	}

	private void SendRankingMessage(int playerID, int rankingPos)
	{
		int[] array = new int[2] { playerID, rankingPos };
		PhotonNetwork.RaiseEvent(13, array, true, RaiseEventOptions.Default);
		OnEventHandler(13, array, base.PlayerControllerProxyRef.GetDragon().playerID);
	}

	private void OnEnterGoalZone(object content)
	{
		int num = (int)content;
		if (LocalFinalRanking.Contains(num))
		{
			return;
		}
		LocalFinalRanking.Add(num);
		if (PhotonNetwork.isMasterClient && !FinalRanking.Contains(num))
		{
			FinalRanking.Add(num);
			SendRankingMessage(num, FinalRanking.Count);
			if (FinalRanking.Count.Equals(EndPlayersForPodium))
			{
				PreparePodium();
			}
		}
		_playersFinished++;
		switch (_playersFinished)
		{
		case 1:
			_timeLeft = Mathf.Min(_timeLeft, 31f);
			break;
		case 2:
			_timeLeft = Mathf.Min(_timeLeft, 16f);
			break;
		case 3:
			_timeLeft = Mathf.Min(_timeLeft, 6f);
			break;
		case 4:
			_timeLeft = 0f;
			break;
		}
	}

	private void OnUpdateRanking(object content, int sender)
	{
		int[] array = (int[])content;
		int num = array[0];
		int num2 = array[1];
		NetworkGameInfo.Instance.SetRanking(num, num2);
		if (!LocalFinalRanking.Contains(num))
		{
			LocalFinalRanking.Add(num);
		}
		if (base.PlayerControllerProxyRef.GetDragon().playerID == num)
		{
			if (!_finished)
			{
				if (num2 == 1)
				{
					AchievementController.Instance.WinMultiplayerRace();
				}
				Finish(num2);
				_finished = true;
			}
		}
		else
		{
			if (!PhotonNetwork.isMasterClient)
			{
				return;
			}
			foreach (ProxyPlayer proxyPlayer in IGameController.IGCInstance.ProxyPlayers)
			{
				if (proxyPlayer.GetDragon().playerID == num && proxyPlayer.GetDragon().IsBot)
				{
					FinishBot(num2);
				}
			}
		}
	}

	private void FinishBot(int rankingPos)
	{
		if (rankingPos.Equals(1))
		{
			MultiplayerRewardData mPReward = GameData.Instance.GetMPReward(rankingPos);
			bool flag = UnityEngine.Random.Range(0f, 1f) < mPReward.GemsRatio;
			NetworkGameInfo.Instance.WinnerReceivedGem = flag;
			PhotonNetwork.RaiseEvent(15, flag ? 1 : 0, true, RaiseEventOptions.Default);
		}
	}

	private void OnStartPodium()
	{
		PhotonNetwork.SendOutgoingCommands();
		PhotonNetwork.Disconnect();
		ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle("MultiplayerPodium");
	}

	public bool HasPlayerFinished(ProxyPlayer player)
	{
		return FinalRanking.Contains(player.GetDragon().playerID);
	}

	public void SetPlayerCheckpoint(int playerId, int checkpointId)
	{
		_playerCheckpoints[playerId] = checkpointId;
	}

	private bool FirstInCheckpoints(ProxyPlayer d1, ProxyPlayer d2)
	{
		if (_playerCheckpoints[d1.GetDragon().playerID] > _playerCheckpoints[d2.GetDragon().playerID])
		{
			return true;
		}
		if (_playerCheckpoints[d1.GetDragon().playerID] == _playerCheckpoints[d2.GetDragon().playerID])
		{
			CheckPointId checkPointId = _checkpoints[_playerCheckpoints[d1.GetDragon().playerID]];
			Vector3 vector = checkPointId.transform.InverseTransformPoint(d1.GetDragon().transform.position);
			Vector3 vector2 = checkPointId.transform.InverseTransformPoint(d2.GetDragon().transform.position);
			if (Mathf.Abs(vector.z - vector2.z) < 0.01f)
			{
				return d1.GetDragon().playerID < d2.GetDragon().playerID;
			}
			return vector.z > vector2.z;
		}
		return false;
	}

	private void RecalculatePlayerPositions()
	{
		CurrentRanking.Clear();
		foreach (ProxyPlayer proxyPlayer in ProxyPlayers)
		{
			if (proxyPlayer == null || !(proxyPlayer.GetDragon() != null))
			{
				continue;
			}
			for (int i = 0; i <= CurrentRanking.Count; i++)
			{
				if (i == CurrentRanking.Count)
				{
					CurrentRanking.Add(proxyPlayer);
					break;
				}
				if (FirstInCheckpoints(proxyPlayer, CurrentRanking[i]))
				{
					CurrentRanking.Insert(i, proxyPlayer);
					break;
				}
			}
		}
		foreach (ProxyPlayer proxyPlayer2 in ProxyPlayers)
		{
			if (proxyPlayer2 == null || proxyPlayer2.GetDragon() == null)
			{
				CurrentRanking.Add(proxyPlayer2);
			}
		}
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

	public void PrepareStartGame()
	{
		float num = (float)PhotonNetwork.time + 4f;
		PhotonNetwork.RaiseEvent(10, num, true, RaiseEventOptions.Default);
		StartGame(num);
	}

	public void StartGame(float serverTime)
	{
		if (gameStarted)
		{
			return;
		}
		gameStarted = true;
		if (GUISceneController != null)
		{
			GUISceneController.ShowGameGUI();
		}
		if (GUIMultiplayerMessages.instance != null)
		{
			GUIMultiplayerMessages.instance.ShowMultiplayerStartCountDown(serverTime, 4f);
		}
		DragonCharacterController[] array = UnityEngine.Object.FindObjectsOfType<DragonCharacterController>();
		DragonCharacterController[] array2 = array;
		foreach (DragonCharacterController dragonCharacterController in array2)
		{
			if (dragonCharacterController != null)
			{
				if (dragonCharacterController.GetInputController() != null)
				{
					dragonCharacterController.GetInputController().IgnoreInput = true;
				}
				ProxyPlayer proxyPlayer = GetProxyPlayer(dragonCharacterController);
				if (proxyPlayer == null)
				{
					ProxyPlayers.Add(new ProxyPlayer(dragonCharacterController));
				}
			}
		}
		if (base.JoystickControllerRef != null)
		{
			base.JoystickControllerRef.SetPlayer(base.PlayerControllerProxyRef);
		}
		_serverStartTime = serverTime;
		_localStartTime = Time.realtimeSinceStartup + 4f;
		_startCooldown = true;
		ResetMasterConfig();
	}

	private void StartRunning()
	{
		StartLevel();
		base.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		for (int i = 0; i < ProxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = ProxyPlayers[i];
			if (proxyPlayer.IsValidDragon())
			{
				DragonCharacterController dragon = proxyPlayer.GetDragon();
				dragon.DragonInputsController.IgnoreInput = false;
				if (dragon.DragonPhotonView.isMine)
				{
					dragon.gameObject.AddComponent<SkillEffectNetwork>();
				}
			}
		}
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.25f);
		MasterAudio.StartPlaylist("MultiPlayer");
	}

	public int GetCurrentRankPosition(ProxyPlayer dragon)
	{
		return CurrentRanking.IndexOf(dragon) + 1;
	}

	public void SetLocalPlayer(DragonCharacterController player)
	{
		base.PlayerControllerProxyRef = new ProxyPlayer(player);
		ProxyPlayers.Add(base.PlayerControllerProxyRef);
		player.GetInputController().IgnoreInput = true;
		CameraThirdPerson component = Camera.main.GetComponent<CameraThirdPerson>();
		component.Init();
		component.setKinematic(true);
		component.setKinematicAround(true, null);
	}

	public void PlayerReachesGoalZone(ProxyPlayer dragon)
	{
		dragon.GetDragon().GetInputController().IgnoreInput = true;
		if (dragon == base.PlayerControllerProxyRef)
		{
			PhotonNetwork.RaiseEvent(11, dragon.GetDragon().playerID, true, RaiseEventOptions.Default);
			OnEventHandler(11, dragon.GetDragon().playerID, dragon.GetDragon().playerID);
			MasterAudio.PlaySoundAndForget("GPBigCoinPicked");
		}
		else if (PhotonNetwork.isMasterClient && dragon.GetDragon().IsBot)
		{
			PhotonNetwork.RaiseEvent(11, dragon.GetDragon().playerID, true, RaiseEventOptions.Default);
			OnEventHandler(11, dragon.GetDragon().playerID, dragon.GetDragon().playerID);
		}
	}

	private void Finish(int rankingPos)
	{
		NetworkGameInfo.Instance.RankingPos = rankingPos;
		GameObject gameObject = GameObject.Find("GoalZoneParticles");
		if (gameObject != null)
		{
			ParticleEmitter component = gameObject.GetComponent<ParticleEmitter>();
			if (component != null)
			{
				component.emit = false;
			}
		}
		GUIMultiplayerMessages.instance.SetSOSMessageActive(false);
		LevelEnded = true;
		EventController.instance.LevelComplete(base.PlayerControllerProxyRef);
		GUIMultiplayerMessages.instance.ShowMutiplayerFinish();
		_mainGUI.SetCurrentPosition(rankingPos);
		ActivateJoystick(false);
		bool flag = UserState.Instance.LevelCompleteMultiplayer(true, false, false, rankingPos, NetworkGameInfo.Instance.BotCount(), _hitCount);
		if (rankingPos.Equals(1))
		{
			NetworkGameInfo.Instance.WinnerReceivedGem = flag;
			PhotonNetwork.RaiseEvent(15, flag ? 1 : 0, true, RaiseEventOptions.Default);
		}
		MasterAudio.FadeAllPlaylistsToVolume(0.25f, 1f);
	}

	private void OnPlayerGotGem(object content, int sender)
	{
		NetworkGameInfo.Instance.WinnerReceivedGem = (int)content == 1;
	}

	public void SlowPlayer(ProxyPlayer target, float time)
	{
		if (this != null)
		{
			StartCoroutine(SlowPlayerWithElapsed(target, time));
		}
	}

	private void StopPlayerAndShowFinish()
	{
		_raceFinished = true;
		if (!HasPlayerFinished(IGameController.IGCInstance.PlayerControllerProxyRef))
		{
			GUIMultiplayerMessages.instance.ShowMutiplayerFinish();
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = true;
		}
		if (!PhotonNetwork.isMasterClient)
		{
			return;
		}
		foreach (ProxyPlayer proxyPlayer in IGameController.IGCInstance.ProxyPlayers)
		{
			if (proxyPlayer.GetDragon().IsBot)
			{
				proxyPlayer.GetDragon().DragonInputsController.IgnoreInput = true;
			}
		}
	}

	private void SetPlayerSlow(ProxyPlayer target, bool value)
	{
		if (target != null && !(target.GetDragon() == null))
		{
			if (target.GetDragon().DragonPhotonView.isMine)
			{
				target.GetDragon().DragonInputsController.SlowMovement(value);
			}
			target.GetDragon().PowerUpDragonController.SlowMovementParticle(value);
		}
	}

	private IEnumerator SlowPlayerWithElapsed(ProxyPlayer target, float time)
	{
		if (target != null && !target.GetDragon().PowerUpDragonController.IsInvincible)
		{
			if (!target.GetDragon().PowerUpDragonController.IsShielded)
			{
				SetPlayerSlow(target, true);
				yield return new WaitForSeconds(time);
				SetPlayerSlow(target, false);
			}
			else
			{
				target.GetDragon().PowerUpDragonController.DisableShieldPowerUp();
			}
		}
	}

	private void PrepareFinalRanking()
	{
		int a = FinalRanking.Count + 1;
		foreach (ProxyPlayer proxyPlayer in ProxyPlayers)
		{
			if (!FinalRanking.Contains(proxyPlayer.GetDragon().playerID))
			{
				SendRankingMessage(proxyPlayer.GetDragon().playerID, Mathf.Max(a, GetCurrentRankPosition(proxyPlayer)));
			}
		}
	}

	private void PreparePodium()
	{
		PrepareFinalRanking();
		PhotonNetwork.RaiseEvent(14, null, true, RaiseEventOptions.Default);
		StartCoroutine(WaitAndStartPodium(0.5f));
	}

	private IEnumerator WaitAndStartPodium(float time)
	{
		yield return new WaitForSeconds(time);
		OnStartPodium();
	}

	private IEnumerator WaitAndPreparePodium(float time)
	{
		yield return new WaitForSeconds(time);
		PreparePodium();
	}

	public void Hit(string hitSource)
	{
		_hitCount++;
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		if (dragonOwnedById != null)
		{
			EventTrackerHelper.MultiplayerHit(false, dragonOwnedById.Id, dragonOwnedById.DragonDataRef.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, hitSource);
		}
	}

	public void RecheckRanking()
	{
		if (!PhotonNetwork.isMasterClient)
		{
			return;
		}
		for (int i = 0; i < LocalFinalRanking.Count; i++)
		{
			int num = LocalFinalRanking[i];
			if (!FinalRanking.Contains(num))
			{
				FinalRanking.Add(num);
				SendRankingMessage(num, FinalRanking.Count);
			}
		}
	}

	public void ResetMasterConfig()
	{
		if (!PhotonNetwork.isMasterClient)
		{
			return;
		}
		RecheckRanking();
		if (!NetworkGameInfo.Instance.IsAnyBot())
		{
			return;
		}
		foreach (ProxyPlayer proxyPlayer in ProxyPlayers)
		{
			if (proxyPlayer != null && proxyPlayer.IsValidDragon() && NetworkGameInfo.Instance.IsBot(proxyPlayer.GetDragon().playerID + 1))
			{
				proxyPlayer.GetDragon().IsBot = true;
				proxyPlayer.GetDragon().GetComponent<DragonMovementControllerBot>().ResumePathFromPos = true;
			}
		}
	}

	private void CreateObjectPool()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.NETWORK);
	}

	public ProxyPlayer GetMissileTarget(ProxyPlayer user)
	{
		ProxyPlayer result = null;
		for (int i = 0; i < CurrentRanking.Count; i++)
		{
			ProxyPlayer proxyPlayer = CurrentRanking[i];
			if (proxyPlayer != user && proxyPlayer != null && proxyPlayer.IsValidDragon() && !HasPlayerFinished(proxyPlayer))
			{
				result = proxyPlayer;
				break;
			}
		}
		return result;
	}

	public List<ProxyPlayer> GetStormTargets(ProxyPlayer user)
	{
		List<ProxyPlayer> list = new List<ProxyPlayer>();
		for (int i = 0; i < CurrentRanking.Count; i++)
		{
			ProxyPlayer proxyPlayer = CurrentRanking[i];
			if (proxyPlayer != user && proxyPlayer != null && proxyPlayer.IsValidDragon() && !HasPlayerFinished(proxyPlayer))
			{
				list.Add(proxyPlayer);
			}
		}
		return list;
	}

	public ProxyPlayer GetNextPlayerOrNull(ProxyPlayer user)
	{
		ProxyPlayer result = null;
		for (int num = CurrentRanking.Count - 1; num >= 0; num--)
		{
			if (CurrentRanking[num] == user && num != 0)
			{
				result = CurrentRanking[num - 1];
				break;
			}
		}
		return result;
	}

	public ProxyPlayer GetTeleportTarget(ProxyPlayer user)
	{
		ProxyPlayer user2 = user;
		ProxyPlayer proxyPlayer = null;
		bool flag = false;
		while (!flag)
		{
			proxyPlayer = GetNextPlayerOrNull(user2);
			if (proxyPlayer == null)
			{
				flag = true;
			}
			else if (proxyPlayer.GetDragon().GetInputController().IgnoreInput)
			{
				user2 = proxyPlayer;
			}
			else
			{
				flag = true;
			}
		}
		if (proxyPlayer != null && proxyPlayer != user && !HasPlayerFinished(proxyPlayer))
		{
			return proxyPlayer;
		}
		return null;
	}
}
