using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkPowerUp
{
	private NetworkBoosterType _type;

	public NetworkPowerUp(NetworkBoosterType type)
	{
		_type = type;
	}

	public NetworkBoosterType GetBoosterType()
	{
		return _type;
	}

	public void UsePowerUp(ProxyPlayer user)
	{
		if (user == null || user.IsValidDragon())
		{
			switch (_type)
			{
			case NetworkBoosterType.MISSILE:
				LaunchMissile(user);
				break;
			case NetworkBoosterType.STORM:
				LaunchStorm(user);
				break;
			case NetworkBoosterType.TELEPORT:
				TeleportToNextPlayer(user);
				break;
			case NetworkBoosterType.TURBO:
				AddTurbo(user);
				break;
			case NetworkBoosterType.SHIELD:
				AddShield(user);
				break;
			case NetworkBoosterType.BOMB:
				MultiplayerGameController.instance.DropBomb(user);
				break;
			case NetworkBoosterType.SPIKEBALL:
				MultiplayerGameController.instance.DropSpikeBall(user);
				break;
			}
		}
	}

	public ProxyPlayer GetMissileTarget(ProxyPlayer user)
	{
		ProxyPlayer result = null;
		if (IGameController.IGCInstance != null)
		{
			List<ProxyPlayer> list = MultiplayerGameController.instance.CurrentRanking();
			for (int i = 0; i < list.Count; i++)
			{
				ProxyPlayer proxyPlayer = list[i];
				if (proxyPlayer != user && proxyPlayer != null && proxyPlayer.IsValidDragon() && !MultiplayerGameController.instance.HasPlayerFinished(proxyPlayer))
				{
					result = proxyPlayer;
					break;
				}
			}
			return result;
		}
		return null;
	}

	private void LaunchMissile(ProxyPlayer user)
	{
		ProxyPlayer missileTarget = GetMissileTarget(user);
		if (missileTarget != null && missileTarget.GetDragon() != null)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("NetworkMissile"), user.GetDragon().transform.position, Quaternion.identity) as GameObject;
			if (gameObject != null)
			{
				float num = ((!MultiplayerGameController.instance.IsNetWorkedGame()) ? 2f : ((float)(PhotonNetwork.time + 2.0)));
				gameObject.GetComponent<NetworkMissile>().Configure(user.GetDragon().transform.position, missileTarget, num);
			}
		}
	}

	private void LaunchStorm(ProxyPlayer user)
	{
		if (!(MultiplayerGameController.instance != null))
		{
			return;
		}
		List<ProxyPlayer> stormTargets = MultiplayerGameController.instance.GetStormTargets(user);
		if (stormTargets != null && stormTargets.Count != 0)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("NetworkThunder"), user.GetDragon().transform.position, Quaternion.identity) as GameObject;
			if (gameObject != null)
			{
				float num = ((!MultiplayerGameController.instance.IsNetWorkedGame()) ? 0.75f : ((float)(PhotonNetwork.time + 0.75)));
				gameObject.GetComponent<NetworkThunder>().Configure(user.GetDragon().transform.position, stormTargets, num);
			}
		}
	}

	private void TeleportToNextPlayer(ProxyPlayer user)
	{
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			if (user.GetDragon().DragonPhotonView.isMine)
			{
				ProxyPlayer teleportTarget = MultiplayerGameController.instance.GetTeleportTarget(user);
				if (teleportTarget != null && teleportTarget.GetDragon() != null)
				{
					user.GetDragon().CommandTeleport(teleportTarget.GetDragon().transform.position, false);
				}
			}
		}
		else
		{
			ProxyPlayer teleportTarget2 = MultiplayerGameController.instance.MultiplayerRace.GetTeleportTarget(user);
			if (teleportTarget2 != null && teleportTarget2.GetDragon() != null)
			{
				user.GetDragon().TeleportToPosition(teleportTarget2.GetDragon().transform.position, false);
			}
		}
	}

	private void AddTurbo(ProxyPlayer user)
	{
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterTurbo", user.GetDragon().transform.position);
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(PowerUpType.TURBO, PowerUpCategory.NETWORK);
		if (!user.GetDragon().IsBot)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
			if (dragonOwnedById != null)
			{
				((PassivePowerUpItem)powerUpItem).AddExtraTime(powerUpItem.Duration * dragonOwnedById.StatBoosterDuration());
			}
		}
		user.GetDragon().PowerUpDragonController.PickedUpPowerUpWithId(powerUpItem, false);
	}

	private void AddShield(ProxyPlayer user)
	{
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterShieldOn", user.GetDragon().transform.position);
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(PowerUpType.SHIELD, PowerUpCategory.NETWORK);
		user.GetDragon().PowerUpDragonController.PickedUpPowerUpWithId(powerUpItem, false);
		float num = powerUpItem.Duration;
		if (!user.GetDragon().IsBot)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
			if (dragonOwnedById != null)
			{
				num += powerUpItem.Duration * dragonOwnedById.StatBoosterDuration();
			}
		}
		user.GetDragon().PowerUpDragonController.RemoveShieldAfter(num);
	}

	public string GetIconName()
	{
		if (_type == NetworkBoosterType.MISSILE)
		{
			return "ic-nb-misile";
		}
		if (_type == NetworkBoosterType.STORM)
		{
			return "ic-nb-storm";
		}
		if (_type == NetworkBoosterType.TELEPORT)
		{
			return "ic-nb-teleport";
		}
		if (_type == NetworkBoosterType.TURBO)
		{
			return "ic-nb-turbo";
		}
		if (_type == NetworkBoosterType.SHIELD)
		{
			return "ic-nb-shield";
		}
		if (_type == NetworkBoosterType.BOMB)
		{
			return "ic-nb-bomb";
		}
		if (_type == NetworkBoosterType.SPIKEBALL)
		{
			return "ic-nb-spikeball";
		}
		return string.Empty;
	}

	public string GetNameLocalized()
	{
		if (_type == NetworkBoosterType.MISSILE)
		{
			return "tid_nbt_missile";
		}
		if (_type == NetworkBoosterType.STORM)
		{
			return "tid_nbt_storm";
		}
		if (_type == NetworkBoosterType.TELEPORT)
		{
			return "tid_nbt_teleport";
		}
		if (_type == NetworkBoosterType.TURBO)
		{
			return "tid_nbt_turbo";
		}
		if (_type == NetworkBoosterType.SHIELD)
		{
			return "tid_nbt_shield";
		}
		if (_type == NetworkBoosterType.BOMB)
		{
			return "tid_nbt_bomb";
		}
		if (_type == NetworkBoosterType.SPIKEBALL)
		{
			return "tid_nbt_spikeball";
		}
		return string.Empty;
	}

	public static NetworkBoosterType GetBoosterByString(string booster)
	{
		switch (booster)
		{
		case "MISSILE":
			return NetworkBoosterType.MISSILE;
		case "STORM":
			return NetworkBoosterType.STORM;
		case "TELEPORT":
			return NetworkBoosterType.TELEPORT;
		case "TURBO":
			return NetworkBoosterType.TURBO;
		case "SHIELD":
			return NetworkBoosterType.SHIELD;
		case "BOMB":
			return NetworkBoosterType.BOMB;
		case "SPIKEBALL":
			return NetworkBoosterType.SPIKEBALL;
		default:
			Debug.LogError("Error getting booster type by string: " + booster);
			return NetworkBoosterType.NONE;
		}
	}
}
