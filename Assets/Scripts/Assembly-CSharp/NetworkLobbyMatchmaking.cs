using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using ExitGames.Client.Photon;
using UnityEngine;

public class NetworkLobbyMatchmaking : MonoBehaviour
{
	private const string RoomPropertyCategoryKey = "C0";

	private const string LobbyName = "DLLobby";

	public const int PlayerCount = 4;

	public static string PreviousNameRoom = string.Empty;

	public static void GlobalMatchmakingPatch_v1_eu() {}

	private PhotonPlayer[] _players;

	private PhotonPlayer[] _momentPlayers;

	private DragonInfo[] _dragonsInfo;

	private int _level;

	private bool _joinedRoom;

	private bool _starting;

	private bool _popupShown;

	private string _toRoom;

	public bool ForceDisconnect;

	public bool Inited;

	public bool HasJoinedRoom
	{
		get
		{
			return _joinedRoom;
		}
	}

	public bool HasStarted
	{
		get
		{
			return _starting;
		}
	}

	public bool PopupShown
	{
		get
		{
			return _popupShown;
		}
	}

	public int Level
	{
		get
		{
			return _level;
		}
	}

	public event Function SetLevelImageDelegate;

	public event FunctionDragonParam ChangeDragonDelegate;

	public event Function1param SetDragonWaitingDelegate;

	public event FunctionStringBool SetPlayerInvitedDelegate;

	public string GetPlayerIDGivenPID(int photonID)
	{
		return _momentPlayers[photonID].customProperties["PLAYERID"].ToString();
	}

	private void SetPlayerInvited(string id, bool value)
	{
		if (this.SetPlayerInvitedDelegate != null)
		{
			this.SetPlayerInvitedDelegate(id, value);
		}
	}

	private void SetDragonWaiting(int id)
	{
		if (this.SetDragonWaitingDelegate != null)
		{
			this.SetDragonWaitingDelegate(id);
		}
	}

	private void ChangeDragon(int id, int dragonID, int skinID, string name, int level, PhotonPlayer player)
	{
		if (this.ChangeDragonDelegate != null)
		{
			this.ChangeDragonDelegate(id, dragonID, skinID, name, level, player);
		}
	}

	private void SetLevelImage()
	{
		if (this.SetLevelImageDelegate != null)
		{
			this.SetLevelImageDelegate();
		}
	}

	private void OnApplicationPause(bool status)
	{
		_starting = false;
		PhotonNetwork.Disconnect();
	}

