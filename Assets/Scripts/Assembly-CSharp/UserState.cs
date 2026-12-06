using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SocialPoint.Attributes;
using SocialPoint.Utils;
using UnityEngine;

public partial class UserState
{
	public enum SocialPlatform
	{
		FACEBOOK = 0,
		GAME_CENTER = 1,
		GOOGLE_PLAY = 2,
		FAKE = 3
	}

	public class SocialFriend
	{
		public string socialId;

		public string backendId;

		public string name;

		public int currentNode;

		public int maxScore;

		public SocialPlatform Platform;

		public SocialFriend(string __socialId, string __backendId, string __name, int __currentNode, int __maxScore, SocialPlatform __platform)
		{
			socialId = __socialId;
			backendId = __backendId;
			name = __name;
			currentNode = __currentNode;
			maxScore = __maxScore;
			Platform = __platform;
		}

		public bool isFake()
		{
			return Platform == SocialPlatform.FAKE;
		}
	}

	public delegate void LifeLostDelegate();

	public const int MaxLives = 5;

	public const int MaxEnergy = 3;

	public const int InitCoins = 0;

	public const int InitGems = 0;

	public const int InitKeys = 0;

	public const int InitRedCrystals = 0;

	public const int InitBlueCrystals = 0;

	private const float kVersionNumber = 3.2f;

	private const float kVersionNumberPremiumEpisodes = 3f;

	private const float kVersionOldNumber = 1.5f;

	private const string currentTournamentId = "current_id";

	private const string tournamentId = "tournament_id";

	private const string tournamentNextTournamentKey = "next_id";

	private const string tournamentPreviousTournamentKey = "previous_id";

	private const string tournamentPreviousIdKey = "idPrevious";

	private const string tournamentNextIdKey = "idNext";

	private const string tournamentCategoryKey = "category";

	private const string tournamentPreviousCategoryKey = "previous_category";

	private const string tournamentTimeRemainingKey = "remaining_seconds";

	private const string tournamentGoalsKey = "goals";

	private const string tournamentGoalsIdKey = "id";

	private const string tournamentGoalsAmountKey = "progression";

	private const string tournamentWinsInARowKey = "win_streak";

	private const string tournamentInfoKey = "tournament_info";

	private const string UserNameAttrKey = "_userName";

	private const string FirstSessionAttrKey = "_firstSession";

	private const string CurrentLevelAttrKey = "_currentLevelId";

	private const string MaxLevelReachedAttrKey = "_maxLevelReached";

	private const string MaxLevelCompletedAttrKey = "_maxLevelCompleted";

	private const string ScoreCoinsAttrKey = "_scoreCoins";

	private const string ScoreMPAttrKey = "_scoreMP";

	private const string LiveAttrKey = "_lives";

	private const string LiveTimeAttrKey = "_lifeLostTime";

	private const string EnergyAttrKey = "_energy";

	private const string EnergyTimeAttrKey = "_energyLostTime";

	private const string GoldAttrKey = "_coins";

	private const string GemsAttrKey = "_gems";

	private const string KeysAttrKey = "_keys";

	private const string CurrentDragonAttrKey = "_currentDragonId";

	private const string AttackLearnedAttrKey = "_attackLearned";

	private const string DragonsAttrKey = "_dragons";

	private const string DragonsSkinsAttrKey = "_dragonskins";

	private const string DragonsUnlockedAttrKey = "_dragonsUnlocked";

	private const string VersionNumberAttrKey = "_versionNumber";

	private const string ItemsAttrKey = "_items";

	private const string TutorialsAttrKey = "_tutorials";

	private const string TutorialsCompletedAttrKey = "_tutorialCompleted";

	private const string NumberOfFailsInMaxLevelAttrKey = "_numberOfFailsInMaxLevel";

	private const string LastRatedVersionAttrKey = "_lastRatedVersion";

	private const string LastUnhappyVersionAttrKey = "_lastUnhappyVersion";

	private const string LastRateTimeAttrKey = "_lastRateTime";

	private const string LastTimeRecommendedFacebookConnectAttrKey = "_lastTimeRecommendedFacebookConnect";

	private const string LastUpgrateTimeAttrKey = "_lastUpgradeTime";

	private const string GameModeAttrKey = "GameModes";

	private const string EpisodesAttrKey = "Episodes";

	private const string RedCrystalsAttrKey = "_redCrystals";

	private const string BlueCrystalsAttrKey = "_blueCrystals";

	private const string SoftGachaTimeAttrKey = "_softGatchaGivenTS";

	private const string ViralGachaTimeAttrKey = "_viralGatchaGivenTS";

	private const string ViralGachaAvailableAttrKey = "_viralGatchaAvailable";

	private const string CinematicsInNodeMapsKey = "_cinematicsNodeMap";

	private const string MicroSeriesMaxCoinsKey = "MicroserieMaxCoins";

	private const string MicroSeriesMaxCoinsPerSessionKey = "MicroserieMaxCoinsPerSession";

	private const string MicroSeriesWayPointsKey = "MicroseriesWayPoints";

	private const string MicroSeriesPlayedKey = "MicroSeriesPlayed";

	private const string MicroSeriesShareReviveKey = "MicroSeriesShareRevive";

	private const string MicroSeriesStartTimeStampKey = "_microseriesStartTimeStamp";

	private const string GivenFacebookGiftKey = "_givenFacebookGift";

	private const string VideoAdsKey = "VideoAds";

	private const string StartOfferTSKey = "StartOfferTS";

	private const string OfferPayedKey = "OfferPayedTS";

	private const string RewardAccumulativeKey = "RewardAccumulative";

	private static readonly string _pathUserStateJsonFile = Path.Combine(Application.persistentDataPath, "UserState.json");

	public static bool SyncEnabled = true;

	private float _versionNumber = -1f;

	private string _userName = string.Empty;

	private bool _firstSession = true;

	private int _currentLevelId = 1;

	private int _maxLevelReached = 1;

	private int _maxLevelCompleted;

	private long _scoreCoins;

	private long _scoreMP;

	private int _lives = 5;

	private double _lifeLostTime;

	private int _energy = 3;

	private double _energyLostTime;

	private int _coins;

	private int _gems;

	private int _keys;

	private int _currentDragonId;

	private bool _attackLearned;

	private int _redCrystals;

	private int _blueCrystals;

	private Dictionary<string, bool> _cinematicByEpisode;

	private List<ItemUserState> _itemsOwned;

	private Dictionary<int, DragonUserState> _dragons;

	private Dictionary<int, DragonSkinsUserState> _dragonskins;

	private List<int> _dragonsUnlocked;

	private List<int> _tutorials;

	private List<int> _tutorialCompleted;

	private string _lastRatedVersion = string.Empty;

	private string _lastUnhappyVersion = string.Empty;

	private double _lastRateTime;

	private double _lastUpgradeTime;

	private int _currentTournamentCategory;

	private int _previousTournamentCategory;

	private int _multiplayerWinsInARow;

	private double _freeGatchaGivenTS;

	private Dictionary<string, GameModeUserState> _gameModes;

	private Dictionary<string, CampaignPhaseUserState> _episodes;

	private CampaignPhaseComplete _campaignComplete;

	private double _viralGatchaGivenTS;

	private bool _viralGatchaAvailable;

	private int _lastTimeRecommendedFacebookConnect;

	private MicroSeriesUserState _microSeriesUserState;

	private int _microSeriesMaxCoins;

	private int _microSeriesMaxCoinsPerSession;

	private int _microSeriesStartTimeStamp;

	private Dictionary<int, bool> _microSeriesWayPoints;

	private bool _microSeriesPlayed;

	private bool _microSeriesReviveShareAvailable;

	private bool _microSerieAccumulativeReward = true;

	private int _sessionPlaysWon;

	private bool _givenFacebookGift;

	private VideoAdsUserState _videoAds;

	public int StartOfferTS;

	public int OfferPayedTS;

	private int _numberOfFailsInMaxLevel;

	public string temporalUserName;

	private List<SocialFriend> _aFriends = new List<SocialFriend>();

	private GameObject _userDragonLock;

	private static UserState _instance;

	public bool OfferPayed
	{
		get
		{
			return StartOfferTS != 0 && OfferPayedTS != 0 && StartOfferTS - OfferPayedTS <= GameData.Instance.OfferManager.Offer.OfferCooldown;
		}
	}

	public string LastRatedVersion
	{
		get
		{
			return _lastRatedVersion;
		}
	}

	public string LastUnhappyVersion
	{
		get
		{
			return _lastUnhappyVersion;
		}
	}

	public double LastRateTime
	{
		get
		{
			return _lastRateTime;
		}
		set
		{
			_lastRateTime = value;
		}
	}

	public int LastTimeRecommendedFacebookConnect
	{
		get
		{
			return _lastTimeRecommendedFacebookConnect;
		}
		set
		{
			_lastTimeRecommendedFacebookConnect = value;
		}
	}

	public double LastUpgradeTime
	{
		get
		{
			return _lastUpgradeTime;
		}
		set
		{
			_lastUpgradeTime = value;
		}
	}

	public Dictionary<int, DragonUserState> GetDragonsOwned
	{
		get
		{
			return _dragons;
		}
	}

	public Dictionary<int, DragonSkinsUserState> GetDragonsSkinsOwned
	{
		get
		{
			return _dragonskins;
		}
	}

	public bool FirstSession
	{
		get
		{
			return _firstSession;
		}
	}

	public int SessionPlaysWon
	{
		get
		{
			return _sessionPlaysWon;
		}
	}

	public int CurrentLevelLegacy
	{
		get
		{
			return _currentLevelId;
		}
	}

	public int FailedInARow
	{
		get
		{
			return _numberOfFailsInMaxLevel;
		}
	}

	public int CurrentLevel
	{
		get
		{
			switch (GameData.Instance.GameMode)
			{
			case GAMEMODE.EPISODE:
				return GetCurrentLevel(GameData.Instance.CurrentEpisodeId, _episodes);
			case GAMEMODE.MICRO_SERIES:
				if (_microSeriesUserState != null)
				{
					return _microSeriesUserState.GetCurrentLevelData().Id;
				}
				return -1;
			default:
				return -1;
			}
		}
	}

	public int MaxLevelReached
	{
		get
		{
			return _maxLevelReached;
		}
	}

	public int MaxLevelCompleted
	{
		get
		{
			return _maxLevelCompleted;
		}
	}

	public int EpisodeMaxLevelReached
	{
		get
		{
			if (string.IsNullOrEmpty(GameData.Instance.CurrentEpisodeId))
			{
				return -1;
			}
			return _episodes[GameData.Instance.CurrentEpisodeId].MaxLevelReached;
		}
	}

	public long ScoreCoins
	{
		get
		{
			return _scoreCoins;
		}
	}

	public int CurrentTournamentCategory
	{
		get
		{
			return _currentTournamentCategory;
		}
	}

	public MPCategory CurrentTournamentCategoryType
	{
		get
		{
			return (MPCategory)_currentTournamentCategory;
		}
	}

	public int PreviousTournamentCategory
	{
		get
		{
			return _previousTournamentCategory;
		}
	}

	public MPCategory PreviousTournamentCategoryType
	{
		get
		{
			return (MPCategory)_previousTournamentCategory;
		}
	}

	public int MultiplayerWinsInARow
	{
		get
		{
			return _multiplayerWinsInARow;
		}
	}

	public int MaxLevelReachedAnyEpisode
	{
		get
		{
			return GetMaxPlayableLevelIdAnyMode(GAMEMODE.EPISODE, _episodes);
		}
	}

	public long ScoreMP
	{
		get
		{
			return _scoreMP;
		}
		set
		{
			if (value > _scoreMP)
			{
				_scoreMP = value;
			}
		}
	}

	public string UserName
	{
		get
		{
			return _userName;
		}
		set
		{
			_userName = value;
			Save(this, false);
		}
	}

	public int Lives
	{
		get
		{
			if (GameData.IsValid)
			{
				UpdateLifeValue();
			}
			return _lives;
		}
		private set
		{
			_lives = value;
			if (GameData.IsValid)
			{
				UpdateLifeValue();
			}
		}
	}

	public float LifeLostTS
	{
		get
		{
			if (GameData.IsValid)
			{
				UpdateLifeValue();
			}
			return (float)_lifeLostTime;
		}
	}

	public float LifeLostHeart
	{
		get
		{
			return (float)_lifeLostTime;
		}
	}

	public bool HasNoLives
	{
		get
		{
			return Lives == 0;
		}
	}

	public int MaxLivesToRegenerate
	{
		get
		{
			return (GameData.Instance != null) ? GameData.Instance.MaxLives() : 5;
		}
	}

	public int Coins
	{
		get
		{
			return _coins;
		}
		private set
		{
			_coins = value;
			if (_coins < 0)
			{
				_coins = 0;
			}
		}
	}

	public int Gems
	{
		get
		{
			return _gems;
		}
		private set
		{
			_gems = value;
			if (_gems < 0)
			{
				_gems = 0;
			}
		}
	}

	public int RedCrystals
	{
		get
		{
			return _redCrystals;
		}
		private set
		{
			_redCrystals = value;
			if (_redCrystals < 0)
			{
				_redCrystals = 0;
			}
		}
	}

	public int BlueCrystals
	{
		get
		{
			return _blueCrystals;
		}
		private set
		{
			_blueCrystals = value;
			if (_blueCrystals < 0)
			{
				_blueCrystals = 0;
			}
		}
	}

	public int MicroSeriesMaxCoins
	{
		get
		{
			return _microSeriesMaxCoins;
		}
	}

	public int MicroSeriesMaxCoinsPerSession
	{
		get
		{
			return _microSeriesMaxCoinsPerSession;
		}
	}

	public bool MicroSeriesPlayed
	{
		get
		{
			return _microSeriesPlayed;
		}
	}

	public bool MicroSeriesReviveShareAvailable
	{
		get
		{
			return _microSeriesReviveShareAvailable;
		}
		set
		{
			_microSeriesReviveShareAvailable = value;
		}
	}

	public float FreeGachaAvailableTimeLeft
	{
		get
		{
			if (FreeGachaAvailable)
			{
				return 0f;
			}
			double asDouble = GameData.Instance.GetGlobalGachaByKey("free_gacha_try_cooldown").AsDouble;
			return (float)(asDouble - (TimeEx.GetTimeStampD() - _freeGatchaGivenTS));
		}
	}

	public bool FreeGachaAvailable
	{
		get
		{
			double asDouble = GameData.Instance.GetGlobalGachaByKey("free_gacha_try_cooldown").AsDouble;
			return TimeEx.GetTimeStampD() - _freeGatchaGivenTS > asDouble;
		}
	}

	public float ViralGachaAvailableTimeLeft
	{
		get
		{
			double asDouble = GameData.Instance.GetViralityGlobalByKey("social_gift_cooldown", "72000").AsDouble;
			return (float)(asDouble - (TimeEx.GetTimeStampD() - _viralGatchaGivenTS));
		}
	}

	public bool ViralGachaAvailable
	{
		get
		{
			return _viralGatchaAvailable;
		}
		set
		{
			_viralGatchaAvailable = value;
		}
	}

	public bool FreeGachaIsUnlocked
	{
		get
		{
			if (GameData.Instance == null) return false;
			GlobalData g = GameData.Instance.GetGlobalGachaByKey("level_to_unlock_free_gacha");
			return g != null && g.AsInt <= MaxLevelCompleted;
		}
	}

	public int Keys
	{
		get
		{
			return _keys;
		}
		private set
		{
			_keys = value;
			if (_keys < 0)
			{
				_keys = 0;
			}
		}
	}

	public bool AttackLearned
	{
		get
		{
			return _attackLearned;
		}
	}

	public int CurrentDragonID
	{
		get
		{
			return _currentDragonId;
		}
	}

	public GameObject PlayerDragon
	{
		get
		{
			return _userDragonLock;
		}
	}

	public static UserState Instance
	{
		get
		{
			if (_instance == null)
			{
				SetupInstance(CreateEmptyUser());
			}
			return _instance;
		}
	}

	public static bool IsValid
	{
		get
		{
			return _instance != null;
		}
	}

	public bool IsCampaignComplete
	{
		get
		{
			return _campaignComplete != null && _campaignComplete.IsValid;
		}
	}

	public CampaignPhaseComplete CampaignComplete
	{
		get
		{
			return _campaignComplete;
		}
	}

	public bool IsMaxScore
	{
		get
		{
			return _microSeriesMaxCoinsPerSession > _microSeriesMaxCoins;
		}
	}

	public bool GivenFacebookGift
	{
		get
		{
			return _givenFacebookGift;
		}
		set
		{
			_givenFacebookGift = value;
		}
	}

	public static event LifeLostDelegate LifeLostEvent;

	private UserState()
	{
		_versionNumber = 3.2f;
		_lifeLostTime = TimeEx.GetTimeStampD();
		_energyLostTime = TimeEx.GetTimeStampD();
		_itemsOwned = new List<ItemUserState>();
		_gameModes = new Dictionary<string, GameModeUserState>();
		_episodes = new Dictionary<string, CampaignPhaseUserState>();
		_microSeriesWayPoints = new Dictionary<int, bool>();
		_videoAds = new VideoAdsUserState();
		PatchCampaigns(this, _versionNumber);
		_tutorialCompleted = new List<int>();
		InitTutorials(ref _tutorials);
		InitDragons(ref _dragons);
		InitDragonsSkins(ref _dragonskins);
		InitDragonsUnlocked(ref _dragonsUnlocked);
		InitBosses(ref _cinematicByEpisode);
	}

