using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{
	private List<int> _playersReady;

	private bool _started;

	private float KMaxTimeWait = 30f;

	private NetworkGoalsGUI _goalsGUI;

	private NetworkLobbyMatchmaking _nlm;

	private NetworkGoalsGUI GoalsGUI
	{
		get
		{
			if (!_goalsGUI)
			{
				_goalsGUI = Object.FindObjectOfType<NetworkGoalsGUI>();
			}
			return _goalsGUI;
		}
	}

	private void OnApplicationPause(bool status)
	{
		PhotonNetwork.Disconnect();
	}

	private void Start()
	{
		_playersReady = new List<int>();
		if (!NetworkGameInfo.IsValid || NetworkGameInfo.Instance.Players == null)
		{
			return;
		}
		for (int i = 0; i < NetworkGameInfo.Instance.Players.Length; i++)
		{
			if (NetworkGameInfo.Instance.Players[i] == null && GoalsGUI != null)
			{
				GoalsGUI.SetPlayerReadyAfter(i + 1, Random.Range(0.5f, 1f));
			}
		}
	}

	private void Update()
	{
		float num = KMaxTimeWait - ((float)PhotonNetwork.time - NetworkGameInfo.Instance.LoadLevelTime);
		if (GoalsGUI != null)
		{
			_goalsGUI.SetTimeLeft(Mathf.Max(0f, Mathf.Min(num + 1f, KMaxTimeWait)));
		}
		if (!_started && PhotonNetwork.isMasterClient && GUIMultiplayerMessages.instance != null && (_playersReady.Count == PhotonNetwork.room.playerCount || num < 0f))
		{
			NetworkGameController.instance.PrepareStartGame();
			_started = true;
		}
	}

	private void OnDisconnectedFromPhoton()
	{
		StartCoroutine(ShowPopUpDisconnected(2f));
	}

	public void ReadyToStart()
	{
		int num = (int)PhotonNetwork.player.customProperties["DL_ID"];
		_playersReady.Add(num);
		if ((bool)GoalsGUI)
		{
			GoalsGUI.SetPlayerReady(num);
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().ShoutReadyToStart();
	}

	public void OpponentReady(int id)
	{
		if (!_playersReady.Contains(id))
		{
			_playersReady.Add(id);
		}
		if ((bool)GoalsGUI)
		{
			GoalsGUI.SetPlayerReady(id);
		}
	}

	private IEnumerator ShowPopUpDisconnected(float time)
	{
		yield return new WaitForSeconds(time);
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionMultiplayer);
	}

	private void OnMasterClientSwitched(PhotonPlayer newMasterClient)
	{
		if (PhotonNetwork.isMasterClient)
		{
			_started = false;
			if ((bool)NetworkGameController.instance)
			{
				_started = NetworkGameController.instance.gameStarted;
				NetworkGameController.instance.ResetMasterConfig();
			}
		}
	}
}
