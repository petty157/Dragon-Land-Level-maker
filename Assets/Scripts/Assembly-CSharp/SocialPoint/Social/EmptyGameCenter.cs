using System.Collections.Generic;
using SocialPoint.Base;

namespace SocialPoint.Social
{
	public class EmptyGameCenter : IGameCenter
	{
		public enum States
		{
			LoggedIn = 0,
			LoggingIn = 1,
			LoggedOut = 2,
			Error = 3
		}

		private bool _isConnected;

		private GameCenterUser _user;

		private List<GameCenterUser> _friends = new List<GameCenterUser>();

		private string _loginSessionUID;

		public override GameCenterUser User
		{
			get
			{
				return _user;
			}
		}

		public override List<GameCenterUser> Friends
		{
			get
			{
				return _friends;
			}
		}

		public override bool IsConnected
		{
			get
			{
				return _isConnected;
			}
		}

		public override bool IsConnecting
		{
			get
			{
				return false;
			}
		}

		public override bool HasError
		{
			get
			{
				return false;
			}
		}

		public EmptyGameCenter(string userName)
		{
			_user = new GameCenterUser(userName, string.Empty, string.Empty);
		}

		public override void UpdateScore(GameCenterScore score, GameCenterScoreDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(score, null);
			}
		}

		public override void UpdateAchievement(GameCenterAchievement achievement, GameCenterAchievementDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(achievement, null);
			}
		}

		public override void ResetAchievements(ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(null);
			}
		}

		public override void Login(ErrorDelegate cbk)
		{
			CreateLoginSessionUID();
			TrackLoginStartEvent(GetLoginSessionUID());
			_isConnected = true;
			if (cbk != null)
			{
				cbk(null);
			}
			NotifyStateChanged();
			TrackLoginEndEvent(GetLoginSessionUID(), States.LoggedIn.ToString());
			ClearLoginSessionUID();
		}

		public override void LoadPhoto(string playerId, uint size, GameCenterPhotoDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(null, null);
			}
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