	private UserState(AttrDic node)
	{
		_userName = node["_userName"].AsValue.ToString();
		_firstSession = node["_firstSession"].AsValue.ToBool();
		_currentLevelId = node["_currentLevelId"].AsValue.ToInt();
		_maxLevelReached = node["_maxLevelReached"].AsValue.ToInt();
		_maxLevelCompleted = node["_maxLevelCompleted"].AsValue.ToInt();
		_scoreCoins = node["_scoreCoins"].AsValue.ToLong();
		_scoreMP = node["_scoreMP"].AsValue.ToInt();
		_lives = node["_lives"].AsValue.ToInt();
		_lifeLostTime = node["_lifeLostTime"].AsValue.ToDouble();
		_energy = node["_energy"].AsValue.ToInt();
		_energyLostTime = node["_energyLostTime"].AsValue.ToDouble();
		_coins = node["_coins"].AsValue.ToInt();
		_gems = node["_gems"].AsValue.ToInt();
		_keys = node["_keys"].AsValue.ToInt();
		_currentDragonId = node["_currentDragonId"].AsValue.ToInt();
		_attackLearned = node["_attackLearned"].AsValue.ToBool();
		_dragons = AttrHelper.ParseDragons(node["_dragons"].AsDic);
		_dragonskins = AttrHelper.ParseDragonsSkins(node["_dragonskins"].AsDic);
		_dragonsUnlocked = AttrHelper.ParseListInt(node["_dragonsUnlocked"].AsList);
		_versionNumber = node["_versionNumber"].AsValue.ToFloat();
		_itemsOwned = AttrHelper.ParseItems(node["_items"].AsList);
		_tutorials = AttrHelper.ParseListInt(node["_tutorials"].AsList);
		_tutorialCompleted = AttrHelper.ParseListInt(node["_tutorialCompleted"].AsList);
		_numberOfFailsInMaxLevel = node["_numberOfFailsInMaxLevel"].AsValue.ToInt();
		_lastRatedVersion = node["_lastRatedVersion"].AsValue.ToString();
		_lastUnhappyVersion = node["_lastUnhappyVersion"].AsValue.ToString();
		_lastRateTime = node["_lastRateTime"].AsValue.ToDouble();
		_lastUpgradeTime = node["_lastUpgradeTime"].AsValue.ToDouble();
		_redCrystals = node["_redCrystals"].AsValue.ToInt();
		_blueCrystals = node["_blueCrystals"].AsValue.ToInt();
		_freeGatchaGivenTS = node["_softGatchaGivenTS"].AsValue.ToDouble();
		_viralGatchaGivenTS = node["_viralGatchaGivenTS"].AsValue.ToDouble();
		_viralGatchaAvailable = node["_viralGatchaAvailable"].AsValue.ToBool();
		_cinematicByEpisode = AttrHelper.ParserDictionaryStringBool(node["_cinematicsNodeMap"].AsDic);
		_gameModes = AttrHelper.ParseGameModes(node["GameModes"].AsDic);
		_episodes = AttrHelper.ParseCampaigns(node["Episodes"].AsDic);
		_microSeriesMaxCoins = node["MicroserieMaxCoins"].AsValue.ToInt();
		_microSeriesMaxCoinsPerSession = node["MicroserieMaxCoinsPerSession"].AsValue.ToInt();
		_microSeriesStartTimeStamp = node["_microseriesStartTimeStamp"].AsValue.ToInt();
		_microSeriesWayPoints = AttrHelper.ParseDictionaryIntBool(node["MicroseriesWayPoints"].AsDic);
		_microSeriesPlayed = node["MicroSeriesPlayed"].AsValue.ToBool();
		_microSeriesReviveShareAvailable = node["MicroSeriesShareRevive"].AsValue.ToBool();
		_givenFacebookGift = node["_givenFacebookGift"].AsValue.ToBool();
		_videoAds = AttrHelper.ParseVideoAds(node["VideoAds"].AsDic);
		StartOfferTS = node["StartOfferTS"].AsValue.ToInt();
		OfferPayedTS = node["OfferPayedTS"].AsValue.ToInt();
		_microSerieAccumulativeReward = node["RewardAccumulative"].AsValue.ToBool();
	}

	static UserState()
	{
		UserState.LifeLostEvent = delegate
		{
		};
	}

	public void DebugResetRatePopup()
	{
		_lastRatedVersion = string.Empty;
		_lastUnhappyVersion = string.Empty;
		_lastRateTime = 0.0;
	}

	public bool LevelHasBeenCompleted(int levelId)
	{
		LevelUserState levelUserStateByAnyId = GetLevelUserStateByAnyId(levelId, GAMEMODE.EPISODE);
		return levelUserStateByAnyId != null && levelUserStateByAnyId.IsComplete;
	}

	private static int GetCurrentLevel(string campaignId, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		if (string.IsNullOrEmpty(campaignId))
		{
			return -1;
		}
		return campaigns[campaignId].CurrentLevel;
	}

	public void UpdateLevelInfo(int maxLevelReached, int maxLevelCompleted)
	{
		_maxLevelReached = Mathf.Max(maxLevelReached, _maxLevelReached);
		_maxLevelCompleted = Mathf.Max(maxLevelCompleted, _maxLevelCompleted);
	}

	public bool CheckDragonFirstDragonCap(int minLevel, int dragonId)
	{
		DragonUserState dragonOwnedById = GetDragonOwnedById(dragonId);
		DragonData dragonById = GameData.Instance.GetDragonById(dragonOwnedById.Id);
		return dragonOwnedById != null && dragonById.StartLevel <= minLevel && dragonOwnedById.CapEvolution == 0 && dragonById.IsPremium;
	}

