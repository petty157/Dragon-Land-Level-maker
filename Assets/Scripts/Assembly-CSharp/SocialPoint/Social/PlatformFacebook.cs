using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.Unity;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Social
{
	public class PlatformFacebook : IFacebook
	{
		public enum States
		{
			LoggedIn = 0,
			LoggingIn = 1,
			LoggedOut = 2,
			LoggingOut = 3,
			LoginCancelled = 4,
			Error = 5
		}

		private States _state = States.LoggedOut;

		private FacebookUser _user;

		private uint _loginRetries;

		private uint _maxLoginRetries = 3u;

		private List<FacebookUser> _friends = new List<FacebookUser>();

		private List<string> _loginPermissions = new List<string>();

		private List<string> _userPermissions;

		private MonoBehaviour _behaviour;

		private string _loginSessionUID;

		public States State
		{
			get
			{
				return _state;
			}
			private set
			{
				if (_state != value)
				{
					_state = value;
					NotifyStateChanged();
				}
			}
		}

		public override List<string> LoginPermissions
		{
			get
			{
				return _loginPermissions;
			}
		}

		public override bool IsConnected
		{
			get
			{
				return State == States.LoggedIn;
			}
		}

		public override bool IsConnecting
		{
			get
			{
				return State == States.LoggingIn || State == States.LoggingOut;
			}
		}

		public override bool HasError
		{
			get
			{
				return State == States.Error;
			}
		}

		public override List<FacebookUser> Friends
		{
			get
			{
				return _friends;
			}
		}

		public override FacebookUser User
		{
			get
			{
				return _user;
			}
		}

		public override string AppId
		{
			set
			{
				throw new Exception("Unity Facebook SDK does not have the option to set the app id programatically.");
			}
		}

		private event ErrorDelegate _eventCallback;

		public PlatformFacebook(MonoBehaviour behaviour)
		{
			_behaviour = behaviour;
		}

		public override void SendAppRequest(FacebookAppRequest req, FacebookAppRequestDelegate cbk = null)
		{
			FB.AppRequest(req.Message ?? string.Empty, (req.To.Count <= 0) ? null : req.To.ToArray(), req.Filters, req.ExcludeIds, null, req.AdditionalDataToString(), req.Title ?? string.Empty, delegate(IAppRequestResult response)
			{
				Error err = null;
				if (!string.IsNullOrEmpty(response.Error))
				{
					err = new Error(response.Error);
				}
				if (!string.IsNullOrEmpty(response.RawResult))
				{
					req.ResultUrl = response.RawResult;
					if (req.RequestCancelled)
					{
						err = new Error(IFacebook.ErrorDialogCancelled);
					}
				}
				if (SuccessResponse(err))
				{
					List<string> list = new List<string>(req.ResultParams["to"].ToString().Split(','));
					int num = 0;
					while (list != null && num < list.Count)
					{
						string text = list[num];
						if (!string.IsNullOrEmpty(text) && !req.Processed.Contains(text))
						{
							req.Processed.Add(text);
						}
						num++;
					}
				}
				if (FinishResponse(err, req) && cbk != null)
				{
					cbk(req, err);
				}
			});
		}

		private bool SuccessResponse(Error err)
		{
			return err == null || !err.HasError;
		}

		private bool FinishResponse(Error err, FacebookAppRequest req)
		{
			return (err != null && err.HasError) || req.To == null || req.To.Count == 0 || req.Processed.Count == req.To.Count;
		}

		public override void PostOnWallWithDialog(FacebookWallPost post, FacebookWallPostDelegate cbk = null)
		{
			string text = post.To;
			if (text == "me")
			{
				text = string.Empty;
			}
			FB.FeedShare(text, post.Link, post.Name, post.Caption, post.Description, post.Picture, string.Empty, delegate(IShareResult response)
			{
				Error err = null;
				if (!string.IsNullOrEmpty(response.Error))
				{
					err = new Error(response.Error);
				}
				if (!string.IsNullOrEmpty(response.RawResult))
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = jsonAttrParser.ParseString(response.RawResult);
					post.PostId = attr.AsDic.GetValue("post_id").ToString();
				}
				if (cbk != null)
				{
					cbk(post, err);
				}
			});
		}

		private bool HasPermissions(List<string> permissions)
		{
			List<string>.Enumerator enumerator = permissions.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (_userPermissions == null || !_userPermissions.Contains(enumerator.Current))
				{
					return false;
				}
			}
			return true;
		}

		public override void AskForPermissions(List<string> permissions, FacebookPermissionsDelegate cbk = null)
		{
			List<string> userPermissions = _userPermissions;
			Error err = null;
			if (!HasPermissions(permissions))
			{
				err = new Error("User does not have the requested permissions.");
			}
			if (cbk != null)
			{
				cbk(userPermissions, err);
			}
		}

		private void SessionCompletionHandler(Error err)
		{
			if (State == States.LoggingIn)
			{
				DidLogin(err, this._eventCallback);
			}
			else if (State == States.LoggingOut)
			{
				DidLogout(err, this._eventCallback);
			}
			else if (State == States.LoginCancelled)
			{
				State = States.LoggedOut;
				DidLoginCancelled(err, this._eventCallback);
			}
			this._eventCallback = null;
		}

		private void DidLogin(Error err, ErrorDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				if (_loginRetries < _maxLoginRetries)
				{
					_loginRetries++;
					FB.LogOut();
					DoLogin(cbk, true);
					return;
				}
				State = States.Error;
				if (cbk != null)
				{
					cbk(err);
				}
			}
			else
			{
				GetLoginSessionInfo(cbk);
			}
		}

		private void OnLoginEnd(Error err, ErrorDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				State = States.Error;
			}
			else
			{
				State = States.LoggedIn;
			}
			if (cbk != null)
			{
				cbk(err);
			}
			if (!string.IsNullOrEmpty(GetLoginSessionUID()))
			{
				string result = State.ToString();
				if (!Error.IsNullOrEmpty(err) && (err.Code == IFacebook.ErrorDialogButtonCancelled || err.Code == IFacebook.ErrorDialogCancelled))
				{
					result = States.LoginCancelled.ToString();
				}
				TrackLoginEndEvent(GetLoginSessionUID(), result);
				ClearLoginSessionUID();
			}
		}

		private void OnLoginEndWithoutErrors(Error err, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(err);
			}
			State = States.LoggedIn;
			if (!string.IsNullOrEmpty(GetLoginSessionUID()))
			{
				TrackLoginEndEvent(GetLoginSessionUID(), State.ToString());
				ClearLoginSessionUID();
			}
		}

		private void DidLogout(Error err, ErrorDelegate cbk)
		{
			_user = new FacebookUser(string.Empty, string.Empty);
			_friends.Clear();
			if (!Error.IsNullOrEmpty(err))
			{
				State = States.Error;
			}
			else
			{
				State = States.LoggedOut;
			}
			if (cbk != null)
			{
				cbk(err);
			}
		}

		private void DidLoginCancelled(Error err, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				Error err2 = ((err == null) ? new Error(IFacebook.ErrorDialogCancelled) : err);
				cbk(err2);
			}
		}

		private FacebookUser ParseUser(AttrDic dicUser)
		{
			string text = dicUser.GetValue("id").ToString();
			string text2 = dicUser.GetValue("name").ToString();
			if (text != null && text2 != null)
			{
				bool usesApp = dicUser.GetValue("installed").ToBool();
				FacebookUser facebookUser = new FacebookUser(text, text2, usesApp);
				AttrDic asDic = dicUser.Get("picture").AsDic.Get("data").AsDic;
				if (!asDic.GetValue("is_silhouette").ToBool())
				{
					facebookUser.PhotoUrl = asDic.GetValue("url").ToString();
				}
				return facebookUser;
			}
			return null;
		}

		private void GetLoginSessionInfo(ErrorDelegate cbk)
		{
			uint userPhotoSize = UserPhotoSize;
			string query = "me?fields=id,name,installed,picture.width(" + userPhotoSize + ").height(" + userPhotoSize + ")";
			FB.API(query, HttpMethod.GET, delegate(IGraphResult result)
			{
				if (!string.IsNullOrEmpty(result.Error))
				{
					if (cbk != null)
					{
						cbk(new Error(result.Error));
					}
				}
				else
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = jsonAttrParser.ParseString(result.RawResult);
					_user = ParseUser(attr.AsDic);
					if (_user != null)
					{
						_user.AccessToken = AccessToken.CurrentAccessToken.TokenString;
						_userPermissions = new List<string>(AccessToken.CurrentAccessToken.Permissions);
						GetLoginFriendsInfo("/me/friends", delegate(Error err)
						{
							if (!Error.IsNullOrEmpty(err))
							{
								OnLoginEndWithoutErrors(err, cbk);
							}
							else
							{
								GetLoginFriendsInfo("/me/invitable_friends", delegate
								{
									OnLoginEndWithoutErrors(null, cbk);
								});
							}
						});
					}
					else if (cbk != null)
					{
						cbk(new Error("Could not read the user json"));
					}
				}
			});
		}

		public override void GetLoginFriendsInfo(string path, ErrorDelegate cbk)
		{
			uint userPhotoSize = UserPhotoSize;
			string text = path + "?fields=id,name,installed,picture.width(" + userPhotoSize + ").height(" + userPhotoSize + ")";
			FB.API(text.ToString(), HttpMethod.GET, delegate(IGraphResult result)
			{
				Error err = new Error(result.Error);
				if (Error.IsNullOrEmpty(err))
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = jsonAttrParser.ParseString(result.RawResult);
					AttrList asList = attr.AsDic.Get("data").AsList;
					for (int i = 0; i < asList.Count; i++)
					{
						FacebookUser facebookUser = ParseUser(asList[i].AsDic);
						if (facebookUser != null && !_friends.Contains(facebookUser))
						{
							_friends.Add(facebookUser);
						}
					}
				}
				if (cbk != null)
				{
					cbk(err);
				}
			});
		}

		public override void Login(ErrorDelegate cbk = null, bool withUi = true)
		{
			if (State == States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(null);
				}
				return;
			}
			if (State != States.LoggedOut && State != States.Error)
			{
				if (cbk != null)
				{
					Error err = null;
					if (State == States.LoggingIn)
					{
						err = new Error("Currently logging in.");
					}
					if (State == States.LoggingOut)
					{
						err = new Error("Currently logging out.");
					}
					cbk(err);
				}
				return;
			}
			CreateLoginSessionUID();
			TrackLoginStartEvent(GetLoginSessionUID());
			State = States.LoggingIn;
			if (!string.IsNullOrEmpty(FB.AppId))
			{
				checkHasAccess(cbk, withUi);
				return;
			}
			FB.Init(delegate
			{
				checkHasAccess(cbk, withUi);
			});
		}

		private void checkHasAccess(ErrorDelegate cbk, bool withUi)
		{
			if (AccessToken.CurrentAccessToken != null)
			{
				DidLogin(null, cbk);
			}
			else
			{
				DoLogin(cbk, withUi);
			}
		}

		private void DoLogin(ErrorDelegate cbk, bool withUi)
		{
			if (!withUi && AccessToken.CurrentAccessToken == null)
			{
				if (cbk != null)
				{
					Error err = new Error(IFacebook.ErrorLoginNeedsUI, "Login needs ui.");
					cbk(err);
				}
				return;
			}
			this._eventCallback = (ErrorDelegate)Delegate.Combine(this._eventCallback, (ErrorDelegate)delegate(Error epet)
			{
				OnLoginEnd(epet, cbk);
			});
			FB.LogInWithReadPermissions(_loginPermissions, delegate(ILoginResult response)
			{
				Error err2 = new Error(response.Error);
				if (Error.IsNullOrEmpty(err2) && !FB.IsLoggedIn)
				{
					err2 = new Error(IFacebook.ErrorDialogCancelled, "Login cancelled.");
					State = States.LoginCancelled;
				}
				SessionCompletionHandler(err2);
			});
		}

		public override void QueryGraph(FacebookGraphQuery query, FacebookGraphQueryDelegate cbk = null)
		{
			Dictionary<string, string> flatParams = query.FlatParams;
			HttpMethod method;
			switch (query.Method)
			{
			case FacebookGraphQuery.MethodType.POST:
				method = HttpMethod.POST;
				break;
			case FacebookGraphQuery.MethodType.DELETE:
				method = HttpMethod.DELETE;
				break;
			default:
				method = HttpMethod.GET;
				break;
			}
			FB.API(query.Path, method, delegate(IGraphResult response)
			{
				Error err = new Error(response.Error);
				if (Error.IsNullOrEmpty(err))
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = jsonAttrParser.ParseString(response.RawResult);
					query.Response = attr.AsDic;
				}
				if (cbk != null)
				{
					cbk(query, err);
				}
			}, flatParams);
		}

		public override void Logout(ErrorDelegate cbk = null)
		{
			if (State == States.LoggedOut)
			{
				if (cbk != null)
				{
					cbk(null);
				}
			}
			else if (State != States.LoggedIn && State != States.Error)
			{
				if (cbk != null)
				{
					Error err = null;
					if (State == States.LoggingIn)
					{
						err = new Error("Currently logging in.");
					}
					if (State == States.LoggingOut)
					{
						err = new Error("Currently logging out.");
					}
					cbk(err);
				}
			}
			else
			{
				State = States.LoggingOut;
				this._eventCallback = cbk;
				FB.LogOut();
				SessionCompletionHandler(null);
			}
		}

		private IEnumerator LoadPhotoFromUrlCorroutine(string url, FacebookPhotoDelegate cbk = null)
		{
			WWW www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"));
			yield return www;
			if (cbk != null)
			{
				cbk(www.texture, new Error(www.error));
			}
		}

		private void LoadPhotoFromUrl(string url, FacebookPhotoDelegate cbk = null)
		{
			_behaviour.StartCoroutine(LoadPhotoFromUrlCorroutine(url, cbk));
		}

		public override void LoadPhoto(string userId, FacebookPhotoDelegate cbk = null)
		{
			if (_user != null && userId == _user.UserId && !string.IsNullOrEmpty(_user.PhotoUrl))
			{
				LoadPhotoFromUrl(_user.PhotoUrl, cbk);
			}
			if (_friends != null)
			{
				for (int i = 0; i < _friends.Count; i++)
				{
					FacebookUser facebookUser = _friends[i];
					if (_user != null && userId == facebookUser.UserId && !string.IsNullOrEmpty(facebookUser.PhotoUrl))
					{
						LoadPhotoFromUrl(facebookUser.PhotoUrl, cbk);
						return;
					}
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("redirect", "1");
			dictionary.Add("type", "square");
			dictionary.Add("width", UserPhotoSize.ToString());
			dictionary.Add("height", UserPhotoSize.ToString());
			FB.API(userId + "/picture", HttpMethod.GET, delegate(IGraphResult response)
			{
				if (cbk != null)
				{
					cbk(response.Texture, new Error(response.Error));
				}
			}, dictionary);
		}

		private void CreateLoginSessionUID()
		{
			_loginSessionUID = SocialEventTracker.CreateLoginSessionUID();
		}

		private void ClearLoginSessionUID()
		{
			_loginSessionUID = string.Empty;
		}

		private string GetLoginSessionUID()
		{
			return _loginSessionUID;
		}
	}
}
