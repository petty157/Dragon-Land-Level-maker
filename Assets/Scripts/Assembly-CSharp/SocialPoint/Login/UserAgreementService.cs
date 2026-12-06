using System;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Hardware;
using SocialPoint.Network;

namespace SocialPoint.Login
{
	public class UserAgreementService
	{
		private const string kApiUri = "/legal/agreement";

		private const string kApiParamAge = "age";

		private const string kApiParamUserId = "user_id";

		private const string kApiParamCountry = "country";

		private const string kApiParamSessionId = "session_id";

		private const string kAttrKeyData = "legal_agreement";

		private const string kAttrKeyDisplay = "display";

		private const string kAttrKeySkippable = "skippable";

		private bool _shouldDisplayPopup;

		private bool _isPopupSkippable;

		private IAppEvents _appEvents;

		private IHttpClient _httpClient;

		private SocialPointLogin _login;

		private IDeviceInfo _deviceInfo;

		public Action<bool> ShowPopupCallback;

		public bool CanShowPopup
		{
			get
			{
				return _shouldDisplayPopup;
			}
		}

		public void Init(SocialPointLogin login, IAppEvents appEvents, IHttpClient httpClient, IDeviceInfo deviceInfo)
		{
			_login = login;
			_appEvents = appEvents;
			_httpClient = httpClient;
			_deviceInfo = deviceInfo;
		}

		public void LoadUserData(Attr data)
		{
			if (data.AttrType == AttrType.DICTIONARY)
			{
				AttrDic asDic = data.AsDic;
				AttrDic asDic2 = asDic.Get("legal_agreement").AsDic;
				_shouldDisplayPopup = asDic2.GetValue("display").ToBool();
				_isPopupSkippable = asDic2.GetValue("skippable").ToBool();
				if (_shouldDisplayPopup)
				{
					_appEvents.RegisterGameWasLoaded(0, OnGameLoaded);
					_appEvents.RegisterMainTutorialFinished(0, onMainTutorialFinished);
				}
			}
		}

		public void AcceptUserAgreement(int age, Action<bool> callback)
		{
			string url = _login.GetUrl("/legal/agreement");
			HttpRequest httpRequest = new HttpRequest(url, HttpRequest.MethodType.POST);
			httpRequest.AddParam("age", age.ToString());
			httpRequest.AddParam("user_id", _login.UserId.ToString());
			httpRequest.AddParam("country", _deviceInfo.AppInfo.Country);
			httpRequest.AddParam("session_id", _login.User.SessionId);
			_httpClient.Send(httpRequest, delegate(HttpResponse response)
			{
				if (callback != null)
				{
					bool obj = OnResponse(response);
					callback(obj);
				}
			});
		}

		private bool OnResponse(HttpResponse resp)
		{
			if (!resp.HasError)
			{
				JsonAttrParser jsonAttrParser = new JsonAttrParser();
				AttrDic asDic = jsonAttrParser.Parse(resp.Body).AsDic;
				_login.User.setGDPRDataDic(asDic);
				_shouldDisplayPopup = false;
				_appEvents.UnregisterGameWasLoaded(OnGameLoaded);
				_appEvents.UnregisterMainTutorialFinished(onMainTutorialFinished);
				return true;
			}
			return false;
		}

		public void ShowPriorityPopup()
		{
			ShowPopup();
		}

		private void OnGameLoaded()
		{
		}

		private void onMainTutorialFinished()
		{
		}

		private void ShowPopup()
		{
			ShowPopupCallback(_isPopupSkippable);
		}
	}
}
