using System;
using System.Collections;
using DarkTonic.MasterAudio;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GUIMicroChallenge : MonoBehaviour
{
	private enum TRANSITION_STATE
	{
		NONE = 0,
		FADEINENTER = 1,
		FADEOUTENTER = 2,
		WAITING = 3,
		FADEIN = 4,
		SWAPPING = 5,
		FADEOUT = 6,
		STARTLEVEL = 7
	}

	private const float kShowTime = 2f;

	private const float kFadeTime = 0.25f;

	public static GUIMicroChallenge Instance;

	public UIRoot uiRoot;

	public UIWidget SceneContent;

	public UIWidget ChallengeWidget;

	public UIWidget ResultWidget;

	public UILabel ResultLabel;

	public Transform RootGamePlay;

	public HighScoreNumController UserScore;

	public GameObject PlayersToBeat;

	public FastTrackSocialCellController PlayerToBeat1;

	public FastTrackSocialCellController PlayerToBeat2;

	public FastTrackSocialCellController PlayerToBeat3;

	public UITexture Courtain;

	public GameObject _heartsGameObject;

	public GameObject exitButton;

	public GameObject exitButtonNoShare;

	public GameObject restartButton;

	public GameObject restartButtonNoShare;

	public GameObject shareButton;

	public GameObject ParticlesNewRecord;

	public GameObject ParticlesConfetti;

	public UITexture GoalTexture;

	public HighScoreCheckPointsController checkPointController;

	private float _timeCounter;

	private bool _loadingLevel;

	private IEnumerator _loadingLevelTimeourCoroutine;

	private Scene _currentMicroLevelScene;

	private string _currentMicroLevelSceneName;

	private string _nextMicroLevelSceneName;

	private GameObject _currentGameplayArea;

	private GameObject _dynamicSound;

	public Camera ScreenShotCamera;

	private GameObject screenShot;

	private float _waitTimeBeforeChangingScene = 0.4f;

	public UIWidget CrossPromoButtonContainer;

	private TRANSITION_STATE _transitionState;

	private bool _isMaxScore;

	public float _timeToStartHeartAnimation = 0.01f;

	public float _timeToFadeHeartPlusAnimation = 0.2f;

	public float _timeToMoveHeartAnimationWhileScaling = 0.2f;

	public float _timeToMoveHeartAnimation = 0.5f;

	public float _timeToExplodeHeartAnimation = 0.3f;

	public Vector3 _scaleHeart = new Vector3(3f, 3f, 3f);

	public GameObject particleToExplodeHeart;

	private TRANSITION_STATE TransitionState
	{
		get
		{
			return _transitionState;
		}
		set
		{
			_transitionState = value;
		}
	}

	private void Awake()
	{
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.EndNamed("scene.gui_micro.request_to_awake");
		int traceAwake = DL_LevelMakerStartupTrace.Begin("gui_micro.Awake");
#endif

		_currentMicroLevelSceneName = string.Empty;
		_nextMicroLevelSceneName = string.Empty;
		Instance = this;
		DownloadScenesInBackgroundManager.Instance.Stop();
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.LoadingManager.RegisterOnLevelLoadedEvent(LevelLoaded);
			ServiceLocator.Instance.LoadingManager.RegisterOnDownloadLevelFailed(ErrorDownloadingLevel);
			ServiceLocator.Instance.LoadingManager.RegisterOnLoadLevelFailed(ErrorLoadingLevel);
		}
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceAwake);
#endif
	}

	private void OnDestroy()
	{
		checkPointController.DestroyCheckPoints();
		if (ScreenShotController.IsValid)
		{
			ScreenShotController.Instance.Clear();
		}
		UnloadNextChallenge();
		UnloadUnusedTextures();
		DestroyAllCurrentLevelInfo(true);
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.LoadingManager.UnregisterOnLevelLoadedEvent(LevelLoaded);
			ServiceLocator.Instance.LoadingManager.UnRegisterOnDownloadLevelFailed(ErrorDownloadingLevel);
			ServiceLocator.Instance.LoadingManager.UnRegisterOnLoadLevelFailed(ErrorLoadingLevel);
		}
		Instance = null;
	}

	private void Start()
	{
#if UNITY_EDITOR
		int traceStart = DL_LevelMakerStartupTrace.Begin("gui_micro.Start");
#endif

		StartCoroutine(LoadDynamicSound(Resources.LoadAsync("DynamicSoundGroupLevel"), "DynamicSoundGroupLevel"));
		StartMicroSeries();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceStart);
