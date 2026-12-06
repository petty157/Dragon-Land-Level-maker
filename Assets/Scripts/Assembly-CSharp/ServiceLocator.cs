using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using DarkTonic.MasterAudio;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Crash;
using SocialPoint.Events;
using SocialPoint.IO;
using SocialPoint.Login;
using SocialPoint.Network;
using SocialPoint.Purchase;
using SocialPoint.QualityStats;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

public partial class ServiceLocator : MonoBehaviour
{
	public static string PlayerPrefVersionKey = "ActualVersionTimestamp";

	private static ServiceLocator _instance;

	public bool CommandErrorFlag;

	private bool _loaded;

	private bool _goToBackgroundTSRestart;

	private long _goToBackgroundTS;

	private long _goToBackgroundTSOffset;

	public static ServiceLocator Instance
	{
		get
		{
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

	public HttpConnectionManager HttpManager { get; private set; }

	public DLLocalizationManager LocalizationManager { get; private set; }

	public IHttpClient HttpClient { get; private set; }

	public UserAgreementService UserAgreementService { get; private set; }

	public IAttrStorage Storage { get; private set; }

	public IAppEvents AppEvents { get; private set; }

	public BaseCrashReporter CrashReporter { get; private set; }

	public BreadcrumbManager Breadcrumbs { get; private set; }

	public DLNotificationManager Notification { get; private set; }

	public CommandQueue CommandQueue { get; private set; }

	public SocialPointEventTracker EventTracker { get; private set; }

	public SocialPointPurchaseStore PurchaseStore { get; private set; }

	public DLCrossPromotionManager CrossPromotion { get; private set; }

	public DLVideoAdManager VideoAdMgr { get; private set; }

	public SocialPictureReferenceDownload SocialPictureReference { get; private set; }

	public SocialPointQualityStats QualityStats { get; private set; }

	public BaseLoadingManager LoadingManager { get; private set; }

	public InGameGUIControllersSpawner InGameGUIControllersSpawner { get; private set; }

	public bool GameLoaded { get; private set; }

	public bool FirstTimeLoadedLobby { get; set; }

	public void ForceInit()
	{
		_loaded = true;
		if (_instance == null)
		{
			_instance = this;
		}
		InitBasicComponents();
		InitBaseLoadingManager();
		InitCommandQueue();
		InitPurchaseStore();
		InitLocalizationManager();
		IniNotificationManager();
		InitCrossPromo();
		InitQualityStats();
		InitSocialPicture();
		InitAdManager();
		InitBaseLoadingManager();
		InitInGameGUIControllersSpawner();
		FinishLoadingComponents();
	}

	private void InitBasicComponents()
	{
#if UNITY_EDITOR
		int traceInitRandomUtils = DL_LevelMakerStartupTrace.Begin("service.basic.InitRandomUtils");
#endif
		InitRandomUtils();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceInitRandomUtils);
#endif
#if UNITY_EDITOR
		int traceInitPathManager = DL_LevelMakerStartupTrace.Begin("service.basic.InitPathManager");
#endif
		InitPathManager();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceInitPathManager);
#endif
#if UNITY_EDITOR
		int traceInitAttrStorage = DL_LevelMakerStartupTrace.Begin("service.basic.InitAttrStorage");
#endif
		InitAttrStorage();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceInitAttrStorage);
#endif
#if UNITY_EDITOR
		int traceInitAppEvents = DL_LevelMakerStartupTrace.Begin("service.basic.InitAppEvents");
#endif
		InitAppEvents();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceInitAppEvents);
#endif
#if UNITY_EDITOR
		int traceInitCurl = DL_LevelMakerStartupTrace.Begin("service.basic.InitCurl");
#endif
		InitCurl();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceInitCurl);
#endif
#if UNITY_EDITOR
		int traceInitCrashReporter = DL_LevelMakerStartupTrace.Begin("service.basic.InitCrashReporter");
#endif
		InitCrashReporter();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceInitCrashReporter);
#endif
#if UNITY_EDITOR
		int traceInitEventTracker = DL_LevelMakerStartupTrace.Begin("service.basic.InitEventTracker");
#endif
		InitEventTracker();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceInitEventTracker);
