using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Events;
using SocialPoint.Login;
using SocialPoint.Network;
using SocialPoint.Social;
using SocialPoint.Utils;
using UnityEngine;

public class HttpConnectionManager
{
	public delegate void LoginResponse();

	public delegate void LoginErrorResponse(Attr data);

	public delegate void NewLinkAccepted();

	private const string loginDataKey = "login_data";

	private const string gameDataKey = "game_data";

	private const string userDataKey = "user";

	private const string configDataKey = "config";

	private const string inboxDataKey = "inbox";

	private const string userDDataKey = "user_data";

	private const string sessionIdKey = "session_id";

	private const string sessionCountKey = "session_count";

	private const string dailyBonusuuidKey = "uuid";

	private const string dailyBonusProcessedKey = "processed";

	private const string dailyBonusRewardKey = "reward";

	private const string dailyBonusKey = "daily_bonus";

	private const string tournamentKey = "tournament";

	private const string timeStampKey = "ts";

	private const string sessionTimeExpireKey = "expire";

	private const string leaderboardStars = "dragon_land_leaderboard";

	private const string environmentPrefKey = "pref_environment_sps_v2";

	private const string proxyPrefKey = "pref_proxy";

	private const float _loginRetryTimer = 30f;

	private const int _loginRetryMax = 5;

	private static HttpConnectionManager _instance;

	private MonoBehaviour _monoBehaviour;

	private SocialPointLogin _login;

	private IHttpClient _httpClient;

	private UserAgreementService _userAgreementService;

	private IAttrStorage _storage;

	private IFacebook _facebook;

	private IAppEvents _appEvents;

	private ILink _linkGameCenter;

	private IGameCenter _gameCenter;

	private ILink _linkGooglePlay;

	private IGoogle _googlePlay;

	private bool _loginProcessing;

	private bool _loginRequired = true;

	private bool _isLinkLogin;

	private ILink _linkFacebook;

	private int _loginRetries;

	private LoginConfirmBackLinkDelegate confirmLinkDelegate;

	private string _baseUrl;

	private List<string> _environments;

	private string _proxy;

	private Action<string> _queryInboxCallback;

	private Action _callbackSocialEvent;

	private Action _callbackSocialEventError;

	private Action<bool, List<string>> _usernameCallback;

	public static HttpConnectionManager Instance
	{
		get
		{
			return _instance;
		}
	}

	public ILink LinkFacebook
	{
		get
		{
			return _linkFacebook;
		}
	}

	public SocialPointLogin SPLogin
	{
		get
		{
			return _login;
		}
	}

	public bool TroubleLogin { get; private set; }

	public bool ForceUpgradeNeeded { get; private set; }

	public bool CustomerSupportNeeded { get; private set; }

	public bool RecommendUpgradeNeeded { get; set; }

	public bool MaintenanceNeeded { get; set; }

	public bool WelcomeBackPackNeeded { get; set; }

	public List<DailybonusData> DailyRewards { get; private set; }

	private TrackingSessionData _sessionData { get; set; }

	public bool LastResponseIsConnectionError { get; private set; }

	public bool IsLoggedIn
	{
		get
		{
			return _sessionData.IsValidSession;
		}
	}

#if UNITY_EDITOR
	/// <summary>Level Maker Direct Play only — local session so menus do not wait on network login.</summary>
	public void LevelMakerMarkLocalSession()
	{
		_loginProcessing = false;
		TroubleLogin = false;
		if (_sessionData == null) _sessionData = new TrackingSessionData();
		_sessionData.StartSession("levelmaker-local", TimeEx.GetTimeStamp(), 86400 * 7);
	}
#endif

	public ulong UserId
	{
		get
		{
			return _login.UserId;
		}
	}

	public string SessionID
	{
		get
		{
			return _sessionData.SessionId;
		}
	}

	public event LoginResponse LoginResponseEvent;

	public event LoginErrorResponse LoginErrorResponseEvent;

	public event NewLinkAccepted NewLinkAcceptedEvent;

	public event NewLinkAccepted GameCenterLinkAcceptedEvent;

	public event NewLinkAccepted FacebookLinkAcceptedEvent;

	public event NewLinkAccepted GooglePlayLinkAcceptedEvent;

	public HttpConnectionManager(MonoBehaviour monoBehaviour, IHttpClient httpClient, UserAgreementService userAgreementService, IAttrStorage storage, IAppEvents appEvents, IEventTracker eventTracker)
	{
		_instance = this;
		_monoBehaviour = monoBehaviour;
		_httpClient = httpClient;
		_userAgreementService = userAgreementService;
		_storage = storage;
		_appEvents = appEvents;
		_loginRetries = 0;
		PrepareEnvironments();
		GameObject gameObject = new GameObject("HttpConnectionManager")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		SetupLogin();
		SetupSocial(gameObject, eventTracker);
		SetupProxy();
		_sessionData = new TrackingSessionData();
		appEvents.OpenedFromSource += OnAppEventsSource;
	}

	private void SetLinkLogin(bool value)
	{
		_isLinkLogin = value;
	}

	private void SetupSocial(GameObject gameObject, IEventTracker eventTracker)
	{
		SetupFacebook(gameObject, eventTracker);
		SetupGameCenter(gameObject, eventTracker);
		SetupGooglePlay(gameObject, eventTracker);
	}

	private void SetupProxy()
	{
		_proxy = PlayerPrefs.GetString("pref_proxy");
		Uri proxy = GlobalAppData.DeviceInfo.NetworkInfo.Proxy;
		if (proxy != null)
		{
			_proxy = proxy.ToString();
		}
		_httpClient.RequestSetup += delegate(HttpRequest req)
		{
			if (req.Proxy == null && !string.IsNullOrEmpty(_proxy))
			{
				req.Proxy = _proxy;
			}
		};
	}

	private void SetupFacebook(GameObject gameObject, IEventTracker eventTracker)
	{
		_facebook = new PlatformFacebook(gameObject.AddComponent<MonoBehaviour>());
		_facebook.LoginPermissions.Add("public_profile");
		_facebook.LoginPermissions.Add("email");
		_facebook.LoginPermissions.Add("user_friends");
		_facebook.TrackEvent += eventTracker.TrackSystemEvent;
		_linkFacebook = new FacebookLink(_facebook);
		_linkFacebook.AddStateChangeDelegate(FacebookStateChangeDelegate);
	}

	private void SetupGameCenter(GameObject gameObject, IEventTracker eventTracker)
	{
	}