#endif
	}

	private void UnloadUnusedTextures()
	{
		if (GoalTexture.mainTexture != null)
		{
			Resources.UnloadAsset(GoalTexture.mainTexture);
			GoalTexture.mainTexture = null;
		}
	}

	protected IEnumerator LoadDynamicSound(ResourceRequest request, string name)
	{
		while (!request.isDone)
		{
			yield return null;
		}
		if (request.asset != null)
		{
			_dynamicSound = UnityEngine.Object.Instantiate(request.asset) as GameObject;
			if (_dynamicSound != null)
			{
				_dynamicSound.name = name;
			}
		}
	}

	private void StartMicroSeries()
	{
		UserState.Instance.ResetCoinsIfNeeded();
		UserState.Instance.ResetMicroSerieTimerIfNeeded();
		checkPointController.DestroyCheckPoints();
		ParticlesNewRecord.SetActive(false);
		ParticlesConfetti.SetActive(false);
		if (GoalTexture != null)
		{
			GoalTexture.mainTexture = Resources.Load("GameTypes/ic-fastTrack") as Texture;
		}
		SharedDataDragon.Instance.GemsUsedInReviveFastTrack = 0;
		GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
		TransitionState = TRANSITION_STATE.NONE;
		Courtain.alpha = 0f;
		_timeCounter = 0f;
		ResultWidget.gameObject.SetActive(false);
		_heartsGameObject.SetActive(false);
#if UNITY_EDITOR
		// Level Maker Direct Play: skip QuickPlay ChallengeWidget / 2s WAITING / FADEIN chrome.
		// Jump straight into authentic level load (EditorLoadNativeLevel).
		if (DL_LevelMakerNativeSession.Active)
		{
			SceneContent.gameObject.SetActive(false);
			ChallengeWidget.gameObject.SetActive(false);
			ScreenShotController.Instance.DeletePolaroid();
			TransitionState = TRANSITION_STATE.SWAPPING;
			LoadingMicroChallengePhaseStart();
			return;
		}
#endif
		SceneContent.gameObject.SetActive(true);
		ChallengeWidget.gameObject.SetActive(true);
		TransitionState = TRANSITION_STATE.WAITING;
		ScreenShotController.Instance.DeletePolaroid();
		ServiceLocator.Instance.CrossPromotion.CreateButtonCrossPromo();
	}

	private void FadeInEnterState()
	{
		_timeCounter += Time.deltaTime;
		Courtain.alpha = Mathf.Lerp(0f, 1f, _timeCounter / 0.25f);
		if (_timeCounter > 0.25f)
		{
			TransitionState = TRANSITION_STATE.NONE;
			SceneContent.gameObject.SetActive(true);
			CleanUpAndTransitionToResultsScreen();
		}
	}

	private void FadeOutEnterState()
	{
		_timeCounter += Time.deltaTime;
		Courtain.alpha = Mathf.Lerp(1f, 0f, _timeCounter / 0.25f);
		if (_timeCounter > 0.25f)
		{
			TransitionState = TRANSITION_STATE.NONE;
		}
	}

	private void WaitingState()
	{
		_timeCounter += Time.deltaTime;
		if (_timeCounter > 2f)
		{
			TransitionState = TRANSITION_STATE.FADEIN;
			_timeCounter = 0f;
		}
	}

	private void FadeInState()
	{
		_timeCounter += Time.deltaTime;
		Courtain.alpha = Mathf.Lerp(0f, 1f, _timeCounter / 0.25f);
		if (_timeCounter > 0.25f)
		{
			TransitionState = TRANSITION_STATE.SWAPPING;
			LoadingMicroChallengePhaseStart();
		}
	}

	private void FadeOutState()
	{
		_timeCounter += Time.deltaTime;
		Courtain.alpha = Mathf.Lerp(1f, 0f, _timeCounter / 0.25f);
		if (_timeCounter > 0.25f)
		{
			TransitionState = TRANSITION_STATE.STARTLEVEL;
#if UNITY_EDITOR
			DL_LevelMakerStartupTrace.EndNamed("challenge.fade_out");
#endif
			if (GoalTexture.mainTexture != null)
			{
				Resources.UnloadAsset(GoalTexture.mainTexture);
				GoalTexture.mainTexture = null;
			}
		}
	}

	private void Update()
	{
		switch (TransitionState)
		{
		case TRANSITION_STATE.FADEINENTER:
			FadeInEnterState();
			break;
		case TRANSITION_STATE.FADEOUTENTER:
			FadeOutEnterState();
			break;
		case TRANSITION_STATE.WAITING:
			WaitingState();
			break;
		case TRANSITION_STATE.FADEIN:
			FadeInState();
			break;
		case TRANSITION_STATE.FADEOUT:
			FadeOutState();
			break;
		case TRANSITION_STATE.SWAPPING:
			break;
		}
	}

	private void LoadingMicroChallengePhaseStart()
	{
		ChallengeWidget.gameObject.SetActive(false);
		ResultWidget.gameObject.SetActive(false);
		_heartsGameObject.SetActive(false);
		if (!string.IsNullOrEmpty(_currentMicroLevelSceneName))
		{
			DestroyAllCurrentLevelInfo();
		}
		LoadNewMicroLevel();
	}

	private void LoadingMicroChallengeAfterLoadingLevel()
	{
		GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
#if UNITY_EDITOR
		int traceActivation = DL_LevelMakerStartupTrace.Begin("scene.native.root_activation", "runtime", "activation");
#endif
		ActivateMicroSeriesRoot(_currentMicroLevelScene);
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceActivation);
#endif
		SceneContent.gameObject.SetActive(false);
		StartCoroutine(PrototypeHelper.UnloadAssets(StartNextChallenge));
	}

	private void StartNextChallenge()
	{
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.Mark("challenge.start_next");
		DL_LevelMakerStartupTrace.Begin("challenge.fade_out", "runtime", "challenge_transition");
#endif

		TransitionState = TRANSITION_STATE.FADEOUT;
		_timeCounter = 0f;
		StartDownloadNextChallenge();
	}

	public void Transition()
	{
		GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
		TransitionState = TRANSITION_STATE.NONE;
		Courtain.alpha = 0f;
		_timeCounter = 0f;
		SceneContent.gameObject.SetActive(false);
		MicroSeriesUserState currentMicroSerie = UserState.Instance.GetCurrentMicroSerie();
		if (currentMicroSerie.IsCompleted() || currentMicroSerie.IsFailed())
		{
			TransitionState = TRANSITION_STATE.FADEINENTER;
			return;
		}
		ChallengeWidget.gameObject.SetActive(true);
		ResultWidget.gameObject.SetActive(false);
		_heartsGameObject.SetActive(false);
		TransitionState = TRANSITION_STATE.FADEIN;
	}

	public void InstantiateCurrentGamePlayArea(GameObject area)
	{
		if (_currentGameplayArea != null)
		{
			UnityEngine.Object.Destroy(_currentGameplayArea);
		}
		_currentGameplayArea = UnityEngine.Object.Instantiate(area);
		_currentGameplayArea.transform.position = area.transform.position;
		_currentGameplayArea.transform.parent = RootGamePlay;
		_currentGameplayArea.SetActive(true);
	}

	public void InstantiateEndLevelItem()
	{
		GameObject gameObject = GameObject.Find("SpawnEndLevel");
		if (gameObject != null)
		{
			Vector3 position = gameObject.transform.position;
			Quaternion rotation = gameObject.transform.rotation;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("FinalCoin", ResourcesFolderPathHelper.COINS)), position + Vector3.up * 1.75f, rotation) as GameObject;
			gameObject2.transform.parent = RootGamePlay;
		}
	}

	public void DestroyGamePlayElements()
	{
		if (!(RootGamePlay == null))
		{
			for (int i = 0; i < RootGamePlay.childCount; i++)
			{
				UnityEngine.Object.Destroy(RootGamePlay.GetChild(i).gameObject);
			}
		}
	}

	private static void ActivateMicroSeriesRoot(Scene scene)
	{
		if (!scene.IsValid())
		{
			return;
		}
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			for (int j = 0; j < rootGameObjects[i].transform.childCount; j++)
			{
				rootGameObjects[i].transform.GetChild(j).gameObject.SetActive(true);
			}
		}
	}

	private void UnloadAllGameScenes()
	{
		Scene sceneByName = UnityEngine.SceneManagement.SceneManager.GetSceneByName("GUIMicroSeriesScene");
		UnityEngine.SceneManagement.SceneManager.SetActiveScene(sceneByName);
		PrototypeHelper.NGUIUnloadSceneFix(sceneByName);
		UnityEngine.SceneManagement.SceneManager.UnloadScene(_currentMicroLevelSceneName);
	}

	private void DestroyAllCurrentLevelInfo(bool destroySound = false)
	{
		if (destroySound)
		{
			DestroyDynamicSound();
		}
		if (_currentMicroLevelScene.IsValid())
		{
			PrototypeHelper.DeactivateRootGameObjects(_currentMicroLevelScene);
			UnloadAllGameScenes();
			_currentMicroLevelSceneName = string.Empty;
		}
		DestroyGamePlayElements();
	}

	private void ErrorDownloadingLevel(string levelName)
	{
		ServiceLocator.Instance.Breadcrumbs.Log("Error Downloading Quick Play level: " + levelName);
		ForceExit();
	}

	private void ErrorLoadingLevel(string levelName)
	{
		ServiceLocator.Instance.Breadcrumbs.Log("Error Loading Quick Play level: " + levelName);
		ForceExit();
	}

	private void ForceExit()
	{
		if (GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			UserState.Instance.AddLives(1, true);
		}
		_loadingLevel = false;
		StopTimeoutCoroutine();
		SceneContent.gameObject.SetActive(true);
		CleanUpAndTransitionToResultsScreen();
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL_FAILED);
		}
	}

	private void CleanUpAndTransitionToResultsScreen()
	{
		UnloadNextChallenge();
		DestroyAllCurrentLevelInfo();
		StartCoroutine(PrototypeHelper.UnloadAssets(TransitionToResultsScreen));
	}

	private void TransitionToResultsScreen()
	{
		ChallengeWidget.gameObject.SetActive(false);
		ResultWidget.gameObject.SetActive(true);
		_heartsGameObject.SetActive(GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool);
		bool asBool = GameData.Instance.GetGlobalByKey("use_share_feature").AsBool;
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active)
		{
			// Reuse the authentic result widget and its existing replay/exit buttons.
			// Private authoring runs have no metagame heart charge or share service.
			_heartsGameObject.SetActive(false);
			asBool = false;
		}
