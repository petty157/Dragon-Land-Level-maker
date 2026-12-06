using System;
using System.Collections.Generic;

public class LevelData
{
	public enum GameType
	{
		NORMAL = 0,
		LATERAL = 1,
		COLLECT_FRUITS = 2,
		COLLECT_ENEMIES = 3,
		RACE = 4,
		BONUS = 5,
		TIME_ATTACK = 6,
		AUTOSCROLL = 7,
		BOSS = 8,
		REWARD = 9,
		MULTIPLAYER_GRINDING = 10,
		DRAGON_GRINDING = 11,
		MICRO = 12,
		NONE = 13
	}

	public enum Difficulty
	{
		EASY = 0,
		MEDIUM = 1,
		HARD = 2,
		EXPERT = 3,
		NONE = 4
	}

	public enum PlayableSkill
	{
		NONE = -1,
		GLIDE = 0,
		WALL_CLIMB = 1,
		WALL_JUMP = 2,
		FLAP_WINGS = 3,
		CLAW = 4,
		STOMP = 5,
		DASH = 6
	}

	public const int InvalidId = -1;

	public const int FirstId = 0;

	private const int kMaxStarsNumber = 3;

	public static string BossMusicName = "dp_1022_boss_music";

	private int _id;

	private int _lvlRequirement;

	private int _lvlworld;

	private int _lvlNext;

	private int _keysRequired;

	private string _name;

	private string _sceneName;

	private string _campaignId;

	private int _nodeId;

	private string _element3D;

	private List<string> _elements3D;

	private bool _isMainPathNode;

	private bool _isStartNode;

	private bool _unlockByDefault;

	private bool _learnGlide;

	private bool _learnAttack;

	private int _timeLimit;

	private int _timeLimitAlert;

	private string _funnel;

	private int _goal1;

	private int _goal2;

	private int _goal3;

	private string _goalTitle;

	private Treasure _award;

	private GameType _levelGameType;

	private bool _inmortal;

	private string _lastVersionRequired;

	private string _musicTrack;

	private DragonRequirements _dragonRequirements;

	private Difficulty _difficulty;

	private List<PlayableSkill> _playableSkills;

	private List<DragonOverrideData> _dragonOverrides;

	private int _minInDangerTryTime;

	private int _minFailedLevelInARow;

	public int Id
	{
		get
		{
			return _id;
		}
	}

	public int lvlRequirement
	{
		get
		{
			return _lvlRequirement;
		}
	}

	public int LvlNext
	{
		get
		{
			return _lvlNext;
		}
	}

	public int lvlworld
	{
		get
		{
			return _lvlworld;
		}
	}

	public int DownloadPriority
	{
		get
		{
			return _nodeId;
		}
	}

	public int KeysRequired
	{
		get
		{
			return _keysRequired;
		}
	}

