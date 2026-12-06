using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Social;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Login
{
	public class FacebookLink : ILink
	{
		private IFacebook _facebook;

		private bool _loginWithUi;

		public static readonly string LinkName = "fb";

		public override string Name
		{
			get
			{
				return LinkName;
			}
		}

		private event StateChangeDelegate _eventStateChange;

		public FacebookLink(MonoBehaviour behaviour, bool loginWithUi = true)
		{
			_loginWithUi = loginWithUi;
			_facebook = new PlatformFacebook(behaviour);
			Init();
		}

		public FacebookLink(IFacebook facebook, bool loginWithUi = true)
		{
			_loginWithUi = loginWithUi;
			_facebook = facebook;
			Init();
		}

		private void Init()
		{
			_facebook.StateChangeEvent += OnStateChanged;
		}

		private FacebookUser GetFacebookUser(User user)
		{
			List<string> externalIds = user.GetExternalIds(LinkName);
			if (_facebook.User != null && externalIds.Contains(_facebook.User.UserId))
			{
				return _facebook.User;
			}
			List<FacebookUser>.Enumerator enumerator = _facebook.Friends.GetEnumerator();
			while (enumerator.MoveNext())
			{
				FacebookUser current = enumerator.Current;
				if (externalIds.Contains(current.UserId))
				{
					return current;
				}
			}
			return null;
		}

		public override void OnNewLocalUser(LocalUser user)
		{
			base.OnNewLocalUser(user);
		}

		public override void AddStateChangeDelegate(StateChangeDelegate cbk)
		{
			this._eventStateChange = (StateChangeDelegate)Delegate.Combine(this._eventStateChange, cbk);
		}

		private void OnStateChanged()
		{
			if (this._eventStateChange != null && _facebook != null && !_facebook.IsConnecting)
			{
				if (_facebook.IsConnected)
				{
					this._eventStateChange(LinkState.Connected);
				}
				else
				{
					this._eventStateChange(LinkState.Disconnected);
				}
			}
		}

		public override void Login(ErrorDelegate cbk)
		{
			_facebook.Login(delegate(Error err)
			{
				OnLogin(err, cbk);
			}, _loginWithUi);
		}

		private void OnLogin(Error err, ErrorDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err) && err.Code == IFacebook.ErrorLoginNeedsUI)
			{
				err = null;
			}
			if (cbk != null)
			{
				cbk(err);
			}
		}

		public void Logout(ErrorDelegate cbk)
		{
			_facebook.Logout(delegate(Error err)
			{
				if (cbk != null)
				{
					cbk(err);
				}
			});
		}

		public override void NotifyAppRequestRecipients(AppRequest req, ErrorDelegate cbk)
		{
			FacebookAppRequest facebookAppRequest = new FacebookAppRequest(req.Description);
			facebookAppRequest.FrictionLess = true;
			facebookAppRequest.Title = req.Title;
			List<string> list = new List<string>();
			List<User>.Enumerator enumerator = req.Recipients.GetEnumerator();
			while (enumerator.MoveNext())
			{
				list.AddRange(enumerator.Current.GetExternalIds(LinkName));
			}
			if (list.Count > 0)
			{
				facebookAppRequest.To = list;
				_facebook.SendAppRequest(facebookAppRequest, delegate(FacebookAppRequest appReq, Error err)
				{
					cbk(err);
				});
			}
			else if (cbk != null)
			{
				cbk(null);
			}
		}

		public override void UpdateUser(User user)
		{
			FacebookUser facebookUser = GetFacebookUser(user);
			if (facebookUser != null)
			{
				user.AddName(facebookUser.Name, string.Empty);
			}
		}

		public override void UpdateLocalUser(LocalUser user)
		{
			if (_facebook.IsConnected && _facebook.User != null)
			{
				user.AddLink(_facebook.User.UserId, Name);
				user.AddName(_facebook.User.Name, Name);
			}
		}

		public override AttrDic GetLinkData()
		{
			FacebookUser user = _facebook.User;
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("external_id", user.UserId);
			attrDic.SetValue("fb_access_token", user.AccessToken);
			return attrDic;
		}

		public override void GetFriendsData(ref List<UserMapping> mappings)
		{
			List<FacebookUser>.Enumerator enumerator = _facebook.Friends.GetEnumerator();
			while (enumerator.MoveNext())
			{
				mappings.Add(new UserMapping(enumerator.Current.UserId, Name));
			}
		}

		public override void UpdateUserPhoto(User user, uint photoSize, ErrorDelegate cbk)
		{
			List<string> externalIds = user.GetExternalIds(LinkName);
			if (externalIds.Count > 0 && externalIds[0].Length > 0)
			{
				string linkName = Name;
				_facebook.LoadPhoto(externalIds[0], delegate(Texture2D texture, Error err)
				{
					if (Error.IsNullOrEmpty(err))
					{
						string text = Application.temporaryCachePath + "/SPLoginFacebook/" + user.Id + "_" + photoSize.ToString() + ".png";
						err = ImageUtils.SaveTextureToFile(texture, text);
						if (Error.IsNullOrEmpty(err))
						{
							user.AddPhotoPath(text, linkName);
						}
					}
					if (cbk != null)
					{
						cbk(err);
					}
				});
			}
			else if (cbk != null)
			{
				cbk(null);
			}
		}

		public override bool IsFriend(User user)
		{
			return GetFacebookUser(user) != null;
		}

		public override void Logout()
		{
			_facebook.Logout(null);
		}

		public override void SetSilent(bool silent)
		{
			_loginWithUi = !silent;
		}
	}
}