#endif
		shareButton.SetActive(asBool);
		restartButton.SetActive(asBool);
		exitButton.SetActive(asBool);
		restartButtonNoShare.SetActive(!asBool);
		exitButtonNoShare.SetActive(!asBool);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(OnExit);
		}
		SetResultsLabels();
		UserState.Instance.ConsumeMicroSerie();
		TransitionState = TRANSITION_STATE.FADEOUTENTER;
		_timeCounter = 0f;
	}

	private void DestroyDynamicSound()
	{
		UnityEngine.Object.Destroy(_dynamicSound);
		_dynamicSound = null;
	}

	private void UnloadNextChallenge()
	{
		if (!string.IsNullOrEmpty(_nextMicroLevelSceneName))
		{
			DownloadManager.Instance.DisposeWWW(DownloadManager.Instance.AddBundleSuffix(_nextMicroLevelSceneName));
			_nextMicroLevelSceneName = string.Empty;
		}
	}

	private void SetResultsLabels()
	{
		MasterAudio.StopAllPlaylists();
		UIController.Instance.HideBlockScreen();
		UIController.Instance.HideTopBlockScreen();
		_isMaxScore = UserState.Instance.IsMaxScore;
		checkPointController.Init();
		if (_isMaxScore)
		{
			MasterAudio.PlaySoundAndForget("FTNewHighScore");
			ResultLabel.applyGradient = true;
			ResultLabel.SetKey("tid_free_wishing_well");
		}
		else
		{
			MasterAudio.PlaySoundAndForget("FTFinish");
			ResultLabel.applyGradient = false;
			ResultLabel.SetKey("tid_well_done");
		}
		ParticlesNewRecord.SetActive(_isMaxScore);
		ParticlesConfetti.SetActive(_isMaxScore);
		UserScore.Init(UserState.Instance.MicroSeriesMaxCoinsPerSession, _isMaxScore);
		InitUsersToBeat();
	}

	private void InitUsersToBeat()
	{
#if UNITY_EDITOR
		if (DL_LocalGameplayData.Active) { PlayersToBeat.SetActive(false); return; }
#endif
		if (GameData.Instance.RankingDeactivated() || GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS).Count < 3)
		{
			PlayersToBeat.SetActive(false);
			return;
		}
		RankingCellData info = GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS)[0];
		PlayerToBeat1.SetInfo(info);
		RankingCellData info2 = GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS)[1];
		PlayerToBeat2.SetInfo(info2);
		RankingCellData info3 = GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS)[2];
		PlayerToBeat3.SetInfo(info3);
	}

	private void LoadNewMicroLevel()
	{
#if UNITY_EDITOR
        if (DL_LevelMakerNativeSession.Active)
        {
            if (!_loadingLevel) StartCoroutine(EditorLoadNativeLevel());
            return;
        }
#endif
		if (_loadingLevel)
		{
			return;
		}
		_loadingLevel = true;
		MicroSeriesUserState currentMicroSerie = UserState.Instance.GetCurrentMicroSerie();
		if (currentMicroSerie != null)
		{
			LevelData currentLevelData = currentMicroSerie.GetCurrentLevelData();
			if (currentLevelData != null)
			{
				_currentMicroLevelSceneName = currentLevelData.SceneName;
				_loadingLevelTimeourCoroutine = LoadLevelTimeout();
				StartCoroutine(_loadingLevelTimeourCoroutine);
				ServiceLocator.Instance.LoadingManager.LoadLevelAdditiveAsync(_currentMicroLevelSceneName, false);
			}
			else
			{
				ForceExit();
			}
		}
		else
		{
			ForceExit();
		}
	}

	private IEnumerator LoadLevelTimeout()
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(60f));
		ServiceLocator.Instance.LoadingManager.StopDownload();
		ForceExit();
	}

	private void StartDownloadNextChallenge()
	{
#if UNITY_EDITOR
        // One-scene test: no original level bundle or next-level prefetch.
        if (DL_LevelMakerNativeSession.Active) return;
#endif
		MicroSeriesUserState currentMicroSerie = UserState.Instance.GetCurrentMicroSerie();
		LevelData nextLevelData = currentMicroSerie.GetNextLevelData();
		if (nextLevelData != null)
		{
			_nextMicroLevelSceneName = nextLevelData.SceneName;
			DownloadManager.Instance.StartDownload(DownloadManager.Instance.AddBundleSuffix(_nextMicroLevelSceneName));
		}
		else
		{
			ForceExit();
		}
	}

	public void OnReplay()
	{
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active)
		{
			UIController.Instance.UnRegisterBackButton();
			StartMicroSeries();
			return;
		}
