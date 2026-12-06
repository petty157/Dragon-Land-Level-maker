using System;
using System.Collections.Generic;
using UnityEngine;

public class MicroSeriesUserState
{
	public static bool AdminAutomaticDebug;

	public static int AdminForceMicroLevel = -1;

	private List<int> _levelsEasy;

	private List<int> _levelsMedium;

	private List<int> _levelsHard;

	private List<int> _levelsExpert;

	private List<int> _playingLevels;

	private Dictionary<LevelData.Difficulty, List<int>> _levelsPlayed;

	private List<LevelData.Difficulty> _serieBase;

	private List<LevelData.Difficulty> _serieLoop;

	private bool _filterCachedLevels;

	private int _index;

	private int _lives;

	private int _numLevels;

	private int _coinsCollected;

	private int _rewardsSpawned;

	private int _waypointsCleared;

	private List<int> _whichWaypointsCleared;

	private string _deathSource;

	private List<DragonData> _playingDragons;

	private List<SkinsDragon> _playingSkins;

	private Queue<GameObject> _dragonPreloading;

	public int LevelsCompleted
	{
		get
		{
			return _index;
		}
	}

	public int CurrentLevel
	{
		get
		{
			return _index + 1;
		}
	}

	public int NumLevels
	{
		get
		{
			return _numLevels;
		}
	}

	public int LivesLeft
	{
		get
		{
			return _lives;
		}
	}

	public int CoinsCollected
	{
		get
		{
			return _coinsCollected;
		}
	}

	public int RewardsSpawned
	{
		get
		{
			return _rewardsSpawned;
		}
	}

	public int WaypointsCleared
	{
		get
		{
			return _waypointsCleared;
		}
	}

	public List<int> WhichWaypointsCleared
	{
		get
		{
			return _whichWaypointsCleared;
		}
	}

	public string DeathSource
	{
		get
		{
			return _deathSource;
		}
	}

	public void Init()
	{
		_playingLevels = new List<int>();
		_playingDragons = new List<DragonData>();
		_playingSkins = new List<SkinsDragon>();
		_dragonPreloading = new Queue<GameObject>();
		_levelsPlayed = GameData.Instance.MicroLevelsPlayed;
		LoadSeries();
		FillLevelDifficulties();
		_filterCachedLevels = true;
		_index = 0;
		_coinsCollected = 0;
		_rewardsSpawned = 0;
		_waypointsCleared = 0;
		_whichWaypointsCleared = new List<int>();
		_deathSource = string.Empty;
		_lives = GameData.Instance.GetGlobalMicroSeriesByKey("lives").AsInt;
		_numLevels = GameData.Instance.GetGlobalMicroSeriesByKey("num_levels").AsInt;
	}

	public void Cleanup()
	{
		if (_dragonPreloading == null)
		{
			return;
		}
		foreach (GameObject item in _dragonPreloading)
		{
			UnityEngine.Object.Destroy(item);
		}
		_dragonPreloading.Clear();
	}

	public LevelData GetCurrentLevelData()
	{
#if UNITY_EDITOR
		// A native authoring session has one selected level. After its completion,
		// authentic results/progression must describe that level, not enqueue another.
		if (DL_LevelMakerNativeSession.Active && IsCompleted())
			return GameData.Instance.GetLevelById(_playingLevels[_index - 1]);
#endif
		while (_index >= _playingLevels.Count)
		{
			AddLevelInQueue(_index, _filterCachedLevels);
		}
		return GameData.Instance.GetLevelById(_playingLevels[_index]);
	}

	public DragonData GetCurrentDragonData()
	{
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active && IsCompleted()) return _playingDragons[_index - 1];
#endif
		return _playingDragons[_index];
	}

	public SkinsDragon GetCurrentSkinData()
	{
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active && IsCompleted()) return _playingSkins[_index - 1];
#endif
		return _playingSkins[_index];
	}

	public LevelData GetNextLevelData()
	{
		while (_index + 1 >= _playingLevels.Count)
		{
			AddLevelInQueue(_index + 1, _filterCachedLevels);
		}
		return GameData.Instance.GetLevelById(_playingLevels[_index + 1]);
	}

	public void SetDeathSource(string deathSource)
	{
		_deathSource = deathSource;
	}

	private void AddLevelInQueue(int seriesSelector, bool filterRequired)
	{
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active)
		{
			// Replay uses the genuine context chosen during bootstrap; no random
			// next-level metadata or original bundle prefetch enters this session.
			SetLevelInList(DL_LevelMakerNativeSession.ContextLevelId);
			return;
		}
