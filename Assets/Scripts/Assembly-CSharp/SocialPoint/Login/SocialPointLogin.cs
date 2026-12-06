using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Hardware;
using SocialPoint.Network;
using SocialPoint.Utils;

namespace SocialPoint.Login
{
	public class SocialPointLogin : IDisposable, ILogin
	{
		private const string BaseUri = "{0}/{1}";

		private const string LoginUri = "user/login";

		private const string LinkUri = "user/link";

		private const string LinkConfirmUri = "user/link/confirm";

		private const string UserMappingUri = "user/link/mapping";

		private const string AppRequestsUri = "requests";

		private const char UriSeparator = '/';

		private const string SecurityTokenStorageKey = "SocialPointLoginClientToken";

		private const string UserIdStorageKey = "SocialPointLoginUserId";

		private const string UserHasRegisteredStorageKey = "SocialPointLoginHasRegistered";

		private const string HttpParamSessionId = "session_id";

		private const string HttpParamDeviceModel = "device_model";

		private const string HttpParamSecurityToken = "security_token";

		private const string HttpParamClientVersion = "client_version";

		private const string HttpParamPlatform = "platform";

		private const string HttpParamClientLanguage = "client_language";

		private const string HttpParamDeviceLanguage = "device_language";

		private const string HttpParamUserIds = "ids";

		private const string HttpParamSocialPointUserIds = "sp";

		private const string HttpParamAppRequestUserIds = "to";

		private const string HttpParamAppRequestType = "type";

		private const string HttpParamTimestamp = "ts";

		private const string HttpParamPlatformVersion = "device_os";

		private const string HttpParamDeviceAid = "device_adid";

		private const string HttpParamDeviceAidEnabled = "device_adid_enabled";

		private const string HttpParamDeviceRooted = "device_rooted";

		private const string HttpParamClientBuild = "client_build";

		private const string HttpParamClientAppId = "client_appid";

		private const string HttpParamLinkConfirmToken = "confirm_link_token";

		private const string HttpParamPrivilegeToken = "privileged_session_token";

		private const string HttpParamLinkChange = "link_change";

		private const string HttpParamLinkChangeCode = "link_change_code";

		private const string HttpParamLinkDecision = "decision";

		private const string HttpParamLinkType = "provider_type";

		private const string HttpParamRequestIds = "request_ids";

		private const string AttrKeyLinksData = "linked_accounts";

		private const string AttrKeyUserId = "user_id";

		private const string AttrKeyLinkProvider = "provider_type";

		private const string AttrKeyLinkExternalId = "external_id";

		private const string AttrKeyConfirmLinkToken = "confirm_link_token";

		private const string AttrKeyLoginData = "login_data";

		private const string AttrKeyGameData = "game_data";

		private const string AttrKeyGenericData = "generic_data";

		public const string AttrKeyData = "data";

		public const string AttrKeyHttpCode = "http_code";

		public const string AttrKeySignature = "signature";

		private const string EventNameLoading = "game.loading";

		private const string EventNameError = "errors.login_error";

		private const string AttrKeyEventError = "error";

		private const string AttrKeyEventLogin = "login";

		private const string AttrKeyEventErrorType = "error_type";

		private const string AttrKeyEventErrorCode = "error_code";

		private const string AttrKeyEventErrorMessage = "error_desc";

		private const string AttrKeyEventErrorHttpCode = "error_code";

		private const string AttrKeyEventErrorData = "data";

		private const string SignatureSeparator = ":";

		private const string SignatureCodeSeparator = "-";

		private const int InvalidSecurityTokenError = 480;

		private const int InvalidSessionError = 482;

		private const int InvalidLinkDataError = 483;

		private const int InvalidProviderTokenError = 484;

		private const int InvalidPrivilegeTokenError = 486;

		private const int MaintenanceMode = 503;

		private const int LooseToLinkedError = 264;

		private const int LinkedToLooseError = 265;

		private const int LinkedToSameError = 266;

		private const int LinkedToLinkedError = 267;

		private const int ForceUpgradeError = 485;

		public const uint DefaultMaxLoginRetries = 5u;

		public const float DefaultTimeout = 30f;

		public const float DefaultActivityTimeout = 15f;

		public const bool DefaultAutoUpdateFriends = true;

		public const uint DefaultAutoUpdateFriendsPhotoSize = 0u;

		public const uint DefaultUserMappingsBlock = 50u;

		private LocalUser _user;

		private int _session;

		public ulong ImpersonatedUserId;

		private IHttpClient _httpClient;

		private string _baseUrl;

		private List<LinkInfo> _links;

		private List<LinkInfo> _pendingLinkConfirms;

		private List<User> _users;

		private bool _restartLogin;

		private ulong _userId;

		private bool _userHasRegistered;

		private bool _userHasRegisteredLoaded;

		private string _securityToken;

		private bool _linkChange;

		private int _linkChangeCode;

		private LinkInfo _linkInfo;

		private LinkState _linkState;

		private UserAgreementService _userAgreementService;

		public LocalUser User
		{
			get
			{
				return _user;
			}
			private set
			{
				_user = value;
			}
		}

		public List<User> Friends { get; private set; }

		public IDeviceInfo DeviceInfo { private get; set; }

		public IAttrStorage Storage { private get; set; }

		public float Timeout { get; set; }

		public float ActivityTimeout { private get; set; }

		public bool AutoUpdateFriends { private get; set; }

		public uint AutoUpdateFriendsPhotosSize { private get; set; }

		public uint MaxLoginRetries { private get; set; }

		public uint UserMappingsBlock { private get; set; }

		public string Language { private get; set; }

		public LoginGenericData GenericData { get; private set; }

		public string PrivilegeToken { get; set; }

		public int Session
		{
			get
			{
				return _session;
			}
		}

		public ulong UserId
		{
			get
			{
				if (ImpersonatedUserId != 0L)
				{
					return ImpersonatedUserId;
				}
				if (_userId == 0L && Storage != null)
				{
					try
					{
						Attr attr = Storage.Load("SocialPointLoginUserId");
						if (attr != null)
						{
							ulong.TryParse(attr.ToString(), out _userId);
						}
					}
					catch (Exception)
					{
					}
				}
				if (_userId == 0L)
				{
					_userId = RandomUtils.GenerateUserId();
					UserHasRegistered = false;
					StoreUserId();
				}
				return _userId;
			}
			set
			{
				_userId = value;
				UserHasRegistered = _userId != 0;
				StoreUserId();
			}
		}

