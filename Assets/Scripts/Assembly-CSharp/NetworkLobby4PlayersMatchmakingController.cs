using System.Collections.Generic;
using UnityEngine;

public class NetworkLobby4PlayersMatchmakingController : MonoBehaviour
{
	private bool markedToDestroy;

	private float kTimeOut = 10f;

	private float kWaitTime = 10f;

	public List<NetworkGUIPlayerLobby> _playersGUI;

	public UILabel _progressLabel;

	public UITexture _progressSprite;

	public UISprite _levelFrame;

	public UITexture _levelTexture;

	public Texture Level1Texture;

	public Texture Level2Texture;

	public Texture Level3Texture;

	public GameObject RemoveEnergyObj;

	public GameObject RemoveEnergySprite;

	private float _timeOutCounter;

	private float _timeOutWait;

	private NetworkLobbyMatchmaking _nlm;

	public UIButton ChangeMapButton;

	private void Start()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		_nlm = new GameObject().AddComponent<NetworkLobbyMatchmaking>();
		_nlm.ChangeDragonDelegate += ChangeDragon;
		_nlm.SetDragonWaitingDelegate += SetDragonWaiting;
		_nlm.SetLevelImageDelegate += SetImageForLevel;
		kTimeOut = GameData.Instance.GetGlobalSettingsByKey("multiplayer_lobby_timeout");
		kWaitTime = GameData.Instance.GetGlobalSettingsByKey("multiplayer_wait_time");
		_nlm.Init();
	}

	private void OnDestroy()
	{
		markedToDestroy = true;
		if ((bool)_nlm)
		{
			_nlm.ChangeDragonDelegate -= ChangeDragon;
			_nlm.SetDragonWaitingDelegate -= SetDragonWaiting;
			_nlm.SetLevelImageDelegate -= SetImageForLevel;
			Object.Destroy(_nlm.gameObject);
		}
	}

	private void ChangeDragon(int id, int dragonID, int skinID, string name, int level, PhotonPlayer player)
	{
		_playersGUI[id].SetDragon(dragonID, skinID, name, level, player);
	}

	private void SetDragonWaiting(int id)
	{
		_playersGUI[id].SetWaiting();
	}

	private void Update()
	{
		if (markedToDestroy || !_nlm)
		{
			return;
		}
		if (!PhotonNetwork.connected)
		{
			_timeOutCounter += Time.deltaTime;
			if (_timeOutCounter > kTimeOut)
			{
				_nlm.ShowPopupNoConnection();
			}
		}
		if (_nlm.HasJoinedRoom)
		{
			_timeOutWait += Time.deltaTime;
			float roomCreatedTime = NetworkGameInfo.Instance.RoomCreatedTime;
			float num = (float)PhotonNetwork.time - roomCreatedTime;
			float num2 = ((!(num > 0f)) ? _timeOutWait : num);
			float num3 = Mathf.Lerp(0f, 100f, num2 / kWaitTime);
			if (PhotonNetwork.isMasterClient && !_nlm.HasStarted && (PhotonNetwork.room.playerCount == 4 || num3 >= 100f))
			{
				PrepareToStart();
			}
			if (!_nlm.HasStarted)
			{
				_progressLabel.SetText((int)num3 + "%");
				_progressSprite.fillAmount = num3 / 100f;
			}
			else
			{
				_progressLabel.SetText("100%");
				_progressSprite.fillAmount = 1f;
			}
		}
	}

	public void Close()
	{
		if (PhotonNetwork.connected)
		{
			if (PhotonNetwork.room != null)
			{
				PhotonNetwork.LeaveRoom();
			}
			PhotonNetwork.Disconnect();
		}
		NetworkGameInfo.Instance.ClearGameObjects();
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void SetImageForLevel()
	{
		_levelFrame.gameObject.SetActive(true);
		LevelMpData levelMpById = GameData.Instance.GetLevelMpById(_nlm.Level);
		if (levelMpById != null)
		{
			_levelTexture.mainTexture = Resources.Load(levelMpById.Thumbnail) as Texture;
		}
	}

	public void PrepareToStart()
	{
		_nlm.PrepareToStart();
		LoadMultiplayerScene();
	}

	private void LoadMultiplayerScene()
	{
		_progressLabel.SetText("100%");
		_progressSprite.fillAmount = 1f;
	}

	private void CheckPlayersInRoom()
	{
		PhotonPlayer[] playerList = PhotonNetwork.playerList;
		for (int i = 0; i < playerList.Length; i++)
		{
			int num = 0;
			if (playerList[i].customProperties != null && playerList[i].customProperties.ContainsKey("DL_ID"))
			{
				num = (int)playerList[i].customProperties["DL_ID"];
				if (num > 0 && _playersGUI[num - 1].Player != playerList[i])
				{
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					if (playerList[i].isLocal)
					{
						num2 = UserState.Instance.CurrentDragonID;
						num3 = UserState.Instance.GetCurrentSelectedSkin();
						num4 = UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID);
					}
					else
					{
						num2 = (int)playerList[i].customProperties["DRAGON_ID"];
						num3 = (int)playerList[i].customProperties["DRAGON_SKIN"];
						num4 = (int)playerList[i].customProperties["DRAGON_LEVEL"];
					}
					_playersGUI[num - 1].SetDragon(num2, num3, string.Empty, num4, playerList[i]);
				}
			}
			else
			{
				_playersGUI[i].SetWaiting();
			}
		}
	}

	public void AdminChangeMap()
	{
	}
}
