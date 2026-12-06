using System.Collections;
using System.Collections.Generic;
using SocialPoint.Utils;
using UnityEngine;

public class DownloadScenesInBackgroundManager : MonoBehaviour
{
	private class AssetBundleRequest
	{
		public string AssetName;

		public string AssetBundleName;

		public bool Exists;

		public bool Required;

		public bool Started;

		public AssetBundleRequest(string assetName)
		{
			AssetName = assetName;
			if (string.IsNullOrEmpty(assetName))
			{
				Exists = false;
				Required = false;
			}
			else
			{
				AssetBundleName = DownloadManager.Instance.AddBundleSuffix(assetName);
				Exists = DownloadManager.Instance.IsInBundle(assetName);
				Required = !DownloadManager.Instance.IsAssetCached(AssetBundleName);
			}
		}

		public bool IsDownloadRequired()
		{
			return Exists && Required;
		}

		public void Start()
		{
			Started = true;
		}

		public void Finish()
		{
			Required = false;
			Started = false;
			DownloadManager.Instance.DisposeWWW(AssetBundleName);
		}

		public void Stop()
		{
			if (Started)
			{
				DownloadManager.Instance.DisposeWWW(AssetBundleName);
				Started = false;
			}
		}
	}

	private class SceneBundleRequest
	{
		public int LevelId;

		public string CampaignId;

		public GAMEMODE GameMode;

		public List<AssetBundleRequest> Requests;

		private static bool _dragonsRequested;

		public SceneBundleRequest(int levelId, string campaignId, GAMEMODE gameMode, bool isFirstLevel)
		{
			LevelId = levelId;
			CampaignId = campaignId;
			GameMode = gameMode;
			Requests = new List<AssetBundleRequest>();
			if (GameData.IsCampaignMode(GameMode))
			{
				LevelData levelById = GameData.Instance.GetLevelById(gameMode, campaignId, levelId);
				if (levelById != null)
				{
					if (isFirstLevel)
					{
						Requests.Add(new AssetBundleRequest(DownloadManager.Instance.GetDefinititionImage(GameData.Instance.GetCampaign(gameMode, campaignId).Image)));
					}
					Requests.Add(new AssetBundleRequest(levelById.SceneName));
					string levelAudioResourceName = GameData.Instance.GetLevelAudioResourceName(levelById);
					if (!string.IsNullOrEmpty(levelAudioResourceName))
					{
						Requests.Add(new AssetBundleRequest(levelAudioResourceName));
					}
					if (levelById.LevelGameType == LevelData.GameType.BOSS)
					{
						Requests.Add(new AssetBundleRequest(LevelData.BossMusicName));
					}
				}
				return;
			}
			switch (gameMode)
			{
			case GAMEMODE.MICRO_SERIES:
			{
				LevelData levelById2 = GameData.Instance.GetLevelById(gameMode, levelId);
				if (levelById2 == null)
				{
					break;
				}
				Requests.Add(new AssetBundleRequest(levelById2.SceneName));
				if (_dragonsRequested)
				{
					break;
				}
				List<DragonData> availableDragons = GameData.Instance.GetAvailableDragons();
				foreach (DragonData item in availableDragons)
				{
					if (item.IsPremium)
					{
						Requests.Add(new AssetBundleRequest(item.Bundle));
						SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(item.Id, 0);
						if (dragonSkinByDragonIdAndSkinId != null)
						{
							Requests.Add(new AssetBundleRequest(dragonSkinByDragonIdAndSkinId.Texture));
						}
					}
				}
				_dragonsRequested = true;
				break;
			}
			case GAMEMODE.MULTIPLAYER:
			{
				LevelMpData levelMpById = GameData.Instance.GetLevelMpById(levelId);
				if (levelMpById != null)
				{
					Requests.Add(new AssetBundleRequest(levelMpById.SceneName));
				}
				break;
			}
			}
		}

		public bool IsDownloadRequired()
		{
			bool flag = false;
			for (int i = 0; i < Requests.Count; i++)
			{
				flag = flag || Requests[i].IsDownloadRequired();
			}
			return flag;
		}

		public void Stop()
		{
			for (int i = 0; i < Requests.Count; i++)
			{
				Requests[i].Stop();
			}
		}
	}

	private const string GlobalMPEnabled = "download_mp";

	private const string GlobalFastTrackEnabled = "download_fast_track";

	private const float downloadCooldownOnSuccess = 10f;

	private const float downloadCooldownOnError = 60f;

	private bool _downloading;

	private bool _enabled;

	private string _currentCampaign = string.Empty;

	private string _queueCampaign = string.Empty;

	private GAMEMODE _currentGameMode = GAMEMODE.NONE;

	private GAMEMODE _queueGameMode = GAMEMODE.NONE;

