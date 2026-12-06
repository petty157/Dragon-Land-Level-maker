using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Social;

namespace SocialPoint.Login
{
	public class GooglePlayLink : ILink
	{
		private IGoogle _googlePlay;

		public static readonly string LinkName = "gp";

		public bool _loginSilent;

		public override string Name
		{
			get
			{
				return LinkName;
			}
		}

		private event StateChangeDelegate _eventStateChange;

		public GooglePlayLink(bool silent)
		{
			_googlePlay = new UnityGoogle();
			_loginSilent = silent;
			Init();
		}

		public GooglePlayLink(IGoogle googlePlay, bool silent)
		{
			_googlePlay = googlePlay;
			_loginSilent = silent;
			Init();
		}

		private void Init()
		{
			_googlePlay.StateChangeEvent += OnStateChanged;
		}

		private void GetUserIdsFromLinkData(Attr linkData, ref List<string> userIds)
		{
			if (linkData.AttrType == AttrType.VALUE)
			{
				userIds.Add(linkData.AsValue.ToString());
			}
			else if (linkData.AttrType == AttrType.LIST)
			{
				userIds.AddRange(linkData.AsList.ToList<string>());
			}
			else if (linkData.AttrType == AttrType.DICTIONARY)
			{
				GetUserIdsFromLinkData(linkData.AsDic.Get(Name), ref userIds);
			}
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
			if (this._eventStateChange != null && _googlePlay != null)
			{
				if (_googlePlay.IsConnected)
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
			_googlePlay.Login(_loginSilent, delegate(Error err)
			{
				OnLogin(err, cbk);
			});
		}

		private void OnLogin(Error err, ErrorDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err) && err.Code == IGameCenter.ErrorLoginCancelled)
			{
				err = null;
			}
			if (cbk != null)
			{
				cbk(err);
			}
		}

		public override void NotifyAppRequestRecipients(AppRequest req, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(null);
			}
		}

		public override void UpdateUser(User user)
		{
			if (_googlePlay.IsConnected && _googlePlay.User != null)
			{
				GoogleUser googlePlayUser = GetGooglePlayUser(user);
				if (googlePlayUser != null)
				{
					user.AddName(googlePlayUser.Name, string.Empty);
				}
			}
		}

		public override void UpdateLocalUser(LocalUser user)
		{
			if (_googlePlay.IsConnected && _googlePlay.User != null)
			{
				user.AddLink(_googlePlay.User.UserId, Name);
				user.AddName(_googlePlay.User.Name, Name);
			}
		}

		public override AttrDic GetLinkData()
		{
			GoogleUser user = _googlePlay.User;
			AttrDic attrDic = new AttrDic();
			string accessToken = _googlePlay.GetAccessToken();
			attrDic.SetValue("gp_external_id", user.UserId);
			attrDic.SetValue("gp_user_name", user.Name);
			attrDic.SetValue("gp_access_token", accessToken);
			return attrDic;
		}

		public override void GetFriendsData(ref List<UserMapping> mappings)
		{
			List<GoogleUser>.Enumerator enumerator = _googlePlay.Friends.GetEnumerator();
			while (enumerator.MoveNext())
			{
				mappings.Add(new UserMapping(enumerator.Current.UserId, Name));
			}
		}

		public override void UpdateUserPhoto(User user, uint photoSize, ErrorDelegate cbk)
		{
		}

		public override bool IsFriend(User user)
		{
			return false;
		}

		public override void Logout()
		{
		}

		private GoogleUser GetGooglePlayUser(User user)
		{
			List<string> externalIds = user.GetExternalIds(LinkName);
			if (externalIds.Contains(_googlePlay.User.UserId))
			{
				return _googlePlay.User;
			}
			List<GoogleUser>.Enumerator enumerator = _googlePlay.Friends.GetEnumerator();
			while (enumerator.MoveNext())
			{
				GoogleUser current = enumerator.Current;
				if (externalIds.Contains(current.UserId))
				{
					return current;
				}
			}
			return null;
		}

		public override void SetSilent(bool silent)
		{
			_loginSilent = silent;
		}
	}
}
