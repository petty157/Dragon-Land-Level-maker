using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GameModeMultiplayerLikeRace : IGameMode
{
	public List<ProxyPlayer> CurrentRanking;

	private List<CheckPointId> _checkpoints;

	private int[] _playerCheckpoints;

	private int _hitCount;

	private List<int> FinalRanking;

	private float _timeLeft;

	private bool _finished;

	private bool _playerArrived;

	public override void PrepareLevel()
	{
		base.PrepareLevel();
		InitValues();
		base.CanContinue = false;
		SpawnBot();
	}

	public override void CreateObjectPool()
	{
		base.CreateObjectPool();
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.NETWORK);
	}

	private void InitValues()
	{
		_timeLeft = 120f;
		CurrentRanking = new List<ProxyPlayer>();
		FinalRanking = new List<int>();
		_playerCheckpoints = new int[4];
		CheckPointId[] collection = Object.FindObjectsOfType<CheckPointId>();
		_checkpoints = new List<CheckPointId>(collection);
		_checkpoints.Sort((CheckPointId cp1, CheckPointId cp2) => cp1.idCheckPoint.CompareTo(cp2.idCheckPoint));
	}

	public void PlayerReachesGoalZone(ProxyPlayer dragon)
	{
		if (!FinalRanking.Contains(dragon.GetDragon().playerID))
		{
			FinalRanking.Add(dragon.GetDragon().playerID);
		}
		dragon.GetDragon().GetInputController().IgnoreInput = true;
		if (dragon == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			_playerArrived = true;
			_timeLeft = 0f;
			MasterAudio.PlaySoundAndForget("GPBigCoinPicked");
		}
	}

	public int GetCurrentRankPosition(ProxyPlayer dragon)
	{
		return CurrentRanking.IndexOf(dragon) + 1;
	}

	public void Hit(string hitSource)
	{
		_hitCount++;
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		if (dragonOwnedById != null)
		{
		}
	}

	public void SlowPlayer(ProxyPlayer target, float time)
	{
		if (this != null)
		{
			StartCoroutine(SlowPlayerWithElapsed(target, time));
		}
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

	public bool HasPlayerFinished(ProxyPlayer player)
	{
		return FinalRanking.Contains(player.GetDragon().playerID);
	}

	public int GetFinalRanking(int playerId)
	{
		int num = FinalRanking.IndexOf(playerId);
		if (num != -1)
		{
			return FinalRanking.IndexOf(playerId) + 1;
		}
		return int.MaxValue;
	}

	private int GetCurrentPosition()
	{
		for (int i = 0; i < CurrentRanking.Count; i++)
		{
			if (CurrentRanking[i] == IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				return i + 1;
			}
		}
		return 1;
	}

	private void CheckTime()
	{
		_timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);
	}

	private void FinishGame()
	{
		GameController.instance.LevelEnded = true;
		GameController.instance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
		GameObject gameObject = GameObject.Find("GoalZoneParticles");
		if (gameObject != null)
		{
			ParticleEmitter component = gameObject.GetComponent<ParticleEmitter>();
			if (component != null)
			{
				component.emit = false;
			}
		}
		if (3 >= GetFinalRanking(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().playerID))
		{
			EventController.instance.LevelComplete(IGameController.IGCInstance.PlayerControllerProxyRef);
			GameWins(1f);
		}
		else
		{
			GameLose(false);
		}
		MasterAudio.FadeAllPlaylistsToVolume(0.25f, 1f);
	}

	private void CheckCurrentPosition()
	{
		CurrentRanking.Clear();
		foreach (ProxyPlayer proxyPlayer in IGameController.IGCInstance.ProxyPlayers)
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
				if (CheckCheckpoints(proxyPlayer, CurrentRanking[i]))
				{
					CurrentRanking.Insert(i, proxyPlayer);
					break;
				}
			}
		}
	}

	private bool CheckCheckpoints(ProxyPlayer d1, ProxyPlayer d2)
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

	private void SortSpawnPoints(SpawnNetworkPlayer[] spawnBotPoint)
	{
		bool flag = true;
		for (int i = 1; i <= spawnBotPoint.Length - 1; i++)
		{
			if (!flag)
			{
				break;
			}
			flag = false;
			for (int j = 0; j < spawnBotPoint.Length - 1; j++)
			{
				if (spawnBotPoint[j + 1].PlayerIndex < spawnBotPoint[j].PlayerIndex)
				{
					SpawnNetworkPlayer spawnNetworkPlayer = spawnBotPoint[j];
					spawnBotPoint[j] = spawnBotPoint[j + 1];
					spawnBotPoint[j + 1] = spawnNetworkPlayer;
					flag = true;
				}
			}
		}
	}

	private void SpawnBot()
	{
		SpawnNetworkPlayer[] array = Object.FindObjectsOfType<SpawnNetworkPlayer>();
		if (array.Length <= 0)
		{
			return;
		}
		SortSpawnPoints(array);
		for (int i = 1; i < array.Length; i++)
		{
			SetupDragon(array[i]);
			DragonData dragonById = GameData.Instance.GetDragonById(array[i].DragonPrefabId);
			GameObject gameObject = Object.Instantiate(Resources.Load(dragonById.PrefabName)) as GameObject;
			DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
			if (component != null)
			{
				gameObject.transform.position = array[i].transform.position;
				gameObject.transform.rotation = array[i].transform.rotation;
				component.IsBot = true;
				component.DragonInputsController.IgnoreInput = true;
				component.playerID = i;
				BotData randomBotSinglePlayerData = GameData.Instance.GetRandomBotSinglePlayerData();
				if (randomBotSinglePlayerData != null)
				{
					component.BotData = randomBotSinglePlayerData;
					component.SetMinBoosterTime(randomBotSinglePlayerData.MinBoosterTime);
					component.SetMaxBoosterTime(randomBotSinglePlayerData.MaxBoosterTime);
				}
				GameController.instance.ProxyPlayers.Add(new ProxyPlayer(component));
				SkinEffect component2 = gameObject.GetComponent<SkinEffect>();
				component2.ApplySkin(array[i].DragonPrefabId, array[i].SkinId);
				gameObject.tag = "PlayerBot";
			}
		}
	}

	private void SetupDragon(SpawnBotInfo spawnBotInfo)
	{
		DragonPrefabReferenceHelper.SetupDragonAndSkin(ref spawnBotInfo.DragonPrefabId, ref spawnBotInfo.SkinId);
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

	private void SetPlayerSlow(ProxyPlayer target, bool value)
	{
		if (target != null && !(target.GetDragon() == null))
		{
			target.GetDragon().DragonInputsController.SlowMovement(value);
			target.GetDragon().PowerUpDragonController.SlowMovementParticle(value);
		}
	}

	public override void UpdateGUI()
	{
		if (!GameController.instance.LevelStarted)
		{
			return;
		}
		if (!_playerArrived)
		{
			CheckCurrentPosition();
		}
		if (!GameController.instance.LevelEnded)
		{
			if (!_playerArrived)
			{
				GUI.SetMultiplayerCurrentPosition(GetCurrentPosition());
			}
			GUI.SetCoins(GameController.instance.GetCoins());
			CheckTime();
			GUI.SetTimeLeft(_timeLeft);
			if (!_finished && _timeLeft <= 0f)
			{
				_finished = true;
				FinishGame();
			}
		}
	}

	public override void GameLose(bool diePlayer)
	{
		if (diePlayer)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead = true;
		}
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			IGameController.IGCInstance.ProxyPlayers[i].GetDragon().DragonInputsController.IgnoreInput = true;
		}
		base.GameLose(diePlayer);
	}

	public override GameModeType GetGameMode()
	{
		return GameModeType.MULTIPLAYER_LIKE_RACE;
	}

	public void SetPlayerCheckpoint(int playerId, int checkpointId)
	{
		_playerCheckpoints[playerId] = checkpointId;
	}

	public override void PlayLevelMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.25f);
		base.PlayLevelMusic();
	}
}