	public void Init()
	{
		PhotonNetwork.automaticallySyncScene = true;
		PhotonNetwork.autoJoinLobby = false;
		string asString = GameData.Instance.GetMultiplayerGlobalByKey("game_version").AsString;
		PhotonNetwork.ConnectUsingSettings(asString);
		_starting = false;
		_players = new PhotonPlayer[4];
		_momentPlayers = new PhotonPlayer[4];
		_dragonsInfo = new DragonInfo[4];
		for (int i = 0; i < _dragonsInfo.Length; i++)
		{
			_dragonsInfo[i] = new DragonInfo();
		}
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Combine(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnEventHandler));
		NetworkGameInfo.Instance.Init();
		Inited = false;
	}

	private MPCategory GetOfflineCategory()
	{
		return MPCategory.BRONZE;
	}

	public void OfflineInit()
	{
		PhotonNetwork.automaticallySyncScene = true;
		PhotonNetwork.autoJoinLobby = false;
		_players = new PhotonPlayer[4];
		_momentPlayers = new PhotonPlayer[4];
		_dragonsInfo = new DragonInfo[4];
		for (int i = 0; i < _dragonsInfo.Length; i++)
		{
			_dragonsInfo[i] = new DragonInfo();
		}
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Combine(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnEventHandler));
		NetworkGameInfo.Instance.Init();
		AddPlayerToPlayersList(PhotonNetwork.player);
		AddBot("UNO");
		AddBot("DOS");
		AddBot("TRES");
		Debug.Log("NUM PLAYERS " + _players.Length);
		MatchInfo matchInfo = new MatchInfo
		{
			Category = GetOfflineCategory(),
			Dragons = new int[4],
			Skins = new int[4],
			Names = new string[4],
			IsBot = new bool[4],
			PlayerIds = new long[4],
			DragonLevels = new int[4]
		};
		NetworkGameInfo.Instance.Players = _players;
		NetworkGameInfo.Instance.NameByID.Clear();
		NetworkGameInfo.Instance.BackendByID.Clear();
		for (int j = 0; j < 4; j++)
		{
			if (_players[j] != null)
			{
				int num = (int)_players[j].customProperties["DRAGON_ID"];
				int num2 = (int)_players[j].customProperties["DRAGON_SKIN"];
				int num3 = (int)_players[j].customProperties["DRAGON_LEVEL"];
				matchInfo.Dragons[j] = num;
				matchInfo.Skins[j] = num2;
				matchInfo.Names[j] = _players[j].name;
				matchInfo.IsBot[j] = false;
				matchInfo.PlayerIds[j] = long.Parse(_players[j].customProperties["PLAYERID"].ToString());
				matchInfo.DragonLevels[j] = num3;
				NetworkGameInfo.Instance.NameByID.Add(j, matchInfo.Names[j]);
				NetworkGameInfo.Instance.BackendByID.Add(j, matchInfo.PlayerIds[j]);
			}
			else
			{
				BotData randomBotData = GameData.Instance.GetRandomBotData(matchInfo.Category);
				_dragonsInfo[j].dragonID = UnityEngine.Random.Range(0, GameData.Instance.GetAvailableDragonCount());
				_dragonsInfo[j].skinID = UnityEngine.Random.Range(0, GameData.Instance.GetDragonSkinsByDragonId(_dragonsInfo[j].dragonID).Count);
				_dragonsInfo[j].playerName = NamesPool.GetRandomName();
				_dragonsInfo[j].botData = randomBotData;
				_dragonsInfo[j].dragonLevel = UnityEngine.Random.Range(randomBotData.MinLevel, randomBotData.MaxLevel);
				ChangeDragon(j, _dragonsInfo[j].dragonID, _dragonsInfo[j].skinID, _dragonsInfo[j].playerName, _dragonsInfo[j].dragonLevel, null);
				matchInfo.Dragons[j] = _dragonsInfo[j].dragonID;
				matchInfo.Skins[j] = _dragonsInfo[j].skinID;
				matchInfo.Names[j] = _dragonsInfo[j].playerName;
				matchInfo.IsBot[j] = true;
				matchInfo.PlayerIds[j] = -1L;
				matchInfo.DragonLevels[j] = _dragonsInfo[j].dragonLevel;
				NetworkGameInfo.Instance.NameByID.Add(j, matchInfo.Names[j]);
				NetworkGameInfo.Instance.BackendByID.Add(j, matchInfo.PlayerIds[j]);
				NetworkGameInfo.Instance.SetPlayerAsBot(j, true, randomBotData);
			}
		}
		NetworkGameInfo.Instance.SetupDragons(matchInfo.Dragons, matchInfo.Skins, matchInfo.DragonLevels);
		NetworkGameInfo.Instance.SetCategory(matchInfo.Category);
	}

	public void OfflinePrepareToStart()
	{
		_starting = true;
	}

	public void MakeRoomVisible()
	{
		if (PhotonNetwork.isMasterClient && PhotonNetwork.inRoom)
		{
			PhotonNetwork.room.visible = true;
		}
	}

	public void SetInitStartTime()
	{
		if (PhotonNetwork.isMasterClient)
		{
			MakeRoomVisible();
			ServiceLocator.Instance.SocialPictureReference.ClearTextures();
			PhotonNetwork.RaiseEvent(3, (float)PhotonNetwork.time, true, RaiseEventOptions.Default);
			OnEventHandler(3, (float)PhotonNetwork.time, 0);
			PhotonNetwork.LoadLevel("MultiplayerLobbyMatchmaking4Players");
		}
	}

	private void RoomInfoHandler(object content)
	{
		float[] array = (float[])content;
		NetworkGameInfo.Instance.RoomCreatedTime = array[0];
		_level = (int)array[1];
		SetLevelImage();
		if (!HasStarted)
		{
			CheckPlayersInRoom();
		}
	}

	private void DragonsSetHandler(object content)
	{
		NetworkGameInfo.Instance.Players = _players;
		NetworkGameInfo.Instance.NameByID.Clear();
		NetworkGameInfo.Instance.BackendByID.Clear();
		MatchInfo matchInfo = (MatchInfo)content;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		for (int i = 0; i < 4; i++)
		{
			list.Add(matchInfo.Dragons[i]);
			list2.Add(matchInfo.Skins[i]);
			list3.Add(matchInfo.DragonLevels[i]);
			if (_players[i] == null)
			{
				ChangeDragon(i, list[i], list2[i], matchInfo.Names[i], list3[i], null);
				NetworkGameInfo.Instance.NameByID.Add(i, matchInfo.Names[i]);
				NetworkGameInfo.Instance.SetPlayerAsBot(i, matchInfo.IsBot[i], null);
				NetworkGameInfo.Instance.BackendByID.Add(i, matchInfo.PlayerIds[i]);
			}
			else
			{
				NetworkGameInfo.Instance.NameByID.Add(i, _players[i].name);
				NetworkGameInfo.Instance.BackendByID.Add(i, matchInfo.PlayerIds[i]);
			}
		}
		_level = matchInfo.Level;
		NetworkGameInfo.Instance.LoadLevelTime = matchInfo.LoadLevelTime;
		NetworkGameInfo.Instance.LevelId = matchInfo.Level;
		NetworkGameInfo.Instance.SetupDragons(list.ToArray(), list2.ToArray(), list3.ToArray());
		NetworkGameInfo.Instance.SetCategory(matchInfo.Category);
		SetLevelImage();
		_starting = true;
		UIController.Instance.ShowSpin("Loading");
	}

	private void EnterNetworkLobbyHandler(object content)
	{
		NetworkGameInfo.Instance.RoomCreatedTime = (float)content;
	}

	private void OnEventHandler(byte eventCode, object content, int sender)
	{
		switch ((NetworkEvents.ENetCode)eventCode)
		{
		case NetworkEvents.ENetCode.ROOM_INFO:
			RoomInfoHandler(content);
			break;
		case NetworkEvents.ENetCode.DRAGONS_SET:
			DragonsSetHandler(content);
			break;
		case NetworkEvents.ENetCode.ENTER_NETWORK_LOBBY:
			EnterNetworkLobbyHandler(content);
			break;
		}
	}

	private void JoinGame()
	{
		if (GameData.Instance.GetMultiplayerGlobalByKey("league_matchmaking").AsBool)
		{
			TypedLobby typedLobby = new TypedLobby("DLLobby", LobbyType.SqlLobby);
			string sqlLobbyFilter = string.Format("{0} = {1}", "C0", UserState.Instance.CurrentTournamentCategory);
			PhotonNetwork.JoinRandomRoom(null, 4, MatchmakingMode.FillRoom, typedLobby, sqlLobbyFilter);
		}
		else
		{
			PhotonNetwork.JoinRandomRoom();
		}
	}

	private void CreateRoom()
	{
		string toRoom = "Room_" + HttpConnectionManager.Instance.UserId + "_" + TimeEx.GetTimeStamp();
		_toRoom = toRoom;
		PreviousNameRoom = _toRoom;
		_level = GameData.Instance.GetLevelMultiplayerId(UserState.Instance.CurrentTournamentCategory);
		RoomOptions roomOptions = new RoomOptions();
		roomOptions.isOpen = true;
		roomOptions.maxPlayers = 4;
		roomOptions.customRoomProperties = new ExitGames.Client.Photon.Hashtable { 
		{
			"C0",
			UserState.Instance.CurrentTournamentCategory
		} };
		roomOptions.customRoomPropertiesForLobby = new string[1] { "C0" };
		TypedLobby typedLobby = new TypedLobby("DLLobby", LobbyType.SqlLobby);
		PhotonNetwork.CreateRoom(_toRoom, roomOptions, typedLobby);
	}

	public void AddBot(string name)
	{
		int i;
		for (i = 0; i < _players.Length && (_players[i] != null || !(_dragonsInfo[i].playerName == string.Empty)); i++)
		{
		}
		if (i < _players.Length)
		{
			_dragonsInfo[i].dragonID = UnityEngine.Random.Range(0, GameData.Instance.GetAvailableDragonCount());
			_dragonsInfo[i].skinID = UnityEngine.Random.Range(0, GameData.Instance.GetDragonSkinsByDragonId(_dragonsInfo[i].dragonID).Count);
			_dragonsInfo[i].playerName = name;
			ChangeDragon(i, _dragonsInfo[i].dragonID, _dragonsInfo[i].skinID, _dragonsInfo[i].playerName, _dragonsInfo[i].dragonLevel, null);
		}
	}

	public void PrepareToStart()
	{
		_starting = true;
		MatchInfo matchInfo = new MatchInfo
		{
			Category = (MPCategory)UserState.Instance.CurrentTournamentCategory,
			Dragons = new int[4],
			Skins = new int[4],
			Names = new string[4],
			IsBot = new bool[4],
			PlayerIds = new long[4],
			DragonLevels = new int[4]
		};
		NetworkGameInfo.Instance.Players = _players;
		NetworkGameInfo.Instance.NameByID.Clear();
		NetworkGameInfo.Instance.BackendByID.Clear();
		for (int i = 0; i < 4; i++)
		{
			if (_players[i] != null)
			{
				int num = (int)_players[i].customProperties["DRAGON_ID"];
				int num2 = (int)_players[i].customProperties["DRAGON_SKIN"];
				int num3 = (int)_players[i].customProperties["DRAGON_LEVEL"];
				matchInfo.Dragons[i] = num;
				matchInfo.Skins[i] = num2;
				matchInfo.DragonLevels[i] = num3;
				matchInfo.Names[i] = _players[i].name;
				matchInfo.IsBot[i] = false;
				matchInfo.PlayerIds[i] = long.Parse(_players[i].customProperties["PLAYERID"].ToString());
				NetworkGameInfo.Instance.NameByID.Add(i, matchInfo.Names[i]);
				NetworkGameInfo.Instance.BackendByID.Add(i, matchInfo.PlayerIds[i]);
				continue;
			}
			BotData botData = _dragonsInfo[i].botData;
			if (_dragonsInfo[i].playerName == string.Empty)
			{
				botData = GameData.Instance.GetRandomBotData(matchInfo.Category);
				_dragonsInfo[i].dragonID = UnityEngine.Random.Range(0, GameData.Instance.GetAvailableDragonCount());
				_dragonsInfo[i].skinID = UnityEngine.Random.Range(0, GameData.Instance.GetDragonSkinsByDragonId(_dragonsInfo[i].dragonID).Count);
				_dragonsInfo[i].playerName = NamesPool.GetRandomName();
				_dragonsInfo[i].botData = botData;
				_dragonsInfo[i].dragonLevel = UnityEngine.Random.Range(botData.MinLevel, botData.MaxLevel);
				ChangeDragon(i, _dragonsInfo[i].dragonID, _dragonsInfo[i].skinID, _dragonsInfo[i].playerName, _dragonsInfo[i].dragonLevel, null);
			}
			matchInfo.Dragons[i] = _dragonsInfo[i].dragonID;
			matchInfo.Skins[i] = _dragonsInfo[i].skinID;
			matchInfo.Names[i] = _dragonsInfo[i].playerName;
			matchInfo.DragonLevels[i] = _dragonsInfo[i].dragonLevel;
			matchInfo.IsBot[i] = true;
			matchInfo.PlayerIds[i] = -1L;
			NetworkGameInfo.Instance.NameByID.Add(i, matchInfo.Names[i]);
			NetworkGameInfo.Instance.SetPlayerAsBot(i, true, botData);
			NetworkGameInfo.Instance.BackendByID.Add(i, matchInfo.PlayerIds[i]);
		}
		NetworkGameInfo.Instance.SetupDragons(matchInfo.Dragons, matchInfo.Skins, matchInfo.DragonLevels);
		NetworkGameInfo.Instance.SetCategory(matchInfo.Category);
		NetworkGameInfo.Instance.LevelId = _level;
		matchInfo.Level = _level;
		NetworkGameInfo.Instance.LoadLevelTime = (float)(int)PhotonNetwork.time + 2f;
		matchInfo.LoadLevelTime = (int)NetworkGameInfo.Instance.LoadLevelTime;
		PhotonNetwork.RaiseEvent(2, matchInfo, true, RaiseEventOptions.Default);
		PhotonNetwork.room.open = false;
		StartCoroutine(WaitAndStart(2f));
		UIController.Instance.ShowSpin("Loading");
	}

	private IEnumerator WaitAndStart(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (PhotonNetwork.connected && _starting)
		{
			string levelName = GameData.Instance.GetLevelMpById(_level).SceneName;
			PhotonNetwork.PrepareLoadLevel(levelName);
			EventTrackerHelper.MultiplayerRaceLoading(NetworkGameInfo.Instance.BotCount());
			ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(levelName);
		}
	}

	public void AddPlayerToPlayersList(PhotonPlayer player)
	{
		for (int i = 0; i < _players.Length; i++)
		{
			if (_players[i] == null)
			{
				_players[i] = player;
				_momentPlayers[i] = player;
				SetPhotonPlayerId(player, i + 1);
				break;
			}
		}
	}

	private void RemovePlayerFromPlayersList(PhotonPlayer player)
	{
		for (int i = 0; i < _players.Length; i++)
		{
			if (_players[i] == player)
			{
				SetDragonWaiting(i);
				_players[i] = null;
			}
		}
	}

	private void RemoveMomentPlayerFromPlayersList(PhotonPlayer player)
	{
		for (int i = 0; i < _momentPlayers.Length; i++)
		{
			if (_momentPlayers[i] == player)
			{
				SetDragonWaiting(i);
				_players[i] = null;
			}
		}
	}

	private void RemoveAllPlayersFromPlayersList()
	{
		for (int i = 0; i < _players.Length; i++)
		{
			_players[i] = null;
			SetDragonWaiting(i);
		}
	}

	public static void SetPlayerDefaultProperties()
	{
		ExitGames.Client.Photon.Hashtable hashtable = new ExitGames.Client.Photon.Hashtable();
		hashtable.Add("DL_ID", -1);
		hashtable.Add("DRAGON_ID", UserState.Instance.CurrentDragonID);
		hashtable.Add("DRAGON_SKIN", UserState.Instance.GetCurrentSelectedSkin());
		hashtable.Add("DRAGON_LEVEL", UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID));
		hashtable.Add("PLAYERID", HttpConnectionManager.Instance.UserId.ToString());
		PhotonNetwork.player.SetCustomProperties(hashtable);
	}

	private void SetPhotonPlayerId(PhotonPlayer player, int id)
	{
		ExitGames.Client.Photon.Hashtable hashtable = new ExitGames.Client.Photon.Hashtable();
		hashtable.Add("DL_ID", id);
		player.SetCustomProperties(hashtable);
		int dragonID = (int)player.customProperties["DRAGON_ID"];
		int skinID = (int)player.customProperties["DRAGON_SKIN"];
		int level = (int)player.customProperties["DRAGON_LEVEL"];
		ChangeDragon(id - 1, dragonID, skinID, player.name, level, player);
	}

	private void OnDestroy()
	{
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Remove(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnEventHandler));
		if (UIController.IsValid)
		{
			UIController.Instance.HideSpin();
		}
	}

	private void OnConnectedToMaster()
	{
		PhotonNetwork.JoinLobby(new TypedLobby("DLLobby", LobbyType.SqlLobby));
	}

	private void OnJoinedLobby()
	{
		PhotonNetwork.player.name = GetPlayerName();
		SetPlayerDefaultProperties();
		NetworkGameInfo.Instance.RoomCreatedTime = (float)PhotonNetwork.time;
		JoinGame();
	}

	private string GetPlayerName()
	{
		return HttpConnectionManager.Instance.GetUserName();
	}

	private void OnCreatedRoom()
	{
	}

	private void OnJoinedRoom()
	{
		if (PhotonNetwork.isMasterClient)
		{
			NetworkGameInfo.Instance.RoomCreatedTime = (float)PhotonNetwork.time;
			RemoveAllPlayersFromPlayersList();
			_players[0] = PhotonNetwork.player;
			SetPhotonPlayerId(PhotonNetwork.player, 1);
			SetLevelImage();
		}
		_joinedRoom = true;
	}

	private PhotonPlayer[] GetSortedPlayers()
	{
		PhotonPlayer[] playerList = PhotonNetwork.playerList;
		PhotonPlayer[] array = new PhotonPlayer[PhotonNetwork.playerList.Length];
		Array.Copy(playerList, array, array.Length);
		Array.Sort(array, (PhotonPlayer x, PhotonPlayer y) => (x != null && y != null) ? x.ID.CompareTo(y.ID) : 0);
		Array.Copy(array, _momentPlayers, Mathf.Min(array.Length, _momentPlayers.Length));
		return array;
	}

	public bool CheckPlayersInRoom()
	{
		PhotonPlayer[] sortedPlayers = GetSortedPlayers();
		int num = 0;
		for (int i = 0; i < sortedPlayers.Length; i++)
		{
			int num2 = 0;
			if (sortedPlayers[i] != null && sortedPlayers[i].customProperties != null && sortedPlayers[i].customProperties.ContainsKey("DL_ID"))
			{
				num2 = (int)sortedPlayers[i].customProperties["DL_ID"];
				if (num2 > 0)
				{
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					if (sortedPlayers[i].isLocal)
					{
						num3 = UserState.Instance.CurrentDragonID;
						num4 = UserState.Instance.GetCurrentSelectedSkin();
						num5 = UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID);
					}
					else
					{
						num3 = (int)sortedPlayers[i].customProperties["DRAGON_ID"];
						num4 = (int)sortedPlayers[i].customProperties["DRAGON_SKIN"];
						num5 = (int)sortedPlayers[i].customProperties["DRAGON_LEVEL"];
					}
					ChangeDragon(i, num3, num4, sortedPlayers[i].name, num5, sortedPlayers[i]);
				}
				num++;
			}
			else
			{
				SetDragonWaiting(i);
			}
		}
		return num >= 4;
	}

	private void OnLeftRoom()
	{
		_joinedRoom = false;
		for (int i = 0; i < 4; i++)
		{
			SetDragonWaiting(i);
		}
	}

	private void OnPhotonJoinRoomFailed()
	{
		CreateRoom();
	}

	private void OnPhotonRandomJoinFailed()
	{
		CreateRoom();
	}

	private void OnPhotonPlayerConnected(PhotonPlayer player)
	{
		if (PhotonNetwork.isMasterClient)
		{
			AddPlayerToPlayersList(player);
			PhotonNetwork.RaiseEvent(1, new float[2]
			{
				NetworkGameInfo.Instance.RoomCreatedTime,
				_level
			}, true, RaiseEventOptions.Default);
		}
	}

	private void OnPhotonPlayerDisconnected(PhotonPlayer player)
	{
		if (PhotonNetwork.isMasterClient)
		{
			RemovePlayerFromPlayersList(player);
		}
		else
		{
			RemoveMomentPlayerFromPlayersList(player);
		}
	}

	private void OnDisconnectedFromPhoton()
	{
		if (!ForceDisconnect)
		{
			ShowPopupNoConnection();
		}
	}

	public void ShowPopupNoConnection()
	{
		if (!_popupShown)
		{
			_popupShown = true;
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DisconnectFromLobby);
			MasterAudio.PlaySoundAndForget("EFErrorMessage");
			if (NodemapScenesController.Instance != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	private void OnMasterClientSwitched(PhotonPlayer player)
	{
		if (player.isLocal)
		{
			for (int i = 0; i < 4; i++)
			{
				SetDragonWaiting(i);
			}
			RemoveAllPlayersFromPlayersList();
			SetupLocalPlayer();
			SetupRemotePlayers();
		}
		_starting = false;
	}

	private void SetupLocalPlayer()
	{
		_players[0] = PhotonNetwork.player;
		SetPhotonPlayerId(PhotonNetwork.player, 1);
		ChangeDragon(0, UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), string.Empty, UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID), PhotonNetwork.player);
	}

	private void SetupRemotePlayers()
	{
		PhotonPlayer[] playerList = PhotonNetwork.playerList;
		foreach (PhotonPlayer photonPlayer in playerList)
		{
			if (!photonPlayer.isLocal)
			{
				AddPlayerToPlayersList(photonPlayer);
			}
		}
	}

	public void AdminChangeNextLevel()
	{
		_level = (_level + 1) % GameData.Instance.GetLevelMpCount();
	}
}