	private void SetupGooglePlay(GameObject gameObject, IEventTracker eventTracker)
	{
		_googlePlay = gameObject.AddComponent<UnityGoogle>();
		_googlePlay.TrackEvent += eventTracker.TrackSystemEvent;
		_linkGooglePlay = new GooglePlayLink(_googlePlay, true);
		_linkGooglePlay.AddStateChangeDelegate(GooglePlayStateChangeDelegate);
	}

	private void PrepareEnvironments()
	{
		HttpsTlsBootstrap.ForceHttpsPrefs();
		_environments = new List<string>();
		_environments.Add("http://127.0.0.1:8080/RHJhZ29uTGFuZA/api/v3/");
		_environments.Add("https://dev.socialslopgames.com/RHJhZ29uTGFuZA/api/v3/");
		if (PlayerPrefs.HasKey("pref_environment_sps_v2"))
		{
			SetupBaseUrl(PlayerPrefs.GetString("pref_environment_sps_v2"));
		}
		else
		{
			SetupBaseUrl(_environments[0]);
		}
	}

	public void RegisterToLoginNewUserEvent(LoginNewUserDelegate eventToRegister)
	{
		_login.NewUserEvent += eventToRegister;
	}

	public void UnRegisterToLoginNewUserEvent(LoginNewUserDelegate eventToUnRegister)
	{
		_login.NewUserEvent -= eventToUnRegister;
	}

	private void SetupBaseUrl(string url)
	{
		PlayerPrefs.SetString("pref_environment_sps_v2", url);
		_baseUrl = url;
	}

	private string GetQueryUrl()
	{
		return _login.GetUrl("query");
	}

	private void SetupQueryRequest(HttpRequest req)
	{
		_login.SetupSessionParameter(req);
	}

	private void SetupLogin()
	{
		_login = new SocialPointLogin(_httpClient, _userAgreementService, _baseUrl);
		_login.Timeout = 120f;
		_login.DeviceInfo = GlobalAppData.DeviceInfo;
		_login.Storage = _storage;
		_login.ForceLoadUserId();
		_login.NewUserEvent += OnNewUserEvent;
		_login.UpdateUserEvent += OnUpdateUserEvent;
		_login.NewLinkBeforeFriendsEvent += OnNewLinkEvent;
		_login.NewLinkAfterFriendsEvent += OnNewLinkEventAfterFriends;
		_login.ConfirmLinkEvent += OnConfirmLinkEvent;
		_login.ErrorEvent += OnLoginError;
		_loginProcessing = false;
		TroubleLogin = false;
		_userAgreementService.Init(_login, _appEvents, _httpClient, GlobalAppData.DeviceInfo);
		_userAgreementService.ShowPopupCallback = UserAgreementShowPopup;
		if (_appEvents == null)
		{
		}
	}

	private static void UserAgreementShowPopup(bool isPopupSkippable)
	{
		PopupCoppaController popupCoppaController = (PopupCoppaController)UIController.Instance.Push(POPUP_TYPE.COPPA_POPUP);
		popupCoppaController.setSkippable(isPopupSkippable);
	}

	public string GetEnvironment()
	{
		return _baseUrl;
	}

	public List<string> GetEnvironments()
	{
		return _environments;
	}

	private void OnAppEventsSource(AppSource src)
	{
		if (SetAppSource(src))
		{
			ServiceLocator.Instance.RestartApp();
		}
	}

	private bool SetAppSource(AppSource src)
	{
		return false;
	}

	public void Login()
	{
#if UNITY_EDITOR
		// Cover timer/retry/admin callers as well as ServiceLocator's offline login path.
		if (DL_LevelMakerNativeSession.Active) return;
#endif
		if (!_loginProcessing && _loginRequired)
		{
			if (_appEvents.Source != null)
			{
				SetAppSource(_appEvents.Source);
			}
			_login.Login(OnLoginResponse);
			_loginProcessing = true;
		}
	}

	public void AdminNewUser()
	{
		_login.ClearUserId();
		_login.ForceLoadUserId();
		ExpireSession();
	}

	public void AdminClearUser()
	{
		_login.ClearUserId();
		_login.ClearClientToken();
	}

	public void SendInboxMessagesQuery(Action<string> callback)
	{
		if (_sessionData == null || _httpClient == null)
		{
			return;
		}
		_queryInboxCallback = callback;
		string text = GetQueryUrl() + "/get_requests?receiverId={receiverId}";
		text = text.Replace("{receiverId}", UserId.ToString("G"));
		text = text.Replace("{sessionId}", _sessionData.SessionId);
		HttpRequest httpRequest = new HttpRequest(text);
		SetupQueryRequest(httpRequest);
		_httpClient.Send(httpRequest, OnInboxMessageResponse);
	}

	private void OnInboxMessageResponse(HttpResponse response)
	{
		ValidateResponse(response);
		if (response.HasError)
		{
			return;
		}
		try
		{
			if (_queryInboxCallback != null)
			{
				_queryInboxCallback(Encoding.UTF8.GetString(response.Body));
			}
		}
		catch (Exception e)
		{
			CatchException(e);
		}
	}

	public int GetServerDeltaTimestamp()
	{
		return _sessionData.DeltaServerTimestamp;
	}

	public ulong GetUserId()
	{
		return UserId;
	}

	private void OnLinkSocials()
	{
		OnLinkAndroid();
	}

	private void OnLinkIOS()
	{
		if (_linkGameCenter != null)
		{
			_login.AddLink(_linkGameCenter);
		}
		if (_linkFacebook != null)
		{
			string externalId = null;
			if (PlayerPrefs.HasKey(CreateLinkIDKey(FacebookLink.LinkName)))
			{
				externalId = PlayerPrefs.GetString(CreateLinkIDKey(FacebookLink.LinkName));
			}
			bool flag = _login.User.HasExactLink(FacebookLink.LinkName, externalId);
			_linkFacebook.SetSilent(flag);
			_login.AddLink(_linkFacebook, (!flag) ? LinkMode.Manual : LinkMode.Auto);
		}
		if (_linkGameCenter != null)
		{
			_login.LoginLink(_linkGameCenter);
		}
	}

	private void OnLinkAndroid()
	{
		bool flag = false;
		if (_linkGooglePlay != null)
		{
			string externalId = null;
			if (PlayerPrefs.HasKey(CreateLinkIDKey(GooglePlayLink.LinkName)))
			{
				externalId = PlayerPrefs.GetString(CreateLinkIDKey(GooglePlayLink.LinkName));
			}
			flag = _login.User.HasExactLink(GooglePlayLink.LinkName, externalId);
			_linkGooglePlay.SetSilent(flag);
			_login.AddLink(_linkGooglePlay);
		}
		bool flag2 = false;
		if (_linkFacebook != null)
		{
			string externalId2 = null;
			if (PlayerPrefs.HasKey(CreateLinkIDKey(FacebookLink.LinkName)))
			{
				externalId2 = PlayerPrefs.GetString(CreateLinkIDKey(FacebookLink.LinkName));
			}
			flag2 = _login.User.HasExactLink(FacebookLink.LinkName, externalId2);
			_linkFacebook.SetSilent(flag2);
			_login.AddLink(_linkFacebook, (!flag2) ? LinkMode.Manual : LinkMode.Auto);
		}
		if (_linkGooglePlay != null && flag)
		{
			_login.LoginLink(_linkGooglePlay);
		}
		else if (flag2)
		{
			_login.LoginLink(_linkFacebook);
		}
	}