#endif
		if (GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			if (UserState.Instance.HasNoLives)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(OnExit);
			}
			else
			{
				ReloadAndStart();
			}
		}
		else
		{
			ReloadAndStart(false);
		}
	}

	private void ReloadAndStart(bool showAnimation = true)
	{
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		StartCoroutine(onReplayClicked(showAnimation));
	}

	private IEnumerator onReplayClicked(bool showAnimation = true)
	{
		if (showAnimation && !GameData.Instance.HeartSpentOnFail)
		{
			HeartLivesTime heartLivesTime = _heartsGameObject.GetComponent<HeartLivesTime>();
			GameObject movingLife = heartLivesTime.GetHeartsForFade();
			yield return new WaitForSeconds(_timeToStartHeartAnimation);
			TweenAlpha.Begin(movingLife, _timeToFadeHeartPlusAnimation, 1f);
			yield return new WaitForSeconds(_timeToFadeHeartPlusAnimation);
			float _timeTowait = ((!(_timeToMoveHeartAnimationWhileScaling > 0f)) ? 0f : Mathf.Min(_timeToMoveHeartAnimationWhileScaling, _timeToMoveHeartAnimation));
			iTween.ScaleTo(movingLife, iTween.Hash("scale", _scaleHeart, "time", _timeToMoveHeartAnimation * 0.5f, "easetype", "linear", "looptype", "pingPong"));
			yield return new WaitForSeconds(_timeTowait);
			float _finalTimetoMove = _timeToMoveHeartAnimation - _timeTowait;
			Vector3 finalPosition = ((!GameData.Instance.GetGlobalByKey("use_share_feature").AsBool) ? restartButtonNoShare.transform.position : restartButton.transform.position);
			iTween.MoveTo(movingLife, iTween.Hash("position", finalPosition, "time", _finalTimetoMove, "islocal", false, "easetype", "linear"));
			yield return new WaitForSeconds(_finalTimetoMove);
			GameObject particle = UnityEngine.Object.Instantiate(particleToExplodeHeart);
			particle.transform.parent = movingLife.transform;
			particle.transform.ChangeLayerAndChildrens(movingLife.layer);
			particle.transform.localPosition = new Vector3(0f, 0f, -50f);
			particle.transform.localScale = new Vector3(1f, 1f, 1f);
			particle.transform.localRotation = Quaternion.identity;
			TweenAlpha.Begin(movingLife, 0.2f, 0f);
			UserState.Instance.LifeLost("QuickPlay");
			yield return new WaitForSeconds(_timeToExplodeHeartAnimation + _waitTimeBeforeChangingScene);
			if (particle != null)
			{
				UnityEngine.Object.Destroy(particle);
			}
			heartLivesTime.ReleaseHeartsForFade();
		}
		else if (GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			UserState.Instance.LifeLost("QuickPlay");
		}
		UIController.Instance.HideTopBlockScreen();
		StartMicroSeries();
	}

	public void ShareScreenShotFromButton()
	{
		ShareScreenShot(null, null);
	}

	public void ShareScreenShot(Action callback, Action failCallback)
	{
		ShareScreenShot(callback, failCallback, UserState.Instance.MicroSeriesMaxCoinsPerSession, UserState.Instance.MicroSeriesMaxCoins, _isMaxScore);
	}

	public void ShareScreenShot(Action callback, Action failCallback, int score, int maxScore, bool isMaxScore)
	{
		if (screenShot == null)
		{
			GameObject prefab = Resources.Load("GUIScreenShot") as GameObject;
			screenShot = NGUITools.AddChild(base.transform.parent.gameObject, prefab);
			if (screenShot != null)
			{
				screenShot.transform.ChangeLayerAndChildrens(DLUIController.GUILayerScreenshot);
			}
		}
		if (screenShot != null)
		{
			GUIScreenShot component = screenShot.GetComponent<GUIScreenShot>();
			if (component != null)
			{
				component.SetActionAfterShare(callback);
				component.SetActionAfterFailShare(failCallback);
				component.ComposeAndSaveFastTrack(uiRoot.gameObject, ScreenShotCamera, score, maxScore, isMaxScore);
				EventTrackerHelper.ShareScreenShot("FastTrack", 0, 0, score, isMaxScore, "FastTrack");
			}
		}
	}

	public void OnExit()
	{
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active)
		{
			DL_LevelMakerNativeSession.ReturnToEditing();
			return;
		}