	private LevelData.Difficulty _currentDifficulty;

	private Queue<int> _currentMicroSeriesIds;

	private SceneBundleRequest _currentRequest;

	private static DownloadScenesInBackgroundManager _instance;

	public static DownloadScenesInBackgroundManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("DownloadScenesInBackgroundManager").AddComponent<DownloadScenesInBackgroundManager>();
				Object.DontDestroyOnLoad(_instance.gameObject);
			}
			return _instance;
		}
	}

	private void Awake()
	{
		SetEnable(true);
	}

	private void Update()
	{
		if (_enabled && !_downloading)
		{
			PrepareDownload();
		}
	}

	private void SetEnable(bool enable)
	{
		_enabled = enable;
	}

	public void Setup(GAMEMODE gameMode, string campaignId, int levelId, bool resetQueue = true)
	{
		SetEnable(true);
		_currentRequest = SetupRequest(gameMode, campaignId, levelId, resetQueue, _currentRequest);
	}

	private SceneBundleRequest SetupRequest(GAMEMODE gameMode, string campaignId, int levelId, bool resetQueue, SceneBundleRequest defaultRequest)
	{
		bool num;
		if (resetQueue)
		{
			if (_queueGameMode == gameMode)
			{
				num = _queueCampaign != campaignId;
				goto IL_0042;
			}
		}
		else if (_currentGameMode == gameMode)
		{
			num = _currentCampaign != campaignId;
			goto IL_0042;
		}
		goto IL_0049;
		IL_0042:
		if (num)
		{
			goto IL_0049;
		}
		goto IL_00d5;
		IL_00d5:
		return defaultRequest;
		IL_0049:
		StopDownload();
		_currentGameMode = gameMode;
		_currentCampaign = campaignId;
		if (resetQueue)
		{
			_queueGameMode = gameMode;
			_queueCampaign = campaignId;
		}
		if (GameData.IsCampaignMode(gameMode))
		{
			LevelData levelById = GameData.Instance.GetLevelById(gameMode, campaignId, levelId);
			if (levelById != null)
			{
				return new SceneBundleRequest(levelById.Id, levelById.CampaignId, gameMode, true);
			}
		}
		else
		{
			switch (gameMode)
			{
			case GAMEMODE.MICRO_SERIES:
				return new SceneBundleRequest(levelId, string.Empty, gameMode, false);
			case GAMEMODE.MULTIPLAYER:
				return new SceneBundleRequest(levelId, string.Empty, gameMode, false);
			}
		}
		goto IL_00d5;
	}

	private SceneBundleRequest PrepareNextRequest(int levelId, string campaignId)
	{
		if (GameData.IsCampaignMode(_currentGameMode))
		{
			if (!(_currentCampaign == _queueCampaign))
			{
				return StartMicroSeriesRequest(LevelData.Difficulty.MEDIUM);
			}
			LevelData levelById = GameData.Instance.GetLevelById(_currentGameMode, campaignId, levelId);
			if (levelById != null)
			{
				int priority = levelById.DownloadPriority + 1;
				LevelData levelByDownloadPriority = GameData.Instance.GetLevelByDownloadPriority(_currentGameMode, campaignId, priority);
				if (levelByDownloadPriority != null)
				{
					return new SceneBundleRequest(levelByDownloadPriority.Id, levelByDownloadPriority.CampaignId, _currentGameMode, false);
				}
				if (levelById.CampaignId == _queueCampaign)
				{
					return StartNextCampaingRequest();
				}
			}
		}
		else
		{
			if (_currentGameMode == GAMEMODE.MICRO_SERIES)
			{
				return PrepareNextMicroSeriesRequest(_currentDifficulty);
			}
			if (_currentGameMode == GAMEMODE.MULTIPLAYER)
			{
				return PrepareNextMPRequest(levelId);
			}
		}
		return SetupRequest(GAMEMODE.NONE, string.Empty, -1, false, null);
	}

	private SceneBundleRequest StartNextCampaingRequest()
	{
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(_currentGameMode, _currentCampaign);
		if (campaign != null)
		{
			CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(_currentGameMode, campaign.CampaingNext);
			if (campaign2 != null)
			{
				LevelData firstLevelInCampaign = GameData.Instance.GetFirstLevelInCampaign(_currentGameMode, campaign2.Id);
				if (firstLevelInCampaign != null)
				{
					return SetupRequest(_currentGameMode, campaign2.Id, firstLevelInCampaign.Id, false, null);
				}
			}
		}
		return StartMicroSeriesRequest(LevelData.Difficulty.MEDIUM);
	}

	private static LevelData.Difficulty GetNextDifficulty(LevelData.Difficulty difficulty)
	{
		switch (difficulty)
		{
		case LevelData.Difficulty.EASY:
			return LevelData.Difficulty.EXPERT;
		case LevelData.Difficulty.EXPERT:
			return LevelData.Difficulty.NONE;
		case LevelData.Difficulty.HARD:
			return LevelData.Difficulty.EASY;
		case LevelData.Difficulty.MEDIUM:
			return LevelData.Difficulty.HARD;
		default:
			return LevelData.Difficulty.NONE;
		}
	}

	private SceneBundleRequest StartMicroSeriesRequest(LevelData.Difficulty difficulty)
	{
		if (GameData.Instance.IsGlobalEnabled("download_fast_track", true) && difficulty != LevelData.Difficulty.NONE)
		{
			_currentDifficulty = difficulty;
			List<int> levelsIdsMicroByDifficulty = GameData.Instance.GetLevelsIdsMicroByDifficulty(difficulty);
			_currentMicroSeriesIds = new Queue<int>(levelsIdsMicroByDifficulty.ToArray());
			if (_currentMicroSeriesIds.Count > 0)
			{
				return SetupRequest(GAMEMODE.MICRO_SERIES, difficulty.ToString(), _currentMicroSeriesIds.Dequeue(), true, null);
			}
			return StartMicroSeriesRequest(GetNextDifficulty(_currentDifficulty));
		}
		return StartMPRequest();
	}

	private SceneBundleRequest PrepareNextMicroSeriesRequest(LevelData.Difficulty difficulty)
	{
		if (_currentMicroSeriesIds.Count > 0)
		{
			return new SceneBundleRequest(_currentMicroSeriesIds.Dequeue(), string.Empty, _currentGameMode, false);
		}
		return StartMicroSeriesRequest(GetNextDifficulty(difficulty));
	}

	private SceneBundleRequest StartMPRequest()
	{
		if (GameData.Instance.IsGlobalEnabled("download_mp", true) && UserState.IsValid && UserState.Instance.MultiplayerIsUnlocked())
		{
			LevelMpData firstLevelMpDownloadPriority = GameData.Instance.GetFirstLevelMpDownloadPriority();
			if (firstLevelMpDownloadPriority != null)
			{
				return SetupRequest(GAMEMODE.MULTIPLAYER, string.Empty, firstLevelMpDownloadPriority.Id, false, null);
			}
		}
		return SetupRequest(GAMEMODE.NONE, string.Empty, -1, false, null);
	}

	private SceneBundleRequest PrepareNextMPRequest(int levelId)
	{
		LevelMpData levelMpById = GameData.Instance.GetLevelMpById(levelId);
		if (levelMpById == null)
		{
			return SetupRequest(GAMEMODE.NONE, string.Empty, -1, false, null);
		}
		int priority = levelMpById.DownloadPriority + 1;
		LevelMpData levelMpByDownloadPriority = GameData.Instance.GetLevelMpByDownloadPriority(priority);
		if (levelMpByDownloadPriority != null)
		{
			return new SceneBundleRequest(levelMpByDownloadPriority.Id, string.Empty, GAMEMODE.MULTIPLAYER, false);
		}
		return SetupRequest(GAMEMODE.NONE, string.Empty, -1, false, null);
	}

	private void PrepareDownload()
	{
		if (_currentRequest != null)
		{
			if (_currentRequest.IsDownloadRequired())
			{
				StartCoroutine(DownloadSceneBundle());
			}
			else
			{
				_currentRequest = PrepareNextRequest(_currentRequest.LevelId, _currentRequest.CampaignId);
			}
		}
	}

	private IEnumerator DownloadSceneBundle()
	{
		_downloading = true;
		for (int i = 0; i < _currentRequest.Requests.Count; i++)
		{
			AssetBundleRequest assetBundleRequest = _currentRequest.Requests[i];
			if (assetBundleRequest.IsDownloadRequired())
			{
				string assetBundleName = assetBundleRequest.AssetBundleName;
				assetBundleRequest.Start();
				yield return StartCoroutine(DownloadManager.Instance.WaitDownload(assetBundleName));
				string error = DownloadManager.Instance.GetError(assetBundleName);
				if (error != null)
				{
					yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(60f));
					continue;
				}
				assetBundleRequest.Finish();
				yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(10f));
			}
		}
		_downloading = false;
	}

	private void StopDownload()
	{
		if (_downloading)
		{
			StopAllCoroutines();
			if (_currentRequest != null)
			{
				_currentRequest.Stop();
			}
			_downloading = false;
		}
	}

	public void Stop()
	{
		StopDownload();
		SetEnable(false);
	}

	public void Resume()
	{
		SetEnable(true);
	}

	private void OnLevelWasLoaded(int level)
	{
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE || GameData.Instance.GameMode == GAMEMODE.NONE)
		{
			Resume();
		}
	}
}
