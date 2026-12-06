using System.Collections.Generic;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class IGameMode : MonoBehaviour
{
	public enum GameModeType
	{
		NONE = -1,
		NORMAL = 0,
		BONUS = 1,
		TIME_ATTACK = 2,
		RACE = 3,
		COLLECT = 4,
		MULTIPLAYER_LIKE_RACE = 5,
		MICROLEVEL = 6
	}

	[HideInInspector]
	public GUIMain GUI;

	[HideInInspector]
	private bool _canContinue = true;

	[HideInInspector]
	private bool _youLose;

	protected bool _isTimedGame;

	protected int _remainingSeconds;

	protected LevelData _lD;

	protected List<GameObject> _objectsCollectedMovingToGUI = new List<GameObject>();

	protected ParticleManager _particleManager;

	public bool CanContinue
	{
		get
		{
			return _canContinue;
		}
		set
		{
			_canContinue = value;
		}
	}

	public bool Youlose
	{
		get
		{
			return _youLose;
		}
		set
		{
			_youLose = value;
		}
	}

	[HideInInspector]
	public bool DeadByLife
	{
		get
		{
			return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead;
		}
	}

	public LevelData GetLevelData()
	{
		return _lD;
	}

	public bool DeadByTime()
	{
		return _isTimedGame && _remainingSeconds <= 0;
	}

	public bool IsTimedGame()
	{
		bool flag = false;
		if (GUI != null)
		{
			flag = GUI.BossActivated;
		}
		return _isTimedGame && !UserState.Instance.FirstSession && !flag;
	}

	public virtual void PrepareLevel()
	{
		_lD = GameData.Instance.GetAnyLevelById(UserState.Instance.CurrentLevel);
		_isTimedGame = GameData.Instance.GetGlobalSettingsByKeyBool("campaign_timed_nodes_enable", false);
		CreateObjectPool();
		Apk03SettingsRuntime.ApplyCampaignTimerGate(this);
	}

	public virtual void CreateObjectPool()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL_SHOT).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FIREBALL_EXPLOSION).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BURNING_ENEMIES).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOOSTERTAKEN).CreatePool(ParticleManager.LowPoolSize);
	}

	public virtual void UpdateGUI()
	{
	}

	public virtual void GameStarts()
	{
		_youLose = false;
	}

	public virtual void GameWins(float time)
	{
		GameController.instance.LevelComplete(time);
	}

	public virtual string GetTextEndGUI()
	{
		return "WellDone";
	}

	public virtual string GetTextLoseGUI()
	{
		return "tid_grinding_fail_node_message";
	}

	public virtual string GetSpriteLoose()
	{
		return "dl_oops_dragon";
	}

	public virtual int GetItemsCollected()
	{
		return 0;
	}

	public virtual void GameLose()
	{
		GameLose(true);
	}

	public virtual void CoinPicked()
	{
	}

	public virtual int GetTotalCoins()
	{
		return 0;
	}

	public virtual void GameLose(bool diePlayer)
	{
		if (!_youLose)
		{
			_youLose = true;
			if (diePlayer)
			{
				GameController.instance.LevelFailedWithDead();
				return;
			}
			GameController.instance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.DisableActivePowerUp();
			GameController.instance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.DisablePassivePowerUp(false);
			GameController.instance.LevelFailedWithoutDead();
		}
	}

	public virtual GameModeType GetGameMode()
	{
		return GameModeType.NORMAL;
	}

	public virtual void Continue()
	{
		_youLose = false;
	}

	public virtual void LevelItemCollected(GameObject GO)
	{
	}

	public virtual void HideElementsToGUI(bool hideFlags)
	{
		for (int i = 0; i < _objectsCollectedMovingToGUI.Count; i++)
		{
			if (_objectsCollectedMovingToGUI[i] != null)
			{
				_objectsCollectedMovingToGUI[i].SetActive(!hideFlags);
			}
		}
	}

	public virtual void SetElementToGUI(GameObject GO)
	{
		_objectsCollectedMovingToGUI.Add(GO);
	}

	public virtual void RemoveElementToGUI(GameObject GO)
	{
		_objectsCollectedMovingToGUI.Remove(GO);
	}

	public virtual DragonData GetLevelDragonData()
	{
		int idDragon = 0;
		int id = ((!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon)) ? UserState.Instance.CurrentDragonID : idDragon);
		return GameData.Instance.GetDragonById(id);
	}

	public virtual int GetForcedSkin()
	{
		return -1;
	}

	public virtual void PlayLoseMusic()
	{
		MasterAudio.PlaySoundAndForget("LVLFailure");
	}

	public virtual void PlayLevelMusic()
	{
		Apk03SettingsRuntime.EnsureMoonworldPlaylists();
		if (_lD != null && !string.IsNullOrEmpty(_lD.MusicTrack))
		{
			MasterAudio.StartPlaylist(_lD.MusicTrack);
		}
	}

	public virtual void ContinueLevelMusic(bool needToRestartMusic = false)
	{
	}

	public virtual bool GotAllItems()
	{
		return false;
	}

	public virtual void LevelItemCollected(GameObject GO, float time)
	{
	}
}