		public bool UserHasRegistered
		{
			get
			{
				if (!_userHasRegisteredLoaded)
				{
					_userHasRegisteredLoaded = true;
					if (Storage != null)
					{
						try
						{
							Attr attr = Storage.Load("SocialPointLoginHasRegistered");
							_userHasRegistered = attr != null && attr.AsValue.ToBool();
						}
						catch (Exception)
						{
							_userHasRegistered = Storage.Has("SocialPointLoginUserId");
							Storage.Save("SocialPointLoginHasRegistered", new AttrBool(_userHasRegistered));
						}
					}
				}
				return _userHasRegistered;
			}
			private set
			{
				_userHasRegisteredLoaded = true;
				_userHasRegistered = value;
				if (Storage != null)
				{
					Storage.Save("SocialPointLoginHasRegistered", new AttrBool(_userHasRegistered));
				}
			}
		}

		public TrackEventDelegate TrackEvent { private get; set; }

		public string SecurityToken
		{
			get
			{
				if (string.IsNullOrEmpty(_securityToken) && Storage != null)
				{
					try
					{
						Attr attr = Storage.Load("SocialPointLoginClientToken");
						if (attr.AttrType == AttrType.VALUE)
						{
							_securityToken = attr.ToString();
						}
					}
					catch (Exception)
					{
					}
				}
				if (string.IsNullOrEmpty(_securityToken))
				{
					SecurityToken = RandomUtils.GenerateSecurityToken();
				}
				return _securityToken;
			}
			set
			{
				_securityToken = value;
				if (Storage != null)
				{
					Storage.Save("SocialPointLoginClientToken", new AttrString(_securityToken));
				}
			}
		}

		public string SessionId
		{
			get
			{
				if (User != null)
				{
					return User.SessionId;
				}
				return null;
			}
		}

		public string BaseUrl
		{
			get
			{
				return _baseUrl;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				_baseUrl = ((!value.EndsWith('/'.ToString())) ? (value + '/') : value);
			}
		}

		public bool IsLogged
		{
			get
			{
				return User.Id != 0;
			}
		}

		private string SignatureSuffix
		{
			get
			{
				string text = string.Empty;
				if (UserId != 0L)
				{
					text = UserId.ToString("X");
					if (DeviceInfo != null)
					{
						string uid = DeviceInfo.Uid;
						uid = ((uid == null || uid.Length <= 7) ? string.Empty : uid.Substring(0, 8));
						text = text + ":" + uid;
					}
				}
				else if (DeviceInfo != null)
				{
					text = DeviceInfo.Uid;
				}
				return text;
			}
		}

		public event LoginHttpRequestDelegate HttpRequestEvent = delegate
		{
		};

		public event LoginNewUserDelegate NewUserEvent = delegate
		{
		};

		public event LoginUpdateUserDelegate UpdateUserEvent = delegate
		{
		};

		public event NewGenericDataDelegate NewGenericDataEvent = delegate
		{
		};

		public event LoginNewLinkDelegate NewLinkBeforeFriendsEvent = delegate
		{
		};

		public event LoginNewLinkDelegate NewLinkAfterFriendsEvent = delegate
		{
		};

		public event LoginConfirmLinkDelegate ConfirmLinkEvent = delegate
		{
		};

		public event LoginErrorDelegate ErrorEvent = delegate
		{
		};

		public event RestartDelegate RestartEvent = delegate
		{
		};

		public SocialPointLogin(IHttpClient client, UserAgreementService userAgreementService, string baseUrl = null)
		{
			Init();
			_httpClient = client;
			_userAgreementService = userAgreementService;
			BaseUrl = baseUrl;
		}

		public void SetSession(int value)
		{
			_session = value;
		}

		[Conditional("DEBUG_SPGUI")]
		private void DebugLog(string msg)
		{
		}

		private void Init()
		{
			_userId = 0uL;
			ImpersonatedUserId = 0uL;
			_userHasRegistered = false;
			_userHasRegisteredLoaded = false;
			Friends = new List<User>();
			User = new LocalUser();
			Timeout = 30f;
			ActivityTimeout = 15f;
			AutoUpdateFriends = true;
			AutoUpdateFriendsPhotosSize = 0u;
			MaxLoginRetries = 5u;
			UserMappingsBlock = 50u;
			SecurityToken = string.Empty;
			Language = null;
			_user = new LocalUser();
			_users = new List<User>();
			_links = new List<LinkInfo>();
			_pendingLinkConfirms = new List<LinkInfo>();
			_restartLogin = true;
		}

		public void Dispose()
		{
			ClearUsersCache();
			_links.Clear();
			Friends.Clear();
			_pendingLinkConfirms.Clear();
		}

		private void AddLinkInfo(LinkInfo info)
		{
			if (!_links.Contains(info))
			{
				info.Link.AddStateChangeDelegate(delegate(LinkState state)
				{
					_linkInfo = info;
					_linkState = state;
					OnLinkStateChanged(_linkInfo, _linkState);
				});
				_links.Add(info);
			}
		}

		private Error HandleResponseErrors(HttpResponse resp, ErrorType def)
		{
			Apk03SettingsRuntime.CaptureLoginIntegrityResponse(resp);
			ErrorType type = def;
			Error error = null;
			if (resp.StatusCode == 485)
			{
				error = new Error("The game needs to be upgraded.");
				type = ErrorType.ForceUpgrade;
			}
			else if (resp.StatusCode == 503)
			{
				error = new Error("Game is under maintenance.");
				type = ErrorType.MaintenanceMode;
			}
			else if (resp.StatusCode == 482)
			{
				error = new Error("Session is invalid.");
				type = ErrorType.InvalidSession;
			}
			else if (resp.StatusCode == 483)
			{
				error = new Error("Link data is invalid.");
				type = ErrorType.InvalidLinkData;
			}
			else if (resp.StatusCode == 484)
			{
				error = new Error("Provider token is invalid.");
				type = ErrorType.InvalidProviderToken;
			}
			else if (resp.StatusCode == 480)
			{
				error = new Error("The user cannot be recovered.");
				type = ErrorType.InvalidSecurityToken;
			}
			else if (resp.StatusCode == 486)
			{
				error = new Error("Privilege token is invalid.");
				type = ErrorType.InvalidPrivilegeToken;
			}
			else if (resp.HasConnectionError)
			{
				error = ((resp.StatusCode != 408) ? new Error("The connection could not be established.") : new Error("The connection timed out."));
				type = ErrorType.Connection;
			}
			if (Error.IsNullOrEmpty(error) && resp.HasError)
			{
				error = resp.Error;
			}
			if (!Error.IsNullOrEmpty(error))
			{
				JsonAttrParser jsonAttrParser = new JsonAttrParser();
				AttrDic attrDic = new AttrDic();
				try
				{
					Attr data = jsonAttrParser.Parse(resp.Body);
					Error error2 = AttrUtils.GetError(data);
					if (!Error.IsNullOrEmpty(error2))
					{
						error = error2;
					}
				}
				catch (Exception)
				{
				}
				attrDic.SetValue("http_code", resp.StatusCode);
				NotifyError(type, error, attrDic);
			}
			return error;
		}

