using System.Collections.Generic;
using SocialPoint.Base;

namespace SocialPoint.Social
{
	public abstract class IGameCenter
	{
		public static readonly int ErrorLoginCancelled = 2;

		public abstract GameCenterUser User { get; }

		public abstract List<GameCenterUser> Friends { get; }

		public abstract bool IsConnected { get; }

		public abstract bool IsConnecting { get; }

		public abstract bool HasError { get; }

		public event GameCenterStateChangeDelegate StateChangeEvent;

		public event TrackEventDelegate TrackEvent;

		protected void NotifyStateChanged()
		{
			if (this.StateChangeEvent != null)
			{
				this.StateChangeEvent();
			}
		}

		protected void TrackLoginStartEvent(string uid)
		{
			SocialEventTracker.TrackLoginStartEvent(uid, "gc", this.TrackEvent);
		}

		protected void TrackLoginEndEvent(string uid, string result)
		{
			SocialEventTracker.TrackLoginEndEvent(uid, result, "gc", this.TrackEvent);
		}

		public abstract void UpdateScore(GameCenterScore score, GameCenterScoreDelegate cbk);

		public abstract void UpdateAchievement(GameCenterAchievement achievement, GameCenterAchievementDelegate cbk);

		public abstract void ResetAchievements(ErrorDelegate cbk);

		public abstract void Login(ErrorDelegate cbk);

		public abstract void LoadPhoto(string playerId, uint size, GameCenterPhotoDelegate cbk);
	}
}
