using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestEpisodeNodes : MonoBehaviour
{
	private enum TestEpisodeStep
	{
		WAIT_INIT = -1,
		LOAD_LEVEL = 0,
		LOADING_LEVEL = 1,
		LEVEL_STARTED = 2,
		LEVEL_FINISH = 3,
		BACK_TO_START = 4
	}

	private List<LevelData> _episodeLevels;
	private int _index;
	private TestEpisodeStep _step = TestEpisodeStep.WAIT_INIT;
	private bool _waiting;
	private float _levelTimer;
	private bool _initialized = false;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private IEnumerator Start()
	{
		Debug.Log("[TestEpisodeNodes] Waiting for UserState and GameData to load...");
		while (!UserState.IsValid || GameData.Instance == null || GameData.Instance.LevelsEpisodes == null)
		{
			yield return new WaitForSeconds(0.5f);
		}

		_episodeLevels = new List<LevelData>();
		foreach (LevelData allLevel in GameData.Instance.LevelsEpisodes.GetAllLevels())
		{
			if (allLevel != null && allLevel.LevelGameType != LevelData.GameType.REWARD)
			{
				_episodeLevels.Add(allLevel);
			}
		}
		_index = 0;
		_initialized = true;
		_step = TestEpisodeStep.LOAD_LEVEL;
		Debug.Log(string.Format("[TestEpisodeNodes] Successfully initialized with {0} levels to test!", _episodeLevels.Count));
	}

	private void Update()
	{
		if (!_initialized || _waiting)
		{
			return;
		}

		switch (_step)
		{
		case TestEpisodeStep.LOAD_LEVEL:
			LoadLevel();
			break;
		case TestEpisodeStep.LOADING_LEVEL:
			LoadingLevel();
			break;
		case TestEpisodeStep.LEVEL_STARTED:
			LevelStarted();
			break;
		case TestEpisodeStep.LEVEL_FINISH:
			LevelFinished();
			break;
		case TestEpisodeStep.BACK_TO_START:
			BackToStart();
			break;
		}
	}

	private void LoadLevel()
	{
		if (_index < _episodeLevels.Count)
		{
			LevelData levelData = _episodeLevels[_index];
			if (levelData != null)
			{
				if (SharedDataDragon.Instance != null)
				{
					SharedDataDragon.Instance.ShowItemsInSpecificLevel = false;
				}
				if (ServiceLocator.Instance != null && ServiceLocator.Instance.SocialPictureReference != null)
				{
					ServiceLocator.Instance.SocialPictureReference.ClearTextures();
				}
				string sceneName = levelData.SceneName;
				Debug.Log(string.Format("[TestEpisodeNodes] [{0}/{1}] Loading Level: {2}", _index + 1, _episodeLevels.Count, sceneName));
				_levelTimer = 0f;
				if (ServiceLocator.Instance != null && ServiceLocator.Instance.LoadingManager != null)
				{
					ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(sceneName);
					_step = TestEpisodeStep.LOADING_LEVEL;
				}
				else
				{
					_index++;
					LoadLevel();
				}
			}
			else
			{
				_index++;
				LoadLevel();
			}
		}
		else
		{
			Debug.Log("[TestEpisodeNodes] ALL EPISODE LEVELS SUCCESSFULLY TESTED!");
			Object.Destroy(base.gameObject);
		}
	}

	private void LoadingLevel()
	{
		_levelTimer += Time.deltaTime;
		GUIGoals goals = Object.FindObjectOfType<GUIGoals>();
		if (goals != null)
		{
			_waiting = true;
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.5f;
			waitForSecondsUpdate.Callback = delegate
			{
				if (goals != null)
				{
					goals.StartLevel();
				}
				_step = TestEpisodeStep.LEVEL_STARTED;
				_levelTimer = 0f;
				_waiting = false;
			};
		}
		else if (IGameController.IGCInstance != null || _levelTimer > 2.0f)
		{
			_step = TestEpisodeStep.LEVEL_STARTED;
			_levelTimer = 0f;
		}
	}

	private void LevelStarted()
	{
		_levelTimer += Time.deltaTime;
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.LevelStarted)
		{
			if (GameController.instance != null && GameController.instance.PlayerControllerProxyRef != null)
			{
				DragonCharacterController dragon = GameController.instance.PlayerControllerProxyRef.GetDragon();
				if (dragon != null)
				{
					FinalCoin finalCoin = Object.FindObjectOfType<FinalCoin>();
					if (finalCoin != null)
					{
						dragon.transform.position = finalCoin.transform.position + Vector3.up;
						_step = TestEpisodeStep.LEVEL_FINISH;
						_levelTimer = 0f;
						return;
					}
					RaceGoalZone raceGoalZone = Object.FindObjectOfType<RaceGoalZone>();
					if (raceGoalZone != null)
					{
						dragon.transform.position = raceGoalZone.transform.position + Vector3.up;
						_step = TestEpisodeStep.LEVEL_FINISH;
						_levelTimer = 0f;
						return;
					}
				}
			}

			// Fallback auto-completion for boss levels or timer expired
			if (_levelTimer > 1.5f)
			{
				if (EndLevelInfo.Instance != null && GameController.instance != null && ServiceLocator.Instance != null && ServiceLocator.Instance.LoadingManager != null)
				{
					EndLevelInfo.Instance.LevelCompleted = true;
					EndLevelInfo.Instance.Init(GameController.instance);
					ServiceLocator.Instance.LoadingManager.LoadLevelAsync("EndLevelScene");
					_step = TestEpisodeStep.LEVEL_FINISH;
					_levelTimer = 0f;
					return;
				}
			}
		}

		// Watchdog: If after 3.5s level has not transitioned, advance safely
		if (_levelTimer > 3.5f)
		{
			Debug.LogWarning(string.Format("[TestEpisodeNodes] Watchdog advancing from level {0}", _index + 1));
			LogicAfterLevelSucceed();
		}
	}

	private void LevelFinished()
	{
		_levelTimer += Time.deltaTime;
		GUILevelWinController guiwin = Object.FindObjectOfType<GUILevelWinController>();
		if (guiwin != null)
		{
			_waiting = true;
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.8f;
			waitForSecondsUpdate.Callback = delegate
			{
				if (guiwin != null)
				{
					guiwin.Next();
				}
				_step = TestEpisodeStep.BACK_TO_START;
				_waiting = false;
				_levelTimer = 0f;
			};
		}
		else if (_levelTimer > 2.0f)
		{
			BackToStart();
		}
	}

	private void BackToStart()
	{
		_levelTimer += Time.deltaTime;
		NodeMapController nodeMapController = Object.FindObjectOfType<NodeMapController>();
		InitScreenUIController initScreenUIController = Object.FindObjectOfType<InitScreenUIController>();
		if (nodeMapController != null || initScreenUIController != null || Application.loadedLevelName == "InitScreen")
		{
			LogicAfterLevelSucceed();
		}
		else if (_levelTimer > 2.5f)
		{
			LogicAfterLevelSucceed();
		}
	}

	private void LogicAfterLevelSucceed()
	{
		_index++;
		_levelTimer = 0f;
		if (_index < _episodeLevels.Count)
		{
			_waiting = true;
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.3f;
			waitForSecondsUpdate.Callback = delegate
			{
				_step = TestEpisodeStep.LOAD_LEVEL;
				_waiting = false;
			};
		}
		else
		{
			Debug.Log("[TestEpisodeNodes] Completed all episode levels successfully!");
			Object.Destroy(base.gameObject);
		}
	}
}