	private void OnLoginResponse(Error err)
	{
		if (!Error.IsNullOrEmpty(err) || ForceUpgradeNeeded)
		{
			return;
		}
		_loginProcessing = false;
		_loginRetries = 0;
		if (this.LoginResponseEvent != null)
		{
			this.LoginResponseEvent();
		}
		TroubleLogin = false;
		RecommendUpgradeNeeded = _login.GenericData.Upgrade.Type == UpgradeType.Suggested;
		MaintenanceNeeded = _login.GenericData.Maintenance != null;
		WelcomeBackPackNeeded = !string.IsNullOrEmpty(_login.GenericData.LastConnection);
		if (MaintenanceNeeded)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ServerMaitenance);
		}
		else if (RecommendUpgradeNeeded)
		{
#if !UNITY_EDITOR && !UNITY_STANDALONE
			PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE);
			if (popupForceUpgrade != null)
			{
				popupForceUpgrade.SetUpgrade(false, UserId.ToString());
			}
#endif
		}
		else if (WelcomeBackPackNeeded)
		{
			UIController.Instance.Push(POPUP_TYPE.WELCOME_BACK_PACK);
		}
	}

	public bool ShouldNotShowPopup()
	{
		return !MaintenanceNeeded && !RecommendUpgradeNeeded && !WelcomeBackPackNeeded;
	}

	public void RefreshFriends()
	{
		if (_facebook.IsConnected)
		{
			_facebook.GetLoginFriendsInfo("/me/friends", null);
			CommandHelper.RefreshMultiplayerFriends(UserId, _facebook.User.AccessToken);
		}
	}

	private void FacebookStateChangeDelegate(LinkState state)
	{
		if (state == LinkState.Connected)
		{
			PlayerPrefs.SetString(CreateLinkIDKey(FacebookLink.LinkName), _facebook.User.UserId);
		}
		else
		{
			PlayerPrefs.DeleteKey(CreateLinkIDKey(FacebookLink.LinkName));
		}
		PlayerPrefs.Save();
	}

	private void OnLoginError(ErrorType error, string msg, Attr data)
	{
		Debug.LogError(string.Format("[Login] error={0} msg={1}", error, msg));
		switch (error)
		{
		case ErrorType.LoginMaxRetries:
		case ErrorType.Login:
		case ErrorType.UserParse:
		case ErrorType.Connection:
		case ErrorType.UsersParse:
		case ErrorType.Users:
			RetryLogin();
			break;
		case ErrorType.MaintenanceMode:
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ServerMaitenance);
			break;
		case ErrorType.ForceUpgrade:
#if !UNITY_EDITOR && !UNITY_STANDALONE
			ForceUpgrade(data);
#endif
			break;
		case ErrorType.InvalidSecurityToken:
			if (_login.ImpersonatedUserId != 0L)
			{
				_login.ImpersonatedUserId = 0uL;
				RetryLogin();
			}
			else
			{
				ForceOpenCustomerSupport(data);
			}
			break;
		case ErrorType.AlreadyLinked:
			ExternalPlatformPopupManager.Instance.ShowPopupExternalPlatformAlreadyLinkedAccount();
			break;
		case ErrorType.InvalidPrivilegeToken:
			_login.PrivilegeToken = null;
			_login.ImpersonatedUserId = 0uL;
			RetryLogin();
			break;
		case ErrorType.LinkLogin:
		case ErrorType.Link:
		case ErrorType.LinkParse:
		case ErrorType.Friends:
		case ErrorType.InvalidSession:
		case ErrorType.InvalidLinkData:
		case ErrorType.LinkConfirm:
		case ErrorType.LinkConfirmParse:
		case ErrorType.AppRequest:
		case ErrorType.ReceiveAppRequests:
		case ErrorType.InvalidProviderToken:
			break;
		}
	}

	private void RetryLogin()
	{
		if (_loginRetries < 5)
		{
			_monoBehaviour.StartCoroutine(WaitAndLogin(30f));
		}
		LoginFailed();
	}

	private void ForceUpgrade(Attr data)
	{
		ForceUpgradeNeeded = true;
		TroubleLogin = false;
		_loginRequired = false;
		Apk03SettingsRuntime.SafeLoadStoreUrlFromLogin(_login);
		if (this.LoginErrorResponseEvent != null)
		{
			this.LoginErrorResponseEvent(data);
		}
	}

	private void ForceOpenCustomerSupport(Attr data)
	{
		CustomerSupportNeeded = true;
		TroubleLogin = false;
		_loginRequired = false;
		if (this.LoginErrorResponseEvent != null)
		{
			this.LoginErrorResponseEvent(data);
		}
	}

	private void OnNewUserEvent(Attr attr)
	{
		ProcessUserEvent(attr.AsDic);
	}

	private void OnUpdateUserEvent(Attr attr)
	{
		ProcessUserEvent(attr.AsDic);
	}

	public static string CreateLinkNameKey(string linkName)
	{
		return linkName + "_name";
	}

	public static string CreateLinkIDKey(string linkName)
	{
		return linkName + "_id";
	}

	private void OnNewLinkEvent(ILink link)
	{
		if (link != null && link.Equals(_linkGameCenter) && _gameCenter != null)
		{
			PlayerPrefs.SetString(CreateLinkNameKey(link.Name), _gameCenter.User.Alias);
			PlayerPrefs.SetString(CreateLinkIDKey(link.Name), _gameCenter.User.UserId);
			if (!_isLinkLogin)
			{
				UpdateNameIfRequired(_gameCenter.User.Alias);
			}
			if (this.GameCenterLinkAcceptedEvent != null)
			{
				this.GameCenterLinkAcceptedEvent();
			}
		}
		if (link != null && link.Equals(_linkGooglePlay) && _googlePlay != null)
		{
			PlayerPrefs.SetString(CreateLinkNameKey(GooglePlayLink.LinkName), _googlePlay.User.Name);
			PlayerPrefs.SetString(CreateLinkIDKey(GooglePlayLink.LinkName), _googlePlay.User.UserId);
			PlayerPrefs.Save();
			if (!_isLinkLogin)
			{
				UpdateNameIfRequired(_googlePlay.User.Name);
			}
			if (this.GooglePlayLinkAcceptedEvent != null)
			{
				this.GooglePlayLinkAcceptedEvent();
			}
		}
		if (link != null && link.Equals(_linkFacebook) && _facebook != null && this.FacebookLinkAcceptedEvent != null)
		{
			this.FacebookLinkAcceptedEvent();
		}
	}

	private static void UpdateNameIfRequired(string name)
	{
		if (!string.IsNullOrEmpty(name) && string.IsNullOrEmpty(UserState.Instance.UserName))
		{
			CommandHelper.SendSetUserNameCommand(name, null, true);
			UserState.Instance.UserName = name;
		}
	}

	private void OnNewLinkEventAfterFriends(ILink link)
	{
		if (link != null && link.Equals(_linkGameCenter) && _gameCenter != null)
		{
			SendSocialFriendsQueryGameCenter();
		}
		if (link != null && link.Equals(_linkGooglePlay) && _googlePlay != null)
		{
			SendSocialFriendsQueryGooglePlay();
		}
		if (link != null && link.Equals(_linkFacebook) && _facebook != null && _facebook.IsConnected)
		{
			SendSocialFriendsQueryFacebook();
		}
	}

	private void OnConfirmLinkEvent(ILink link, LinkConfirmType type, Attr data, LoginConfirmBackLinkDelegate cbk)
	{
		if (_linkGameCenter != null && _linkGameCenter.Equals(link))
		{
			ExternalPlatformPopupManager.Instance.ExternalPlarformLinkResult += OnUserExternalPlatformResponse;
			ExternalPlatformPopupManager.Instance.ShowPopupExternalPlatform(type);
			confirmLinkDelegate = cbk;
		}
		else if (_linkGooglePlay != null && _linkGooglePlay.Equals(link))
		{
			ExternalPlatformPopupManager.Instance.ExternalPlarformLinkResult += OnUserExternalPlatformResponse;
			ExternalPlatformPopupManager.Instance.ShowPopupExternalPlatform(type);
			confirmLinkDelegate = cbk;
		}
		else if (cbk != null)
		{
			cbk(LinkConfirmDecision.Cancel);
		}
	}

	private void OnUserExternalPlatformResponse(object sender, ExternalPlatromConfirmLinkResult externalPlatformResult)
	{
		ExternalPlatformPopupManager.Instance.ExternalPlarformLinkResult -= OnUserExternalPlatformResponse;
		if (confirmLinkDelegate != null)
		{
			SetLinkLogin(externalPlatformResult.LinkExternalAccount);
			if (externalPlatformResult.LinkExternalAccount && this.NewLinkAcceptedEvent != null)
			{
				this.NewLinkAcceptedEvent();
			}
			confirmLinkDelegate(externalPlatformResult.LinkExternalAccount ? LinkConfirmDecision.Change : LinkConfirmDecision.Cancel);
		}
	}

	private void ValidateResponse(HttpResponse response)
	{
		LastResponseIsConnectionError = response.HasConnectionError;
	}

	public void ResetUrl(string url)
	{
	}

	public void Reset()
	{
		SetLinkLogin(false);
		_sessionData.Expire();
		if (_linkFacebook != null)
		{
			_login.RemoveLink(_linkFacebook);
		}
		if (_linkGameCenter != null)
		{
			_login.RemoveLink(_linkGameCenter);
		}
		if (_linkGooglePlay != null)
		{
			_login.RemoveLink(_linkGooglePlay);
		}
	}

	public int GetTimeStamp()
	{
		return TimeEx.GetTimeStamp() + _sessionData.DeltaServerTimestamp;
	}

	private static void NotifyUserLoginFailed()
	{
		GUIStart gUIStart = UnityEngine.Object.FindObjectOfType<GUIStart>();
		if (gUIStart != null)
		{
			gUIStart.ShowUnableToStartPopup();
		}
	}

	private void LoginFailed()
	{
		_loginProcessing = false;
		TroubleLogin = true;
		NotifyUserLoginFailed();
	}

	private void ProcessUserEvent(AttrDic attrDic)
	{
		try
		{
			GlobalAppData.LoadStoreURL(_login.GenericData.StoreUrl);
			ProcessSessionJson(attrDic["login_data"].AsDic);
			ProcessGameDataJson(attrDic["game_data"].AsDic["config"], _login.GenericData);
			ProcessUserJson(attrDic["game_data"].AsDic["user"].AsDic);
			ProcessUserInbox(attrDic["inbox"]);
			ProcessUserDataJson(attrDic["user_data"].AsDic);
			if (_isLinkLogin)
			{
				ServiceLocator.Instance.LoadInitScreen(true);
			}
		}
		catch (Exception ex)
		{
			_login.NotifyError(ErrorType.UserParse, new Error(ex.ToString()), new AttrDic());
			Debug.LogException(ex);
			_sessionData.Expire();
		}
		ServiceLocator.Instance.OnDispatchGameWasLoaded(delegate
		{
			OnLinkSocials();
			_appEvents.TriggerGameWasLoaded();
		});
		SetLinkLogin(false);
	}

	private void ProcessUserDataJson(AttrDic node)
	{
		_login.SetSession(node["session_count"].AsValue.ToInt());
		ParseDailyBonus(node["daily_bonus"].AsList);
		ParseShopOffer(node);
	}

	private void ParseDailyBonus(AttrList nodeList)
	{
		DailyRewards = new List<DailybonusData>();
		for (int i = 0; i < nodeList.Count; i++)
		{
			string uuid = string.Empty;
			bool processed = false;
			ResourceData reward = null;
			AttrDic asDic = nodeList[i].AsDic;
			if (asDic.ContainsKey("uuid"))
			{
				uuid = asDic.GetValue("uuid").ToString();
			}
			if (asDic.ContainsKey("processed"))
			{
				processed = asDic.GetValue("processed").ToBool();
			}
			if (asDic.ContainsKey("reward"))
			{
				reward = new ResourceData(asDic.Get("reward").AsDic);
			}
			DailyRewards.Add(new DailybonusData(uuid, processed, reward, i + 1));
		}
		if (DailyRewards.Count > 0)
		{
			int num = 0;
			DailybonusData dailybonusData = DailyRewards.Find((DailybonusData x) => !x.Processed);
			if (dailybonusData != null)
			{
				num = DailyRewards.IndexOf(dailybonusData);
			}
			DailyRewards[num].IsCurrent = true;
			if (num < DailyRewards.Count - 1)
			{
				DailyRewards[num + 1].IsNext = true;
			}
		}
	}

	private void ParseShopOffer(AttrDic node)
	{
		GameData.Instance.ShopIAPManager.Init(node);
	}

	private void ProcessSessionJson(AttrDic node)
	{
		_sessionData.StartSession(node["session_id"].AsValue.ToString(), node["ts"].AsValue.ToInt(), node["expire"].AsValue.ToInt());
	}

	private static void ProcessUserJson(AttrDic node)
	{
		UserState.Load(node);
	}

	private static void ProcessUserInbox(Attr node)
	{
		if (GameData.IsValid)
		{
			GameData.Instance.GetMessageData().LoadInboxMessageData(node.AsList);
		}
	}

	private static void ProcessTournamentJson(string nodeInfo)
	{
		UserState.LoadTournamentInfo(nodeInfo);
	}

	private void ProcessGameDataJson(Attr node, LoginGenericData loginData)
	{
		GameData.Load(node, false, loginData);
	}

	public bool GameCenterIsConnected()
	{
		return _gameCenter != null && _gameCenter.IsConnected;
	}

	public string GameCenterUser()
	{
		return (!GameCenterIsConnected()) ? string.Empty : _gameCenter.User.UserId;
	}

	public string GameCenterLinkUser()
	{
		if (_login != null && _login.User != null)
		{
			return _login.User.GetExternalId(GameCenterLink.LinkName);
		}
		return "NULL";
	}

	public List<GameCenterUser> GetGameCenterFriends()
	{
		return _gameCenter.Friends;
	}

	public GoogleUser GetGoogleFriendById(string socialId)
	{
		foreach (GoogleUser friend in _googlePlay.Friends)
		{
			if (friend.UserId == socialId)
			{
				return friend;
			}
		}
		return null;
	}

	public Texture2D GetGoogleFriendPhoto(string socialId)
	{
		return (!GooglePlayIsConnected()) ? null : _googlePlay.GetUserPhoto(socialId);
	}

	public void DoAchievement(string id, double percent, GameCenterAchievementDelegate callback = null)
	{
		if (GameCenterIsConnected())
		{
			GameCenterAchievement achievement = new GameCenterAchievement(id, percent);
			_gameCenter.UpdateAchievement(achievement, callback);
		}
	}

	public void ResetAchievement()
	{
		if (GameCenterIsConnected())
		{
			_gameCenter.ResetAchievements(null);
		}
	}

	public bool GooglePlayIsConnected()
	{
		return _googlePlay != null && _googlePlay.IsConnected;
	}

	public string GooglePlayUser()
	{
		return (!GooglePlayIsConnected()) ? string.Empty : _googlePlay.User.UserId;
	}

	public string GooglePlayLinkUser()
	{
		if (_login != null && _login.User != null)
		{
			return _login.User.GetExternalId(GooglePlayLink.LinkName);
		}
		return "NULL";
	}

	public void DoAchievementGooglePlay(string id, double percent, GoogleAchievementDelegate callback = null)
	{
		if (GooglePlayIsConnected())
		{
			GoogleAchievement achievement = new GoogleAchievement(id, 1);
			_googlePlay.UpdateAchievement(achievement, callback);
		}
	}

	public void ShowAchievements()
	{
		if (GooglePlayIsConnected())
		{
			_googlePlay.ShowAchievementsUI();
		}
	}

	public bool LoginGooglePlay()
	{
		if (GooglePlayIsConnected())
		{
			_googlePlay.Logout(null);
		}
		else if (_googlePlay != null && _linkGooglePlay != null)
		{
			_linkGooglePlay.SetSilent(false);
			_linkGooglePlay.Login(null);
		}
		return GooglePlayIsConnected();
	}

	private void GooglePlayStateChangeDelegate(LinkState state)
	{
		if (state == LinkState.Connected)
		{
			PlayerPrefs.SetString(CreateLinkIDKey(GooglePlayLink.LinkName), _googlePlay.User.UserId);
		}
		else
		{
			PlayerPrefs.DeleteKey(CreateLinkIDKey(GooglePlayLink.LinkName));
		}
	}

	public void FacebookLogin(Action callback, bool withUI = true, Action callbackBeforeGiveReward = null, Action callbackFail = null)
	{
		if (!_login.User.IsFacebookEnabled)
		{
			if (callback != null)
			{
				callback();
			}
			return;
		}
		_facebook.Login(delegate(Error err)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				if (callbackFail != null)
				{
					callbackFail();
				}
			}
			else
			{
				if (callbackBeforeGiveReward != null)
				{
					callbackBeforeGiveReward();
				}
				UserState.Instance.GiveFacebookGift();
			}
			if (callback != null)
			{
				callback();
			}
		}, withUI);
	}

	public void FacebookLogout()
	{
		if (_facebook.IsConnected)
		{
			_facebook.Logout(FacebookLogoutResponse);
		}
	}

	public bool FacebookIsConnected()
	{
		return _facebook != null && _facebook.IsConnected;
	}

	public string FacebookUser()
	{
		return (!FacebookIsConnected()) ? string.Empty : _facebook.User.UserId;
	}

	public string FacebookLinkUser()
	{
		if (_login != null && _login.User != null)
		{
			return _login.User.GetExternalId(FacebookLink.LinkName);
		}
		return "NULL";
	}

	public string GetExternalIDGivenProvider(string provider)
	{
		string result = string.Empty;
		switch (provider)
		{
		case "fb":
			if (FacebookIsConnected())
			{
				result = _facebook.User.UserId;
			}
			break;
		case "gp":
			if (GooglePlayIsConnected())
			{
				result = _googlePlay.User.UserId;
			}
			break;
		case "gc":
			if (GameCenterIsConnected())
			{
				result = _gameCenter.User.UserId;
			}
			break;
		}
		return result;
	}

	public void FacebookLogoutResponse(Error err)
	{
		if (Error.IsNullOrEmpty(err))
		{
			PlayerPrefs.DeleteKey(CreateLinkIDKey(FacebookLink.LinkName));
		}
	}

	public void UnregisterSocialEvent(Action callback, Action callbackError)
	{
		if (_callbackSocialEvent != null)
		{
			_callbackSocialEvent = (Action)Delegate.Remove(_callbackSocialEvent, callback);
		}
		if (_callbackSocialEventError != null)
		{
			_callbackSocialEventError = (Action)Delegate.Remove(_callbackSocialEventError, callbackError);
		}
	}

	private bool ProcessDataFacebook(string title, string message, Action callback, Action callbackError, FacebookAppRequestDelegate callbackResponseFacebook, List<string> to, List<object> filters)
	{
		if (!_facebook.IsConnected)
		{
			return false;
		}
		FacebookAppRequest facebookAppRequest = new FacebookAppRequest();
		if (callback != null)
		{
			_callbackSocialEvent = (Action)Delegate.Combine(_callbackSocialEvent, callback);
		}
		if (callbackError != null)
		{
			_callbackSocialEventError = (Action)Delegate.Combine(_callbackSocialEventError, callbackError);
		}
		facebookAppRequest.Message = message;
		facebookAppRequest.Title = title;
		if (filters != null && filters.Count > 0)
		{
			facebookAppRequest.Filters = filters;
		}
		if (to != null && to.Count > 0)
		{
			facebookAppRequest.To = to;
		}
		_facebook.SendAppRequest(facebookAppRequest, callbackResponseFacebook);
		return true;
	}

	private bool ProcessResponse(FacebookAppRequest appReq, Error err, AttrList friendsSelectedBackend, bool skipIfExistBackendIds = false)
	{
		List<string> processed = appReq.Processed;
		int num = 0;
		while (friendsSelectedBackend != null && num < processed.Count)
		{
			string friendBackendID = UserState.Instance.getFriendBackendID(processed[num]);
			if (!string.IsNullOrEmpty(friendBackendID))
			{
				friendsSelectedBackend.Add(new AttrString(friendBackendID));
			}
			num++;
		}
		if (!Error.IsNullOrEmpty(err))
		{
			if (_callbackSocialEventError != null)
			{
				_callbackSocialEventError();
				_callbackSocialEvent = null;
				_callbackSocialEventError = null;
			}
			return false;
		}
		return (friendsSelectedBackend != null && friendsSelectedBackend.Count > 0) || skipIfExistBackendIds;
	}

	private void ProcessSuccessPetition()
	{
		if (_callbackSocialEvent != null)
		{
			_callbackSocialEvent();
			_callbackSocialEvent = null;
		}
		_callbackSocialEventError = null;
	}

	public bool OpenPopUpFacebookAskLives(Action callback, Action callbackError)
	{
		List<object> list = new List<object>();
		if (UserState.Instance.getFriends() != null)
		{
			list.Add("app_users");
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_ask_lives_title");
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_ask_lives_message");
		return ProcessDataFacebook(word, word2, callback, callbackError, FacebookAskLiveDirectResponse, null, list);
	}

	public void FacebookAskLiveDirectResponse(FacebookAppRequest appReq, Error err)
	{
		AttrList attrList = new AttrList();
		if (ProcessResponse(appReq, err, attrList, true) || attrList.Count > 0)
		{
			List<long> list = new List<long>();
			for (int i = 0; i < attrList.Count; i++)
			{
				list.Add(long.Parse(attrList[i].AsValue.ToString()));
			}
			CommandHelper.AskForLifeCommand(list, UserId);
		}
		ProcessSuccessPetition();
	}

	public bool FacebookSendLives(List<string> usersId, Action callback, Action callbackError)
	{
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_send_lives_title");
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_send_lives_message");
		return ProcessDataFacebook(word, word2, callback, callbackError, FacebookSendLiveResponse, usersId, null);
	}

	public void FacebookSendLiveResponse(FacebookAppRequest appReq, Error err)
	{
		AttrList friendsSelectedBackend = new AttrList();
		ProcessResponse(appReq, err, friendsSelectedBackend);
		ProcessSuccessPetition();
	}

	public bool FacebookInvite(Action callback, Action callbackError)
	{
		List<object> list = new List<object>();
		if (UserState.Instance.getFriends() != null)
		{
			list.Add("app_non_users");
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_send_invite_title");
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_social_layer_fb_request_send_invite_message");
		return ProcessDataFacebook(word, word2, callback, callbackError, FacebookInviteFriendsResponse, null, list);
	}

	public void FacebookInviteFriendsResponse(FacebookAppRequest appReq, Error err)
	{
		AttrList friendsSelectedBackend = null;
		GameData.Instance.AmountInvitesDone = appReq.Processed.Count;
		if (appReq.Processed.Count > 0)
		{
			CommandHelper.SendProgressiveInviteCommand(appReq.Processed);
		}
		ProcessResponse(appReq, err, friendsSelectedBackend);
		ProcessSuccessPetition();
	}

	public void FacebookAskEnergyResponse(FacebookAppRequest appReq, Error err)
	{
		AttrList friendsSelectedBackend = null;
		ProcessResponse(appReq, err, friendsSelectedBackend);
		ProcessSuccessPetition();
	}

	public void UpdateCoinsScore(long score)
	{
		UpdateScore("dragon_land_leaderboard", score);
	}

	public void UpdateScore(string leaderboard, long score)
	{
		if (_gameCenter != null)
		{
			GameCenterScore score2 = new GameCenterScore(leaderboard, score);
			_gameCenter.UpdateScore(score2, null);
		}
	}

	public string GetGameCenterName()
	{
		return (_gameCenter == null) ? null : _gameCenter.User.DisplayName;
	}

	public void GetGameCenterPhoto(string userId, uint photoSize, GameCenterPhotoDelegate cbk)
	{
		if (_gameCenter != null)
		{
			_gameCenter.LoadPhoto(userId, photoSize, cbk);
		}
	}

	public void EnableProxy(string proxyAddress)
	{
		PlayerPrefs.SetString("pref_proxy", proxyAddress);
		SetProxy(proxyAddress);
	}

	public void ClearProxy()
	{
		PlayerPrefs.DeleteKey("pref_proxy");
		SetProxy(null);
	}

	public string GetCurrentProxy()
	{
		return PlayerPrefs.GetString("pref_proxy");
	}

	private void SetProxy(string proxyAddress)
	{
		_proxy = proxyAddress;
	}

	public string GetUserName()
	{
		if (!string.IsNullOrEmpty(UserState.Instance.UserName))
		{
			return UserState.Instance.UserName;
		}
		if (_gameCenter != null && _gameCenter.IsConnected && !string.IsNullOrEmpty(_gameCenter.User.Alias))
		{
			UpdateNameIfRequired(_gameCenter.User.Alias);
		}
		if (_googlePlay != null && _googlePlay.IsConnected && !string.IsNullOrEmpty(_googlePlay.User.Name))
		{
			UpdateNameIfRequired(_googlePlay.User.Name);
		}
		if (!string.IsNullOrEmpty(UserState.Instance.UserName))
		{
			return UserState.Instance.UserName;
		}
		return "User_" + UserId;
	}

	public void SendIsUsernameAvailabelQuery(string name, Action<bool, List<string>> callback)
	{
		_usernameCallback = callback;
		string text = GetQueryUrl() + "/is_username_available?username={username}";
		text = text.Replace("{username}", name);
		HttpRequest httpRequest = new HttpRequest(text);
		SetupQueryRequest(httpRequest);
		_httpClient.Send(httpRequest, OnUsernameAvailableResponse);
	}

	private void OnUsernameAvailableResponse(HttpResponse response)
	{
		ValidateResponse(response);
		if (response.HasError)
		{
			return;
		}
		try
		{
			AttrDic asDic = new JsonAttrParser().Parse(response.Body).AsDic;
			bool arg = asDic["available"].AsValue.ToBool();
			List<string> list = new List<string>();
			if (asDic.ContainsKey("suggestions"))
			{
				AttrList asList = asDic["suggestions"].AsList;
				foreach (Attr item in asList)
				{
					list.Add(item.ToString());
				}
			}
			if (_usernameCallback != null)
			{
				_usernameCallback(arg, list);
			}
		}
		catch (Exception e)
		{
			CatchException(e);
		}
	}

	public void SendSocialFriendsQueryFacebook()
	{
		string text = GetQueryUrl() + "/friends?userId={userId}&provider={provider}&ids={ids}";
		text = text.Replace("{userId}", UserId.ToString("G"));
		text = text.Replace("{provider}", "fb");
		text = text.Replace("{ids}", GetFacebookFriendList());
		HttpRequest httpRequest = new HttpRequest(text);
		SetupQueryRequest(httpRequest);
		_httpClient.Send(httpRequest, OnSocialFriendsResponseFacebook);
	}

	private string GetFacebookFriendList()
	{
		string text = string.Empty;
		if (!FacebookIsConnected() || _facebook.Friends == null)
		{
			return text;
		}
		int num = 0;
		int num2 = (int)GameData.Instance.GetGlobalSettingsByKey("max_send_social_fb", 100f);
		foreach (FacebookUser friend in _facebook.Friends)
		{
			if (friend != null && num < num2)
			{
				text = text + friend.UserId + ",";
			}
			num++;
		}
		if (text.Length > 0)
		{
			text = text.TrimEnd(',');
		}
		return text;
	}

	private void SendSocialFriendsQueryGameCenter()
	{
		string text = GetQueryUrl() + "/friends?userId={userId}&provider={provider}&ids={ids}";
		text = text.Replace("{userId}", UserId.ToString("G"));
		text = text.Replace("{provider}", "gc");
		text = text.Replace("{ids}", GetGameCenterFriendList());
		HttpRequest httpRequest = new HttpRequest(text);
		SetupQueryRequest(httpRequest);
		_httpClient.Send(httpRequest, OnSocialFriendsResponseGameCenter);
	}

	private string GetGameCenterFriendList()
	{
		string text = string.Empty;
		if (!GameCenterIsConnected() || _gameCenter.Friends == null)
		{
			return text;
		}
		int num = 0;
		int num2 = (int)GameData.Instance.GetGlobalSettingsByKey("max_send_social_gc", 100f);
		foreach (GameCenterUser friend in _gameCenter.Friends)
		{
			if (friend != null && num < num2)
			{
				text = text + friend.UserId + ",";
			}
			num++;
		}
		if (text.Length > 0)
		{
			text = text.TrimEnd(',');
		}
		return text;
	}

	private void SendSocialFriendsQueryGooglePlay()
	{
		string text = GetQueryUrl() + "/friends?userId={userId}&provider={provider}&ids={ids}";
		text = text.Replace("{userId}", UserId.ToString("G"));
		text = text.Replace("{provider}", "gp");
		text = text.Replace("{ids}", GetGooglePlayFriendList());
		HttpRequest httpRequest = new HttpRequest(text);
		SetupQueryRequest(httpRequest);
		_httpClient.Send(httpRequest, OnSocialFriendsResponseGooglePlay);
	}

	private string GetGooglePlayFriendList()
	{
		string text = string.Empty;
		if (!GooglePlayIsConnected() || _googlePlay.Friends == null)
		{
			return text;
		}
		int num = 0;
		int num2 = (int)GameData.Instance.GetGlobalSettingsByKey("max_send_social_gp", 100f);
		foreach (GoogleUser friend in _googlePlay.Friends)
		{
			if (friend != null && num < num2)
			{
				text = text + friend.UserId + ",";
			}
			num++;
		}
		if (text.Length > 0)
		{
			text = text.TrimEnd(',');
		}
		return text;
	}

	private string GetNameFromFacebookID(string facebookID)
	{
		for (int i = 0; i < _facebook.Friends.Count; i++)
		{
			if (_facebook.Friends[i].UserId == facebookID)
			{
				return _facebook.Friends[i].Name;
			}
		}
		return "FacebookUnknown";
	}

	private string GetNameFromGameCenterId(string gameCenterId)
	{
		for (int i = 0; i < _gameCenter.Friends.Count; i++)
		{
			if (_gameCenter.Friends[i].UserId == gameCenterId)
			{
				return _gameCenter.Friends[i].Alias;
			}
		}
		return "GameCenterUnkown";
	}

	private string GetNameFromGooglePlayId(string googlePlayId)
	{
		for (int i = 0; i < _googlePlay.Friends.Count; i++)
		{
			if (_googlePlay.Friends[i].UserId == googlePlayId)
			{
				return _googlePlay.Friends[i].Name;
			}
		}
		return "GooglePlayUnkown";
	}

	private void LoadFacebookFriends(AttrDic dic)
	{
		List<string> list = dic.Keys.ToList();
		UserState.Instance.ClearFriendsByPlatform(UserState.SocialPlatform.FACEBOOK);
		for (int i = 0; i < list.Count; i++)
		{
			AttrDic asDic = dic[list[i]].AsDic;
			string text = list[i];
			string backendId = asDic["id"].AsValue.ToString();
			int currentNode = asDic["_maxLevelReached"].AsValue.ToInt();
			int maxScore = asDic["_microSeriesMaxCoins"].AsValue.ToInt();
			string nameFromFacebookID = GetNameFromFacebookID(text);
			UserState.Instance.AddSocialFriend(text, backendId, nameFromFacebookID, currentNode, maxScore, UserState.SocialPlatform.FACEBOOK);
		}
	}

	private void OnSocialFriendsResponseFacebook(HttpResponse response)
	{
		ValidateResponse(response);
		if (response.HasError)
		{
			return;
		}
		try
		{
			AttrDic asDic = new JsonAttrParser().Parse(response.Body).AsDic;
			if (asDic.Count > 0)
			{
				LoadFacebookFriends(asDic);
			}
		}
		catch (Exception e)
		{
			CatchException(e);
		}
	}

	private void LoadGameCenterFriends(AttrDic dic)
	{
		List<string> list = dic.Keys.ToList();
		UserState.Instance.ClearFriendsByPlatform(UserState.SocialPlatform.GAME_CENTER);
		for (int i = 0; i < list.Count; i++)
		{
			AttrDic asDic = dic[list[i]].AsDic;
			string text = list[i];
			string backendId = asDic["id"].AsValue.ToString();
			int currentNode = asDic["_maxLevelReached"].AsValue.ToInt();
			int maxScore = asDic["_microSeriesMaxCoins"].AsValue.ToInt();
			string nameFromGameCenterId = GetNameFromGameCenterId(text);
			UserState.Instance.AddSocialFriend(text, backendId, nameFromGameCenterId, currentNode, maxScore, UserState.SocialPlatform.GAME_CENTER);
		}
	}

	private void LoadGooglePlayFriends(AttrDic dic)
	{
		List<string> list = dic.Keys.ToList();
		UserState.Instance.ClearFriendsByPlatform(UserState.SocialPlatform.GOOGLE_PLAY);
		for (int i = 0; i < list.Count; i++)
		{
			AttrDic asDic = dic[list[i]].AsDic;
			string text = list[i];
			string backendId = asDic["id"].AsValue.ToString();
			int currentNode = asDic["_maxLevelReached"].AsValue.ToInt();
			int maxScore = asDic["_microSeriesMaxCoins"].AsValue.ToInt();
			string nameFromGooglePlayId = GetNameFromGooglePlayId(text);
			UserState.Instance.AddSocialFriend(text, backendId, nameFromGooglePlayId, currentNode, maxScore, UserState.SocialPlatform.GOOGLE_PLAY);
		}
	}

	private void OnSocialFriendsResponseGameCenter(HttpResponse response)
	{
		ValidateResponse(response);
		if (response.HasError)
		{
			return;
		}
		try
		{
			AttrDic asDic = new JsonAttrParser().Parse(response.Body).AsDic;
			if (asDic.Count > 0)
			{
				LoadGameCenterFriends(asDic);
			}
		}
		catch (Exception e)
		{
			CatchException(e);
		}
	}

	private void OnSocialFriendsResponseGooglePlay(HttpResponse response)
	{
		ValidateResponse(response);
		if (response.HasError)
		{
			return;
		}
		try
		{
			AttrDic asDic = new JsonAttrParser().Parse(response.Body).AsDic;
			if (asDic.Count > 0)
			{
				LoadGooglePlayFriends(asDic);
			}
		}
		catch (Exception e)
		{
			CatchException(e);
		}
	}

	public void SendGetTournamentInfo(Action callback, Action callbackError, float timeout = 60f)
	{
		string text = GetQueryUrl() + "/current_tournament_info?user_id={userId}";
		text = text.Replace("{userId}", UserId.ToString("G"));
		HttpRequest httpRequest = new HttpRequest(text);
		httpRequest.ActivityTimeout = timeout;
		SetupQueryRequest(httpRequest);
		_httpClient.Send(httpRequest, delegate(HttpResponse response)
		{
			OnGetTournamentInfoResponse(response, callback, callbackError);
		});
	}

	private void OnGetTournamentInfoResponse(HttpResponse response, Action callback, Action callbackError)
	{
		ValidateResponse(response);
		if (!response.HasError)
		{
			try
			{
				ProcessTournamentJson(Encoding.UTF8.GetString(response.Body));
				if (callback != null)
				{
					callback();
				}
				return;
			}
			catch (Exception e)
			{
				CatchException(e);
				if (callbackError != null)
				{
					callbackError();
				}
				return;
			}
		}
		if (callbackError != null)
		{
			callbackError();
		}
	}

	public void SendGetAllTournaments(Action callback)
	{
		string text = GetQueryUrl() + "/all_tournament_info?user_id={userId}";
		text = text.Replace("{userId}", UserId.ToString("G"));
		HttpRequest httpRequest = new HttpRequest(text);
		SetupQueryRequest(httpRequest);
		_httpClient.Send(httpRequest, delegate(HttpResponse response)
		{
			OnGetAllTournamentResponse(response);
			if (callback != null)
			{
				callback();
			}
		});
	}

	private void OnGetAllTournamentResponse(HttpResponse response)
	{
		ValidateResponse(response);
		if (!response.HasError)
		{
			GameData.Instance.GetRankingData().LoadMPRankingData(Encoding.UTF8.GetString(response.Body));
		}
	}

	public void SendGetSocialRanking(Action callback)
	{
		GameData.Instance.GetRankingData().LoadStoredFastTrackData();
		string text = GetQueryUrl() + "/social_leaderboards?user_id={userId}&fb_friends={fbFriends}&gc_friends={gcFriends}&gp_friends={gpFriends}";
		text = text.Replace("{userId}", UserId.ToString("G"));
		text = text.Replace("{fbFriends}", GetFacebookFriendList());
		text = text.Replace("{gcFriends}", GetGameCenterFriendList());
		text = text.Replace("{gpFriends}", GetGooglePlayFriendList());
		HttpRequest httpRequest = new HttpRequest(text);
		SetupQueryRequest(httpRequest);
		_httpClient.Send(httpRequest, delegate(HttpResponse response)
		{
			OnGetSocialRankingResponse(response);
			if (callback != null)
			{
				callback();
			}
		});
	}

	private void OnGetSocialRankingResponse(HttpResponse response)
	{
		ValidateResponse(response);
		if (!response.HasError)
		{
			UserState.LoadSingleTournamentInfo(Encoding.UTF8.GetString(response.Body));
			GameData.Instance.GetRankingData().LoadSocialRanking(Encoding.UTF8.GetString(response.Body));
		}
	}

	public bool IsSocialLogged()
	{
		return _facebook.IsConnected || (_gameCenter != null && _gameCenter.IsConnected) || (_googlePlay != null && _googlePlay.IsConnected);
	}

	public void ExpireSession()
	{
		_sessionData.Expire();
		Login();
	}

	private static void CatchException(Exception e)
	{
		Debug.LogException(e);
	}

	private IEnumerator WaitAndLogin(float seconds)
	{
		_loginRetries++;
		yield return _monoBehaviour.StartCoroutine(CoroutineUtils.WaitForRealSeconds(seconds));
		if (!IsLoggedIn)
		{
			Login();
		}
	}

	public void DL_ResumeLoginIfNeeded()
	{
		if (!IsLoggedIn && _loginRequired)
		{
			_loginProcessing = false;
			_loginRetries = 0;
			TroubleLogin = false;
			if ((object)_monoBehaviour != null)
			{
				_monoBehaviour.StartCoroutine(WaitAndLogin(2f));
			}
			else
			{
				Login();
			}
		}
	}
}
