using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Social;

namespace SocialPoint.Login
{
	public class GameCenterLink : ILink
	{
		private IGameCenter _gameCenter;

		public static readonly string LinkName = "gc";

		public override string Name
		{
			get
			{
				return LinkName;
			}
		}

		private event StateChangeDelegate _eventStateChange;

		public GameCenterLink()
		{
			_gameCenter = new UnityGameCenter();
			Init();
		}

		public GameCenterLink(IGameCenter gameCenter)
		{
			_gameCenter = gameCenter;
			Init();
		}

		private void Init()
		{
			_gameCenter.StateChangeEvent += OnStateChanged;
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

		private GameCenterUser GetGameCenterUser(User user)
		{
			List<string> externalIds = user.GetExternalIds(LinkName);
			if (externalIds.Contains(_gameCenter.User.UserId))
			{
				return _gameCenter.User;
			}
			List<GameCenterUser>.Enumerator enumerator = _gameCenter.Friends.GetEnumerator();
			while (enumerator.MoveNext())
			{
				GameCenterUser current = enumerator.Current;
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
			if (this._eventStateChange != null && _gameCenter != null && !_gameCenter.IsConnecting)
			{
				if (_gameCenter.IsConnected)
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
			_gameCenter.Login(delegate(Error err)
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
			GameCenterUser gameCenterUser = GetGameCenterUser(user);
			if (gameCenterUser != null)
			{
				user.AddName(gameCenterUser.Alias, string.Empty);
			}
		}

		public override void UpdateLocalUser(LocalUser user)
		{
			if (_gameCenter.IsConnected && _gameCenter.User != null)
			{
				user.AddLink(_gameCenter.User.UserId, Name);
				user.AddName(_gameCenter.User.Alias, Name);
			}
		}

		public override AttrDic GetLinkData()
		{
			GameCenterUser user = _gameCenter.User;
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("gc_external_id", user.UserId);
			attrDic.SetValue("alias", user.Alias);
			string val = "unknown";
			switch (user.Age)
			{
			case GameCenterUser.AgeGroup.Underage:
				val = "underage";
				break;
			case GameCenterUser.AgeGroup.Adult:
				val = "adult";
				break;
			case GameCenterUser.AgeGroup.Unknown:
				val = "unknown";
				break;
			}
			attrDic.SetValue("ageGroup", val);
			GameCenterUserVerification verification = user.Verification;
			if (!string.IsNullOrEmpty(verification.Url))
			{
				attrDic.SetValue("gc_verification_url", verification.Url);
				attrDic.SetValue("gc_verification_signature", verification.Signature.ToString());
				attrDic.SetValue("gc_verification_salt", verification.Salt.ToString());
				attrDic.SetValue("gc_verification_time", verification.Time.ToString());
			}
			else
			{
				attrDic.SetValue("gc_verification_url", string.Empty);
				attrDic.SetValue("gc_verification_signature", string.Empty);
				attrDic.SetValue("gc_verification_salt", string.Empty);
				attrDic.SetValue("gc_verification_time", string.Empty);
			}
			return attrDic;
		}

		public override void GetFriendsData(ref List<UserMapping> mappings)
		{
			List<GameCenterUser>.Enumerator enumerator = _gameCenter.Friends.GetEnumerator();
			while (enumerator.MoveNext())
			{
				mappings.Add(new UserMapping(enumerator.Current.UserId, Name));
			}
		}

		public override void UpdateUserPhoto(User user, uint photoSize, ErrorDelegate cbk)
		{
			List<string> externalIds = user.GetExternalIds(LinkName);
			if (externalIds.Count > 0 && !string.IsNullOrEmpty(externalIds[0]))
			{
				string linkName = Name;
				_gameCenter.LoadPhoto(externalIds[0], photoSize, delegate(string path, Error err)
				{
					if (Error.IsNullOrEmpty(err))
					{
						user.AddPhotoPath(path, linkName);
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
			return GetGameCenterUser(user) != null;
		}

		public override void Logout()
		{
		}

		public override void SetSilent(bool silent)
		{
		}
	}
}