		public string GetUrl(string uri)
		{
			string format = _baseUrl + "{0}/{1}" + '/' + uri.TrimStart('/');
			string arg = "0";
			if (DeviceInfo != null)
			{
				arg = DeviceInfo.Uid;
			}
			return string.Format(format, UserId.ToString(), arg);
		}

		private void DoLogin(ErrorDelegate cbk, uint retry, LinkFilter filter)
		{
			_pendingLinkConfirms.Clear();
			if (retry > MaxLoginRetries)
			{
				Error err = new Error("Max amount of login retries reached.");
				NotifyError(ErrorType.LoginMaxRetries, err);
				OnLoginEnd(err, cbk);
				return;
			}
			HttpRequest httpRequest = new HttpRequest(GetUrl("user/login"), HttpRequest.MethodType.POST);
			SetupLoginHttpRequest(httpRequest);
			if (this.HttpRequestEvent != null)
			{
				this.HttpRequestEvent(httpRequest);
			}
			_httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				OnLogin(resp, cbk, retry, filter);
			});
		}

		private void OnLogin(HttpResponse resp, ErrorDelegate cbk, uint retry, LinkFilter filter)
		{
			if (resp.StatusCode == 480 && !UserHasRegistered)
			{
				ClearUserId();
				DoLogin(cbk, retry + 1, filter);
				return;
			}
			Error err = HandleResponseErrors(resp, ErrorType.Login);
			if (!Error.IsNullOrEmpty(err))
			{
				OnLoginEnd(err, cbk);
				return;
			}
			OnNewLocalUser(resp);
			if (ImpersonatedUserId == 0L)
			{
				NextLinkLogin(null, cbk, filter);
			}
			else
			{
				OnLoginEnd(err, cbk);
			}
		}

		private void OnLoginEnd(Error err, ErrorDelegate cbk)
		{
			if (Error.IsNullOrEmpty(err))
			{
				_linkChange = false;
				_linkChangeCode = 0;
			}
			if (Error.IsNullOrEmpty(err) && AutoUpdateFriends && AutoUpdateFriendsPhotosSize != 0)
			{
				GetUsersPhotos(new List<User> { User }, AutoUpdateFriendsPhotosSize, delegate(List<User> users, Error err2)
				{
					if (cbk != null)
					{
						cbk(err2);
					}
				});
			}
			else if (cbk != null)
			{
				cbk(err);
			}
		}

		private void OnLinkLogin(LinkInfo info, Error err, ErrorDelegate cbk, LinkFilter filter)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				AttrDic attrDic = new AttrDic();
				attrDic.SetValue("provider_type", info.Link.Name);
				NotifyError(ErrorType.LinkLogin, err, attrDic);
			}
			NextLinkLogin(info, cbk, filter);
		}

		private LinkInfo GetNextLinkInfo(LinkInfo info, LinkFilter filter)
		{
			if (info != null)
			{
				int num = _links.IndexOf(info);
				if (num != -1)
				{
					num++;
					if (_links.Count > num)
					{
						return _links.GetRange(num, _links.Count - num).FirstOrDefault((LinkInfo item) => item.MatchesFilter(filter));
					}
					return null;
				}
				return null;
			}
			if (_links.Count == 0)
			{
				return null;
			}
			return null;
		}

		private void NextLinkLogin(LinkInfo info, ErrorDelegate cbk, LinkFilter filter)
		{
			info = GetNextLinkInfo(info, filter);
			if (info == null)
			{
				OnLoginEnd(null, cbk);
			}
			else
			{
				DoLinkLogin(info, cbk, filter);
			}
		}

		private void DoLinkLogin(LinkInfo info, ErrorDelegate cbk, LinkFilter filter)
		{
			info.Link.Login(delegate(Error err)
			{
				OnLinkLogin(info, err, cbk, filter);
			});
		}

		private void OnLinkStateChanged(LinkInfo info, LinkState state)
		{
			if (ImpersonatedUserId != 0L)
			{
				return;
			}
			switch (state)
			{
			case LinkState.Disconnected:
				CleanOldFriends();
				break;
			case LinkState.Connected:
			{
				LocalUser localUser = ((!(_user != null)) ? new LocalUser() : new LocalUser(_user));
				info.Link.UpdateLocalUser(localUser);
				if (localUser != null && _user != null && localUser.Links.SequenceEqual(_user.Links))
				{
					UpdateLinkData(info, false);
					break;
				}
				info.LinkData = info.Link.GetLinkData();
				HttpRequest httpRequest = new HttpRequest();
				SetupHttpRequest(httpRequest, "user/link");
				httpRequest.AddParam("security_token", SecurityToken);
				httpRequest.AddParam("provider_type", info.Link.Name);
				using (IEnumerator<KeyValuePair<string, Attr>> enumerator = info.LinkData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						httpRequest.AddParam(enumerator.Current.Key, enumerator.Current.Value);
					}
				}
				_httpClient.Send(httpRequest, delegate(HttpResponse resp)
				{
					OnNewLinkResponse(info, resp);
				});
				break;
			}
			}
		}

		private void OnNewLinkResponse(LinkInfo info, HttpResponse resp)
		{
			LinkConfirmType linkConfirmType = LinkConfirmType.None;
			switch (resp.StatusCode)
			{
			case 265:
				linkConfirmType = LinkConfirmType.LinkedToLoose;
				break;
			case 267:
				linkConfirmType = LinkConfirmType.LinkedToLinked;
				break;
			case 264:
				linkConfirmType = LinkConfirmType.LooseToLinked;
				break;
			case 266:
				resp.StatusCode = 200;
				break;
			}
			if (!resp.HasError && linkConfirmType != LinkConfirmType.None)
			{
				Attr attr = null;
				try
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					attr = jsonAttrParser.Parse(resp.Body);
				}
				catch (Exception ex)
				{
					Error err = new Error(ex.ToString());
					NotifyError(ErrorType.LinkParse, err, info.LinkData);
				}
				if (attr != null)
				{
					AttrDic asDic = attr.AsDic;
					string text = asDic.GetValue("confirm_link_token").AsValue.ToString();
					info.Token = text;
					info.ConfirmType = linkConfirmType;
					NotifyConfirmLink(info, linkConfirmType, text, attr);
				}
			}
			else
			{
				Error err2 = HandleResponseErrors(resp, ErrorType.Link);
				if (Error.IsNullOrEmpty(err2))
				{
					UpdateLinkData(info, false);
				}
			}
		}

		private void NotifyConfirmLink(LinkInfo info, LinkConfirmType type, string linkToken, Attr data)
		{
			bool flag = _pendingLinkConfirms.Count != 0;
			_pendingLinkConfirms.Add(info);
			if (flag)
			{
				return;
			}
			if (this.ConfirmLinkEvent != null)
			{
				this.ConfirmLinkEvent(info.Link, type, data, delegate(LinkConfirmDecision decision)
				{
					OnConfirmLinkNotifyBack(info, type, linkToken, decision);
				});
			}
			else
			{
				CancelLink(info);
			}
		}

		private void OnConfirmLinkNotifyBack(LinkInfo info, LinkConfirmType type, string linkToken, LinkConfirmDecision decision)
		{
			if (info.Token == linkToken)
			{
				ConfirmLink(linkToken, decision, delegate
				{
					OnConfirmLinkNotifyBackEnd(info);
				});
			}
		}

		private void OnConfirmLinkNotifyBackEnd(LinkInfo info)
		{
			_pendingLinkConfirms.Remove(info);
			if (_pendingLinkConfirms.Count > 0)
			{
				LinkInfo linkInfo = _pendingLinkConfirms.First();
				_pendingLinkConfirms.Remove(linkInfo);
				NotifyConfirmLink(linkInfo, linkInfo.ConfirmType, linkInfo.Token, linkInfo.LinkData);
			}
		}

		private void CancelLink(LinkInfo info)
		{
			info.Link.Logout();
		}

		private List<UserMapping> LoadUserLinks(Attr data)
		{
			List<UserMapping> list = new List<UserMapping>();
			if (data.AttrType == AttrType.LIST)
			{
				AttrList asList = data.AsList;
				IEnumerator<Attr> enumerator = asList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					AttrDic asDic = enumerator.Current.AsDic;
					string provider = asDic.GetValue("provider_type").AsValue.ToString();
					string id = asDic.GetValue("external_id").AsValue.ToString();
					list.Add(new UserMapping(id, provider));
				}
			}
			else if (data.AttrType == AttrType.DICTIONARY)
			{
				AttrDic asDic2 = data.AsDic;
				IEnumerator<KeyValuePair<string, Attr>> enumerator2 = asDic2.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string key = enumerator2.Current.Key;
					string id2 = enumerator2.Current.Value.AsValue.ToString();
					list.Add(new UserMapping(id2, key));
				}
			}
			return list;
		}

		private User LoadUser(Attr data)
		{
			if (data.AttrType != AttrType.DICTIONARY)
			{
				return null;
			}
			AttrDic asDic = data.AsDic;
			if (asDic.ContainsKey("user_id"))
			{
				ulong result = 0uL;
				ulong.TryParse(asDic.GetValue("user_id").ToString(), out result);
				if (result == 0L)
				{
					return null;
				}
				List<UserMapping> links = LoadUserLinks(asDic.Get("linked_accounts"));
				return new User(result, links);
			}
			return null;
		}

		private LocalUser LoadLocalUser(Attr data)
		{
			User user = LoadUser(data);
			if (user == null)
			{
				return null;
			}
			return new LocalUser(user.Id, user.Links, data);
		}

		private void OnNewLocalUser(HttpResponse resp)
		{
			Attr attr = null;
			try
			{
				JsonAttrParser jsonAttrParser = new JsonAttrParser();
				attr = jsonAttrParser.Parse(resp.Body);
			}
			catch (Exception ex)
			{
				Error err = new Error(ex.ToString());
				NotifyError(ErrorType.UserParse, err);
				return;
			}
			ulong id = User.Id;
			AttrDic asDic = attr.AsDic;
			Attr data = null;
			if (asDic != null)
			{
				data = asDic.Get("login_data");
				_user = LoadLocalUser(data);
			}
			GenericData = null;
			if (asDic.ContainsKey("generic_data"))
			{
				GenericData = new LoginGenericData(asDic.Get("generic_data"));
				if (GenericData.Upgrade.Type == UpgradeType.Forced)
				{
					Error err2 = new Error(GenericData.Upgrade.Message);
					NotifyError(ErrorType.ForceUpgrade, err2, asDic);
					return;
				}
				TimeUtils.Offset = GenericData.DeltaTime;
				if (this.NewGenericDataEvent != null)
				{
					this.NewGenericDataEvent(asDic.Get("generic_data"));
				}
			}
			if (_user != null)
			{
				if (UserId != _user.Id)
				{
					UserId = _user.Id;
				}
				UserHasRegistered = true;
				List<LinkInfo>.Enumerator enumerator = _links.GetEnumerator();
				while (enumerator.MoveNext())
				{
					enumerator.Current.Link.OnNewLocalUser(_user);
				}
				_userAgreementService.LoadUserData(data);
				if (id != User.Id)
				{
					NotifyNewUser(attr);
				}
				else
				{
					NotifyUpdateUser(attr);
				}
			}
			else
			{
				Error err3 = new Error("Could not load the user.");
				AttrDic attrDic = new AttrDic();
				attrDic.Set("data", attr);
				NotifyError(ErrorType.UserParse, err3, attrDic);
			}
		}

		private static int GetLinkConfirmTypeCode(LinkConfirmType type)
		{
			switch (type)
			{
			case LinkConfirmType.LinkedToLinked:
				return 267;
			case LinkConfirmType.LinkedToLoose:
				return 265;
			case LinkConfirmType.LooseToLinked:
				return 264;
			default:
				return 0;
			}
		}

		private void OnLinkConfirmResponse(LinkInfo info, LinkConfirmDecision decision, HttpResponse resp, ErrorDelegate cbk)
		{
			Error err = HandleResponseErrors(resp, ErrorType.Link);
			bool flag = false;
			int linkChangeCode = 0;
			if (info != null)
			{
				linkChangeCode = GetLinkConfirmTypeCode(info.ConfirmType);
				info.Token = string.Empty;
				info.ConfirmType = LinkConfirmType.None;
			}
			if (Error.IsNullOrEmpty(err))
			{
				if (decision == LinkConfirmDecision.Change)
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = null;
					try
					{
						attr = jsonAttrParser.Parse(resp.Body);
						if (attr != null)
						{
							ulong result = 0uL;
							ulong.TryParse(attr.ToString(), out result);
							if (result != 0L)
							{
								if (result != UserId)
								{
									_linkChangeCode = linkChangeCode;
									_linkChange = true;
									UserId = result;
									flag = true;
								}
							}
							else
							{
								ClearUserId();
								flag = true;
							}
						}
						err = new Error("Confirm response did no contain a valid user id.");
					}
					catch (Exception ex)
					{
						err = new Error(ex.ToString());
					}
					if (!Error.IsNullOrEmpty(err))
					{
						AttrDic attrDic = new AttrDic();
						attrDic.Set("data", attr);
						NotifyError(ErrorType.LinkConfirmParse, err, attrDic);
					}
				}
				if (info != null)
				{
					if (decision == LinkConfirmDecision.Cancel)
					{
						CancelLink(info);
					}
					else
					{
						UpdateLinkData(info, flag);
					}
				}
			}
			if (cbk != null)
			{
				cbk(err);
			}
			if (flag)
			{
				info.Pending = true;
				restart();
			}
		}

		private void restart()
		{
			this.RestartEvent();
			if (_restartLogin)
			{
				Login();
			}
		}

		private void NotifyNewUser(Attr data)
		{
			this.NewUserEvent(data);
		}

		private void NotifyUpdateUser(Attr data)
		{
			this.UpdateUserEvent(data);
		}

		private void NotifyNewLink(LinkInfo info, bool beforeFriends)
		{
			if (beforeFriends)
			{
				this.NewLinkBeforeFriendsEvent(info.Link);
			}
			else
			{
				this.NewLinkAfterFriendsEvent(info.Link);
			}
		}

		public void NotifyError(ErrorType type, Error err, AttrDic data = null)
		{
			if (data == null)
			{
				data = new AttrDic();
			}
			string text = string.Empty + (int)type;
			if (data.ContainsKey("http_code"))
			{
				text = text + "-" + data.GetValue("http_code");
			}
			string val = text + ":" + SignatureSuffix;
			data.SetValue("signature", val);
			if (TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic();
				AttrDic attrDic2 = new AttrDic();
				attrDic.Set("error", attrDic2);
				AttrDic attrDic3 = new AttrDic();
				attrDic2.Set("login", attrDic3);
				attrDic3.SetValue("error_type", (int)type);
				attrDic3.SetValue("error_code", err.Code);
				attrDic3.SetValue("error_desc", err.Msg);
				int val2 = 0;
				if (data.AsDic.ContainsKey("http_code"))
				{
					val2 = data.AsDic.GetValue("http_code").ToInt();
				}
				attrDic3.SetValue("error_code", val2);
				attrDic3.Set("data", data);
				if (type != ErrorType.LinkLogin)
				{
					TrackEvent("errors.login_error", attrDic);
				}
			}
			if (this.ErrorEvent != null)
			{
				this.ErrorEvent(type, err.ToString(), data);
			}
		}

		private void OnAppRequestResponse(HttpResponse resp, AppRequest req, ErrorDelegate cbk)
		{
			Error err = HandleResponseErrors(resp, ErrorType.AppRequest);
			if (Error.IsNullOrEmpty(err))
			{
				OnAppRequestLinkNotified(null, req, null, cbk);
			}
			else
			{
				OnAppRequestEnd(req, err, cbk);
			}
		}

		private void OnAppRequestLinkNotified(LinkInfo info, AppRequest req, Error err, ErrorDelegate cbk)
		{
			if (Error.IsNullOrEmpty(err))
			{
				info = GetNextLinkInfo(info, LinkFilter.All);
				if (info != null)
				{
					info.Link.NotifyAppRequestRecipients(req, delegate(Error err2)
					{
						OnAppRequestLinkNotified(info, req, err2, cbk);
					});
					return;
				}
			}
			OnAppRequestEnd(req, err, cbk);
		}

		private void OnAppRequestEnd(AppRequest req, Error err, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(err);
			}
		}

		private void UpdateLinkData(LinkInfo info, bool disableUpdatingFriends)
		{
			info.Link.UpdateLocalUser(_user);
			NotifyNewLink(info, true);
			if (!disableUpdatingFriends && AutoUpdateFriends)
			{
				List<UserMapping> mappings = new List<UserMapping>();
				info.Link.GetFriendsData(ref mappings);
				UpdateFriends(mappings, delegate
				{
					NotifyNewLink(info, false);
				});
			}
			else
			{
				NotifyNewLink(info, false);
			}
		}

		private void OnUpdateFriendsResponse(HttpResponse resp, List<UserMapping> mappings, uint block, LoginUsersDelegate cbk)
		{
			if (block != 0)
			{
				Error err = HandleResponseErrors(resp, ErrorType.Friends);
				if (!Error.IsNullOrEmpty(err))
				{
					OnUpdateFriendsEnd(mappings, err, cbk);
					return;
				}
				List<User> users = Friends;
				err = ParseUsersResponse(resp, ref users);
				if (!Error.IsNullOrEmpty(err))
				{
					OnUpdateFriendsEnd(mappings, err, cbk);
					return;
				}
				Friends = users;
			}
			HttpRequest httpRequest = new HttpRequest();
			SetupHttpRequest(httpRequest, "user/link/mapping");
			if (SetupUserMappingsHttpRequest(httpRequest, mappings, block))
			{
				_httpClient.Send(httpRequest, delegate(HttpResponse resp2)
				{
					OnUpdateFriendsResponse(resp2, mappings, block + 1, cbk);
				});
			}
			else
			{
				OnUpdateFriendsEnd(mappings, null, cbk);
			}
		}

		private void OnUpdateFriendsEnd(List<UserMapping> mappings, Error err, LoginUsersDelegate cbk)
		{
			List<User> list = Friends.Where((User u) => mappings.Where((UserMapping map) => u.HasLink(map.Id)).Count() > 0).ToList();
			if (AutoUpdateFriendsPhotosSize != 0 && list.Count > 0)
			{
				GetUsersPhotos(list, AutoUpdateFriendsPhotosSize, cbk);
			}
			else if (cbk != null)
			{
				UpdateUsersCache(list);
				cbk(Friends, err);
			}
		}

		private void OnUserPhotoLink(LinkInfo info, User user, List<User> users, uint photoSize, Error err, LoginUsersDelegate cbk)
		{
			if (user == null)
			{
				if (users.Count > 0)
				{
					OnUserPhotoLink(info, users.First(), users, photoSize, err, cbk);
				}
				else
				{
					OnUsersPhotosEnd(users, err, cbk);
				}
				return;
			}
			if (user.AppInstalled)
			{
				GetCachedUserById(user.Id, ref user);
			}
			info = GetNextLinkInfo(info, LinkFilter.All);
			if (info != null)
			{
				info.Link.UpdateUserPhoto(user, photoSize, delegate(Error err2)
				{
					OnUserPhotoLink(info, user, users, photoSize, err2, cbk);
				});
				return;
			}
			int num = users.IndexOf(user);
			if (num != -1)
			{
				num++;
				if (users.Count > num)
				{
					user = users[num];
				}
				else
				{
					user = null;
				}
			}
			else
			{
				user = null;
			}
			if (user != null)
			{
				OnUserPhotoLink(null, user, users, photoSize, err, cbk);
			}
			else
			{
				OnUsersPhotosEnd(users, err, cbk);
			}
		}

		private void OnUsersPhotosEnd(List<User> users, Error err, LoginUsersDelegate cbk)
		{
			UpdateUsersCache(users);
			OnUsersEnd(users, err, cbk);
		}

		private void OnUsersEnd(List<User> users, Error err, LoginUsersDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(users, err);
			}
		}

		private void OnGetUsersByIdResponse(HttpResponse resp, List<UserMapping> mappings, uint block, uint photoSize, List<User> users, LoginUsersDelegate cbk)
		{
			Error err = resp.Error;
			if (Error.IsNullOrEmpty(err) && block != 0)
			{
				err = HandleResponseErrors(resp, ErrorType.Users);
			}
			if (Error.IsNullOrEmpty(err) && block != 0)
			{
				err = ParseUsersResponse(resp, ref users);
			}
			if (Error.IsNullOrEmpty(err))
			{
				HttpRequest httpRequest = new HttpRequest();
				SetupHttpRequest(httpRequest, "user/link/mapping");
				if (SetupUserMappingsHttpRequest(httpRequest, mappings, block))
				{
					httpRequest.AddQueryParam("session_id", User.SessionId);
					_httpClient.Send(httpRequest, delegate(HttpResponse resp2)
					{
						OnGetUsersByIdResponse(resp2, mappings, block + 1, photoSize, users, cbk);
					});
					return;
				}
			}
			OnGetUsersByIdEnd(photoSize, users, err, cbk);
		}

		private void OnGetUsersByIdEnd(uint photoSize, List<User> users, Error err, LoginUsersDelegate cbk)
		{
			UpdateUsersCache(users);
			if (Error.IsNullOrEmpty(err) && photoSize != 0)
			{
				GetUsersPhotos(users, photoSize, delegate(List<User> u, Error err2)
				{
					OnUsersEnd(u, err2, cbk);
				});
			}
			else
			{
				OnUsersEnd(users, err, cbk);
			}
		}

		private Error ParseUsersResponse(HttpResponse resp, ref List<User> users)
		{
			if (resp.Body.Length > 0)
			{
				AttrList attrList = new AttrList();
				try
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					attrList = jsonAttrParser.Parse(resp.Body).AsList;
				}
				catch (Exception ex)
				{
					NotifyError(ErrorType.UsersParse, new Error(ex.ToString()));
					return new Error(ex.ToString());
				}
				IEnumerator<Attr> enumerator = attrList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					AttrDic asDic = enumerator.Current.AsDic;
					User tmpUser = LoadUser(asDic);
					if (tmpUser != null)
					{
						List<LinkInfo>.Enumerator enumerator2 = _links.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							enumerator2.Current.Link.UpdateUser(tmpUser);
						}
						users.RemoveAll((User u) => u == tmpUser);
						users.Add(tmpUser);
					}
				}
			}
			return null;
		}

		private bool GetCachedUserById(ulong userId, ref User user)
		{
			if (User.Id == userId)
			{
				user.Combine(User);
				return true;
			}
			User user2 = _users.FirstOrDefault((User item) => item.Id == userId);
			if (user2 != null)
			{
				user.Combine(user2);
			}
			return user2 != null;
		}

		private bool GetCachedUserByTempId(string tempId, ref User user)
		{
			if (User.TempId == tempId)
			{
				user.Combine(User);
				return true;
			}
			User user2 = _users.FirstOrDefault((User item) => item.TempId == tempId);
			if (user2 != null)
			{
				user.Combine(user2);
			}
			return user2 != null;
		}

		private void UpdateUsersCache(List<User> tmpUsers)
		{
			List<User>.Enumerator enumerator = tmpUsers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (User == enumerator.Current)
				{
					User.Combine(enumerator.Current);
				}
				User user = Friends.FirstOrDefault((User item) => item == enumerator.Current);
				if (user != null)
				{
					user.Combine(enumerator.Current);
				}
				User user2 = _users.FirstOrDefault((User item) => item == enumerator.Current);
				if (user2 != null)
				{
					user2.Combine(enumerator.Current);
				}
				else
				{
					_users.Add(enumerator.Current);
				}
			}
		}

		private void CleanOldFriends()
		{
			Friends.RemoveAll((User u) => _links.FirstOrDefault((LinkInfo lInfo) => lInfo.Link.IsFriend(u)) == null);
		}

		private void StoreUserId()
		{
			if (Storage != null)
			{
				Storage.Save("SocialPointLoginUserId", new AttrString(UserId.ToString()));
			}
		}

		private bool SetupUserMappingsHttpRequest(HttpRequest req, List<UserMapping> mappings, uint block)
		{
			if (UserMappingsBlock == 0 && block != 0)
			{
				return false;
			}
			int num = (int)(block * UserMappingsBlock);
			if (mappings.Count <= num)
			{
				return false;
			}
			AttrDic attrDic = new AttrDic();
			int num2 = (int)((UserMappingsBlock != 0) ? (num + UserMappingsBlock) : mappings.Count);
			if (num2 > mappings.Count)
			{
				num2 = mappings.Count;
			}
			List<UserMapping>.Enumerator enumerator = mappings.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UserMapping current = enumerator.Current;
				if (!attrDic.ContainsKey(current.Provider))
				{
					attrDic.Set(current.Provider, new AttrList());
				}
				attrDic.Get(current.Provider).AsList.AddValue(current.Id);
			}
			JsonAttrSerializer jsonAttrSerializer = new JsonAttrSerializer();
			req.AddParam("ids", jsonAttrSerializer.SerializeString(attrDic));
			return true;
		}

		private void SetupLoginHttpRequest(HttpRequest req)
		{
			req.AddHeader("Accept", "application/json");
			req.AcceptCompressed = true;
			if (req.Timeout == 0f)
			{
				req.Timeout = Timeout;
			}
			if (req.ActivityTimeout == 0f)
			{
				req.ActivityTimeout = ActivityTimeout;
			}
			string securityToken = SecurityToken;
			if (!req.HasParam("security_token") && !string.IsNullOrEmpty(securityToken))
			{
				req.AddParam("security_token", securityToken);
			}
			if (!req.HasParam("ts"))
			{
				req.AddParam("ts", TimeUtils.GetTimestamp(DateTime.UtcNow).ToString());
			}
			if (DeviceInfo != null)
			{
				if (!req.HasParam("device_model"))
				{
					req.AddParam("device_model", DeviceInfo.String);
				}
				if (!req.HasParam("client_version"))
				{
					req.AddParam("client_version", DeviceInfo.AppInfo.ShortVersion);
				}
				if (!req.HasParam("platform"))
				{
					req.AddParam("platform", DeviceInfo.Platform);
				}
				if (!req.HasParam("client_language"))
				{
					req.AddParam("client_language", Language);
				}
				if (!req.HasParam("device_language"))
				{
					req.AddParam("device_language", DeviceInfo.AppInfo.Language);
				}
				if (!req.HasParam("client_build"))
				{
					req.AddParam("client_build", DeviceInfo.AppInfo.Version);
				}
				if (!req.HasParam("client_appid"))
				{
					req.AddParam("client_appid", DeviceInfo.AppInfo.Id);
				}
				if (!req.HasParam("device_os"))
				{
					req.AddParam("device_os", DeviceInfo.PlatformVersion);
				}
				if (!req.HasParam("device_adid"))
				{
					req.AddParam("device_adid", DeviceInfo.AdvertisingId);
				}
				if (!req.HasParam("device_adid_enabled"))
				{
					req.AddParam("device_adid_enabled", (!DeviceInfo.AdvertisingIdEnabled) ? "0" : "1");
				}
				if (!req.HasParam("device_rooted"))
				{
					req.AddParam("device_rooted", (!DeviceInfo.Rooted) ? "0" : "1");
				}
				if (!req.HasParam("privileged_session_token") && !string.IsNullOrEmpty(PrivilegeToken))
				{
					req.AddParam("privileged_session_token", PrivilegeToken);
				}
			}
			if (!req.HasParam("link_change"))
			{
				req.AddParam("link_change", (!_linkChange) ? "0" : "1");
			}
			if (!req.HasParam("link_change_code"))
			{
				req.AddParam("link_change_code", new AttrInt(_linkChangeCode));
			}
			Apk03SettingsRuntime.AttachLoginIntegrity(req);
		}

		public void Login(ErrorDelegate cbk = null, LinkFilter filter = LinkFilter.Auto)
		{
			if (TrackEvent != null)
			{
				TrackEvent("game.loading", new AttrDic());
			}
			DoLogin(cbk, 0u, filter);
		}

		public void LoginLinks(ErrorDelegate cbk = null)
		{
			NextLinkLogin(null, cbk, LinkFilter.Normal);
		}

		public void LoginLink(ILink link, ErrorDelegate cbk = null, LinkFilter linkFilter = LinkFilter.Auto)
		{
			LinkInfo info = _links.FirstOrDefault((LinkInfo item) => item.Link == link);
			DoLinkLogin(info, cbk, linkFilter);
		}

		public void AddLink(ILink link, LinkMode mode = LinkMode.Auto)
		{
			AddLinkInfo(new LinkInfo(link, mode));
		}

		public bool RemoveLink(ILink link)
		{
			LinkInfo linkInfo = _links.FirstOrDefault((LinkInfo item) => item.Link == link);
			if (linkInfo != null)
			{
				return _links.Remove(linkInfo);
			}
			return false;
		}

		public void ConfirmLink(string linkToken, LinkConfirmDecision decision, ErrorDelegate cbk = null)
		{
			LinkInfo linkInfo = _links.FirstOrDefault((LinkInfo item) => item.Token == linkToken);
			HttpRequest httpRequest = new HttpRequest();
			SetupHttpRequest(httpRequest, "user/link/confirm");
			httpRequest.AddParam("security_token", SecurityToken);
			httpRequest.AddParam("confirm_link_token", linkToken);
			httpRequest.AddParam("decision", decision.ToString().ToLower());
			if (linkInfo != null)
			{
				linkInfo.Token = string.Empty;
			}
			_httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				OnLinkConfirmResponse(linkInfo, decision, resp, cbk);
			});
		}

		public void ClearClientToken()
		{
			_securityToken = null;
			if (Storage != null)
			{
				Storage.Remove("SocialPointLoginClientToken");
			}
		}

		public void ClearUserId()
		{
			_userId = 0uL;
			_userHasRegistered = false;
			_userHasRegisteredLoaded = true;
			if (Storage != null)
			{
				Storage.Remove("SocialPointLoginUserId");
				Storage.Remove("SocialPointLoginHasRegistered");
			}
		}

		public void ClearUser()
		{
			User = new LocalUser();
		}

		public void ClearUsersCache()
		{
			_users.Clear();
		}

		public void GetFriendsByTempId(List<string> userIds, List<User> users)
		{
			List<User>.Enumerator enumerator = Friends.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string value = userIds.FirstOrDefault((string tmpId) => tmpId == enumerator.Current.TempId);
				if (!string.IsNullOrEmpty(value))
				{
					users.Add(enumerator.Current);
				}
			}
		}

		public void SetupHttpRequest(HttpRequest req, string Uri)
		{
			if (req.Timeout == 0f)
			{
				req.Timeout = Timeout;
			}
			if (req.ActivityTimeout == 0f)
			{
				req.ActivityTimeout = ActivityTimeout;
			}
			req.Method = HttpRequest.MethodType.POST;
			req.Url = new Uri(GetUrl(Uri));
			SetupSessionParameter(req);
		}

		public void SetupSessionParameter(HttpRequest req)
		{
			if (User != null && !string.IsNullOrEmpty(User.SessionId))
			{
				req.AddQueryParam("session_id", User.SessionId);
			}
		}

		public void UpdateFriends(LoginUsersDelegate cbk = null)
		{
			List<UserMapping> mappings = new List<UserMapping>();
			List<LinkInfo>.Enumerator enumerator = _links.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Link.GetFriendsData(ref mappings);
			}
			UpdateFriends(mappings, cbk);
		}

		public void UpdateFriends(List<UserMapping> mappings, LoginUsersDelegate cbk = null)
		{
			if (mappings.Count > 0)
			{
				HttpResponse resp = new HttpResponse();
				OnUpdateFriendsResponse(resp, mappings, 0u, cbk);
			}
			else if (cbk != null)
			{
				cbk(Friends, null);
			}
		}

		public void GetUsersPhotos(List<User> users, uint photoSize, LoginUsersDelegate cbk = null)
		{
			if (users.Count == 0)
			{
				OnUsersPhotosEnd(users, null, cbk);
			}
			else
			{
				OnUserPhotoLink(null, null, users, photoSize, null, cbk);
			}
		}

		public void GetUsersPhotosById(List<ulong> userIds, uint photoSize, LoginUsersDelegate cbk = null)
		{
			GetUsersById(userIds, photoSize, cbk);
		}

		public void GetUsersPhotosByTempId(List<string> userIds, uint photoSize, LoginUsersDelegate cbk = null)
		{
			List<User> list = new List<User>();
			List<string>.Enumerator enumerator = userIds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				User user = new User();
				if (GetCachedUserByTempId(enumerator.Current, ref user))
				{
					list.Add(user);
				}
			}
			GetUsersPhotos(list, photoSize, cbk);
		}

		public void GetUsersById(List<ulong> userIds, LoginUsersDelegate cbk = null)
		{
			GetUsersById(userIds, 0u, cbk);
		}

		public void GetUsersById(List<ulong> userIds, uint photoSize, LoginUsersDelegate cbk = null)
		{
			List<User> list = new List<User>();
			List<UserMapping> list2 = new List<UserMapping>();
			List<ulong>.Enumerator enumerator = userIds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				User user = new User();
				if (GetCachedUserById(enumerator.Current, ref user))
				{
					list.Add(user);
				}
				else
				{
					list2.Add(new UserMapping(enumerator.Current.ToString(), "sp"));
				}
			}
			HttpResponse resp = new HttpResponse();
			OnGetUsersByIdResponse(resp, list2, 0u, photoSize, list, cbk);
		}

		public void GetCachedUsersById(List<ulong> userIds, ref List<User> users)
		{
			List<ulong>.Enumerator enumerator = userIds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				User user = new User();
				if (GetCachedUserById(enumerator.Current, ref user))
				{
					users.Add(user);
				}
			}
		}

		public void GetCachedUsersByTempId(List<string> userIds, ref List<User> users)
		{
			List<string>.Enumerator enumerator = userIds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				User user = new User();
				if (GetCachedUserByTempId(enumerator.Current, ref user))
				{
					users.Add(user);
				}
			}
		}

		public void SendAppRequest(AppRequest req, ErrorDelegate cbk = null)
		{
			HttpRequest httpRequest = new HttpRequest();
			SetupHttpRequest(httpRequest, "requests");
			AttrDic attrDic = new AttrDic();
			attrDic.Set("type", new AttrString(req.Type));
			AttrDic attrDic2 = new AttrDic();
			List<User>.Enumerator enumerator = req.Recipients.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UserMapping appRequestRecipient = enumerator.Current.AppRequestRecipient;
				if (appRequestRecipient.Id != null)
				{
					if (appRequestRecipient.Provider == null)
					{
						appRequestRecipient.Provider = "sp";
					}
					if (!attrDic2.ContainsKey(appRequestRecipient.Provider))
					{
						attrDic2.Set(appRequestRecipient.Provider, new AttrList());
					}
					attrDic2.Get(appRequestRecipient.Provider).AsList.AddValue(appRequestRecipient.Id);
				}
			}
			attrDic.Set("to", attrDic2);
			httpRequest.Body = new JsonAttrSerializer().Serialize(attrDic);
			_httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				OnAppRequestResponse(resp, req, cbk);
			});
		}

		public void GetReceivedAppRequests(AppRequestDelegate cbk = null)
		{
			HttpRequest httpRequest = new HttpRequest();
			SetupHttpRequest(httpRequest, "requests");
			httpRequest.Method = HttpRequest.MethodType.GET;
			_httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				OnReceivedAppRequestResponse(resp, cbk);
			});
		}

		public void OnReceivedAppRequestResponse(HttpResponse resp, AppRequestDelegate cbk)
		{
			Error err = HandleResponseErrors(resp, ErrorType.ReceiveAppRequests);
			List<AppRequest> list = new List<AppRequest>();
			if (Error.IsNullOrEmpty(err))
			{
				JsonAttrParser jsonAttrParser = new JsonAttrParser();
				Attr attr = null;
				try
				{
					attr = jsonAttrParser.Parse(resp.Body);
					if (attr != null)
					{
						if (attr.AttrType == AttrType.DICTIONARY)
						{
							AttrDic asDic = attr.AsDic;
							IEnumerator<KeyValuePair<string, Attr>> enumerator = asDic.GetEnumerator();
							while (enumerator.MoveNext())
							{
								AttrDic asDic2 = enumerator.Current.Value.AsDic;
								asDic2["id"] = new AttrString(enumerator.Current.Key);
								AppRequest item = new AppRequest(asDic2["type"].AsValue.ToString(), asDic2);
								list.Add(item);
							}
						}
						else if (attr.AttrType == AttrType.LIST)
						{
							AttrList asList = attr.AsList;
							IEnumerator<Attr> enumerator2 = asList.GetEnumerator();
							while (enumerator2.MoveNext())
							{
								AttrDic asDic3 = enumerator2.Current.AsDic;
								string type = asDic3.GetValue("type").AsValue.ToString();
								list.Add(new AppRequest(type, asDic3));
							}
						}
					}
				}
				catch (Exception ex)
				{
					err = new Error(ex.ToString());
				}
				if (!Error.IsNullOrEmpty(err))
				{
					AttrDic attrDic = new AttrDic();
					attrDic.Set("data", attr);
					NotifyError(ErrorType.ReceiveAppRequests, err, attrDic);
				}
			}
			if (cbk != null)
			{
				cbk(list, err);
			}
		}

		public void DeleteAppRequest(List<string> ids, ErrorDelegate cbk)
		{
			HttpRequest httpRequest = new HttpRequest();
			SetupHttpRequest(httpRequest, "requests");
			httpRequest.Method = HttpRequest.MethodType.DELETE;
			httpRequest.AddQueryParam("request_ids", string.Join(",", ids.ToArray()));
			_httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				OnDeleteAppRequestResponse(resp, cbk);
			});
		}

		public void OnDeleteAppRequestResponse(HttpResponse resp, ErrorDelegate cbk)
		{
			Error err = HandleResponseErrors(resp, ErrorType.ReceiveAppRequests);
			if (cbk != null)
			{
				cbk(err);
			}
		}

		public ulong ForceLoadUserId()
		{
			return UserId;
		}
	}
}
