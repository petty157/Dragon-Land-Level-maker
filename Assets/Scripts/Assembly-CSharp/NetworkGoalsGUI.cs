using System.Collections;
using UnityEngine;

public class NetworkGoalsGUI : MonoBehaviour
{
	public UILabel TouchToStartLabel;

	public UILabel OpponentReadyLabel;

	public NetworkPlayersReadyGUI PlayersReady;

	public UILabel StartCooldownLabel;

	public void Start()
	{
		ReadyToStart();
	}

	public void ReadyToStart()
	{
		TouchToStartLabel.SetKey("Waiting");
		NetworkManager networkManager = Object.FindObjectOfType<NetworkManager>();
		if ((bool)networkManager)
		{
			networkManager.ReadyToStart();
		}
		if (PhotonNetwork.connected)
		{
			UserState.Instance.LifeLost("MultiPlayer");
		}
	}

	public void OpponentsReady()
	{
		OpponentReadyLabel.SetKey("tid_multiplayer_all_opponents_ready");
	}

	public void GameStart()
	{
		TouchToStartLabel.SetKey("StartGame");
	}

	public void SetPlayerReady(int id)
	{
		PlayersReady.SetPlayerReady(id);
	}

	public void SetPlayerReadyAfter(int id, float seconds)
	{
		StartCoroutine(SetPlayerReadyAfterSeconds(id, seconds));
	}

	private IEnumerator SetPlayerReadyAfterSeconds(int id, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		PlayersReady.SetPlayerReady(id);
	}

	public void SetTimeLeft(float time)
	{
		StartCooldownLabel.SetText((int)time + string.Empty);
	}
}