	public int NodeId
	{
		get
		{
			return _nodeId;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
	}

	public string SceneName
	{
		get
		{
			return _sceneName;
		}
	}

	public string CampaignId
	{
		get
		{
			return _campaignId;
		}
	}

	public string Element3D
	{
		get
		{
			return _element3D;
		}
	}

	public List<string> Elements3D
	{
		get
		{
			return _elements3D;
		}
	}

	public bool LearnGlide
	{
		get
		{
			return _learnGlide;
		}
	}

	public bool LearnAttack
	{
		get
		{
			return _learnAttack;
		}
	}

	public int TimeLimit
	{
		get
		{
			return _timeLimit;
		}
	}

	public int TimeLimitAlert
	{
		get
		{
			return _timeLimitAlert;
		}
	}

	public string Funnel
	{
		get
		{
			return _funnel;
		}
	}

	public int Goal1
	{
		get
		{
			return _goal1;
		}
	}

	public int Goal2
	{
		get
		{
			return _goal2;
		}
	}

	public int Goal3
	{
		get
		{
			return _goal3;
		}
	}

	public string GoalTitle
	{
		get
		{
			return _goalTitle;
		}
	}

	public GameType LevelGameType
	{
		get
		{
			return _levelGameType;
		}
		set
		{
			_levelGameType = value;
		}
	}

	public bool IsSceneDownloadRequired
	{
		get
		{
			return true;
		}
	}

	public string LastVersionRequired
	{
		get
		{
			return _lastVersionRequired;
		}
	}

	public string MusicTrack
	{
		get
		{
			return _musicTrack;
		}
	}

	public bool Inmortal
	{
		get
		{
			return _inmortal;
		}
	}

	public bool IsStartNode
	{
		get
		{
			return _isStartNode;
		}
	}

	public bool IsNormalNode
	{
		get
		{
			return _isMainPathNode;
		}
	}

	public bool IsBossNode
	{
		get
		{
			return _levelGameType == GameType.BOSS;
		}
	}

	public bool IsUnlockedByDefault
	{
		get
		{
			return _unlockByDefault;
		}
	}

	public DragonRequirements DragonRequirements
	{
		get
		{
			return _dragonRequirements;
		}
	}

	public bool IsKeysRequired
	{
		get
		{
			return KeysRequired > 0;
		}
	}

	public Difficulty Dificulty
	{
		get
		{
			return _difficulty;
		}
	}

	public int MinInDangerTryTime
	{
		get
		{
			return _minInDangerTryTime;
		}
	}

	public int MinFailedLevelInARow
	{
		get
		{
			return _minFailedLevelInARow;
		}
	}

	public LevelData(int id, int lvlRequirement, int lvlworld, int lvlNext, bool mainPathNode, bool startNode, bool unlockByDefault, int nodeId, string name, string sceneName, string campaignId, string element3D, List<string> elements3d, bool learnGlide, bool learnAttack, int timeLimit, int timeLimitAlert, string funnel, int goal1, int goal2, int goal3, int keysRequired, string goalTitle, string level_gametype, bool inmortal, string lastVersionRequired, string musicTrack, DragonRequirements dragonRequirements, int minInDangerTryTime, int minFailedLevelInARow)
	{
		_id = id;
		_lvlRequirement = lvlRequirement;
		_lvlNext = lvlNext;
		_lvlworld = lvlworld;
		_isMainPathNode = mainPathNode;
		_isStartNode = startNode;
		_unlockByDefault = unlockByDefault;
		_keysRequired = keysRequired;
		_nodeId = nodeId;
		_name = name;
		_sceneName = sceneName;
		_campaignId = campaignId;
		_element3D = element3D;
		_elements3D = elements3d;
		_learnGlide = learnGlide;
		_learnAttack = learnAttack;
		_timeLimit = timeLimit;
		_timeLimitAlert = timeLimitAlert;
		_funnel = funnel;
		_goal1 = goal1;
		_goal2 = goal2;
		_goal3 = goal3;
		_goalTitle = goalTitle;
		_inmortal = inmortal;
		_lastVersionRequired = lastVersionRequired;
		_musicTrack = musicTrack;
		_dragonRequirements = dragonRequirements;
		_minInDangerTryTime = minInDangerTryTime;
		_minFailedLevelInARow = minFailedLevelInARow;
		_levelGameType = GameType.NORMAL;
		if (!string.IsNullOrEmpty(level_gametype))
		{
			try {
				_levelGameType = (GameType)Enum.Parse(typeof(GameType), level_gametype, true);
			} catch (Exception) {
				_levelGameType = GameType.NORMAL;
			}
		}
	}

	public LevelData(int id, string sceneName, Difficulty difficulty, GameType levelGametype, string musicTrack, List<PlayableSkill> playableSkills, List<DragonOverrideData> dragonOverrides)
	{
		_id = id;
		_sceneName = sceneName;
		_difficulty = difficulty;
		_levelGameType = levelGametype;
		_musicTrack = musicTrack;
		_playableSkills = playableSkills;
		_dragonOverrides = dragonOverrides;
	}

	public List<SpecialSkillData> GetPlayableSpecialSkills()
	{
		List<SpecialSkillData> list = new List<SpecialSkillData>();
		foreach (PlayableSkill playableSkill in _playableSkills)
		{
			SpecialSkillData specialSkillByName = GameData.Instance.GetSpecialSkillByName(playableSkill.ToString());
			if (specialSkillByName != null)
			{
				list.Add(specialSkillByName);
			}
		}
		return list;
	}

	public List<DragonOverrideData> GetDragonOverrides()
	{
		return _dragonOverrides;
	}

	public int GetSumOfCoinRewards(int currentPlayerStarNumber, int newStarGainedNumber)
	{
		int num = 0;
		int[] coinRewardsForStarData = GetCoinRewardsForStarData(currentPlayerStarNumber, newStarGainedNumber);
		foreach (int num2 in coinRewardsForStarData)
		{
			num += num2;
		}
		return num;
	}

	public int[] GetCoinRewardsForStarData(int currentPlayerStarNumber, int newStarGainedNumber)
	{
		int[] array = new int[4];
		for (int i = currentPlayerStarNumber; i <= newStarGainedNumber; i++)
		{
			array[i] = GetCoinRewardForStarWithNumber();
		}
		return array;
	}

	public int GetCoinRewardForStarWithNumber()
	{
		return 0;
	}

	public int GetRequirementByStart()
	{
		return 0;
	}

	public bool CanBeLoadedByVersion()
	{
#if UNITY_EDITOR || DL_PC_RESTORE
		return true;
#else
		try
		{
			if (string.IsNullOrEmpty(_lastVersionRequired) || _lastVersionRequired == "0")
				return true;
			double req;
			if (!double.TryParse(_lastVersionRequired, out req))
				return true;
			double cur;
			if (!double.TryParse(GlobalAppData.Version, out cur))
				return true;
			return req <= cur;
		}
		catch
		{
			return true;
		}
#endif
	}
}