	public bool SkipDragonEvolve(int minLevel)
	{
		bool result = false;
		Dictionary<int, DragonUserState>.Enumerator enumerator = GetDragonsOwned.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DragonUserState value = enumerator.Current.Value;
			DragonData dragonById = GameData.Instance.GetDragonById(value.Id);
			int capEvolution = value.CapEvolution;
			int tierIdBylevel = GameData.Instance.GetTierIdBylevel(dragonById.StartLevel);
			if (capEvolution != tierIdBylevel)
			{
				result = true;
				break;
			}
		}
		enumerator.Dispose();
		return result;
	}

	public bool CheckAnyDragonCanUpgrade()
	{
		bool result = false;
		foreach (KeyValuePair<int, DragonUserState> dragon in _dragons)
		{
			if (CheckDragonCanUpgrade(dragon.Value.Id))
			{
				result = true;
			}
		}
		return result;
	}

	public bool CheckDragonCanUpgrade(int dragonID)
	{
		bool result = false;
		DragonUserState dragonOwnedById = GetDragonOwnedById(dragonID);
		if (dragonOwnedById == null || dragonOwnedById.DragonDataRef == null)
		{
			return false;
		}
		try
		{
			float num = (float)dragonOwnedById.GetNextLevelExperience() / 2f;
			if (!dragonOwnedById.MaxLevel && (float)Coins >= num)
			{
				result = true;
			}
		}
		catch {}
		return result;
	}

	public List<DragonUserState> GetOwnedDragonsBySpecialSkill(LevelData levelData)
	{
		List<DragonUserState> list = new List<DragonUserState>();
		int skillBasedLevel = (int)levelData.DragonRequirements.SkillBasedLevel;
		Dictionary<int, DragonUserState>.Enumerator enumerator = _dragons.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DragonUserState value = enumerator.Current.Value;
			if (value.DragonDataRef.SpecialSkillId == skillBasedLevel)
			{
				list.Add(value);
			}
		}
		enumerator.Dispose();
		return list;
	}

	public void AdminSave()
	{
		Save(this, true);
	}

	private static void Save(UserState state, bool forceSend)
	{
#if UNITY_EDITOR
		if (DL_LocalGameplayData.Active) return;
#endif
		if (SyncEnabled)
		{
			Attr args = state.Serialize();
			CommandHelper.AddUserStateCommand(args, forceSend);
		}
	}

	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("_userName", _userName);
		attrDic.SetValue("_firstSession", _firstSession);
		attrDic.SetValue("_currentLevelId", _currentLevelId);
		attrDic.SetValue("_maxLevelReached", _maxLevelReached);
		attrDic.SetValue("_maxLevelCompleted", _maxLevelCompleted);
		attrDic.SetValue("_scoreCoins", _scoreCoins);
		attrDic.SetValue("_scoreMP", _scoreMP);
		attrDic.SetValue("_lives", _lives);
		attrDic.SetValue("_lifeLostTime", _lifeLostTime);
		attrDic.SetValue("_energy", _energy);
		attrDic.SetValue("_energyLostTime", _energyLostTime);
		attrDic.SetValue("_coins", _coins);
		attrDic.SetValue("_gems", _gems);
		attrDic.SetValue("_keys", _keys);
		attrDic.SetValue("_currentDragonId", _currentDragonId);
		attrDic.SetValue("_attackLearned", _attackLearned);
		attrDic.Set("_dragons", AttrHelper.Serialize(_dragons));
		attrDic.Set("_dragonskins", AttrHelper.Serialize(_dragonskins));
		attrDic.Set("_dragonsUnlocked", AttrHelper.Serialize(_dragonsUnlocked));
		attrDic.SetValue("_versionNumber", _versionNumber);
		attrDic.Set("_items", AttrHelper.Serialize(_itemsOwned));
		attrDic.Set("_tutorials", AttrHelper.Serialize(_tutorials));
		attrDic.Set("_tutorialCompleted", AttrHelper.Serialize(_tutorialCompleted));
		attrDic.Set("_cinematicsNodeMap", AttrHelper.Serialize(_cinematicByEpisode));
		attrDic.SetValue("_numberOfFailsInMaxLevel", _numberOfFailsInMaxLevel);
		attrDic.SetValue("_lastRatedVersion", _lastRatedVersion);
		attrDic.SetValue("_lastUnhappyVersion", _lastUnhappyVersion);
		attrDic.SetValue("_lastRateTime", _lastRateTime);
		attrDic.SetValue("_lastTimeRecommendedFacebookConnect", _lastTimeRecommendedFacebookConnect);
		attrDic.SetValue("_lastUpgradeTime", _lastUpgradeTime);
		attrDic.SetValue("_redCrystals", _redCrystals);
		attrDic.SetValue("_blueCrystals", _blueCrystals);
		attrDic.SetValue("_softGatchaGivenTS", _freeGatchaGivenTS);
		attrDic.SetValue("_viralGatchaGivenTS", _viralGatchaGivenTS);
		attrDic.SetValue("_viralGatchaAvailable", _viralGatchaAvailable);
		attrDic.SetValue("MicroserieMaxCoins", _microSeriesMaxCoins);
		attrDic.SetValue("MicroserieMaxCoinsPerSession", _microSeriesMaxCoinsPerSession);
		attrDic.SetValue("_microseriesStartTimeStamp", _microSeriesStartTimeStamp);
		attrDic.Set("MicroseriesWayPoints", AttrHelper.Serialize(_microSeriesWayPoints));
		attrDic.SetValue("MicroSeriesPlayed", _microSeriesPlayed);
		attrDic.SetValue("MicroSeriesShareRevive", _microSeriesReviveShareAvailable);
		attrDic.Set("GameModes", AttrHelper.Serialize(_gameModes));
		attrDic.Set("Episodes", AttrHelper.Serialize(_episodes));
		attrDic.SetValue("_givenFacebookGift", _givenFacebookGift);
		attrDic.Set("VideoAds", _videoAds.Serialize());
		attrDic.SetValue("StartOfferTS", StartOfferTS);
		attrDic.SetValue("OfferPayedTS", OfferPayedTS);
		attrDic.SetValue("RewardAccumulative", _microSerieAccumulativeReward);
		Apk03SettingsRuntime.AppendAchievementsToSerialize(attrDic);
		return attrDic;
	}

	public void SaveState(bool forceSend)
	{
		Save(this, forceSend);
	}

	private static UserState CreateEmptyUser()
	{
		return new UserState();
	}

	public static void ResetUserState()
	{
		SetupInstance(CreateEmptyUser());
		_instance.UpdatePlayerDragonAssetRefLock();
		_instance.InitFakeFriends();
		if (PlayerPrefs.HasKey("SaveUserStateForItems"))
		{
			PlayerPrefs.DeleteKey("SaveUserStateForItems");
		}
	}

	private static void SetupInstance(UserState instance)
	{
		_instance = instance;
		Patch(_instance);
	}

	private static UserState LoadFromFile()
	{
		Debug.LogError("User State : Load from file should happen only in editor, in scene play mode");
		if (File.Exists(_pathUserStateJsonFile))
		{
			string data = File.ReadAllText(_pathUserStateJsonFile);
			Attr attr = new JsonAttrParser().ParseString(data);
			return Deserialize(attr.AsDic);
		}
		return CreateEmptyUser();
	}

	public static void Load(AttrDic node)
	{
		SetupInstance(Deserialize(node));
		_instance.UpdateLifeValue();
		_instance.InitFakeFriends();
		SyncEnabled = true;
		TutorialManager.Instance.Reload(_instance);
		if (!GameData.Instance.IsShopOfferActive())
		{
			GameData.Instance.OfferManager.CheckIfActive();
		}
		GameData.Instance.ProgressiveInviteManager.OnUserStateLoaded(_instance);
	}

	public void LoadDragonReference()
	{
		_instance.UpdatePlayerDragonAssetRefLock();
	}

	public static void LoadTournamentInfo(string nodeInfo)
	{
		if (_instance == null)
		{
			Debug.LogError("UserState : Bad access to noninitalized instance.");
		}
		else
		{
			ParseTournamentInfo(_instance, nodeInfo);
		}
	}

	public static void LoadSingleTournamentInfo(string nodeInfo)
	{
		if (_instance == null)
		{
			Debug.LogError("UserState : Bad access to noninitalized instance.");
		}
		else
		{
			ParseSingleTournamentInfo(_instance, nodeInfo);
		}
	}

	private static void ParseSingleTournamentInfo(UserState userState, string nodeInfo)
	{
		AttrDic asDic = new JsonAttrParser().ParseString(nodeInfo).AsDic;
		AttrDic asDic2 = asDic["tournament_info"].AsDic;
		string value = string.Empty;
		float num = 0f;
		if (asDic2.ContainsKey("tournament_id"))
		{
			value = asDic2["tournament_id"].AsValue.ToString();
		}
		if (asDic2.ContainsKey("remaining_seconds"))
		{
			num = asDic2["remaining_seconds"].AsValue.ToFloat();
		}
		GameData.Instance.SetCurrentTournament(string.Empty, 0f);
		if (!string.IsNullOrEmpty(value) && num > 0f)
		{
			GameData.Instance.SetCurrentTournament(value, num);
		}
	}

	private static void ParseTournamentInfo(UserState userState, string nodeInfo)
	{
		AttrDic asDic = new JsonAttrParser().ParseString(nodeInfo).AsDic;
		if (asDic.Count <= 0)
		{
			return;
		}
		string value = string.Empty;
		float num = 0f;
		if (asDic.ContainsKey("current_id"))
		{
			value = asDic["current_id"].AsValue.ToString();
		}
		if (asDic.ContainsKey("remaining_seconds"))
		{
			num = asDic["remaining_seconds"].AsValue.ToFloat();
		}
		GameData.Instance.SetCurrentTournament(string.Empty, 0f);
		if (!string.IsNullOrEmpty(value) && num > 0f)
		{
			GameData.Instance.SetCurrentTournament(value, num);
		}
		if (asDic.ContainsKey("next_id"))
		{
			GameData.Instance.SetNextTournament(asDic["next_id"].AsValue.ToString());
		}
		if (asDic.ContainsKey("previous_id"))
		{
			GameData.Instance.SetPreviousTournament(asDic["previous_id"].AsValue.ToString());
		}
		if (asDic.ContainsKey("category"))
		{
			userState._currentTournamentCategory = (int)GetCategoryFromString(asDic["category"].AsValue.ToString());
		}
		userState._previousTournamentCategory = 0;
		if (asDic.ContainsKey("previous_category"))
		{
			userState._previousTournamentCategory = (int)GetCategoryFromString(asDic["previous_category"].AsValue.ToString());
		}
		userState._multiplayerWinsInARow = 0;
		if (asDic.ContainsKey("win_streak"))
		{
			int multiplayerWinsInARow = asDic["win_streak"].AsValue.ToInt();
			userState._multiplayerWinsInARow = multiplayerWinsInARow;
		}
		GameData.Instance.ResetAllGoals();
		if (asDic.ContainsKey("goals"))
		{
			AttrList asList = asDic["goals"].AsList;
			IEnumerator<Attr> enumerator = asList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string id = enumerator.Current.AsDic["id"].AsValue.ToString();
				int progress = enumerator.Current.AsDic["progression"].AsValue.ToInt();
				GameData.Instance.InitializeTournamentGoalProgress(id, progress);
			}
		}
	}

	private static MPCategory GetCategoryFromString(string text)
	{
		switch (text)
		{
		case "bronze":
			return MPCategory.BRONZE;
		case "silver":
			return MPCategory.SILVER;
		case "gold":
			return MPCategory.GOLD;
		default:
			return MPCategory.BRONZE;
		}
	}

	private void UpdatePlayerDragonAssetRefLock()
	{
		try
		{
			if (_userDragonLock != null)
			{
				UnityEngine.Object.Destroy(_userDragonLock);
			}
			_userDragonLock = UnityEngine.Object.Instantiate(ResourcesEx.Load(GameData.Instance.GetDragonById(CurrentDragonID).PrefabName)) as GameObject;
			_userDragonLock.name = "UserPrefabAssetReference";
			_userDragonLock.SetActive(false);
			UnityEngine.Object.DontDestroyOnLoad(_userDragonLock);
			SkinEffect component = _userDragonLock.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.LoadDefaultShader = true;
				component.ApplySkin(CurrentDragonID, GetCurrentSelectedSkin());
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public bool IsDragonPlayerLoaded()
	{
		if (_userDragonLock != null)
		{
			PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(_userDragonLock.transform);
			if (componentInChildrenRecursive != null)
			{
				return componentInChildrenRecursive.IsAssetLoaded;
			}
			return true;
		}
		return false;
	}

	public void UseFreeSofGachaTries()
	{
		_freeGatchaGivenTS = TimeEx.GetTimeStampD();
	}

	public void UseViralGachaTries()
	{
		_viralGatchaAvailable = false;
		_viralGatchaGivenTS = TimeEx.GetTimeStampD();
	}

	public string PlayerDragonError()
	{
		if (_userDragonLock != null)
		{
			PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(_userDragonLock.transform);
			if (componentInChildrenRecursive != null)
			{
				return componentInChildrenRecursive.Error;
			}
		}
		return "Player Dragon Game Object Not Found";
	}

	private static UserState Deserialize(AttrDic node)
	{
		return new UserState(node);
	}

	private static void Patch(UserState userState)
	{
		if (userState == null) return;
		float ver = (_instance != null) ? _instance._versionNumber : 0f;
		try { PatchDragons(userState, ver); } catch {}
		try { PatchEvolutionDragon(userState); } catch {}
		try { PatchSkinsOwnedDragon(userState, ver); } catch {}
		try { PatchGameModes(userState, ver); } catch {}
		try { PatchFirstEpisode(userState, ver); } catch {}
		try { PatchCampaigns(userState, ver); } catch {}
		try { PatchDragonsUnlocked(userState, ver); } catch {}
		try { PatchDragonsLevels(userState, ver); } catch {}
		try { PatchDragonsSkins(userState, ver); } catch {}
		try { PatchTutorials(userState, ver); } catch {}
		try { PatchDialogsNodeMap(userState, ver); } catch {}
		try { PatchBlueCrystals(userState, ver); } catch {}
		try { PatchXpPotionsCrystals(userState, ver); } catch {}
		try { PatchBossUnlocked(userState, ver); } catch {}
		try { PatchFastTRack(userState, ver); } catch {}
		userState._versionNumber = 3.2f;
	}

	private static void PatchFirstEpisode(UserState userState, float versionNumber)
	{
		PatchFirstEpisode(userState);
	}

	private static void PatchFirstEpisode(UserState userState)
	{
		if (userState == null || userState._episodes == null || GameData.Instance == null)
		{
			return;
		}
		CampaignPhaseUserState value = null;
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("first_session_tutorial");
		if (globalByKey == null)
		{
			return;
		}
		int num = (int)GameData.Instance.GetGlobalSettingsByKey("level_return_episode_1", 5f);
		int num2 = (int)GameData.Instance.GetGlobalSettingsByKey("min_level_to_return_episode_1", 5f);
		int num3 = (int)GameData.Instance.GetGlobalSettingsByKey("max_level_to_return_episode_1", 7f);
		int num4 = num - 1;
		LevelData levelById = GameData.Instance.GetLevelById(num);
		if (levelById != null)
		{
			num4 = levelById.lvlRequirement;
		}
		userState._episodes.TryGetValue(globalByKey.AsString, out value);
		if (value != null)
		{
			bool forceUnlock = value.MaxLevelReached >= num2 && !value.IsComplete;
			value.ForceLevel(num, num3, num4, forceUnlock);
			if (userState._maxLevelReached <= num3 && userState._maxLevelReached > num2)
			{
				userState._maxLevelReached = num;
				userState._maxLevelCompleted = num4;
			}
		}
	}

	private static void PatchRemoveNodes(UserState userState, float versionNumber)
	{
		PatchRemoveNodes(userState);
	}

	private static bool NeedForceUnlock(CampaignPhaseUserState campaignPhaseUserState, UpdateNodesNextVersionData nodeToUpdate)
	{
		return !campaignPhaseUserState.IsComplete && campaignPhaseUserState.MaxLevelReached >= nodeToUpdate.LevelNew;
	}

	private static void PatchRemoveNodes(UserState userState)
	{
		List<UpdateNodesNextVersionData> updateNodes = GameData.Instance.GetUpdateNodes();
		List<CampaignPhaseUserState> list = new List<CampaignPhaseUserState>();
		for (int i = 0; i < updateNodes.Count; i++)
		{
			UpdateNodesNextVersionData updateNodesNextVersionData = updateNodes[i];
			if (!userState._episodes.ContainsKey(updateNodesNextVersionData.EpisodeId))
			{
				continue;
			}
			CampaignPhaseUserState campaignPhaseUserState = userState._episodes[updateNodesNextVersionData.EpisodeId];
			if (campaignPhaseUserState.Levels.ContainsKey(updateNodesNextVersionData.LevelToRemove))
			{
				if (!list.Contains(campaignPhaseUserState))
				{
					list.Add(campaignPhaseUserState);
				}
				bool forceUnlock = NeedForceUnlock(campaignPhaseUserState, updateNodesNextVersionData);
				campaignPhaseUserState.UpdateLevel(updateNodesNextVersionData.LevelToRemove, updateNodesNextVersionData.Action, updateNodesNextVersionData.LevelNew, forceUnlock);
			}
		}
		bool flag = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, userState._maxLevelCompleted) != null;
		bool flag2 = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, userState._currentLevelId) != null;
		bool flag3 = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, userState._maxLevelReached) != null;
		if (!userState.FirstSession)
		{
			if (!flag2)
			{
				userState._currentLevelId = -1;
			}
			if (!flag3)
			{
				userState._maxLevelReached = -1;
			}
			if (!flag)
			{
				userState._maxLevelCompleted = 0;
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			CampaignPhaseUserState campaignPhaseUserState2 = list[j];
			ContainerLevelData containerLevel = GameData.Instance.GetContainerLevel(GAMEMODE.EPISODE);
			if (campaignPhaseUserState2.IsAvailable)
			{
				campaignPhaseUserState2.RecalculateMaxLevelReachedAndCurrentLevel(userState, containerLevel);
			}
		}
	}

	private static void PatchSkinsOwnedDragon(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f)
		{
			MoveDragonOwnedToSkinsUserState(userState._dragons, ref userState._dragonskins);
		}
	}

	private static void PatchDialogsNodeMap(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f && (userState._cinematicByEpisode == null || userState._cinematicByEpisode.Count == 0))
		{
			InitBosses(ref userState._cinematicByEpisode);
		}
	}

	private static void PatchTutorials(UserState userState, float version)
	{
		if (version < 3.2f && userState._tutorials == null)
		{
			InitTutorials(ref userState._tutorials);
		}
		if (userState._tutorialCompleted == null)
		{
			userState._tutorialCompleted = new List<int>();
		}
		for (int i = 0; i < GameData.Instance.CountTutorialConfigsData(); i++)
		{
			bool flag = true;
			int idRootTutorial = GameData.Instance.GetTutorialConfigDataById(i).IdRootTutorial;
			for (int j = 0; j < userState._tutorialCompleted.Count; j++)
			{
				if (userState._tutorialCompleted[j] == idRootTutorial)
				{
					flag = false;
					break;
				}
			}
			if (flag && !userState._tutorials.Contains(idRootTutorial))
			{
				userState._tutorials.Add(idRootTutorial);
			}
		}
	}

	private static void PatchDragonsUnlocked(UserState userState, float version)
	{
		if (userState._dragonsUnlocked == null)
		{
			userState._dragonsUnlocked = new List<int>();
		}
	}

	private static void PatchDragons(UserState userState, float version)
	{
		if (version.Equals(1.5f) && (userState._dragons == null || userState._dragons.Count.Equals(0)))
		{
			InitDragons(ref userState._dragons);
		}
	}

	private static void PatchEvolutionDragon(UserState userState)
	{
		foreach (KeyValuePair<int, DragonUserState> dragon in userState._dragons)
		{
			userState.UpdateDragonEvolution(dragon.Value);
		}
	}

	private void UpdateDragonEvolution(DragonUserState dUS)
	{
		if (dUS == null || GameData.Instance == null) return;
		int tierIdBylevel = GameData.Instance.GetTierIdBylevel(dUS.Level);
		if (tierIdBylevel > dUS.CapEvolution)
		{
			dUS.ForceIncreaseDragonEvolution(tierIdBylevel);
		}
	}

	private static void PatchDragonsLevels(UserState userState, float version)
	{
		if (!(version < 3.2f))
		{
			return;
		}
		foreach (KeyValuePair<int, DragonUserState> dragon in userState._dragons)
		{
			int maxLevel = dragon.Value.DragonDataRef.MaxLevel;
			int num = Mathf.Min(dragon.Value.LevelLegacy, maxLevel);
			for (int i = 1; i < num; i++)
			{
				dragon.Value.AddExperience(GameData.Instance.DragonLevelExperience.GetExpNeededForLevel(i));
			}
		}
	}

	private static void PatchResourcesGameMode(UserState userState, GAMEMODE gameMode, GameResourcesManager.ResourceType resourceTypeOri, GameResourcesManager.ResourceType resourceTypeDest)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			PatchResourcesGameModeLevel(ref userState._episodes, resourceTypeOri, resourceTypeDest);
		}
	}

	private static void PatchResourcesGameModeLevel(ref Dictionary<string, CampaignPhaseUserState> campaign, GameResourcesManager.ResourceType resourceTypeOri, GameResourcesManager.ResourceType resourceTypeDest)
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> item in campaign)
		{
			if (!item.Value.IsAvailable)
			{
				continue;
			}
			foreach (KeyValuePair<int, LevelUserState> level in item.Value.Levels)
			{
				if (!level.Value.IsComplete)
				{
					continue;
				}
				List<int> itemsCollectedByResource = level.Value.GetItemsCollectedByResource(resourceTypeOri);
				if (itemsCollectedByResource == null || itemsCollectedByResource.Count <= 0)
				{
					continue;
				}
				if (resourceTypeDest != GameResourcesManager.ResourceType.NONE)
				{
					foreach (int item2 in itemsCollectedByResource)
					{
						level.Value.AddItemPickedToCollected(resourceTypeDest, item2);
					}
				}
				level.Value.RemoveResource(resourceTypeOri);
			}
		}
	}

	private static void PatchBlueCrystals(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f)
		{
			userState.RedCrystals += userState.BlueCrystals;
			userState.BlueCrystals = 0;
			PatchResourcesGameMode(userState, GAMEMODE.EPISODE, GameResourcesManager.ResourceType.BLUE_CRYSTAL, GameResourcesManager.ResourceType.RED_CRYSTAL);
		}
	}

	private static void PatchXpPotionsCrystals(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f)
		{
			PatchResourcesGameMode(userState, GAMEMODE.EPISODE, GameResourcesManager.ResourceType.POTION_EXPERIENCE, GameResourcesManager.ResourceType.NONE);
		}
	}

	private static void PatchDragonsSkins(UserState userState, float versionNumber)
	{
		if (userState._dragonskins == null)
		{
			userState._dragonskins = new Dictionary<int, DragonSkinsUserState>();
		}
	}

	private static void PatchGameModes(UserState userState, float versionNumber)
	{
		if (GameData.Instance == null || GameData.Instance.GetGameModes() == null) return;
		for (int i = 0; i < GameData.Instance.GetGameModes().Count; i++)
		{
			GameModeData gameModeData = GameData.Instance.GetGameModes()[i];
			if (gameModeData != null && gameModeData.HasGameState && !userState._gameModes.ContainsKey(gameModeData.Type.ToString()))
			{
				userState._gameModes.Add(gameModeData.Type.ToString(), new GameModeUserState());
			}
		}
		if (userState._gameModes.ContainsKey(GAMEMODE.MP_TOURNAMENT.ToString()) && userState._gameModes[GAMEMODE.MP_TOURNAMENT.ToString()].IsUnlocked && userState._gameModes.ContainsKey(GAMEMODE.MULTIPLAYER.ToString()))
		{
			userState._gameModes[GAMEMODE.MULTIPLAYER.ToString()].Unlock();
			userState._gameModes[GAMEMODE.MULTIPLAYER.ToString()].ProcessStatusChanged();
		}
		string key = GAMEMODE.EPISODE.ToString();
		if (userState._gameModes.ContainsKey(key))
		{
			userState._gameModes[key].Unlock();
			userState._gameModes[key].ProcessStatusChanged();
		}
		foreach (KeyValuePair<string, CampaignPhaseData> episode in GameData.Instance.Episodes)
		{
			if (userState._episodes == null || !userState._episodes.ContainsKey(episode.Value.Id) || !userState._episodes[episode.Value.Id].IsComplete || episode.Value.GameModesToUnlock == null || episode.Value.GameModesToUnlock.Count <= 0)
			{
				continue;
			}
			foreach (string item in episode.Value.GameModesToUnlock)
			{
				if (userState._gameModes[item].IsLocked)
				{
					userState._gameModes[item].Unlock();
					userState._gameModes[item].ProcessStatusChanged();
				}
			}
		}
	}

	private static void PatchCampaigns(UserState userState, float versionNumber)
	{
		if (GameData.Instance == null || GameData.Instance.Episodes == null || GameData.Instance.LevelsEpisodes == null || userState == null)
		{
			return;
		}
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		PatchCampaign(ref userState._episodes, GameData.Instance.Episodes, GameData.Instance.LevelsEpisodes);
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		PatchRemoveNodes(userState, versionNumber);
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		PatchUnlockCampaign(userState, userState._episodes, GameData.Instance.Episodes, GameData.Instance.LevelsEpisodes);
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		PatchPremiumCampaign(versionNumber, "episode_10", userState._episodes, GameData.Instance.Episodes);
		GameData.Instance.GameMode = GAMEMODE.NONE;
	}

	private static void PatchBossUnlocked(UserState userState, float versionNumber)
	{
		if (versionNumber < 3.2f)
		{
			UnlockBossForOldUsers(userState);
		}
	}

	private static void PatchFastTRack(UserState userState, float versionNumber)
	{
		bool asBool = GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool;
		if (asBool != userState._microSerieAccumulativeReward)
		{
			userState._microSerieAccumulativeReward = asBool;
			userState.RefreshMicroSerieData(true);
		}
	}

	private static void UnlockBossForOldUsers(UserState userstate)
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> episode in userstate._episodes)
		{
			if (episode.Value.IsComplete)
			{
				episode.Value.UnlockBoss();
			}
		}
	}

	private static void PatchCampaign(ref Dictionary<string, CampaignPhaseUserState> campaign, Dictionary<string, CampaignPhaseData> campaignsData, ContainerLevelData containerLevels)
	{
		if (campaign == null)
		{
			campaign = new Dictionary<string, CampaignPhaseUserState>();
		}
		foreach (KeyValuePair<string, CampaignPhaseData> campaignsDatum in campaignsData)
		{
			if (campaign.ContainsKey(campaignsDatum.Key))
			{
				PatchCampaign(campaign[campaignsDatum.Key], containerLevels.Levels[campaignsDatum.Key]);
			}
			else if (containerLevels.Levels.ContainsKey(campaignsDatum.Key))
			{
				campaign[campaignsDatum.Key] = CreateCampaingUserState(campaignsDatum.Value, containerLevels.Levels[campaignsDatum.Key]);
			}
		}
	}

	private static void PatchCampaign(CampaignPhaseUserState campaingUserState, Dictionary<int, LevelData> levels)
	{
		campaingUserState.AddLevels(levels);
	}

	private static void PatchUnlockCampaign(UserState userState, Dictionary<string, CampaignPhaseUserState> campaign, Dictionary<string, CampaignPhaseData> campaignsData, ContainerLevelData containerLevels)
	{
		foreach (KeyValuePair<string, CampaignPhaseData> campaignsDatum in campaignsData)
		{
			if (campaign.ContainsKey(campaignsDatum.Key))
			{
				PatchUnlockCampaign(userState, campaign[campaignsDatum.Key], containerLevels.Levels[campaignsDatum.Key]);
			}
		}
	}

	private static void PatchUnlockCampaign(UserState userState, CampaignPhaseUserState campaingUserState, Dictionary<int, LevelData> levels)
	{
		campaingUserState.UnlockLevels(levels, userState, true);
	}

	private static void PatchPremiumCampaign(float versionNumber, string campaignId, Dictionary<string, CampaignPhaseUserState> campaigns, Dictionary<string, CampaignPhaseData> campaignsData)
	{
		if (versionNumber < 3f)
		{
			CampaignPhaseUserState value;
			campaigns.TryGetValue(campaignId, out value);
			CampaignPhaseData value2;
			campaignsData.TryGetValue(campaignId, out value2);
			if (value != null && value2 != null)
			{
				PatchPremiumCampaign(value, value2);
			}
		}
	}

	private static void PatchPremiumCampaign(CampaignPhaseUserState campaign, CampaignPhaseData campaignData)
	{
		if (campaignData.IsPremiumEpisode)
		{
			campaign.PatchPremium();
		}
	}

	private static CampaignPhaseUserState CreateCampaingUserState(CampaignPhaseData campaignData, Dictionary<int, LevelData> levels)
	{
		return new CampaignPhaseUserState(campaignData, levels);
	}

	private static void Convert(UserState userState, float versionNumber)
	{
		if (versionNumber.Equals(1.5f))
		{
			ConvertFrom1_5(userState);
		}
		if (versionNumber < 3.2f)
		{
			ConvertFrom1_6(userState);
		}
		userState._versionNumber = 3.2f;
	}

	private static void ConvertFrom1_5(UserState userState)
	{
		if (userState._dragons == null || userState._dragons.Count.Equals(0))
		{
			InitDragons(ref userState._dragons);
		}
		if (userState._tutorials == null || userState._tutorials.Count.Equals(0))
		{
			InitTutorials(ref userState._tutorials);
		}
		if (userState._tutorialCompleted == null)
		{
			userState._tutorialCompleted = new List<int>();
		}
	}

	private static void ConvertFrom1_6(UserState userState)
	{
		MoveDragonOwnedToSkinsUserState(userState._dragons, ref userState._dragonskins);
	}

	private static void InitDragons(ref Dictionary<int, DragonUserState> dragons)
	{
		dragons = new Dictionary<int, DragonUserState>();
		InitDragon(dragons, 0);
	}

	private static void InitDragonsSkins(ref Dictionary<int, DragonSkinsUserState> dragonsSkins)
	{
		dragonsSkins = new Dictionary<int, DragonSkinsUserState>();
		InitDragonSkin(dragonsSkins, 0, 0);
	}

	private static void MoveDragonOwnedToSkinsUserState(Dictionary<int, DragonUserState> dragons, ref Dictionary<int, DragonSkinsUserState> dragonsSkins)
	{
		if (dragonsSkins == null)
		{
			dragonsSkins = new Dictionary<int, DragonSkinsUserState>();
		}
		if (!dragonsSkins.Count.Equals(0))
		{
			return;
		}
		foreach (KeyValuePair<int, DragonUserState> dragon in dragons)
		{
			if (dragon.Value.OwnedSkins != null)
			{
				dragonsSkins.Add(dragon.Key, new DragonSkinsUserState(dragon.Value.OwnedSkins));
				continue;
			}
			List<int> list = new List<int>();
			list.Add(0);
			List<int> ownedSkins = list;
			dragonsSkins.Add(dragon.Key, new DragonSkinsUserState(ownedSkins));
		}
	}

	private static void InitDragon(Dictionary<int, DragonUserState> dragons, int dragonId)
	{
		dragons.Add(dragonId, new DragonUserState(dragonId));
		DragonUserState value = null;
		dragons.TryGetValue(dragonId, out value);
		value.IncreaseDragonLevel();
	}

	private static void InitDragonSkin(Dictionary<int, DragonSkinsUserState> dragonsSkins, int dragonId, int dragonSkinId)
	{
		dragonsSkins.Add(dragonId, new DragonSkinsUserState(dragonSkinId));
	}

	private static void InitDragonsUnlocked(ref List<int> dragonsUnlocked)
	{
		dragonsUnlocked = new List<int>();
	}

	private static void InitTutorials(ref List<int> tutorials)
	{
		tutorials = new List<int>();
		if (GameData.Instance == null) return;
		for (int i = 0; i < GameData.Instance.CountTutorialConfigsData(); i++)
		{
			TutorialConfigData t = GameData.Instance.GetTutorialConfigDataById(i);
			if (t != null)
			{
				tutorials.Add(t.IdRootTutorial);
			}
		}
	}


	private static void InitBosses(ref Dictionary<string, bool> cinematicByEpisode)
	{
		cinematicByEpisode = new Dictionary<string, bool>();
		if (GameData.Instance == null || GameData.Instance.Episodes == null) return;
		foreach (KeyValuePair<string, CampaignPhaseData> episode in GameData.Instance.Episodes)
		{
			cinematicByEpisode[episode.Key] = true;
		}
	}

	public string GetMaxPlayableCampaignIdForMode(GAMEMODE mode)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return GetMaxPlayableCampaignIdAnyMode(mode, _episodes);
		}
		return string.Empty;
	}

	private string GetMaxPlayableCampaignIdAnyMode(GAMEMODE gameMode, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		int num = -1;
		string result = string.Empty;
		foreach (KeyValuePair<string, CampaignPhaseUserState> campaign2 in campaigns)
		{
			CampaignPhaseData campaign = GameData.Instance.GetCampaign(gameMode, campaign2.Key);
			if (campaign != null && campaign.IsAvailable && campaign.Order > num && campaign2.Value.IsReadyToPlay)
			{
				num = campaign.Order;
				result = campaign2.Key;
			}
		}
		return result;
	}

	public string GetMaxAvailableCampaignIdForMode(GAMEMODE mode)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return GetMaxAvailableCampaignIdAnyMode(mode, _episodes);
		}
		return string.Empty;
	}

	private string GetMaxAvailableCampaignIdAnyMode(GAMEMODE gameMode, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		int num = -1;
		string result = string.Empty;
		foreach (KeyValuePair<string, CampaignPhaseUserState> campaign2 in campaigns)
		{
			CampaignPhaseData campaign = GameData.Instance.GetCampaign(gameMode, campaign2.Key);
			if (campaign != null && campaign.IsAvailable && campaign.Order > num && campaign2.Value.IsAvailable)
			{
				num = campaign.Order;
				result = campaign2.Key;
			}
		}
		return result;
	}

	private CampaignPhaseUserState GetMaxPlayableCampaignAnyMode(GAMEMODE gameMode, Dictionary<string, CampaignPhaseUserState> mode)
	{
		int num = -1;
		CampaignPhaseUserState result = null;
		foreach (KeyValuePair<string, CampaignPhaseUserState> item in mode)
		{
			CampaignPhaseData campaign = GameData.Instance.GetCampaign(gameMode, item.Key);
			if (campaign != null && campaign.IsAvailable && campaign.Order > num && item.Value.IsReadyToPlay)
			{
				num = campaign.Order;
				result = item.Value;
			}
		}
		return result;
	}

	private int GetMaxPlayableLevelIdAnyMode(GAMEMODE gameMode, Dictionary<string, CampaignPhaseUserState> mode)
	{
		CampaignPhaseUserState maxPlayableCampaignAnyMode = GetMaxPlayableCampaignAnyMode(gameMode, mode);
		return (maxPlayableCampaignAnyMode != null) ? maxPlayableCampaignAnyMode.MaxLevelReached : (-1);
	}

	public bool IsAnyEpisodeReadyToBuy()
	{
		bool result = false;
		Dictionary<string, CampaignPhaseUserState>.Enumerator enumerator = _episodes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.IsReadyToBuy)
			{
				result = true;
				break;
			}
		}
		enumerator.Dispose();
		return result;
	}

	public CampaignPhaseData GetFirstEpisodeReadyToBuy()
	{
		CampaignPhaseData result = null;
		Dictionary<string, CampaignPhaseData>.Enumerator enumerator = GameData.Instance.Episodes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (_episodes.ContainsKey(enumerator.Current.Key) && _episodes[enumerator.Current.Key].IsReadyToBuy)
			{
				result = enumerator.Current.Value;
			}
		}
		enumerator.Dispose();
		return result;
	}

	private void InitFakeFriends()
	{
		int count = GameData.Instance.GetCampaigns(GAMEMODE.EPISODE).Count;
		int num = 10;
		int num2 = 20;
		int num3 = 5;
		int num4 = num3 * count;
		List<int> list = new List<int>();
		for (int i = 0; i < num4; i++)
		{
			list.Add(i);
		}
		list.Sort((int a, int b) => 1 - 2 * UnityEngine.Random.Range(0, 1));
		List<int> list2 = new List<int>();
		for (int num5 = 0; num5 < count; num5++)
		{
			int num6 = num3;
			int num7 = num5 * num2 + 1;
			for (int num8 = 0; num8 < 100; num8++)
			{
				if (num6 <= 0)
				{
					break;
				}
				int item = UnityEngine.Random.Range(num7, num7 + num);
				if (!list2.Contains(item))
				{
					list2.Add(item);
					num6--;
				}
			}
		}
		for (int num9 = 0; num9 < list2.Count; num9++)
		{
			int _currentNode = list2[num9];
			int item2 = list[UnityEngine.Random.Range(0, list.Count)];
			list.Remove(item2);
			int _maxScore = UnityEngine.Random.Range(0, 100);
			_aFriends.Add(new SocialFriend(item2.ToString("00"), string.Empty, "FakeFriend", _currentNode, _maxScore, SocialPlatform.FAKE));
		}
	}

	public void UpgradeAppTime()
	{
		_lastUpgradeTime = TimeEx.GetTimeStamp();
		Save(this, false);
	}

	public void RateApp(string action, bool update, bool rated)
	{
		if (update)
		{
			_lastRatedVersion = GlobalAppData.DeviceInfo.AppInfo.ShortVersion;
			Save(this, false);
		}
		EventTrackerHelper.RateApp(action);
	}

	public void OnRatePopupShown()
	{
		_lastRateTime = TimeEx.GetTimeStamp();
		Save(this, false);
	}

	public void OnPlayerHavingFunAndRated()
	{
		_lastRatedVersion = GlobalAppData.DeviceInfo.AppInfo.ShortVersion;
		Save(this, false);
	}

	public void OnPlayerNotHavingFun()
	{
		_lastUnhappyVersion = GlobalAppData.DeviceInfo.AppInfo.ShortVersion;
		Save(this, false);
	}

	private void UpdateLifeValue()
	{
		double num = GameData.Instance.RefillTime();
		bool flag = false;
		int num2 = 0;
		double num3 = TimeEx.GetTimeStampD() - _lifeLostTime;
		while (_lives < MaxLivesToRegenerate && num3 > num)
		{
			num3 -= num;
			_lifeLostTime += num;
			AddLives(1, false);
			num2++;
			flag = true;
		}
		if (flag)
		{
			EventTrackerHelper.EnergyEarning("Heart", (short)num2);
			Save(this, true);
		}
	}

	private void UpdateDragonsEvolutionTime()
	{
		foreach (KeyValuePair<int, DragonUserState> dragon in _dragons)
		{
			if (dragon.Value.TimeToFinishEvolution > 0)
			{
				dragon.Value.UpdateEvolutionTime();
			}
		}
	}

	public float GetNextLifeTimeLeft()
	{
		UpdateLifeValue();
		if (_lives >= MaxLivesToRegenerate)
		{
			return 0f;
		}
		double num = TimeEx.GetTimeStampD() - _lifeLostTime;
		return (float)(GameData.Instance.RefillTime() - num);
	}

	public void UnlockDefeatBosscurrentCampaign()
	{
		CampaignPhaseUserState currentCampaign = Instance.GetCurrentCampaign();
		if (currentCampaign != null)
		{
			currentCampaign.UnlockBoss();
		}
		Save(this, true);
	}

	public bool OnPlayLevel(int levelId)
	{
		if (!IsDragonPlayerLoaded())
		{
			if (PlayerDragonError() == null)
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON);
			}
			else
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON_FAILED);
			}
			return false;
		}
		if (TutorialManager.Instance.IsTutorialActive())
		{
			TutorialManager.Instance.ThrowEvent();
		}
		return true;
	}

	public void LoadingLevel(int levelId)
	{
		LoadLevelTracks(levelId);
		LifeLost("Campaign");
	}

	private void LoadLevelTracks(int levelId)
	{
		CampaignPhaseUserState currentCampaign = GetCurrentCampaign();
		if (currentCampaign != null)
		{
			currentCampaign.LoadingLevel(GameData.Instance.GetLevelById(levelId));
		}
	}

	public void LevelStart(LevelData levelData)
	{
		if (levelData != null)
		{
			DragonUserState dragonOwnedById = GetDragonOwnedById(CurrentDragonID);
			LevelUserState levelUserStateById = GetLevelUserStateById(levelData.Id);
			bool isReward = GameData.Instance.IsRewardRoom(levelData.Id);
			bool isKeysRequired = levelData.IsKeysRequired;
			bool isFirstUnlocked = levelUserStateById == null || !levelUserStateById.IsComplete;
			bool isExtra = !levelData.IsNormalNode;
			EventTrackerHelper.StageStarted(levelData.Name, levelData.Id, levelData.NodeId, levelData.lvlworld, GameData.Instance.GameModeString, levelData.CampaignId, isReward, isKeysRequired, isFirstUnlocked, isExtra, (int)dragonOwnedById.MaxHealth(), levelData.DragonRequirements.StatRequirement.ToString(), PrototypeHelper.DoesDragonComplishRequirement(dragonOwnedById, levelData.DragonRequirements), ServiceLocator.Instance.LoadingManager.LastLoadedLevelLoadingTime, GetDynamicHandicap(levelData));
		}
	}

	public void LevelExit()
	{
		CampaignPhaseUserState currentCampaign = GetCurrentCampaign();
		if (currentCampaign != null)
		{
			currentCampaign.ExitLevel();
		}
	}

	public bool CompleteLevel(LevelData levelData, Dictionary<int, LevelData> levelsData)
	{
		CampaignPhaseUserState currentCampaign = GetCurrentCampaign();
		if (currentCampaign == null)
		{
			return false;
		}
		return currentCampaign.CompleteLevel(levelData, levelsData, this, false);
	}

	public bool CompleteCampaign(int levelCompleted, int levelUnlocked)
	{
		LevelData anyLevelById = GameData.Instance.GetAnyLevelById(levelCompleted);
		if (anyLevelById == null)
		{
			return false;
		}
		LevelData anyLevelById2 = GameData.Instance.GetAnyLevelById(levelUnlocked);
		if (anyLevelById2 == null)
		{
			return false;
		}
		if (anyLevelById.CampaignId != anyLevelById2.CampaignId)
		{
			CampaignPhaseData campaign = GameData.Instance.GetCampaign(anyLevelById.CampaignId);
			if (campaign == null)
			{
				return false;
			}
			CampaignPhaseUserState campaignInCurrentGameMode = GetCampaignInCurrentGameMode(campaign.CampaingNext);
			if (campaignInCurrentGameMode != null)
			{
				LevelUserState levelUserStateByAnyId = GetLevelUserStateByAnyId(levelUnlocked);
				if (levelUserStateByAnyId != null)
				{
					levelUserStateByAnyId.UnlockLevel();
				}
				UnlockRewardDragon(campaign);
				UnlockGameModes(campaign.GameModesToUnlock);
				if (campaignInCurrentGameMode.Unlock(campaign.CampaingNext))
				{
					_campaignComplete = new CampaignPhaseComplete(GameData.Instance.GameMode, anyLevelById.CampaignId);
					AddResource(campaign.Reward, "CampaignComplete", anyLevelById.CampaignId, false);
					if (campaign.ExtraReward != null)
					{
						AddResource(campaign.ExtraReward, "CampaignComplete", anyLevelById.CampaignId, false);
					}
					Save(this, true);
				}
				return true;
			}
		}
		return false;
	}

	private void UnlockGameModes(List<string> gameModesToUnlock)
	{
		for (int i = 0; i < gameModesToUnlock.Count; i++)
		{
			if (!string.IsNullOrEmpty(gameModesToUnlock[i]))
			{
				string key = gameModesToUnlock[i];
				if (_gameModes.ContainsKey(key))
				{
					_gameModes[key].Unlock();
				}
			}
		}
	}

	public void ProcessGameModesStatus()
	{
		bool flag = false;
		foreach (KeyValuePair<string, GameModeUserState> gameMode in _gameModes)
		{
			if (gameMode.Value.StatusChanged)
			{
				gameMode.Value.ProcessStatusChanged();
				flag = true;
			}
		}
		if (flag)
		{
			Save(this, false);
		}
	}

	public bool IsCurrentCampaignComplete()
	{
		return GameData.Instance.GameMode == GAMEMODE.EPISODE && IsCampaignComplete && CampaignComplete.CampaignId == GameData.Instance.CurrentEpisodeId;
	}

	public bool LevelComplete(int coinsEarned, bool wonLevel, bool exitLevel, bool restartLevel, bool secretLevel, int timeSpent, int dragonsUsed, int skinsUsed, int enemiesKilled, int enemiesDamageAmount, int itemsPicked, int itemsPotionHpPicked, int hpLost, int hitPoints, int lifePicked, Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>> ItemsGenericCatched, int multiplayerRacePosition, bool timeOut)
	{
		bool result = false;
		int currentLevel = CurrentLevel;
		LevelData levelById = GameData.Instance.GetLevelById(currentLevel);
		if (levelById == null)
		{
			return false;
		}
		LevelUserState levelUserStateById = GetLevelUserStateById(currentLevel);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		bool isReward = GameData.Instance.IsRewardRoom(currentLevel);
		bool isKeysRequired = levelById.IsKeysRequired;
		bool isFirstUnlocked = levelUserStateById != null && !levelUserStateById.IsComplete;
		bool isExtra = !levelById.IsNormalNode;
		NodemapScenesController.pendingEvent = new NodemapScenesController.OnEvent((!wonLevel) ? NodemapScenesController.OnEvent.Type.AfterPlayLose : NodemapScenesController.OnEvent.Type.AfterPlayWin);
		float dynamicHandicap = GetDynamicHandicap(levelById);
		if (wonLevel)
		{
			if (MaxLevelReachedAnyEpisode == levelById.Id)
			{
				_numberOfFailsInMaxLevel = 0;
			}
			_sessionPlaysWon++;
			_firstSession = false;
			TutorialManager.Instance.LevelComplete();
			result = CompleteLevel(levelById, GameData.Instance.GetCurrentLevels());
			AddCoins(coinsEarned, false, false, "Stage", EventTrackerHelper.GetStageSessionUID());
			if (levelById.LearnAttack)
			{
				_attackLearned = true;
			}
			bool flag = true;
			if (PlayerPrefs.HasKey("SaveUserStateForItems"))
			{
				flag = PlayerPrefs.GetInt("SaveUserStateForItems") == 1;
			}
			if (flag && ItemsGenericCatched != null && ItemsGenericCatched.Count > 0)
			{
				foreach (KeyValuePair<GameResourcesManager.ResourceType, List<ItemCollected>> item in ItemsGenericCatched)
				{
					for (int i = 0; i < item.Value.Count; i++)
					{
						if (item.Value[i].Id != -1)
						{
							switch (item.Key)
							{
							case GameResourcesManager.ResourceType.GEMS:
								levelUserStateById.AddItemPickedToCollected(item.Key, item.Value[i].Id);
								num++;
								break;
							case GameResourcesManager.ResourceType.LIVES:
								levelUserStateById.AddItemPickedToCollected(item.Key, item.Value[i].Id);
								num2++;
								break;
							case GameResourcesManager.ResourceType.RED_CRYSTAL:
								levelUserStateById.AddItemPickedToCollected(item.Key, item.Value[i].Id);
								num3++;
								break;
							case GameResourcesManager.ResourceType.KEY:
								levelUserStateById.AddItemPickedToCollected(item.Key, item.Value[i].Id);
								num4++;
								break;
							case GameResourcesManager.ResourceType.MULTIPLE_GOLD:
								levelUserStateById.AddItemPickedToCollected(item.Key, item.Value[i].Id);
								num5++;
								break;
							}
						}
					}
				}
				if (num > 0)
				{
					AddGems(GemCurrencyMult.ScaleGemAmount(num), false, false, "Stage", EventTrackerHelper.GetStageSessionUID());
				}
				if (num2 > 0)
				{
					AddLives(num2, false);
				}
				if (num3 > 0)
				{
					AddRedCrystals(num3, false, false, "Stage", EventTrackerHelper.GetStageSessionUID());
				}
				if (num4 > 0)
				{
					AddKeys(num4, false, false, "Stage", EventTrackerHelper.GetStageSessionUID());
				}
			}
		}
		else
		{
			LevelExit();
			if (GameData.Instance.GameMode == GAMEMODE.EPISODE && !exitLevel && !restartLevel && MaxLevelReachedAnyEpisode == levelById.Id && timeSpent >= levelById.MinInDangerTryTime)
			{
				_numberOfFailsInMaxLevel++;
			}
			coinsEarned = 0;
		}
		EventTrackerHelper.StageEnd(levelById.Name, levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, wonLevel, exitLevel, restartLevel, secretLevel, isReward, isKeysRequired, isFirstUnlocked, isExtra, !wonLevel, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, enemiesDamageAmount, num, num3, num4, itemsPotionHpPicked, itemsPicked, timeOut, dynamicHandicap);
		CampaignScoreCalculator();
		Save(this, true);
		return result;
	}

	private float GetDynamicHandicap(LevelData levelData)
	{
		CampaignDynamicBalancingData dynamicBalancingData = GameData.Instance.GetDynamicBalancingData();
		if (dynamicBalancingData != null && levelData != null && dynamicBalancingData.Enabled && levelData.Id == MaxLevelReachedAnyEpisode)
		{
			return (!GameData.Instance.IsInDanger(levelData.Id)) ? dynamicBalancingData.NormalReplacementValue : dynamicBalancingData.InDangerReplacementValue;
		}
		return 0f;
	}

	public bool LevelCompleteRewardRoom(RewardRoomData rrD, int timeSpent, int hitPoints)
	{
		int currentLevel = CurrentLevel;
		LevelData levelById = GameData.Instance.GetLevelById(currentLevel);
		LevelUserState levelUserStateById = GetLevelUserStateById(currentLevel);
		DragonUserState dragonOwnedById = GetDragonOwnedById(CurrentDragonID);
		bool result = CompleteLevel(levelById, GameData.Instance.GetCurrentLevels());
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		bool isReward = GameData.Instance.IsRewardRoom(levelById.Id);
		bool isKeysRequired = levelById.IsKeysRequired;
		bool isFirstUnlocked = !levelUserStateById.IsComplete;
		bool isExtra = !levelById.IsNormalNode;
		for (int i = 0; i < rrD.LengthResources; i++)
		{
			ResourceData resourceById = rrD.GetResourceById(i);
			AddResource(resourceById, "RewardRoom", EventTrackerHelper.GetStageSessionUID(), false);
			switch (resourceById.TypeResource)
			{
			case GameResourcesManager.ResourceType.GOLD:
				num += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.GEMS:
				num2 += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.LIVES:
				num3 += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.RED_CRYSTAL:
				num4 += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.KEY:
				num5 += resourceById.Value;
				break;
			case GameResourcesManager.ResourceType.BOOSTER:
			{
				ItemData itemById = GameData.Instance.GetItemById(resourceById.Type);
				if (itemById.ItemType == PowerUpType.HEART)
				{
					num3 += resourceById.Value;
				}
				else if (itemById.ItemType == PowerUpType.HEALTH)
				{
					num7 += resourceById.Value;
				}
				else
				{
					num6 += resourceById.Value;
				}
				break;
			}
			}
		}
		EventTrackerHelper.StageEnd(levelById.Name, levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, true, false, false, false, isReward, isKeysRequired, isFirstUnlocked, isExtra, !GameData.Instance.HeartSpentOnFail, 1, (dragonOwnedById.SelectedSkin != 0) ? 1 : 0, 0, timeSpent, 0, 0, hitPoints, 0, num2, num4, num5, num7, num6, false, 0f);
		CampaignScoreCalculator();
		Save(this, true);
		return result;
	}

	public Dictionary<GameResourcesManager.ResourceType, int> GetAllPickedSpawnResourcesByEpisode()
	{
		Dictionary<GameResourcesManager.ResourceType, int> dictionary = new Dictionary<GameResourcesManager.ResourceType, int>();
		dictionary.Add(GameResourcesManager.ResourceType.RED_CRYSTAL, 0);
		dictionary.Add(GameResourcesManager.ResourceType.KEY, 0);
		dictionary.Add(GameResourcesManager.ResourceType.GEMS, 0);
		Dictionary<int, LevelData> currentLevels = GameData.Instance.GetCurrentLevels();
		List<int> list = new List<int>(currentLevels.Keys);
		foreach (int item in list)
		{
			Dictionary<GameResourcesManager.ResourceType, int> dictionary3;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary2 = (dictionary3 = dictionary);
			GameResourcesManager.ResourceType key2;
			GameResourcesManager.ResourceType key = (key2 = GameResourcesManager.ResourceType.RED_CRYSTAL);
			int num = dictionary3[key2];
			dictionary2[key] = num + GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, currentLevels[item].Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary5;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary4 = (dictionary5 = dictionary);
			GameResourcesManager.ResourceType key3 = (key2 = GameResourcesManager.ResourceType.KEY);
			num = dictionary5[key2];
			dictionary4[key3] = num + GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, currentLevels[item].Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary7;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary6 = (dictionary7 = dictionary);
			GameResourcesManager.ResourceType key4 = (key2 = GameResourcesManager.ResourceType.GEMS);
			num = dictionary7[key2];
			dictionary6[key4] = num + GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, currentLevels[item].Id);
		}
		return dictionary;
	}

	public Dictionary<GameResourcesManager.ResourceType, int> GetAllPickedSpawnResourcesByEpisode(GAMEMODE gameMode, string campaingId)
	{
		Dictionary<GameResourcesManager.ResourceType, int> dictionary = new Dictionary<GameResourcesManager.ResourceType, int>();
		dictionary.Add(GameResourcesManager.ResourceType.RED_CRYSTAL, 0);
		dictionary.Add(GameResourcesManager.ResourceType.KEY, 0);
		dictionary.Add(GameResourcesManager.ResourceType.GEMS, 0);
		Dictionary<int, LevelData> campaignLevels = GameData.Instance.GetCampaignLevels(gameMode, campaingId);
		List<int> list = new List<int>(campaignLevels.Keys);
		foreach (int item in list)
		{
			Dictionary<GameResourcesManager.ResourceType, int> dictionary3;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary2 = (dictionary3 = dictionary);
			GameResourcesManager.ResourceType key2;
			GameResourcesManager.ResourceType key = (key2 = GameResourcesManager.ResourceType.RED_CRYSTAL);
			int num = dictionary3[key2];
			dictionary2[key] = num + GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, gameMode, campaingId, campaignLevels[item].Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary5;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary4 = (dictionary5 = dictionary);
			GameResourcesManager.ResourceType key3 = (key2 = GameResourcesManager.ResourceType.KEY);
			num = dictionary5[key2];
			dictionary4[key3] = num + GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, gameMode, campaingId, campaignLevels[item].Id);
			Dictionary<GameResourcesManager.ResourceType, int> dictionary7;
			Dictionary<GameResourcesManager.ResourceType, int> dictionary6 = (dictionary7 = dictionary);
			GameResourcesManager.ResourceType key4 = (key2 = GameResourcesManager.ResourceType.GEMS);
			num = dictionary7[key2];
			dictionary6[key4] = num + GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, gameMode, campaingId, campaignLevels[item].Id);
		}
		return dictionary;
	}

	public int GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, int levelId)
	{
		return GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(resourceType, GetLevelUserStateById(levelId));
	}

	public int GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, GAMEMODE gameMode, string campaignId, int levelId)
	{
		return GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(resourceType, GetLevelUserStateById(gameMode, campaignId, levelId));
	}

	private int GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType resourceType, LevelUserState lvlUs)
	{
		if (lvlUs == null)
		{
			return 0;
		}
		List<int> itemsCollectedByResource = lvlUs.GetItemsCollectedByResource(resourceType);
		if (itemsCollectedByResource != null)
		{
			return itemsCollectedByResource.Count;
		}
		return 0;
	}

	public int GetAllPickedSpawnResourcesInLevelByType(GameResourcesManager.ResourceType resourceType)
	{
		LevelUserState levelUserStateById = GetLevelUserStateById(GetCurrentCampaign().CurrentLevel);
		List<int> itemsCollectedByResource = levelUserStateById.GetItemsCollectedByResource(resourceType);
		if (itemsCollectedByResource != null)
		{
			return itemsCollectedByResource.Count;
		}
		return 0;
	}

	public bool MultiplayerIsUnlocked()
	{
		GameModeUserState gameModeUserState = GetGameModeUserState(GAMEMODE.MULTIPLAYER);
		if (gameModeUserState == null)
		{
			return false;
		}
		return gameModeUserState.IsUnlocked;
	}

	public void LevelStartMultiplayer(int botCount)
	{
		CommandHelper.SendStartRaceCommand();
		DragonUserState dragonOwnedById = GetDragonOwnedById(CurrentDragonID);
		EventTrackerHelper.MultiplayerRaceStarted(false, dragonOwnedById.Id, dragonOwnedById.DragonDataRef.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, botCount, ServiceLocator.Instance.LoadingManager.LastLoadedLevelLoadingTime);
	}

	public MultiplayerRewardData SetupTournamentRewardData(int rankingPos)
	{
		MultiplayerRewardData mPReward = GameData.Instance.GetMPReward(rankingPos);
		MPTournamentCategory currentTournamentCategory = GameData.Instance.GetCurrentTournamentCategory(CurrentTournamentCategoryType);
		if (currentTournamentCategory == null)
		{
			return mPReward;
		}
		return new MultiplayerRewardData(rankingPos, new ResourceData(GameResourcesManager.ResourceType.GOLD, mPReward.RewardResource.Value * currentTournamentCategory.GoldMultiplier), mPReward.Points, currentTournamentCategory.GemPercentage);
	}

	public bool LevelCompleteMultiplayer(bool finished, bool exitPause, bool disconnected, int rankingPos, int botCount, int hitCount)
	{
		int points = 0;
		bool flag = false;
		DragonUserState dragonOwnedById = GetDragonOwnedById(CurrentDragonID);
		if (finished)
		{
			MultiplayerRewardData multiplayerRewardData = SetupTournamentRewardData(rankingPos);
			if (rankingPos.Equals(1))
			{
				flag = UnityEngine.Random.Range(0f, 1f) < multiplayerRewardData.GemsRatio;
			}
			AddCoins(multiplayerRewardData.RewardResource.Value, false, false, "MultiPlayer", EventTrackerHelper.GetStageSessionUID());
			ScoreMP += multiplayerRewardData.Points;
			points = multiplayerRewardData.Points;
			if (flag)
			{
				AddGems(1, false, false, "MultiPlayer", EventTrackerHelper.GetStageSessionUID());
			}
			GameData.Instance.UpdateTournamentGoalProgress("goal_get_points", multiplayerRewardData.Points);
			if (rankingPos == 1)
			{
				GameData.Instance.UpdateTournamentGoalProgress("goal_win_races", 1);
				GameData.Instance.UpdateTournamentGoalProgress("goal_win_races_row", 1);
				_multiplayerWinsInARow++;
			}
			else
			{
				GameData.Instance.UpdateTournamentGoalProgress("goal_win_races_row");
				_multiplayerWinsInARow = 0;
			}
			GameData.Instance.GetTournamentsGoals().SendTournamentGoalsProgressToBackend();
			CommandHelper.SendEndRaceCommand(rankingPos, dragonOwnedById.Id, dragonOwnedById.SelectedSkin, dragonOwnedById.Level);
		}
		EventTrackerHelper.MultiplayerRaceEnd(false, exitPause, disconnected, dragonOwnedById.Id, dragonOwnedById.DragonDataRef.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, !finished, botCount, hitCount, points, rankingPos);
		Save(this, true);
		return flag;
	}

	public void LifeLost(string source)
	{
		if (GameData.Instance.IsInfiniteLivesEnabled())
		{
			return;
		}
		double num = 0.0;
		if (_lives < MaxLivesToRegenerate)
		{
			num = TimeEx.GetTimeStampD() - _lifeLostTime;
		}
		_lifeLostTime = TimeEx.GetTimeStampD() - num;
		_lives = Mathf.Max(0, _lives - 1);
		EventTrackerHelper.EnergySpending("Heart", source, 1);
		Save(this, true);
		try
		{
			if (UserState.LifeLostEvent != null)
			{
				UserState.LifeLostEvent();
			}
		}
		catch
		{
		}
	}

	public void DragonOwned(DragonData dragon)
	{
		if (!_dragons.ContainsKey(dragon.Id))
		{
			_dragons.Add(dragon.Id, new DragonUserState(dragon.Id));
			DragonUserState value = null;
			_dragons.TryGetValue(dragon.Id, out value);
			AddOrCreateOwnedDragonSkin(dragon.Id, 0, true);
			value.IncreaseDragonLevel();
			UpdateDragonEvolution(value);
			AchievementController.Instance.CheckUnlockDragon(dragon.Id);
			AchievementController.Instance.CheckSkillsUnlock();
		}
	}

	public bool HasSkinOwned(DragonData dragon, int SkinId)
	{
		DragonSkinsUserState value = null;
		if (_dragonskins.TryGetValue(dragon.Id, out value))
		{
			return value.OwnedSkins.Contains(SkinId);
		}
		return false;
	}

	public void AddOrCreateOwnedDragonSkin(int dragonId, int skinId, bool selectSkin = false)
	{
		DragonSkinsUserState value = null;
		if (_dragonskins.TryGetValue(dragonId, out value))
		{
			value.BuySkin(skinId);
		}
		else if (skinId != 0)
		{
			_dragonskins.Add(dragonId, new DragonSkinsUserState(new List<int> { 0, skinId }));
		}
		else
		{
			_dragonskins.Add(dragonId, new DragonSkinsUserState(skinId));
		}
		if (selectSkin)
		{
			DragonUserState value2 = null;
			if (_dragons.TryGetValue(dragonId, out value2))
			{
				value2.SelectSkin(skinId);
			}
		}
	}

	public bool BuyDragonSkin(int dragonId, int SkinId)
	{
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, SkinId);
		if (!CheckUserCanPaySkin(dragonSkinByDragonIdAndSkinId))
		{
			return false;
		}
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		string subcategory = string.Format("{0}_{1}", dragonById.Name, SkinId.ToString());
		if (dragonSkinByDragonIdAndSkinId.Cost.CostType == CostDragon.UseToBuy.COINS)
		{
			RemoveCoins(dragonSkinByDragonIdAndSkinId.Cost.Quantity, false, "Skin", subcategory);
		}
		else if (dragonSkinByDragonIdAndSkinId.Cost.CostType == CostDragon.UseToBuy.GEMS)
		{
			RemoveGems(dragonSkinByDragonIdAndSkinId.Cost.Quantity, false, "Skin", subcategory);
		}
		AddOrCreateOwnedDragonSkin(dragonId, SkinId, true);
		AchievementController.Instance.CheckGetSkin();
		DragonUserState value = null;
		if (_dragons.TryGetValue(dragonId, out value))
		{
			EventTrackerHelper.EquipSkinDragon(value.DragonDataRef.Id, value.DragonDataRef.Name, value.Level, SkinId, string.Empty, string.Empty, string.Empty);
		}
		CampaignScoreCalculator();
		Save(this, true);
		return true;
	}

	public int GetCurrentSelectedSkin()
	{
		return GetSelectedSkin(CurrentDragonID);
	}

	public int GetSelectedSkin(int dragonId)
	{
		DragonUserState value = null;
		_dragons.TryGetValue(dragonId, out value);
		if (value != null)
		{
			return value.SelectedSkin;
		}
		return 0;
	}

	public void SelectSkin(DragonData dragon, int SkinId, bool save = true)
	{
		DragonUserState value = null;
		_dragons.TryGetValue(dragon.Id, out value);
		value.SelectSkin(SkinId);
		EventTrackerHelper.EquipSkinDragon(dragon.Id, dragon.Name, value.Level, SkinId, string.Empty, string.Empty, string.Empty);
		if (save)
		{
			Save(this, false);
		}
		UpdatePlayerDragonAssetRefLock();
	}

	public SkinsDragon GetSkin(int dragonId)
	{
		DragonUserState value = null;
		_dragons.TryGetValue(dragonId, out value);
		return GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, value.SelectedSkin);
	}

	public int GetDragonOwnedCount()
	{
		return _dragons.Count;
	}

	public int GetAllSkins()
	{
		int num = 0;
		foreach (KeyValuePair<int, DragonSkinsUserState> dragonskin in _dragonskins)
		{
			if (dragonskin.Value.OwnedSkins != null)
			{
				num += dragonskin.Value.OwnedSkins.Count;
			}
		}
		return num;
	}

	public bool HasExtraSkins(int idDragon)
	{
		DragonSkinsUserState value = null;
		if (_dragonskins.TryGetValue(idDragon, out value) && value.OwnedSkins.Count > 1)
		{
			return true;
		}
		return false;
	}

	public int GetDragonOwnedIdByKey(int key)
	{
		return _dragons[key].Id;
	}

	public DragonUserState GetDragonOwnedById(int dragonId)
	{
		DragonUserState value = null;
		_dragons.TryGetValue(dragonId, out value);
		return value;
	}

	public bool IsDragonOwned(int dragonId)
	{
		return _dragons.ContainsKey(dragonId);
	}

	public void ChangeDragon(int dragonId, bool save = true)
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.FreeLevelActive)UnityEditor.EditorPrefs.SetInt(DL_LevelMakerNativeSession.Key+"freeDragon",dragonId);
#endif
		if (!_currentDragonId.Equals(dragonId))
		{
			_currentDragonId = dragonId;
			if (save)
			{
				Save(this, false);
			}
			UpdatePlayerDragonAssetRefLock();
		}
	}

	public bool IsMaxLevel(int dragonId)
	{
		DragonUserState value = null;
		_dragons.TryGetValue(dragonId, out value);
		return value.Level == GameData.Instance.GetDragonMaxLevel(dragonId);
	}

	public int GetDragonWithMaxLevel()
	{
		int result = -1;
		int num = -10;
		foreach (KeyValuePair<int, DragonUserState> dragon in _dragons)
		{
			if (dragon.Value.Level > num && !IsMaxLevel(dragon.Key))
			{
				num = dragon.Value.Level;
				result = dragon.Key;
			}
		}
		return result;
	}

	public bool SomeDragonToEvolve()
	{
		foreach (KeyValuePair<int, DragonUserState> dragon in _dragons)
		{
			int key = dragon.Key;
			if (!IsMaxLevel(key) && GameData.Instance.MaxTierDragonEvolution(key))
			{
				return true;
			}
		}
		return false;
	}

	private void IncreaseDragonLevelById(int dragonId)
	{
		DragonUserState value = null;
		_dragons.TryGetValue(dragonId, out value);
		value.IncreaseDragonLevel();
	}

	public int GetDragonLevel(int dragonId)
	{
		DragonUserState value = null;
		if (_dragons.TryGetValue(dragonId, out value))
		{
			return value.Level;
		}
		return 1;
	}

	public void UnlockRewardDragon(CampaignPhaseData campaignData)
	{
		int dragonUnlocked = campaignData.DragonUnlocked;
		if (dragonUnlocked != -1)
		{
			if (!_dragonsUnlocked.Contains(dragonUnlocked))
			{
				_dragonsUnlocked.Add(dragonUnlocked);
			}
			ClaimRewardDragon(campaignData);
		}
	}

	public void AminUnlockDragon(int idDragon)
	{
		if (idDragon != -1 && !_dragonsUnlocked.Contains(idDragon))
		{
			_dragonsUnlocked.Add(idDragon);
		}
	}

	public bool IsDragonUnlocked(int idDragon)
	{
		return _dragonsUnlocked.Contains(idDragon);
	}

	public bool UserHasItem(int itemId)
	{
		ItemUserState itemUserState = _itemsOwned.Find((ItemUserState i) => i.ItemId == itemId);
		if (itemUserState == null)
		{
			return false;
		}
		return true;
	}

	public ItemUserState GetItemUserStateById(int itemId)
	{
		return _itemsOwned.Find((ItemUserState i) => i.ItemId == itemId);
	}

	public int GetAmountItem(int itemId)
	{
		ItemUserState itemUserStateById = GetItemUserStateById(itemId);
		if (itemUserStateById != null)
		{
			return itemUserStateById.Count;
		}
		return 0;
	}

	public GameModeUserState GetGameModeUserState(GAMEMODE gameMode)
	{
		string key = gameMode.ToString();
		if (_gameModes.ContainsKey(key))
		{
			return _gameModes[key];
		}
		return null;
	}

	public LevelUserState GetLevelUserStateById(int id)
	{
		return GetLevelUserStateById(GameData.Instance.GameMode, id);
	}

	public LevelUserState GetLevelUserStateById(GAMEMODE gameMode, int id)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetEpisodeLevelUserStateById(id);
		}
		return null;
	}

	public LevelUserState GetLevelUserStateById(GAMEMODE gameMode, string campaignId, int id)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetEpisodeLevelUserStateById(campaignId, id);
		}
		return null;
	}

	public LevelUserState GetEpisodeLevelUserStateById(int levelId)
	{
		return GetEpisodeLevelUserStateById(GameData.Instance.CurrentEpisodeId, levelId);
	}

	private LevelUserState GetEpisodeLevelUserStateById(string campaignId, int levelId)
	{
		return GetLevelUserStateById(campaignId, levelId, _episodes);
	}

	private LevelUserState GetLevelUserStateById(string episodeId, int levelId, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		CampaignPhaseUserState campaign = GetCampaign(episodeId, campaigns);
		if (campaign != null)
		{
			LevelUserState value = null;
			campaign.Levels.TryGetValue(levelId, out value);
			return value;
		}
		return null;
	}

	public LevelUserState GetLevelUserStateByAnyId(int levelId, GAMEMODE mode)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return GetEpisodeLevelUserStateByAnyId(levelId);
		}
		return null;
	}

	public LevelUserState GetLevelUserStateByAnyId(int levelId)
	{
		return GetLevelUserStateByAnyId(levelId, GameData.Instance.GameMode);
	}

	public LevelUserState GetEpisodeLevelUserStateByAnyId(int levelId)
	{
		return GetLevelUserStateByAnyId(levelId, _episodes);
	}

	private LevelUserState GetLevelUserStateByAnyId(int levelId, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> campaign in campaigns)
		{
			if (campaign.Value.Levels.ContainsKey(levelId))
			{
				return campaign.Value.Levels[levelId];
			}
		}
		return null;
	}

	public void UnlockLevelWithKeys(int levelId)
	{
		LevelUserState levelUserStateById = GetLevelUserStateById(levelId);
		if (levelUserStateById != null)
		{
			levelUserStateById.UnlockLevelWithKeys();
		}
		LevelData levelById = GameData.Instance.GetLevelById(levelId);
		if (levelById != null)
		{
			RemoveKeys(levelById.KeysRequired, true, GameData.Instance.GameModeString, levelId.ToString());
		}
	}

	public CampaignPhaseUserState GetCurrentCampaign()
	{
		GAMEMODE gameMode = GameData.Instance.GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetEpisodeCurrentCampaign();
		}
		return null;
	}

	public bool SomeCampaignNeedsUnlock()
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> episode in _episodes)
		{
			CampaignPhaseUserState value = episode.Value;
			if (!value.IsLocked && !value.IsReadyToPlay)
			{
				return true;
			}
		}
		return false;
	}

	public CampaignPhaseUserState GetCampaignInCurrentGameMode(string campaignId)
	{
		GAMEMODE gameMode = GameData.Instance.GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GetCampaign(campaignId, _episodes);
		}
		return null;
	}

	public int GetMaxLevelForCampaign(GAMEMODE mode, string campaignID)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			if (_episodes != null && _episodes.ContainsKey(campaignID))
			{
				return _episodes[campaignID].MaxLevelReached;
			}
			return 0;
		}
		return -1;
	}

	public CampaignPhaseUserState GetCampaign(GAMEMODE mode, string campaignId)
	{
		if (mode == GAMEMODE.EPISODE)
		{
			return GetCampaign(campaignId, _episodes);
		}
		return null;
	}

	public CampaignPhaseUserState GetEpisodeCurrentCampaign()
	{
		return GetCampaign(GameData.Instance.CurrentEpisodeId, _episodes);
	}

	private CampaignPhaseUserState GetCampaign(string campaignId, Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		CampaignPhaseUserState value = null;
		if (campaigns.TryGetValue(campaignId, out value))
		{
			return value;
		}
		return null;
	}

	public void UnlockEpisode(string campaignId, bool save)
	{
		UnlockCampaign(campaignId, _episodes, save);
	}

	public void CampaignBought(int gems, int gold, string campaignId, string category)
	{
		if (gems > 0)
		{
			RemoveGems(gems, false, category, campaignId);
		}
		if (gold > 0)
		{
			RemoveCoins(gold, false, category, campaignId);
		}
		if (_episodes.ContainsKey(campaignId))
		{
			_episodes[campaignId].Buy();
		}
		Save(this, true);
	}

	public void UnlockCampaign(string campaignId, Dictionary<string, CampaignPhaseUserState> campaings, bool save)
	{
		if (!string.IsNullOrEmpty(campaignId))
		{
			if (campaings.ContainsKey(campaignId))
			{
				campaings[campaignId].Unlock(campaignId);
			}
			if (save)
			{
				Save(this, true);
			}
		}
	}

	public void ProcessCampaignsStatus()
	{
		GAMEMODE gameMode = GameData.Instance.GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			ProcessCampaignsStatus(_episodes);
		}
	}

	private void ProcessCampaignsStatus(Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		bool flag = false;
		foreach (KeyValuePair<string, CampaignPhaseUserState> campaign in campaigns)
		{
			if (campaign.Value.StatusChanged)
			{
				campaign.Value.ProcessStatusChanged();
				flag = true;
			}
		}
		if (flag)
		{
			Save(this, false);
		}
	}

	public void AdminUnlockGameModes()
	{
		foreach (KeyValuePair<string, GameModeUserState> gameMode in _gameModes)
		{
			gameMode.Value.Unlock();
		}
		AdminSave();
	}

	public void AminUnlockEpisodes()
	{
		AdminUnlockCampaigns(_episodes);
	}

	private void AdminUnlockCampaigns(Dictionary<string, CampaignPhaseUserState> campaings)
	{
		foreach (KeyValuePair<string, CampaignPhaseUserState> campaing in campaings)
		{
			campaing.Value.AdminUnlock();
		}
		AdminSave();
	}

	public bool IsCompletedLevelAnimationRequired(int levelId)
	{
		CampaignPhaseUserState currentCampaign = GetCurrentCampaign();
		if (currentCampaign == null)
		{
			return false;
		}
		return currentCampaign.CompletedLevelAnimation && currentCampaign.CompletedLevel == levelId;
	}

	public void ProcessNextLevelUnlocked()
	{
		CampaignPhaseUserState currentCampaign = GetCurrentCampaign();
		if (currentCampaign != null)
		{
			currentCampaign.ProcessCompletelLevelAnimation();
		}
	}

	public ItemUserState GetOrCreateUserStateById(int itemId)
	{
		ItemUserState itemUserState = _itemsOwned.Find((ItemUserState i) => i.ItemId == itemId);
		if (itemUserState == null)
		{
			itemUserState = new ItemUserState(itemId);
			_itemsOwned.Add(itemUserState);
		}
		return itemUserState;
	}

	public void IAPComplete(IAPData iap)
	{
		string category = "PlayStore";
		if (iap.Coins > 0)
		{
			AddCoins(iap.Coins, true, true, category, iap.IapId);
		}
		if (iap.Gems > 0)
		{
			AddGems(iap.Gems, true, true, category, iap.IapId);
		}
	}

	public bool CanBuyItem(int itemId)
	{
		return CheckUserCanPayItem(GetItemDataById(itemId));
	}

	public bool AssignStorageItem(int itemId, bool save, bool forceSend, string category, string subcategory)
	{
		ItemUserState orCreateUserStateById = GetOrCreateUserStateById(itemId);
		orCreateUserStateById.Count++;
		EventTrackerHelper.BoosterEarned(string.Empty, -1L, -1, -1, string.Empty, string.Empty, orCreateUserStateById.ItemDataRef.Name, orCreateUserStateById.ItemDataRef.Id, true, category, subcategory);
		if (save)
		{
			Save(this, forceSend);
		}
		return true;
	}

	public bool CanBuyNotPaidIAP(IAPData iap, string category, string subcategory)
	{
		if (!Pay(iap.CostResource, category, subcategory))
		{
			return false;
		}
		if (iap.Coins != 0)
		{
			AddCoins(iap.Coins, true, true, category, subcategory);
		}
		if (iap.Gems != 0)
		{
			AddGems(iap.Gems, true, true, category, subcategory);
		}
		return true;
	}

	public bool BuyStorageItem(int itemId, string category, string subcategory, bool sendTracker = true)
	{
		ItemData itemDataById = GetItemDataById(itemId);
		if (!CheckUserCanPayItem(itemDataById))
		{
			return false;
		}
		ItemUserState orCreateUserStateById = GetOrCreateUserStateById(itemId);
		int amount = itemDataById.Price();
		if (itemDataById.BuyUsing == PayMethod.COINS)
		{
			RemoveCoins(amount, false, "Booster", itemId.ToString());
		}
		else
		{
			RemoveGems(amount, false, "Booster", itemId.ToString());
		}
		orCreateUserStateById.Count++;
		if (sendTracker)
		{
			EventTrackerHelper.BoosterEarned(string.Empty, -1L, -1, -1, string.Empty, string.Empty, orCreateUserStateById.ItemDataRef.Name, orCreateUserStateById.ItemDataRef.Id, true, category, subcategory);
		}
		Save(this, false);
		return true;
	}

	public void BuyCrystal(ShopItemData itemData)
	{
		if (itemData.BuyUsing == PayMethod.COINS)
		{
			RemoveCoins(itemData.Coins, false, ResourceData.GetStringResource(itemData.Type), itemData.Id.ToString());
		}
		else if (itemData.BuyUsing == PayMethod.GEMS)
		{
			RemoveGems(itemData.Gems, false, ResourceData.GetStringResource(itemData.Type), itemData.Id.ToString());
		}
		ResourceData resource = new ResourceData(itemData.Type, itemData.Amount);
		AddResource(resource, "Store", string.Empty);
	}

	public void ClaimRewardDragon(CampaignPhaseData campaignData)
	{
		int dragonUnlocked = campaignData.DragonUnlocked;
		int dragonUnlockedLevel = campaignData.DragonUnlockedLevel;
		DragonData dragonById = GameData.Instance.GetDragonById(dragonUnlocked);
		if (!OwnsDragon(dragonById))
		{
			DragonOwned(dragonById);
			DragonUserState value = null;
			_dragons.TryGetValue(dragonById.Id, out value);
			if (value != null)
			{
				value.AddExperienceForLevel(value, dragonUnlockedLevel);
				UpdateDragonEvolution(value);
			}
			EventTrackerHelper.BuyDragon(dragonById.Id, dragonById.Name, value.Level, value.SelectedSkin, string.Empty, string.Empty, string.Empty, 0, 0, true);
		}
	}

	public bool BuyDragon(int idDragon)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(idDragon);
		if (!CheckUserCanPayDragon(dragonById))
		{
			return false;
		}
		int soft_currency = 0;
		int hard_currency = 0;
		if (dragonById.Cost.CostType == CostDragon.UseToBuy.COINS)
		{
			soft_currency = dragonById.Cost.Quantity;
			RemoveCoins(dragonById.Cost.Quantity, false, "Dragon", dragonById.Name);
		}
		else if (dragonById.Cost.CostType == CostDragon.UseToBuy.GEMS)
		{
			hard_currency = dragonById.Cost.Quantity;
			RemoveGems(dragonById.Cost.Quantity, false, "Dragon", dragonById.Name);
		}
		DragonOwned(dragonById);
		DragonUserState value = null;
		_dragons.TryGetValue(dragonById.Id, out value);
		EventTrackerHelper.BuyDragon(dragonById.Id, dragonById.Name, value.Level, value.SelectedSkin, string.Empty, string.Empty, string.Empty, soft_currency, hard_currency, false);
		if (value != null)
		{
			value.AddExperienceForLevel(value, dragonById.StartLevel);
			UpdateDragonEvolution(value);
		}
		CampaignScoreCalculator();
		Save(this, true);
		return true;
	}

	public bool BuyLifeItem(int itemId, string category, string subcategory)
	{
		if (BuyStorageItem(itemId, category, subcategory, false))
		{
			AddLives(1, true);
			return true;
		}
		return false;
	}

	public bool UseItem(int itemId)
	{
		return UseItem(GetItemUserStateById(itemId));
	}

	private bool UseItem(ItemUserState item)
	{
		if (item != null)
		{
			item.Count--;
			Save(this, false);
			return true;
		}
		return false;
	}

	public bool OwnsDragon(DragonData dragon)
	{
		return _dragons.ContainsKey(dragon.Id);
	}

	private ItemData GetItemDataById(int itemId)
	{
		return GameData.Instance.GetItemById(itemId);
	}

	private bool CheckUserCanPayItem(ItemData itemData)
	{
		if (itemData != null)
		{
			if (itemData.BuyUsing == PayMethod.COINS)
			{
				if (Coins >= itemData.Price())
				{
					return true;
				}
			}
			else if (Gems >= itemData.Price())
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckUserCanPaySkin(SkinsDragon skinData)
	{
		if (skinData != null)
		{
			if (skinData.Cost.CostType == CostDragon.UseToBuy.COINS)
			{
				if (Coins >= skinData.Cost.Quantity)
				{
					return true;
				}
			}
			else if (Gems >= skinData.Cost.Quantity)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckUserCanPayDragon(DragonData dragonData)
	{
		if (dragonData != null)
		{
			if (dragonData.Cost.CostType == CostDragon.UseToBuy.COINS)
			{
				if (Coins >= dragonData.Cost.Quantity)
				{
					return true;
				}
			}
			else if (Gems >= dragonData.Cost.Quantity)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckUserCanPay(ResourceData rd)
	{
		if (rd.TypeResource == GameResourcesManager.ResourceType.GOLD && rd.Value <= Coins)
		{
			return true;
		}
		if (rd.TypeResource == GameResourcesManager.ResourceType.GEMS && rd.Value <= Gems)
		{
			return true;
		}
		return false;
	}

	private bool Pay(ResourceData rd, string category, string subcategory)
	{
		if (!CheckUserCanPay(rd))
		{
			return false;
		}
		if (rd.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			RemoveCoins(rd.Value, true, category, subcategory);
			return true;
		}
		if (rd.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			RemoveGems(rd.Value, true, category, subcategory);
			return true;
		}
		return false;
	}

	public void EndTutorial(int rootTutorial)
	{
		if (_tutorials.Contains(rootTutorial))
		{
			_tutorials.Remove(rootTutorial);
			_tutorialCompleted.Add(rootTutorial);
			Save(this, true);
		}
	}

	public void SkipTutorials()
	{
		_tutorials.Clear();
		AdminSave();
	}

	public bool ExistTutorial(int rootTutorial)
	{
		return _tutorials.Contains(rootTutorial);
	}

	public int GetIdTutorial(int id)
	{
		int result = -1;
		if (id < _tutorials.Count)
		{
			result = _tutorials[id];
		}
		return result;
	}

	public int NumTutorials()
	{
		if (_tutorials == null)
		{
			return 0;
		}
		return _tutorials.Count;
	}

	public void Revive(int checkpoint, int gemsRevive)
	{
		LevelData levelById = GameData.Instance.GetLevelById(CurrentLevel);
		if (levelById != null)
		{
			EventTrackerHelper.StageRevive(levelById.Name, levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, gemsRevive);
			RemoveGems(gemsRevive, true, "revive", EventTrackerHelper.GetStageSessionUID());
		}
	}

	public bool IsCinematicActive(string episode_ID)
	{
		int result;
		if (episode_ID != null)
		{
			bool flag = _episodes.ContainsKey(episode_ID) && _episodes[episode_ID].MaxLevelReached == GameData.Instance.GetFirstLevelInCampaign(GAMEMODE.EPISODE, episode_ID).Id;
			bool flag2 = GameData.Instance.GameMode == GAMEMODE.EPISODE && GameData.Instance.GetGlobalSettingsByKeyBool("show_introduction", false) && GameData.Instance.GetEpisode(episode_ID).ShowCinematicNodemap;
			bool flag3 = _cinematicByEpisode != null && _cinematicByEpisode.ContainsKey(episode_ID) && _cinematicByEpisode[episode_ID];
			if (flag2 && flag3)
			{
				result = (flag ? 1 : 0);
				goto IL_00b4;
			}
		}
		result = 0;
		goto IL_00b4;
		IL_00b4:
		return (byte)result != 0;
	}

	public void DisableCinematic(string episode_ID)
	{
		if (episode_ID != null && _cinematicByEpisode != null && _cinematicByEpisode.ContainsKey(episode_ID) && _cinematicByEpisode[episode_ID])
		{
			_cinematicByEpisode[episode_ID] = false;
			if (this != null)
			{
				Save(this, false);
			}
		}
	}

	public int GetDragonEvolveTS(int idDragon)
	{
		DragonUserState dragonOwnedById = GetDragonOwnedById(idDragon);
		return (dragonOwnedById != null) ? dragonOwnedById.TimeToFinishEvolution : DragonCapData.DefaultEvolutionTime;
	}

	public bool IsDragonEvolving(int idDragon)
	{
		DragonUserState dragonOwnedById = GetDragonOwnedById(idDragon);
		return dragonOwnedById != null && dragonOwnedById.Evolving;
	}

	public bool SetStartEvolutionDragon(int time, int idDragon)
	{
		DragonUserState dragonOwnedById = GetDragonOwnedById(idDragon);
		if (dragonOwnedById == null)
		{
			return false;
		}
		dragonOwnedById.TimeToFinishEvolution = (int)TimeUtils.GetTimestampDouble(TimeUtils.Now) + time;
		dragonOwnedById.Evolving = true;
		Save(this, true);
		return true;
	}

	public bool EvolveDragon(int idDragon, int gemsCost)
	{
		DragonUserState dragonOwnedById = GetDragonOwnedById(idDragon);
		if (dragonOwnedById == null)
		{
			return false;
		}
		dragonOwnedById.IncreaseDragonEvolution();
		if (gemsCost > 0)
		{
			RemoveGems(gemsCost, false, "evolve_speed_up", idDragon.ToString());
		}
		Save(this, true);
		return true;
	}

	public ResourceData GetResourceCostForStat(int currentStatLevel)
	{
		return GameData.Instance.DragonBoostCost.GetBoostInfo(currentStatLevel).Cost;
	}

	public bool BuyDragonUpgrade(int dragonID)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dragonID);
		if (dragonById == null)
		{
			return false;
		}
		if (!OwnsDragon(dragonById))
		{
			return false;
		}
		DragonUserState dragonOwnedById = GetDragonOwnedById(dragonID);
		if (dragonOwnedById == null)
		{
			return false;
		}
		int boostLevel = dragonOwnedById.BoostLevel;
		ResourceData resourceCostForStat = GetResourceCostForStat(boostLevel);
		if (Pay(resourceCostForStat, "Dragon_Upgrade", dragonById.Name))
		{
			dragonOwnedById.IncreaseStat();
			EventTrackerHelper.DragonBoostPurchased(dragonID, dragonOwnedById.Level, resourceCostForStat.Value, dragonOwnedById.BoostLevel);
			Save(this, false);
			return true;
		}
		return false;
	}

	public bool CanStatBeImproved(int dragonID, STATS_DRAGON dragonStat)
	{
		if (!OwnsDragon(GameData.Instance.GetDragonById(dragonID)))
		{
			return false;
		}
		DragonUserState dragonOwnedById = GetDragonOwnedById(dragonID);
		return !GameData.Instance.DragonBoostCost.IsAtMax(dragonOwnedById.BoostLevel);
	}

	private void CheckPreviousLevel(int level, int nextLevel, int currentDragon)
	{
	}

	public bool AddExperienceToDragon(int dragonID, bool save, bool track, int exp, string category, string subcategory, int amount = 1)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dragonID);
		DragonUserState dragonOwnedById = GetDragonOwnedById(dragonID);
		int level = dragonOwnedById.Level;
		int expForMaxLevel = GameData.Instance.DragonLevelExperience.GetExpForMaxLevel(dragonOwnedById.DragonDataRef.MaxLevel);
		int num = expForMaxLevel - dragonOwnedById.Experience;
		float stat = dragonOwnedById.GetStat(STATS_DRAGON.HEALTH);
		float stat2 = dragonOwnedById.GetStat(STATS_DRAGON.ATTACK_DMG);
		if (!dragonOwnedById.MaxLevel && num >= exp)
		{
			dragonOwnedById.AddExperience(exp);
		}
		else if (!dragonOwnedById.MaxLevel)
		{
			dragonOwnedById.AddExperience(num);
		}
		int level2 = dragonOwnedById.Level;
		if (track)
		{
			EventTrackerHelper.ExperienceUpDragon(dragonById.Id, dragonById.Name, level, level2, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, exp, category, subcategory);
		}
		if (level < level2)
		{
			EventTrackerHelper.LevelUpDragon(dragonById.Id, dragonById.Name, level, level2, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, exp, category, subcategory);
			float stat3 = dragonOwnedById.GetStat(STATS_DRAGON.HEALTH);
			float stat4 = dragonOwnedById.GetStat(STATS_DRAGON.ATTACK_DMG);
			CampaignScoreCalculator();
			if (track)
			{
				EventTrackerHelper.LevelUpDragonStat(dragonById.Id, dragonById.Name, level, level2, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, level2, "level_up", string.Empty, STATS_DRAGON.HEALTH.ToString(), stat, stat3, 0f, 0f, false);
				EventTrackerHelper.LevelUpDragonStat(dragonById.Id, dragonById.Name, level, level2, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty, level2, "level_up", string.Empty, STATS_DRAGON.ATTACK_DMG.ToString(), stat2, stat4, 0f, 0f, false);
			}
		}
		if (save)
		{
			Save(this, false);
		}
		return true;
	}

	public void AddGems(int amount, bool save, bool forceSend, string category, string subcategory)
	{
		Gems += amount;
		EventTrackerHelper.GemsEarning(amount, category, subcategory);
		if (save)
		{
			Save(this, forceSend);
		}
	}

	private void RemoveGems(int amount, bool save, string category, string subcategory)
	{
		Gems -= amount;
		Gems = Mathf.Max(0, Gems);
		EventTrackerHelper.GemsSpending(amount, category, subcategory);
		if (save)
		{
			Save(this, false);
		}
	}

	public void AddRedCrystals(int amount, bool save, bool forceSend, string category, string subcategory)
	{
		RedCrystals += amount;
		EventTrackerHelper.CrystalEarning(amount, category, subcategory, "rc");
		if (save)
		{
			Save(this, forceSend);
		}
	}

	public void RemoveRedCrystals(int amount, bool save, string category, string subcategory)
	{
		RedCrystals -= amount;
		RedCrystals = Mathf.Max(0, RedCrystals);
		EventTrackerHelper.CrystalSpending(amount, category, subcategory, "rc");
		if (save)
		{
			Save(this, false);
		}
	}

	public void AddKeys(int amount, bool save, bool forceSend, string category, string subcategory)
	{
		Keys += amount;
		EventTrackerHelper.KeysEarning(amount, category, subcategory);
		if (save)
		{
			Save(this, forceSend);
		}
	}

	public void RemoveKeys(int amount, bool save, string category, string subcategory)
	{
		Keys -= amount;
		Keys = Mathf.Max(0, Keys);
		EventTrackerHelper.KeysSpending(amount, category, subcategory);
		if (save)
		{
			Save(this, false);
		}
	}

	public void RewardDragon(int uniqueId, bool save, bool forceSend = false)
	{
		DragonData dragonData = null;
		SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(uniqueId);
		if (dragonSkinsByUniqueSkinId != null && !_dragons.ContainsKey(dragonSkinsByUniqueSkinId.DragonID))
		{
			dragonData = GameData.Instance.GetDragonById(dragonSkinsByUniqueSkinId.DragonID);
			DragonOwned(dragonData);
		}
		if (dragonData != null)
		{
			EventTrackerHelper.BuyDragon(dragonData.Id, dragonData.Name, 1, 0, string.Empty, string.Empty, string.Empty, 0, 0, true);
			CampaignScoreCalculator();
		}
		if (save)
		{
			Save(this, forceSend);
		}
	}

	public void RewardSkin(int uniqueId, bool save, bool forceSend = false)
	{
		SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(uniqueId);
		if (dragonSkinsByUniqueSkinId != null)
		{
			AddOrCreateOwnedDragonSkin(dragonSkinsByUniqueSkinId.DragonID, dragonSkinsByUniqueSkinId.SkinID);
			CampaignScoreCalculator();
		}
		if (save)
		{
			Save(this, forceSend);
		}
	}

	public void AddResource(ResourceData resource, string category, string subcategory, bool save = true, bool forceSend = false)
	{
		switch (resource.TypeResource)
		{
		case GameResourcesManager.ResourceType.BRICKS:
			break;
		case GameResourcesManager.ResourceType.GEMS:
			AddGems(GemCurrencyMult.DisplayValue(resource), save, forceSend, category, subcategory);
			break;
		case GameResourcesManager.ResourceType.GOLD:
			AddCoins(resource.Value, save, forceSend, category, subcategory);
			break;
		case GameResourcesManager.ResourceType.LIVES:
			AddLives(resource.Value, save);
			break;
		case GameResourcesManager.ResourceType.BLUE_CRYSTAL:
			break;
		case GameResourcesManager.ResourceType.RED_CRYSTAL:
			AddRedCrystals(resource.Value, save, forceSend, category, subcategory);
			break;
		case GameResourcesManager.ResourceType.ENERGY:
			break;
		case GameResourcesManager.ResourceType.POTION:
			break;
		case GameResourcesManager.ResourceType.KEY:
			AddKeys(resource.Value, save, forceSend, category, subcategory);
			break;
		case GameResourcesManager.ResourceType.DRAGON:
			if (resource.HasValidDragonOrSkin())
			{
				RewardDragon(resource.Type, save, forceSend);
			}
			else if (resource.CanGetDragonRewardByTier())
			{
				resource.GetDragonResourceRewardByTier();
				if (resource.Type != -1)
				{
					RewardDragon(resource.Type, save, forceSend);
				}
			}
			break;
		case GameResourcesManager.ResourceType.SKIN:
			if (resource.HasValidDragonOrSkin())
			{
				RewardSkin(resource.Type, save, forceSend);
			}
			else if (resource.CanGetDragonSkinRewardByTier())
			{
				resource.GetSkinResourceRewardByTier();
				if (resource.Type != -1)
				{
					RewardSkin(resource.Type, save, forceSend);
				}
			}
			break;
		case GameResourcesManager.ResourceType.POTION_EXPERIENCE:
			break;
		case GameResourcesManager.ResourceType.BOOSTER:
		{
			ItemData itemById = GameData.Instance.GetItemById(resource.Type);
			if (itemById.ItemType == PowerUpType.HEART)
			{
				AddLives(resource.Value, save);
				break;
			}
			for (int i = 0; i < resource.Value; i++)
			{
				AssignStorageItem(resource.Type, save, forceSend, category, subcategory);
			}
			break;
		}
		default:
			Debug.LogError("UserState AddResource : Unexisting resource type");
			break;
		}
	}

	public void AddCoins(int amount, bool save, bool forceSend, string category, string subcategory)
	{
		Coins += amount;
		_scoreCoins += amount;
		EventTrackerHelper.GoldEarning(amount, category, subcategory);
		if (save)
		{
			Save(this, forceSend);
		}
	}

	public void RemoveCoins(int amount, bool save, string category, string subcategory)
	{
		Coins -= amount;
		Coins = Mathf.Max(0, Coins);
		EventTrackerHelper.GoldSpending(amount, category, subcategory);
		if (save)
		{
			Save(this, false);
		}
	}

	public void ResetTutorials()
	{
		_tutorials.Clear();
		_tutorialCompleted.Clear();
		InitTutorials(ref _tutorials);
		AdminSave();
	}

	public void AdminBuyAllDragons()
	{
		List<DragonData> availableDragons = GameData.Instance.GetAvailableDragons();
		foreach (DragonData item in availableDragons)
		{
			if (!_dragons.ContainsKey(item.Id))
			{
				ForceAddDragon(item.Id);
			}
		}
		AdminSave();
	}

	public void ForceAddDragon(int idDragon)
	{
		_dragons.Add(idDragon, new DragonUserState(idDragon));
		AddOrCreateOwnedDragonSkin(idDragon, 0);
		IncreaseDragonLevelById(idDragon);
	}

	public void AdminUnlockAllDragons()
	{
		List<DragonData> availableDragons = GameData.Instance.GetAvailableDragons();
		foreach (DragonData item in availableDragons)
		{
			if (!_dragons.ContainsKey(item.Id) && !_dragonsUnlocked.Contains(item.Id))
			{
				AminUnlockDragon(item.Id);
			}
		}
		AdminSave();
	}

	public void AdminLevelDownAllDragons()
	{
		foreach (KeyValuePair<int, DragonUserState> dragon in _dragons)
		{
			dragon.Value.SetLevel(1);
		}
		AdminSave();
	}

	public void AdminLevelUpAllDragons()
	{
		foreach (KeyValuePair<int, DragonUserState> dragon in _dragons)
		{
			int dragonMaxLevel = GameData.Instance.GetDragonMaxLevel(dragon.Key);
			dragon.Value.SetLevel(dragonMaxLevel);
		}
		AdminSave();
	}

	public void FastForwardTime()
	{
		_lifeLostTime = TimeEx.GetTimeStampD() - GameData.Instance.RefillTime() + 60.0;
		_freeGatchaGivenTS -= 86400.0;
		AdminSave();
	}

	public void AdminGiveLives(int lives)
	{
		_lives = lives;
		_lifeLostTime = TimeEx.GetTimeStampD();
		UpdateLifeValue();
		AdminSave();
	}

	public void AdminRemoveLives()
	{
		_lives = 0;
		_lifeLostTime = TimeEx.GetTimeStampD();
		UpdateLifeValue();
		AdminSave();
	}

	public void GetFullLives(int gems, string category, string subcategory)
	{
		RemoveGems(gems, false, category, subcategory);
		_lives = MaxLivesToRegenerate;
		UpdateLifeValue();
		Save(this, true);
	}

	public void AddLives(int amount, bool save)
	{
		_lives += amount;
		UpdateLifeValue();
		EventTrackerHelper.EnergyEarning("Heart", (short)amount);
		if (save)
		{
			Save(this, true);
		}
	}

	public void AdminGiveCoins()
	{
		AddCoins(500000, true, false, "AdminPanel", string.Empty);
		AdminSave();
	}

	public void AdminGiveCrystalsForEpisode(string episode)
	{
		CampaignPhaseUserState campaign = GetCampaign(GAMEMODE.EPISODE, episode);
		if (campaign == null)
		{
			return;
		}
		Dictionary<int, LevelUserState> levels = campaign.Levels;
		foreach (KeyValuePair<int, LevelUserState> item in levels)
		{
			List<SpawnResourceData> allSpawnResourceData = GameData.Instance.GetAllSpawnResourceData(GAMEMODE.EPISODE, item.Key);
			foreach (SpawnResourceData item2 in allSpawnResourceData)
			{
				if (item2.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.RED_CRYSTAL)
				{
					item.Value.AddItemPickedToCollected(item2.ResourceToSpawn.TypeResource, item2.ResourceId);
				}
			}
		}
		AdminSave();
	}

	public void AdminGiveGems()
	{
		AddGems(50000, true, false, "AdminPanel", string.Empty);
		AdminSave();
	}

	public void AdminGiveKeys()
	{
		AddKeys(10, true, false, "AdminPanel", string.Empty);
		AdminSave();
	}

	public void AdminForceMaxLevelLegacy(int level)
	{
		_maxLevelReached = level;
		AdminSave();
	}

	public void AdminForceUserStateVersionLegacy()
	{
		_versionNumber = 1.6f;
		AdminSave();
	}

	public void AdminForceUserStateNewVersion()
	{
		_versionNumber = 3.2f;
		AdminSave();
	}

	public void AminRemoveKeys()
	{
		_keys = 0;
		AdminSave();
	}

	private bool AdminBuyStorageItemInCheat(int itemId, int numberCheats)
	{
		GetOrCreateUserStateById(itemId).Count += numberCheats;
		AdminSave();
		return true;
	}

	public void AdminAddBoosters()
	{
		for (int i = 0; i < GameData.Instance.GetItemsCount(); i++)
		{
			ItemData itemById = GameData.Instance.GetItemById(i);
			if (itemById != null)
			{
				AdminBuyStorageItemInCheat(itemById.Id, 100);
			}
		}
		AdminSave();
	}

	public void AdminClearFriends()
	{
		_aFriends.Clear();
		AdminSave();
	}

	public void ClearResources()
	{
		Gems = 0;
		Coins = 0;
		RedCrystals = 0;
		Keys = 0;
		_itemsOwned.Clear();
		AdminSave();
	}

	public void ClearDragons()
	{
		_dragons.Clear();
		DragonOwned(GameData.Instance.GetDragonById(0));
		AdminSave();
	}

	public void ClearDragonsSkins()
	{
		_dragonskins.Clear();
		foreach (KeyValuePair<int, DragonUserState> dragon in _dragons)
		{
			AddOrCreateOwnedDragonSkin(dragon.Key, 0);
		}
		AdminSave();
	}

	public void ForceCompleteLevel(GAMEMODE mode, string campaignId, int levelId, bool save)
	{
		GAMEMODE gameMode = GameData.Instance.GameMode;
		try
		{
			GameData.Instance.GameMode = mode;
			ContainerLevelData containerLevel = GameData.Instance.GetContainerLevel(mode);
			if (containerLevel == null)
			{
				return;
			}
			_firstSession = false;
			List<int> requiredLevels = containerLevel.GetRequiredLevels(levelId);
			for (int i = 0; i < requiredLevels.Count; i++)
			{
				int levelId2 = requiredLevels[i];
				LevelData levelById = containerLevel.GetLevelById(levelId2);
				if (levelById == null)
				{
					break;
				}
				CampaignPhaseUserState campaign = GetCampaign(mode, levelById.CampaignId);
				if (campaign == null)
				{
					return;
				}
				campaign.LoadingLevel(levelById);
				campaign.CompleteLevel(levelById, containerLevel.GetLevels(levelById.CampaignId), this, false);
			}
			CampaignScoreCalculator();
			if (save)
			{
				Save(this, true);
			}
		}
		catch
		{
		}
		GameData.Instance.GameMode = gameMode;
	}

	public List<SocialFriend> getFriends(bool allowFakes = true)
	{
		if (allowFakes)
		{
			return _aFriends;
		}
		List<SocialFriend> list = new List<SocialFriend>();
		foreach (SocialFriend aFriend in _aFriends)
		{
			if (!aFriend.isFake())
			{
				list.Add(aFriend);
			}
		}
		return list;
	}

	public List<SocialFriend> GetFakeFriends()
	{
		List<SocialFriend> list = new List<SocialFriend>();
		foreach (SocialFriend aFriend in _aFriends)
		{
			if (aFriend.isFake())
			{
				list.Add(aFriend);
			}
		}
		return list;
	}

	public SocialFriend GetSocialFriend(string backendID)
	{
		for (int i = 0; i < _aFriends.Count; i++)
		{
			if (_aFriends[i].backendId == backendID)
			{
				return _aFriends[i];
			}
		}
		return null;
	}

	public bool IsUserSocialFriend(string backendID)
	{
		for (int i = 0; i < _aFriends.Count; i++)
		{
			if (_aFriends[i].backendId == backendID)
			{
				return true;
			}
		}
		return false;
	}

	public string getFriendBackendID(string socialId)
	{
		for (int i = 0; i < _aFriends.Count; i++)
		{
			if (_aFriends[i].socialId == socialId)
			{
				return _aFriends[i].backendId;
			}
		}
		return null;
	}

	public string getFriendSocialId(string backendId)
	{
		for (int i = 0; i < _aFriends.Count; i++)
		{
			if (_aFriends[i].backendId == backendId)
			{
				return _aFriends[i].socialId;
			}
		}
		return null;
	}

	public string getFriendAlias(string backendId)
	{
		for (int i = 0; i < _aFriends.Count; i++)
		{
			if (_aFriends[i].backendId == backendId)
			{
				return _aFriends[i].name;
			}
		}
		return string.Empty;
	}

	public List<string> getAllFriendBackendID()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < _aFriends.Count; i++)
		{
			list.Add(_aFriends[i].backendId);
		}
		return list;
	}

	public void ClearFriendsByPlatform(SocialPlatform platform)
	{
		_aFriends.RemoveAll((SocialFriend friend) => friend.Platform == platform);
	}

	public void AddSocialFriend(string socialID, string backendId, string name, int currentNode, int maxScore, SocialPlatform platform)
	{
		_aFriends.Add(new SocialFriend(socialID, backendId, name, currentNode, maxScore, platform));
	}

	public bool CanPlayLevelMultiplayerByCategory(LevelMpData levelData)
	{
		if (levelData != null && levelData.Categories != null)
		{
			return Array.Exists(levelData.Categories, (MPCategory element) => element == CurrentTournamentCategoryType);
		}
		return false;
	}

	public void ResetMicroSerieTimerIfNeeded()
	{
		if (GetTimeToResetMicroSerie() <= 0)
		{
			_microSeriesStartTimeStamp = (int)TimeUtils.Timestamp;
			SaveState(true);
		}
	}

	public void ResetCoinsIfNeeded()
	{
		if (!GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			_microSeriesMaxCoinsPerSession = 0;
		}
	}

	public void RefreshMicroSerieData(bool forceRefresh = false)
	{
		if (GetTimeToResetMicroSerie() <= 0 || forceRefresh)
		{
			_microSeriesMaxCoinsPerSession = 0;
			_microSeriesReviveShareAvailable = true;
			_microSeriesWayPoints = new Dictionary<int, bool>();
			CalculateFastTrackWaypoints();
		}
	}

	private void CalculateFastTrackWaypoints()
	{
		List<MicroRewardData> microWayPoints = GameData.Instance.GetMicroWayPoints();
		for (int i = 0; i < microWayPoints.Count; i++)
		{
			_microSeriesWayPoints.Add(microWayPoints[i].WayPoint, false);
		}
	}

	public int GetTimeToResetMicroSerie()
	{
		int num = (int)TimeUtils.Timestamp - _microSeriesStartTimeStamp;
		int asInt = GameData.Instance.GetGlobalMicroSeriesByKey("reset_time_seconds").AsInt;
		return (int)Mathf.Max(0f, asInt - num);
	}

	public int GetCoinsToNextWaypoint()
	{
		MicroRewardData nextWayPointData = GetNextWayPointData();
		return (nextWayPointData != null) ? nextWayPointData.WayPoint : 0;
	}

	public int GetCoinsToNextWaypointInGame()
	{
		MicroRewardData nextWayPointData = GetNextWayPointData();
		return (nextWayPointData != null) ? nextWayPointData.WayPoint : 0;
	}

	public bool IsWaypointCleared(int waypoint)
	{
		return _microSeriesWayPoints.Keys.Contains(waypoint) && _microSeriesWayPoints[waypoint];
	}

	public void WaypointCleared(int waypoint)
	{
		MicroRewardData microWayPointByWayPoint = GameData.Instance.GetMicroWayPointByWayPoint(waypoint);
		if (microWayPointByWayPoint != null)
		{
			_microSeriesWayPoints[waypoint] = true;
			microWayPointByWayPoint.UpdateRewardValue(GameData.Instance.GetMicroWayPointsGoldRewardsByNode(Instance.MaxLevelReachedAnyEpisode));
			AddResource(microWayPointByWayPoint.Reward, "FastTrack", "waypoint_" + waypoint, true, true);
		}
	}

	private MicroRewardData GetNextWayPointData()
	{
		int num = -1;
		foreach (KeyValuePair<int, bool> microSeriesWayPoint in _microSeriesWayPoints)
		{
			if (!microSeriesWayPoint.Value)
			{
				num = microSeriesWayPoint.Key;
				break;
			}
		}
		return (num == -1) ? null : GameData.Instance.GetMicroWayPointByWayPoint(num);
	}

	public string GetNextWayPointSprite()
	{
		MicroRewardData nextWayPointData = GetNextWayPointData();
		return (nextWayPointData == null) ? string.Empty : nextWayPointData.GetRewardIcon();
	}

	public List<int> GetMicroLevelWaypoints()
	{
		return _microSeriesWayPoints.Keys.ToList();
	}

	public List<int> GetMicroLevelWaypointsNotCleared()
	{
		List<int> list = new List<int>();
		foreach (int key in _microSeriesWayPoints.Keys)
		{
			if (!_microSeriesWayPoints[key])
			{
				list.Add(key);
			}
		}
		return list;
	}

	public bool AllMicroLevelWaypointsAreCleared()
	{
		return GetMicroLevelWaypointsNotCleared().Count == 0;
	}

	public MicroSeriesUserState GetCurrentMicroSerie()
	{
		if (!IsMicroSerieActive())
		{
			RefreshMicroSerieData();
			NewMicroSerie();
			if (MicroSeriesPlayed)
			{
				int maxLevelReachedAnyEpisode = MaxLevelReachedAnyEpisode;
				LevelData anyLevelById = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, maxLevelReachedAnyEpisode);
				EventTrackerHelper.StageStarted(anyLevelById.Name, anyLevelById.Id, anyLevelById.NodeId, anyLevelById.lvlworld, "FastTrack", string.Empty, false, false, false, false, 0, string.Empty, false, ServiceLocator.Instance.LoadingManager.LastLoadedLevelLoadingTime, 0f);
			}
			else
			{
				EventTrackerHelper.StageStarted("-1", 0L, 0, 0, "FastTrack", string.Empty, false, false, false, false, 0, string.Empty, false, 0, 0f);
			}
		}
		return _microSeriesUserState;
	}

	public bool IsMicroSerieActive()
	{
		return _microSeriesUserState != null;
	}

	public MicroSeriesUserState NewMicroSerie()
	{
		_microSeriesUserState = new MicroSeriesUserState();
		_microSeriesUserState.Init();
		return _microSeriesUserState;
	}

	public void MicroSerieFinished()
	{
		_sessionPlaysWon += _microSeriesUserState.LevelsCompleted;
		_microSeriesMaxCoinsPerSession += _microSeriesUserState.CoinsCollected;
#if UNITY_EDITOR
		if (DL_LocalGameplayData.Active) { CompleteLocalGameplayState(); return; }
#endif
		EventTrackerHelper.StageEnd(_microSeriesUserState.GetCurrentLevelData().SceneName, _microSeriesUserState.GetCurrentLevelData().Id, 0, 0, "FastTrack", _microSeriesUserState.GetCurrentLevelData().Dificulty.ToString(), false, false, false, false, false, false, false, false, GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, false, 0f);
		EventTrackerHelper.FastTrackFinish(_microSeriesUserState.CoinsCollected, IsMaxScore, _microSeriesUserState.LevelsCompleted, _microSeriesUserState.GetCurrentLevelData().Id, _microSeriesUserState.WaypointsCleared, _microSeriesUserState.GetCurrentLevelData().Dificulty.ToString(), _microSeriesUserState.DeathSource);
		if (IsMaxScore)
		{
			_microSeriesMaxCoins = _microSeriesMaxCoinsPerSession;
			CommandHelper.UpdateFastTrackLeaderboard(_microSeriesMaxCoins);
		}
		AchievementController.Instance.CheckFastrack(_microSeriesUserState.LevelsCompleted);
		_microSeriesPlayed = true;
		Save(this, true);
	}

	public void ConsumeMicroSerie()
	{
		if (_microSeriesUserState != null)
		{
			_microSeriesUserState.Cleanup();
		}
		_microSeriesUserState = null;
	}

	public void AdminRemoveAndResetMicroSeries(bool fullReset = true)
	{
		_microSeriesUserState = null;
		_microSeriesStartTimeStamp = 0;
		if (fullReset)
		{
			_microSeriesMaxCoins = 0;
		}
		_microSeriesMaxCoinsPerSession = 0;
		RefreshMicroSerieData();
		AdminSave();
	}

	public void AdminEnableFacebookGift()
	{
		_givenFacebookGift = false;
		AdminSave();
	}

	public PopupFacebookGiftController ShowFacebookGift(PopupFacebookGiftController.Mode mode)
	{
		FacebookGift facebookGift = GameData.Instance.GetFacebookGift();
		if (!facebookGift.isValid())
		{
			return null;
		}
		if (mode == PopupFacebookGiftController.Mode.Thanks)
		{
			AddOrCreateOwnedDragonSkin(facebookGift.dragonId, facebookGift.skinId, true);
			if (facebookGift.r1 != null)
			{
				AddResource(facebookGift.r1, "facebookGift", string.Empty, false);
			}
			if (facebookGift.r2 != null)
			{
				AddResource(facebookGift.r2, "facebookGift", string.Empty, false);
			}
		}
		if (UIController.Instance.IsTopViewController(POPUP_TYPE.NO_LIVES))
		{
			UIController.Instance.Pop();
		}
		PopupFacebookGiftController popupFacebookGiftController = UIController.Instance.Push(POPUP_TYPE.FACEBOOK_GIFT) as PopupFacebookGiftController;
		popupFacebookGiftController.SetRewards(facebookGift);
		popupFacebookGiftController.SetMode(mode);
		LastTimeRecommendedFacebookConnect = TimeEx.GetTimeStamp();
		return popupFacebookGiftController;
	}

	public void GiveFacebookGift()
	{
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("show_facebook_gift");
		if ((globalByKey != null || globalByKey.AsBool) && !_givenFacebookGift)
		{
			_givenFacebookGift = true;
			if (ShowFacebookGift(PopupFacebookGiftController.Mode.Thanks) != null)
			{
				CampaignScoreCalculator();
			}
			SaveState(true);
		}
	}

	public void CampaignScoreCalculator()
	{
		int num = 0;
		Dictionary<string, GlobalData> globalSocialScore = GameData.Instance.GetGlobalSocialScore();
		if (globalSocialScore != null && globalSocialScore.Count > 0)
		{
			int asInt = globalSocialScore["level_completed"].AsInt;
			int asInt2 = globalSocialScore["dragon_level"].AsInt;
			int asInt3 = globalSocialScore["item_collected"].AsInt;
			foreach (KeyValuePair<string, CampaignPhaseUserState> episode in _episodes)
			{
				if (!episode.Value.IsAvailable)
				{
					continue;
				}
				foreach (KeyValuePair<int, LevelUserState> level in episode.Value.Levels)
				{
					if (!level.Value.IsComplete)
					{
						continue;
					}
					num += asInt;
					foreach (KeyValuePair<GameResourcesManager.ResourceType, List<int>> item in level.Value.ItemsPickedColletedInLevel)
					{
						num += item.Value.Count * asInt3;
					}
				}
			}
			foreach (KeyValuePair<int, DragonUserState> dragon in _dragons)
			{
				num += asInt2 * dragon.Value.Level;
			}
		}
		CommandHelper.UpdateCampaignLeaderboard(MaxLevelCompleted, num);
	}

	public VideoAdsUserState GetVideoAdsUserState()
	{
		return _videoAds;
	}
}