#endif
		if (AdminAutomaticDebug)
		{
			List<LevelData> allLevels = GameData.Instance.LevelsMicro.GetAllLevels();
			SetLevelInList(allLevels[seriesSelector % allLevels.Count].Id);
			return;
		}
		if (AdminForceMicroLevel != -1)
		{
			SetLevelInList(AdminForceMicroLevel);
			return;
		}
		switch ((seriesSelector >= _serieBase.Count) ? _serieLoop[(seriesSelector - _serieBase.Count) % _serieLoop.Count] : _serieBase[seriesSelector])
		{
		case LevelData.Difficulty.EASY:
			AddLevelRandomly(_levelsEasy, _levelsPlayed[LevelData.Difficulty.EASY], filterRequired);
			break;
		case LevelData.Difficulty.MEDIUM:
			AddLevelRandomly(_levelsMedium, _levelsPlayed[LevelData.Difficulty.MEDIUM], filterRequired);
			break;
		case LevelData.Difficulty.HARD:
			AddLevelRandomly(_levelsHard, _levelsPlayed[LevelData.Difficulty.HARD], filterRequired);
			break;
		case LevelData.Difficulty.EXPERT:
			AddLevelRandomly(_levelsExpert, _levelsPlayed[LevelData.Difficulty.EXPERT], filterRequired);
			break;
		}
		_filterCachedLevels = false;
	}

	private void AddLevelRandomly(List<int> levelIds, List<int> levelsPlayed, bool filterCachedLevels)
	{
		if (levelsPlayed == null)
		{
			levelsPlayed = new List<int>();
		}
		if (levelsPlayed.Count >= levelIds.Count)
		{
			levelsPlayed.Clear();
		}
		List<int> list = new List<int>(levelIds);
		if (filterCachedLevels)
		{
			foreach (int levelId in levelIds)
			{
				LevelData levelById = GameData.Instance.GetLevelById(GAMEMODE.MICRO_SERIES, levelId);
				if (levelById == null)
				{
					list.Remove(levelId);
				}
				else if (!DownloadManager.Instance.IsAssetCached(DownloadManager.Instance.AddBundleSuffix(levelById.SceneName)))
				{
					list.Remove(levelId);
				}
			}
		}
		foreach (int item in levelsPlayed)
		{
			if (list.Contains(item))
			{
				list.Remove(item);
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			int num = list[index];
			SetLevelInList(num);
			if (!levelsPlayed.Contains(num))
			{
				levelsPlayed.Add(num);
			}
		}
		else
		{
			int index2 = UnityEngine.Random.Range(0, levelIds.Count);
			int num2 = levelIds[index2];
			SetLevelInList(num2);
			if (!levelsPlayed.Contains(num2))
			{
				levelsPlayed.Add(num2);
			}
		}
	}

	private void SetLevelInList(int levelId)
	{
		_playingLevels.Add(levelId);
		LevelData levelById = GameData.Instance.GetLevelById(levelId);
		DragonData dragonData = ChoseAndGetDragonToPlay(levelById);
		SkinsDragon skinsDragon = ChooseAndGetSkinId(levelById, dragonData);
		_playingDragons.Add(dragonData);
		_playingSkins.Add(skinsDragon);
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(dragonData.PrefabName)) as GameObject;
		gameObject.name = "PreloadDragon_" + skinsDragon.Name;
		gameObject.SetActive(false);
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		SkinEffect component = gameObject.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			component.ApplySkin(dragonData.Id, skinsDragon.SkinID);
		}
		_dragonPreloading.Enqueue(gameObject);
		if (_dragonPreloading.Count > 2)
		{
			UnityEngine.Object.Destroy(_dragonPreloading.Peek());
			_dragonPreloading.Dequeue();
		}
	}

	public void LevelCompleted(int coinsCollected)
	{
		_coinsCollected += coinsCollected;
		_index++;
		if (IsCompleted())
		{
			UserState.Instance.MicroSerieFinished();
		}
	}

	private void RewardSpawned()
	{
		_rewardsSpawned++;
	}

	public void LifeLost(int coinsCollected)
	{
		_coinsCollected += coinsCollected;
		_lives--;
		if (IsFailed())
		{
			UserState.Instance.MicroSerieFinished();
		}
	}

	public bool IsCompleted()
	{
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active) return _index >= 1;
#endif
		return false;
	}

	public bool IsFailed()
	{
		return _lives <= 0;
	}

	public void WaypointCleared(int waypoint)
	{
		RewardSpawned();
		_waypointsCleared++;
		_whichWaypointsCleared.Add(waypoint);
		UserState.Instance.WaypointCleared(waypoint);
	}

	private void LoadSeries()
	{
		string asString = GameData.Instance.GetGlobalMicroSeriesByKey("serie_base").AsString;
		string asString2 = GameData.Instance.GetGlobalMicroSeriesByKey("serie_loop").AsString;
		string[] array = asString.Split(',');
		string[] array2 = asString2.Split(',');
		_serieBase = new List<LevelData.Difficulty>();
		_serieLoop = new List<LevelData.Difficulty>();
		for (int i = 0; i < array.Length; i++)
		{
			LevelData.Difficulty item = (LevelData.Difficulty)(int)Enum.Parse(typeof(LevelData.Difficulty), array[i]);
			_serieBase.Add(item);
		}
		for (int j = 0; j < array2.Length; j++)
		{
			LevelData.Difficulty item2 = (LevelData.Difficulty)(int)Enum.Parse(typeof(LevelData.Difficulty), array2[j]);
			_serieLoop.Add(item2);
		}
	}

	private void FillLevelDifficulties()
	{
		_levelsEasy = GameData.Instance.GetLevelsIdsMicroByDifficulty(LevelData.Difficulty.EASY);
		_levelsMedium = GameData.Instance.GetLevelsIdsMicroByDifficulty(LevelData.Difficulty.MEDIUM);
		_levelsHard = GameData.Instance.GetLevelsIdsMicroByDifficulty(LevelData.Difficulty.HARD);
		_levelsExpert = GameData.Instance.GetLevelsIdsMicroByDifficulty(LevelData.Difficulty.EXPERT);
	}

	private static DragonData ChoseAndGetDragonToPlay(LevelData ld)
	{
		List<DragonData> list = new List<DragonData>();
		List<DragonOverrideData> dragonOverrides = ld.GetDragonOverrides();
		if (dragonOverrides != null && dragonOverrides.Count > 0)
		{
			for (int i = 0; i < dragonOverrides.Count; i++)
			{
				list.Add(GameData.Instance.GetDragonById(dragonOverrides[i].DragonId));
			}
		}
		if (list.Count == 0)
		{
			List<SpecialSkillData> playableSpecialSkills = ld.GetPlayableSpecialSkills();
			foreach (SpecialSkillData item in playableSpecialSkills)
			{
				List<DragonData> dragonsWithSkill = GameData.Instance.GetDragonsWithSkill(item);
				foreach (DragonData item2 in dragonsWithSkill)
				{
					if (item2.Available && item2.IsPremium)
					{
						list.Add(item2);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			return list[UnityEngine.Random.Range(0, list.Count)];
		}
		Debug.LogError("Could not find any dragon matching the caracteristics in the micro level, returning default");
		return GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
	}

	private static SkinsDragon ChooseAndGetSkinId(LevelData ld, DragonData dragon)
	{
		List<DragonOverrideData> dragonOverrides = ld.GetDragonOverrides();
		if (dragonOverrides != null && dragonOverrides.Count > 0)
		{
			List<SkinsDragon> list = new List<SkinsDragon>();
			for (int i = 0; i < dragonOverrides.Count; i++)
			{
				if (dragon.Id == dragonOverrides[i].DragonId)
				{
					list.Add(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonOverrides[i].DragonId, dragonOverrides[i].SkinId));
				}
			}
			if (list.Count > 0)
			{
				return list[UnityEngine.Random.Range(0, list.Count)];
			}
		}
		return GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragon.Id, 0);
	}
}
