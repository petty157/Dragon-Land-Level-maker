using System.Collections.Generic;
using UnityEngine;

public class MultiplayerGameController : MonoBehaviour
{
	public static MultiplayerGameController instance;

	public GameModeMultiplayerLikeRace MultiplayerRace { get; private set; }

	public bool IsMultiplayerGame()
	{
		return MultiplayerRace != null;
	}

	public bool IsNetWorkedGame()
	{
		return PhotonNetwork.connected;
	}

	private void Awake()
	{
		instance = this;
		if (GameData.Instance.GameMode == GAMEMODE.MULTIPLAYER)
		{
			if (IsNetWorkedGame())
			{
				base.gameObject.AddComponent<NetworkManager>();
				base.gameObject.AddComponent<NetworkGameController>();
			}
		}
		else
		{
			MultiplayerRace = base.gameObject.AddComponent<GameModeMultiplayerLikeRace>();
			base.gameObject.AddComponent<GameController>();
			GameController.instance.GameMode = MultiplayerRace;
		}
	}

	public void PlayerReachesGoalZone(ProxyPlayer dragon)
	{
		if (IsNetWorkedGame())
		{
			NetworkGameController.instance.PlayerReachesGoalZone(dragon);
		}
		else
		{
			MultiplayerRace.PlayerReachesGoalZone(dragon);
		}
	}

	public int GetCurrentRankPosition(ProxyPlayer dragon)
	{
		if (IsNetWorkedGame())
		{
			return NetworkGameController.instance.GetCurrentRankPosition(dragon);
		}
		return MultiplayerRace.GetCurrentRankPosition(dragon);
	}

	public void Hit(string hitSource)
	{
		if (IsNetWorkedGame())
		{
			NetworkGameController.instance.Hit(hitSource);
		}
		else
		{
			MultiplayerRace.Hit(hitSource);
		}
	}

	public void SlowPlayer(ProxyPlayer target, float time)
	{
		if (IsNetWorkedGame() && NetworkGameController.instance != null)
		{
			NetworkGameController.instance.SlowPlayer(target, time);
		}
		else if (MultiplayerRace != null)
		{
			MultiplayerRace.SlowPlayer(target, time);
		}
	}

	public ProxyPlayer GetNextPlayerOrNull(ProxyPlayer user)
	{
		if (IsNetWorkedGame())
		{
			return NetworkGameController.instance.GetNextPlayerOrNull(user);
		}
		return MultiplayerRace.GetNextPlayerOrNull(user);
	}

	public List<ProxyPlayer> GetStormTargets(ProxyPlayer user)
	{
		if (IsNetWorkedGame())
		{
			return NetworkGameController.instance.GetStormTargets(user);
		}
		return MultiplayerRace.GetStormTargets(user);
	}

	public ProxyPlayer GetTeleportTarget(ProxyPlayer user)
	{
		if (IsNetWorkedGame())
		{
			return NetworkGameController.instance.GetTeleportTarget(user);
		}
		return MultiplayerRace.GetTeleportTarget(user);
	}

	public bool HasPlayerFinished(ProxyPlayer player)
	{
		if (IsNetWorkedGame())
		{
			return NetworkGameController.instance.HasPlayerFinished(player);
		}
		return MultiplayerRace.HasPlayerFinished(player);
	}

	public void DropBomb(ProxyPlayer user)
	{
		if (IsNetWorkedGame())
		{
			if (user.GetDragon().DragonPhotonView.isMine)
			{
				user.GetDragon().DropBomb();
			}
		}
		else
		{
			user.GetDragon().DropBomb();
		}
	}

	public void DropSpikeBall(ProxyPlayer user)
	{
		if (IsNetWorkedGame())
		{
			if (user.GetDragon().DragonPhotonView.isMine)
			{
				user.GetDragon().DropSpikeBall();
			}
		}
		else
		{
			user.GetDragon().DropSpikeBall();
		}
	}

	public List<ProxyPlayer> CurrentRanking()
	{
		if (IsNetWorkedGame())
		{
			return NetworkGameController.instance.CurrentRanking;
		}
		return MultiplayerRace.CurrentRanking;
	}

	public void SetPlayerCheckpoint(int playerId, int checkpointId)
	{
		if (IsNetWorkedGame())
		{
			if ((bool)NetworkGameController.instance)
			{
				NetworkGameController.instance.SetPlayerCheckpoint(playerId, checkpointId);
			}
		}
		else if ((bool)MultiplayerRace)
		{
			MultiplayerRace.SetPlayerCheckpoint(playerId, checkpointId);
		}
	}
}