#endif
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		TransitionScreenController.GoToInitScreen(true);
	}

	private void LevelLoaded(string levelName)
	{
		StopTimeoutCoroutine();
		if (GameData.Instance.IsLevelMicroChallenge(levelName) && levelName.Equals(_currentMicroLevelSceneName))
		{
			_currentMicroLevelScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(levelName);
			_loadingLevel = false;
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(UnityEngine.SceneManagement.SceneManager.GetSceneByName(_currentMicroLevelSceneName));
			LoadingMicroChallengeAfterLoadingLevel();
		}
	}

	private void StopTimeoutCoroutine()
	{
		if (_loadingLevelTimeourCoroutine != null)
		{
			StopCoroutine(_loadingLevelTimeourCoroutine);
			_loadingLevelTimeourCoroutine = null;
		}
	}
#if UNITY_EDITOR
    private IEnumerator EditorLoadNativeLevel()
    {
        _loadingLevel = true;
        // Unity 5.3 LoadSceneAsync takes a build-settings scene NAME, not an Assets/... path.
        // Passing the full path returns null and the level never appears.
        string scenePath = DL_LevelMakerNativeSession.ScenePath;
        _currentMicroLevelSceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
        UnityEngine.SceneManagement.Scene existing = UnityEngine.SceneManagement.SceneManager.GetSceneByName(_currentMicroLevelSceneName);
        if (existing.IsValid() && existing.isLoaded)
        {
            Debug.LogError("[Level Maker] Native level is already loaded. Stop Play and start a fresh test session.");
            _loadingLevel = false;
            yield break;
        }
        int traceLoad = DL_LevelMakerStartupTrace.Begin("scene.native.async_load", "runtime", "scene_load");
        AsyncOperation loading = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_currentMicroLevelSceneName, UnityEngine.SceneManagement.LoadSceneMode.Additive);
        if (loading == null)
        {
            DL_LevelMakerStartupTrace.End(traceLoad, false);
            Debug.LogError("[Level Maker] Failed to start native scene load '" + _currentMicroLevelSceneName + "' (from " + scenePath + "). Confirm Play level added it to Build Settings.");
            _loadingLevel = false;
            yield break;
        }
        yield return loading;
        DL_LevelMakerStartupTrace.Mark("scene.native.async_operation_completed");
        _currentMicroLevelScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(_currentMicroLevelSceneName);
        if (!_currentMicroLevelScene.IsValid() || !_currentMicroLevelScene.isLoaded)
        {
            DL_LevelMakerStartupTrace.End(traceLoad, false);
            Debug.LogError("[Level Maker] Native scene did not load. Inspect the Console; no original level bundle fallback is used.");
            _loadingLevel = false;
            yield break;
        }
        DL_LevelMakerStartupTrace.End(traceLoad);
        int traceActive = DL_LevelMakerStartupTrace.Begin("scene.native.set_active", "runtime", "activation");
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(_currentMicroLevelScene);
        DL_LevelMakerStartupTrace.End(traceActive);
        _loadingLevel = false;
        Debug.Log("[Level Maker] Loaded native scene; handing activation, SpawnPlayer, gameplay cloning, camera and HUD to original micro-challenge code.");
        LoadingMicroChallengeAfterLoadingLevel();
        // After Root/GAMEPLAY wake: force Diffuse on pink/unsupported mats (not a .unity load failure).
        DL_LevelMakerPlayVisuals.FixLoadedLevel(_currentMicroLevelScene);
        StartCoroutine(EditorFixVisualsAfterClone());
    }

    private IEnumerator EditorFixVisualsAfterClone()
    {
        // Gameplay area is cloned a moment later — fix again so platforms are not pink.
        yield return null;
        yield return null;
        DL_LevelMakerPlayVisuals.FixActiveScenes();
        yield return new WaitForSeconds(0.75f);
        DL_LevelMakerPlayVisuals.FixActiveScenes();
    }
#endif

}
