using System.Collections.Generic;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Social
{
	/// <summary>
	/// PC Editor stub — Google Play Games SDK removed from compile (Android-only junk).
	/// </summary>
	public class UnityGoogle : MonoBehaviour, IGoogle
	{
		private GoogleUser _user = new GoogleUser("pc_editor", "PC Editor", string.Empty);
		private readonly List<GoogleUser> _friends = new List<GoogleUser>();

		public event GoogleStateChangeDelegate StateChangeEvent;
		public event TrackEventDelegate TrackEvent;

		public List<GoogleUser> Friends { get { return _friends; } }
		public GoogleUser User { get { return _user; } }
		public bool IsConnected { get { return false; } }
		public IEnumerable<GoogleAchievement> Achievements { get { return null; } }

		public void Login(bool silent, ErrorDelegate cbk = null)
		{
			if (cbk != null)
				cbk(new Error("Google Play disabled on PC restore"));
		}

		public void Logout(ErrorDelegate cbk)
		{
			if (cbk != null)
				cbk(null);
		}

		public void UpdateAchievement(GoogleAchievement achievement, GoogleAchievementDelegate cbk = null)
		{
			if (cbk != null)
				cbk(achievement, new Error("Google Play disabled on PC restore"));
		}

		public void ResetAchievement(GoogleAchievement achi, GoogleAchievementDelegate cbk = null)
		{
			if (cbk != null)
				cbk(achi, new Error("Google Play disabled on PC restore"));
		}

		public void ShowAchievementsUI() { }

		public void LoadLeaderboard(GoogleLeaderboard ldb, uint rowCount, GoogleLeaderboardDelegate cbk)
		{
			if (cbk != null)
				cbk(ldb, new Error("Google Play disabled on PC restore"));
		}

		public void UpdateLeaderboard(GoogleLeaderboard ldb, GoogleLeaderboardDelegate cbk = null)
		{
			if (cbk != null)
				cbk(ldb, new Error("Google Play disabled on PC restore"));
		}

		public void ShowLeaderboardsUI(string id = null) { }

		public void IncrementEvent(string id, uint quantity = 1) { }

		public void ShowViewQuestsUI(GoogleQuestEventDelegate cbk = null)
		{
			if (cbk != null)
				cbk(GoogleQuestEvent.Empty, new Error("Google Play disabled on PC restore"));
		}

		public string GetAccessToken() { return string.Empty; }

		public Texture2D GetUserPhoto(string userID) { return null; }
	}
}
