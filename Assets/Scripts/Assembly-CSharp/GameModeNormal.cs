using DarkTonic.MasterAudio;
using UnityEngine;

public class GameModeNormal : IGameMode
{
	private enum State
	{
		None = 0,
		WaitStart = 1,
		MoveTimerFirstTime = 2,
		ShowTimer = 3,
		WaitTimer = 4,
		GoToFinalPosition = 5,
		DoCountDown = 6
	}

	private const float kTimeWaitAtStart = 0f;

	private const float kTimeToFadeLevelTimer = 0.3f;

	private const float kTimeToWaitLevelTimer = 0.5f;

	private const float kTimeToMoveLevelTimer = 0.3f;

	private State _state;

	private float _time;

	private int _previousTime;

	public override void PrepareLevel()
	{
		base.PrepareLevel();
		if (_lD != null && IsTimedGame())
		{
			GameController.instance.ApplyTimeCounter = false;
			_state = State.None;
		}
		base.CanContinue = true;
		SpawnEndLevelItem();
	}

	public override void GameStarts()
	{
		base.GameStarts();
		if (_lD != null && IsTimedGame())
		{
			_time = 0f;
			_state = State.WaitStart;
		}
	}

	private void WaitStart()
	{
		_time += Time.deltaTime;
		if (_time > 0f)
		{
			_time = 0f;
			_state = State.MoveTimerFirstTime;
		}
	}

	private void MoveTimerFirstTime()
	{
		if (_lD != null)
		{
			GUI.LevelTimer.SetKey("tid_time_format11", false, _lD.TimeLimit.ToString());
		}
		GUI.LevelTimer.transform.position = GUI.ContainerTimerInitial.transform.position;
		GUI.LevelTimer.transform.localScale *= 3.5f;
		_state = State.ShowTimer;
	}

	private void ShowTimer()
	{
		GUI.LevelTimer.gameObject.SetActive(true);
		StartCoroutine(DLTweenHelper.ChangeAlphaFromTo(GUI.LevelTimer, 0.3f, 0f, 1f));
		_time = 0f;
		_state = State.WaitTimer;
	}

	private void WaitTimer()
	{
		_time += Time.deltaTime;
		if (_time > 0.5f)
		{
			iTween.MoveTo(GUI.LevelTimer.gameObject, iTween.Hash("position", GUI.ContainerTimerFinal.transform.position, "easetype", iTween.EaseType.easeInOutQuart, "time", 0.3f));
			StartCoroutine(DLTweenHelper.ChangeScaleTo(GUI.LevelTimer, 0.3f, Vector3.one));
			_time = 0f;
			_state = State.GoToFinalPosition;
		}
	}

	private void GoToFinalPosition()
	{
		_time += Time.deltaTime;
		if (_time > 0.3f)
		{
			_time = 0f;
			_state = State.DoCountDown;
			GameController.instance.ApplyTimeCounter = true;
		}
	}

	public override void UpdateGUI()
	{
		if (_lD != null && IsTimedGame())
		{
			UpdateTimerAnimationState();
		}
		GUI.SetCoins(GameController.instance.GetCoins());
	}

	private void UpdateTimerAnimationState()
	{
		switch (_state)
		{
		case State.None:
			break;
		case State.WaitStart:
			WaitStart();
			break;
		case State.MoveTimerFirstTime:
			MoveTimerFirstTime();
			break;
		case State.ShowTimer:
			ShowTimer();
			break;
		case State.WaitTimer:
			WaitTimer();
			break;
		case State.GoToFinalPosition:
			GoToFinalPosition();
			break;
		case State.DoCountDown:
			UpdateTimer();
			break;
		}
	}

	private void UpdateTimer()
	{
		UpdateRemainingTime();
		if (_remainingSeconds > 0)
		{
			if (_previousTime != _remainingSeconds)
			{
				_previousTime = _remainingSeconds;
				GUI.SetTime(_remainingSeconds, "tid_time_format11", _lD.TimeLimitAlert);
			}
		}
		else
		{
			GameLose(false);
		}
	}

	private void UpdateRemainingTime()
	{
		if (_lD != null && IsTimedGame())
		{
			_remainingSeconds = _lD.TimeLimit - (int)GameController.instance.GetLevelTimeCounter();
		}
	}

	public override GameModeType GetGameMode()
	{
		return GameModeType.NORMAL;
	}

	public override void GameLose(bool diePlayer)
	{
		if (IsTimedGame())
		{
			GUIMain.Instance.ShowLevelTimer(false);
			base.CanContinue &= diePlayer;
			_state = State.None;
		}
		base.GameLose(diePlayer);
	}

	public override void Continue()
	{
		if (_lD != null && IsTimedGame())
		{
			GUI.ResetTimeCounter();
			GameController.instance.ResetTimeCounter();
			ContinueLevelMusic(_remainingSeconds <= _lD.TimeLimitAlert);
			_state = State.DoCountDown;
		}
		base.Continue();
	}

	public override void ContinueLevelMusic(bool needToRestartMusic = false)
	{
		if (needToRestartMusic)
		{
			PlayLevelMusic();
		}
		else
		{
			MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		}
	}

	public override string GetTextLoseGUI()
	{
		if (IsTimedGame() && !base.DeadByLife)
		{
			return "tid_lose_level_by_time_message";
		}
		return "tid_grinding_fail_node_message";
	}

	public override void PlayLoseMusic()
	{
		if (IsTimedGame() && !base.DeadByLife)
		{
			MasterAudio.PlaySoundAndForget("LVLCountDownLoose");
		}
		else
		{
			MasterAudio.PlaySoundAndForget("LVLFailure");
		}
	}

	public override void PlayLevelMusic()
	{
		if (_lD == null)
		{
			return;
		}
		UpdateRemainingTime();
		if (IsTimedGame() && _remainingSeconds <= _lD.TimeLimitAlert)
		{
			if (!GameController.instance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.IsInvincible)
			{
				StartCoroutine(DLMasterAudioHelper.ChangePlaylistTo("SinglePlayerHurryUp", 0.5f, 0.5f, 1f));
			}
		}
		else if (!string.IsNullOrEmpty(_lD.MusicTrack))
		{
			StartCoroutine(DLMasterAudioHelper.ChangePlaylistTo(_lD.MusicTrack, 0.5f, 0.5f, 1f));
		}
	}

	private void SpawnEndLevelItem()
	{
		GameObject gameObject = GameObject.Find("SpawnEndLevel");
		if ((bool)gameObject)
		{
			Vector3 position = gameObject.transform.position;
			Quaternion rotation = gameObject.transform.rotation;
			bool flag = _lD != null && _lD.LevelGameType == LevelData.GameType.BOSS;
			int num = -1;
			if (GameData.Instance.GetCurrentCampaign() != null)
			{
				num = GameData.Instance.GetCurrentCampaign().DragonUnlocked;
			}
			if (flag && num != -1 && !UserState.Instance.IsDragonOwned(num))
			{
				position = PhysicsHelper.GetGroundCollision(position);
				GameObject gameObject2 = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CageDragon", ResourcesFolderPathHelper.GAME_MODES)), position, rotation) as GameObject;
				gameObject2.GetComponent<BlockedDragon>().setIdDragonUnlocked(num);
			}
			else
			{
				Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("FinalCoin", ResourcesFolderPathHelper.COINS)), position + Vector3.up * 1.75f, rotation);
			}
		}
	}
}
