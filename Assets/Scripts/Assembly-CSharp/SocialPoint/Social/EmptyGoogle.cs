using System.Collections.Generic;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Social
{
	public class EmptyGoogle : IGoogle
	{
		public enum States
		{
			LoggedIn = 0,
			LoggingIn = 1,
			LoggedOut = 2,
			Error = 3
		}

		private bool _isConnected;

		private GoogleUser _user;

		private List<GoogleUser> _friends = new List<GoogleUser>();

		private string _loginSessionUID;

		public GoogleUser User
		{
			get
			{
				return _user;
			}
		}

		public bool IsConnected
		{
			get
			{
				return _isConnected;
			}
		}

		public IEnumerable<GoogleAchievement> Achievements
		{
			get
			{
				return null;
			}
		}

		public List<GoogleUser> Friends
		{
			get
			{
				return _friends;
			}
		}

		public event GoogleStateChangeDelegate StateChangeEvent;

		public event TrackEventDelegate TrackEvent;

		public EmptyGoogle(string id, string name)
		{
			_user = new GoogleUser(id, name, string.Empty);
		}

		public void Login(bool silent, ErrorDelegate cbk)
		{
			CreateLoginSessionUID();
			SocialEventTracker.TrackLoginStartEvent(GetLoginSessionUID(), "gp", this.TrackEvent);
			_isConnected = true;
			if (cbk != null)
			{
				cbk(null);
			}
			if (this.StateChangeEvent != null)
			{
				this.StateChangeEvent();
			}
			SocialEventTracker.TrackLoginEndEvent(GetLoginSessionUID(), States.LoggedIn.ToString(), "gp", this.TrackEvent);
			ClearLoginSessionUID();
		}

		public void Logout(ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(new Error("Empty Google implementation"));
			}
		}

		public void UpdateAchievement(GoogleAchievement achievement, GoogleAchievementDelegate cbk = null)
		{
			if (cbk != null)
			{
				cbk(achievement, new Error("Empty Google implementation"));
			}
		}

		public void ResetAchievement(GoogleAchievement achievement, GoogleAchievementDelegate cbk = null)
		{
			if (cbk != null)
			{
				cbk(achievement, new Error("Empty Google implementation"));
			}
		}

		public void ShowAchievementsUI()
		{
		}

		public void LoadLeaderboard(GoogleLeaderboard ldb, uint rowCount, GoogleLeaderboardDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(ldb, new Error("Empty Google implementation"));
			}
		}

		public void UpdateLeaderboard(GoogleLeaderboard ldb, GoogleLeaderboardDelegate cbk = null)
		{
			if (cbk != null)
			{
				cbk(ldb, new Error("Empty Google implementation"));
			}
		}

		public void ShowLeaderboardsUI(string id = null)
		{
		}

		public void IncrementEvent(string id, uint quantity = 1)
		{
		}

		public void ShowViewQuestsUI(GoogleQuestEventDelegate cbk = null)
		{
			if (cbk != null)
			{
				cbk(GoogleQuestEvent.Empty, new Error("Empty Google implementation"));
			}
		}

		public string GetAccessToken()
		{
			return "google_play_unity_editor_accesstoken";
		}

		public Texture2D GetUserPhoto(string userID)
		{
			return null;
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