#endif
#if UNITY_EDITOR
		int traceInitHttpConnectionManager = DL_LevelMakerStartupTrace.Begin("service.basic.InitHttpConnectionManager");
#endif
		InitHttpConnectionManager();
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceInitHttpConnectionManager);
#endif
	}

	private static void InitRandomUtils()
	{
		RandomUtils.Init(GlobalAppData.DeviceUid);
	}

	private static void InitPathManager()
	{
		PathsManager.Init();
	}

	private void InitAttrStorage()
	{
		Storage = new TransitionAttrStorage(new PlayerPrefsAttrStorage(), new PersistentAttrStorage(GlobalAppData.DeviceUid, string.Empty));
	}

	private void InitCurl()
	{
#if UNITY_EDITOR || DL_PC_RESTORE
		// PC restore only. Android player keeps authentic CurlHttpClient.
		HttpsTlsBootstrap.EnsureTls12ForDotNet();
		HttpClient = new QualityStatsHttpClient(new WwwHttpClient(this));
#else
		CurlHttpClient curlHttpClient = new CurlHttpClient(this);
		curlHttpClient.AppEvents = AppEvents;
		curlHttpClient.Config = "dragonland";
		HttpClient = curlHttpClient;
		HttpClient = new QualityStatsHttpClient(HttpClient);
#endif
	}

	private void InitLocalizationManager()
	{
		LocalizationManager = new DLLocalizationManager(HttpClient, GlobalAppData.DeviceInfo.AppInfo);
		LocalizationManager.Location.ProjectId = "dl";
		LocalizationManager.Location.EnvironmentId = "prod";
		LocalizationManager.Location.SecretKey = "";
		LocalizationManager.InitializeCurrentLanguage();
		LocalizationManager.Load();
		LocalizationManager.SetSupportedLanguagesNameList();
	}

	private void InitAppEvents()
	{
		AppEvents = new SocialPointAppEvents();
		AppEvents.RegisterGameWasLoaded(0, OnGameWasLoaded);
		AppEvents.RegisterWillGoBackground(25, OnAppWillGoBackground);
		AppEvents.WasOnBackground += OnWasOnBackground;
	}

	private void InitHttpConnectionManager()
	{
		UserAgreementService = new UserAgreementService();
		HttpManager = new HttpConnectionManager(this, HttpClient, UserAgreementService, Storage, AppEvents, EventTracker);
		HttpManager.NewLinkAcceptedEvent += OnNewLinkAccepted;
		HttpManager.RegisterToLoginNewUserEvent(OnLoginNewUserDelegate);
		HttpManager.SPLogin.TrackEvent = EventTracker.TrackSystemEvent;
		CrashReporter.RequestSetup = HttpManager.SPLogin.SetupHttpRequest;
		CrashReporter.GetUserId = () => HttpManager.SPLogin.UserId;
		EventTracker.RequestSetup = HttpManager.SPLogin.SetupHttpRequest;
		EventTrackerHelper.GenerateLoginStepSessionUID();
		EventTrackerHelper.LoginStep("1000");
	}

	private void InitCommandQueue()
	{
		CommandQueue = new CommandQueue(this, HttpClient);
		CommandQueue.CommandError += CommandHelper.OnCommandQueueCommandError;
		CommandQueue.GeneralError += CommandHelper.OnCommandQueueGeneralError;
		CommandQueue.ResponseReceive += CommandHelper.OnCommandQueueResponseReceive;
		CommandQueue.ResponseAttrReceive += CommandHelper.OnCommandQueueResponseAttrReceive;
		CommandQueue.SyncChange += CommandHelper.OnCommandQueueSyncChange;
		CommandQueue.RequestSetup = HttpManager.SPLogin.SetupHttpRequest;
		CommandQueue.AutoSyncEnabled = false;
#if UNITY_EDITOR
		// AutoSyncEnabled only disables user-state serialization, not periodic pings.
		// Keep the local queue but do not start its online/background send loop.
		if (!DL_LevelMakerNativeSession.Active)
#endif
		CommandQueue.AppEvents = AppEvents;
		CommandQueue.TrackEvent = EventTracker.TrackSystemEvent;
		EventTracker.CommandQueue = CommandQueue;
	}

	private void InitEventTracker()
	{
		EventTracker = new SocialPointEventTracker(this, false);
		EventTracker.HttpClient = HttpClient;
		EventTracker.DeviceInfo = GlobalAppData.DeviceInfo;
		EventTracker.AppEvents = AppEvents;
		EventTracker.Start();
		CrashReporter.TrackEvent = EventTracker.TrackSystemEvent;
	}

	private void InitPurchaseStore()
	{
		PurchaseStore = new SocialPointPurchaseStore(HttpClient, CommandQueue);
		PurchaseStore.PurchaseCompleted = InAppPurchaseHelper.OnPurchaseCompleted;
		PurchaseStore.ProductsUpdated += InAppPurchaseHelper.OnPurchaseStoreProductsUpdated;
		PurchaseStore.PurchaseUpdated += InAppPurchaseHelper.OnPurchaseUpdated;
		PurchaseStore.RequestSetup = HttpManager.SPLogin.SetupHttpRequest;
		PurchaseStore.GetUserId = HttpManager.GetUserId;
		PurchaseStore.TrackEvent = EventTracker.TrackSystemEvent;
	}

	private void InitCrashReporter()
	{
		Breadcrumbs = new BreadcrumbManager();
		CrashReporter = new SocialPointCrashReporter(this, HttpClient, GlobalAppData.DeviceInfo, Breadcrumbs);
#if UNITY_EDITOR
		// Its GameWasLoaded subscription enables uploads of stored exceptions/crashes.
		// Keep the manager/breadcrumb dependencies, without starting that online service.
		if (!DL_LevelMakerNativeSession.Active)
#endif
		CrashReporter.AppEvents = AppEvents;
		CrashReporter.ErrorLogActive = false;
	}

	private void InitBaseLoadingManager()
	{
		LoadingManager = base.gameObject.AddComponent<BaseLoadingManager>();
		LoadingManager.Breadcrumbs = Breadcrumbs;
	}

	private void InitInGameGUIControllersSpawner()
	{
		InGameGUIControllersSpawner = (UnityEngine.Object.Instantiate(Resources.Load("InGameGUIControllersSpawner")) as GameObject).GetComponent<InGameGUIControllersSpawner>();
		InGameGUIControllersSpawner.transform.SetParent(base.transform);
	}

	private void InitCrossPromo()
	{
		CrossPromotion = new DLCrossPromotionManager(this, AppEvents, EventTracker);
		HttpManager.SPLogin.HttpRequestEvent += CrossPromotion.OnLoginHttpRequest;
		HttpManager.SPLogin.Language = LocalizationManager.CurrentLanguage;
		HttpManager.SPLogin.NewGenericDataEvent += CrossPromotion.ParseCrossPromo;
	}

	private void InitSocialPicture()
	{
		SocialPictureReference = new SocialPictureReferenceDownload();
	}

	private void InitAdManager()
	{
		VideoAdMgr = base.gameObject.AddComponent<DLVideoAdManager>();
	}

	private void Login()
	{
		EventTrackerHelper.LoginStep("1002");
#if UNITY_EDITOR
		// Level Maker: no external server. Load baked gamedata + local user, then continue.
		if (DL_LevelMakerOfflineBootstrap.ShouldUse)
		{
			if (DL_LevelMakerOfflineBootstrap.TryApply())
				return;
			Debug.LogError("[ServiceLocator] Level Maker offline boot failed — refusing network login (no 5192 dependency).");
			return;
		}
#endif
		HttpManager.Login();
	}

	private void SwitchToLoginScene()
	{
#if UNITY_EDITOR
        if (DL_LevelMakerNativeSession.Active) return;
#endif
		GC.Collect();
		LoadingManager.LoadLevel("LoginScene");
	}

	private static void FinishLoadingComponents()
	{
		EventTrackerHelper.LoginStep("1001");
	}

	private static void InitControlInput()
	{
		UnityEngine.Object.Instantiate(Resources.Load("InputControlManager"));
	}

	private void Awake()
	{
#if UNITY_EDITOR
		int traceAwake = DL_LevelMakerStartupTrace.Begin("service_locator.Awake");
#endif

		InitControlInput();
		MasterAudio.Instance.disableLogging = true;
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceAwake);
#endif
	}

	private void InitQualityStats()
	{
		QualityStats = new SocialPointQualityStats(GlobalAppData.DeviceInfo, AppEvents);
		QualityStats.TrackEvent = EventTracker.TrackSystemEvent;
		QualityStatsHttpClient qualityStatsHttpClient = HttpClient as QualityStatsHttpClient;
		if (qualityStatsHttpClient != null)
		{
			QualityStats.AddQualityStatsHttpClient(qualityStatsHttpClient);
		}
	}

	private void Start()
	{
        if (DL_LevelMakerReleaseSafety.AuthoringOnly)
        {
#if UNITY_EDITOR
            if (DL_LocalGameplayData.Active) { StartReducedForLevelMaker(); return; }
            Debug.LogError("[Level Maker] Use Play Level in the Level Maker window. Account login and ordinary client startup are disabled.");
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Debug.LogError("[Level Maker] This is an Editor authoring project. Standalone game clients are not supported.");
            enabled = false;
#endif
            return;
        }
#if UNITY_EDITOR
		if (DL_LocalGameplayData.Active) { StartReducedForLevelMaker(); return; }
#endif
#if UNITY_EDITOR
		int traceStart = DL_LevelMakerStartupTrace.Begin("service_locator.Start");
#endif

		if (!_loaded)
		{
			if (_instance == null)
			{
				_instance = this;
			}
			List<Action> list = new List<Action>();
			list.Add(InitBasicComponents);
			list.Add(InitBaseLoadingManager);
			list.Add(InitCommandQueue);
			list.Add(InitPurchaseStore);
			list.Add(InitLocalizationManager);
			list.Add(IniNotificationManager);
			list.Add(InitCrossPromo);
			list.Add(InitQualityStats);
			list.Add(InitSocialPicture);
			list.Add(InitAdManager);
			list.Add(InitInGameGUIControllersSpawner);
			list.Add(FinishLoadingComponents);
			list.Add(Login);
			list.Add(SwitchToLoginScene);
			StartCoroutine(OnDispatchLoadingCallbacks(list));
			PrototypeHelper.AddPerformanceInfo();
		}
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceStart);
#endif
	}

	private void IniNotificationManager()
	{
		Notification = new DLNotificationManager(this, AppEvents, CommandQueue);
	}

	public void OnDispatchGameWasLoaded(Action act)
	{
		StartCoroutine(OnDispatchGameWasLoadedCoroutine(act));
	}

	private IEnumerator OnDispatchGameWasLoadedCoroutine(Action act)
	{
#if UNITY_EDITOR
		int traceYield = DL_LevelMakerStartupTrace.Begin("game_was_loaded.deferred_frame", "runtime", "event_dispatch");
#endif
		yield return null;
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceYield);
#endif
		act();
	}

	private IEnumerator OnDispatchLoadingCallbacks(List<Action> callbacks)
	{
#if UNITY_EDITOR
		int traceFlow = DL_LevelMakerStartupTrace.Begin("service.callback_dispatch", "runtime", "coroutine");
#endif
		foreach (Action callback in callbacks)
		{
#if UNITY_EDITOR
			int traceCallback = DL_LevelMakerStartupTrace.BeginCallback(callback, traceFlow, false);
#endif
			if (callback != null)
			{
				try
				{
					callback();
				}
				catch (Exception ex)
				{
#if UNITY_EDITOR
					DL_LevelMakerStartupTrace.End(traceCallback, false);
#endif

					Debug.LogWarning("[ServiceLocator] OnDispatchLoadingCallbacks exception caught: " + ex.Message);
				}
			}
#if UNITY_EDITOR
			DL_LevelMakerStartupTrace.End(traceCallback);
			int traceYield = DL_LevelMakerStartupTrace.BeginCallback(callback, traceFlow, true);
#endif
			yield return null;
#if UNITY_EDITOR
			DL_LevelMakerStartupTrace.End(traceYield);
#endif
		}
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceFlow);
#endif
	}

	private void OnGameWasLoaded()
	{
#if UNITY_EDITOR
		if (DL_LocalGameplayData.Active) { OnPrivateGameWasLoaded(); return; }
#endif
#if UNITY_EDITOR
		int traceLoaded = DL_LevelMakerStartupTrace.Begin("service.game_was_loaded_handler");
#endif

		try { EventTrackerHelper.LoginStep("1003"); } catch (Exception) {}
		try { InitializeBackendConfig(); } catch (Exception) {}
		try { InitializeStore(); } catch (Exception) {}
		try { InitRemoteNotifications(); } catch (Exception) {}
		try { InitBackButton(); } catch (Exception) {}
		FirstTimeLoadedLobby = true;
		try
		{
			List<Action> list = new List<Action>();
			list.Add(UserState.Instance.LoadDragonReference);
			list.Add(InitializeVideoAdManager);
			StartCoroutine(OnDispatchLoadingCallbacks(list));
		}
		catch (Exception) {}
		if (HttpManager.IsLoggedIn && Breadcrumbs != null)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Breadcrumbs.Log(stringBuilder.AppendFormat("UserID: {0}", HttpManager.UserId).ToString());
				stringBuilder.Length = 0;
				Breadcrumbs.Log(stringBuilder.AppendFormat("SessionID: {0}", HttpManager.SessionID).ToString());
			}
			catch (Exception) {}
		}
		GameLoaded = true;
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.Mark("service.game_loaded_flag_set");
#endif
		Debug.Log("[ServiceLocator] OnGameWasLoaded: GameLoaded set to TRUE.");
		try
		{
			AdminController adminController = SharedDataDragon.Instance.adminController;
			if (adminController == null)
			{
#if UNITY_EDITOR
				DL_LevelMakerStartupTrace.Mark("admin.scene_load_requested");
#endif
				Instance.LoadingManager.LoadLevelAdditive("GUIAdminPanel");
			}
		}
		catch (Exception) {}
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceLoaded);
#endif
	}

	private void OnAppWillGoBackground()
	{
		_goToBackgroundTS = TimeUtils.Timestamp;
	}

	private void OnWasOnBackground()
	{
		if (GameLoaded && _goToBackgroundTSRestart && (_goToBackgroundTS > TimeUtils.Timestamp || _goToBackgroundTS + _goToBackgroundTSOffset < TimeUtils.Timestamp))
		{
			RestartApp();
		}
	}

	private void InitBackButton()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
	}

	private void InitializeStore()
	{
		PurchaseStore.SetUseAppReceipt(GameData.Instance.GetGlobalBackendByKey("use_app_receipt").AsBool);
		if (!PurchaseStore.HasProductsLoaded)
		{
			PurchaseStore.LoadProducts(GameData.Instance.GetIAPIds());
		}
	}

	private void InitializeBackendConfig()
	{
		CommandQueue.SetConfigValues(GameData.Instance.GetGlobalBackendByKey("commands_interval", CommandQueue.SendInterval.ToString()).AsInt, GameData.Instance.GetGlobalBackendByKey("commands_request_timeout", CommandQueue.Timeout.ToString()).AsFloat);
		EventTracker.SetConfigValues(GameData.Instance.GetGlobalBackendByKey("tracks_interval", EventTracker.SendInterval.ToString()).AsInt, GameData.Instance.GetGlobalBackendByKey("tracks_request_timeout", EventTracker.Timeout.ToString()).AsFloat);
		EventTrackerHelper.SetPrefLoginStepSendUrgent(GameData.Instance.GetGlobalBackendByKey("send_login_step_as_urgent", "true").AsString);
		_goToBackgroundTSOffset = GameData.Instance.GetGlobalBackendByKey("background_session_timeout", "86400").AsLong;
		_goToBackgroundTSRestart = GameData.Instance.GetGlobalBackendByKey("background_session_timeout_enabled", "false").AsBool;
	}

	private void InitializeVideoAdManager()
	{
#if !UNITY_EDITOR
		try
		{
			if (!VideoAdMgr.IsSDKLoaded)
			{
				bool enable = false;
				try
				{
					var adsData = GameData.Instance != null ? GameData.Instance.GetVideoAdsData() : null;
					if (adsData != null)
					{
						enable = adsData.Enable;
					}
				}
				catch (Exception) {}
				string userId = (HttpManager.SPLogin != null) ? HttpManager.SPLogin.UserId.ToString() : "1234567";
				VideoAdMgr.Init(false, false, enable, "39905", userId, "c4bd0e1948fb8f1f2d8df2e6b8723fda");
				UserState.LifeLostEvent += VideoAdMgr.UserStateLifeLost;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[ServiceLocator] VideoAdMgr.Init exception: " + ex.Message);
		}
#else
		Debug.Log("[ServiceLocator] Skipping Fyber VideoAdMgr.Init in Unity Editor to avoid DontDestroyOnLoad crash.");
#endif
	}

	private void InitRemoteNotifications()
	{
		Notification.RegisterForRemote();
	}

	public void OnLoginNewUserDelegate(Attr data)
	{
		if (HttpManager.SPLogin.GenericData != null)
		{
			PlayerPrefs.SetString("user_importance", HttpManager.SPLogin.GenericData.UserImportance);
		}
	}

	private void OnNewLinkAccepted()
	{
		OnLinkCommandQueue();
		OnLinkAnalytics();
	}

	private void OnLinkCommandQueue()
	{
		CommandQueue.Send();
		CommandQueue.Reset();
		CommandQueue.Stop();
	}

	private void OnLinkAnalytics()
	{
		EventTracker.Send();
		EventTracker.Reset();
		EventTracker.Stop();
	}

	public void AllowSync(bool enable)
	{
		UserState.SyncEnabled = enable;
	}

	private void OnDestroy()
	{
		try
		{
			StopLocalizationManager();
			if (HttpManager != null)
				HttpManager.UnRegisterToLoginNewUserEvent(OnLoginNewUserDelegate);
		}
		catch (System.Exception)
		{
		}
	}

	private void StopLocalizationManager()
	{
		if (LocalizationManager != null)
		{
			LocalizationManager.Dispose();
			LocalizationManager = null;
		}
	}

	public void OnCommandError(PopUpEffectInformation.TypeInformation info = PopUpEffectInformation.TypeInformation.NoConnectionToServer)
	{
		CommandErrorFlag = true;
		TutorialManager.Instance.CancelTutorial();
		ExternalPlatformPopupManager.Instance.CommandErrorResult += OnPressOkCommandResponse;
		CommandQueue.Stop();
		EventTracker.Stop();
		ExternalPlatformPopupManager.Instance.ShowPopUpConnection(info);
	}

	private void OnPressOkCommandResponse(object sender, CommandErrorResult commandResult)
	{
		ExternalPlatformPopupManager.Instance.CommandErrorResult -= OnPressOkCommandResponse;
		RestartApp();
	}

	public void RestartApp()
	{
#if UNITY_EDITOR
        if (DL_LevelMakerNativeSession.Active)
        {
            Debug.LogError("[Level Maker] The game requested a session restart. Returning to editing instead of opening LoginScene. Check the preceding connection error.");
            UnityEditor.EditorApplication.isPlaying = false;
            return;
        }
#endif
		if (GameLoaded)
		{
			TutorialManager.Instance.CancelTutorial();
			CommandQueue.Stop();
			CommandQueue.Reset();
			EventTracker.Stop();
			EventTracker.Reset();
			HttpManager.Reset();
			CrossPromotion.OnGameWillRestart();
			HttpManager.Login();
			Reset();
			LoadingManager.LoadLevel("LoginScene");
			CommandErrorFlag = false;
			GameLoaded = false;
		}
	}

	public void Reset()
	{
		GameData.Instance.GameMode = GAMEMODE.NONE;
		SharedDataDragon.Instance.Reset();
		Time.timeScale = 1f;
	}

	public void LoadInitScreen(bool reset = false)
	{
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active)
		{
			Debug.Log("[ServiceLocator] LoadInitScreen skipped — Level Maker Direct Play.");
			return;
		}
#endif
		GameLoaded = true;
		if (reset)
		{
			Reset();
		}
		try
		{
			if (GameData.Instance != null && GameData.IsCampaignMode(GameData.Instance.GameMode))
			{
				CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
				if (currentCampaign != null && TextureReferenceController.Instance != null && DownloadManager.Instance != null)
				{
					TextureReferenceController.Instance.DownloadTexture(DownloadManager.Instance.GetDefinititionImage(currentCampaign.Image));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[ServiceLocator] LoadInitScreen campaign texture warning: " + ex.Message);
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
		Debug.Log("[ServiceLocator] LoadingLevel InitScreen now...");
		LoadingManager.LoadLevel("InitScreen");
	}
}
