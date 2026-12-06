using System.Collections.Generic;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Social
{
	public interface IGoogle
	{
		GoogleUser User { get; }

		bool IsConnected { get; }

		List<GoogleUser> Friends { get; }

		IEnumerable<GoogleAchievement> Achievements { get; }

		event GoogleStateChangeDelegate StateChangeEvent;

		event TrackEventDelegate TrackEvent;

		void Login(bool silent, ErrorDelegate cbk = null);

		void Logout(ErrorDelegate cbk);

		void UpdateAchievement(GoogleAchievement achievement, GoogleAchievementDelegate cbk = null);

		void ResetAchievement(GoogleAchievement achi, GoogleAchievementDelegate cbk = null);

		void ShowAchievementsUI();

		void LoadLeaderboard(GoogleLeaderboard ldb, uint rowCount, GoogleLeaderboardDelegate cbk);

		void UpdateLeaderboard(GoogleLeaderboard ldb, GoogleLeaderboardDelegate cbk = null);

		void ShowLeaderboardsUI(string id = null);

		void IncrementEvent(string id, uint quantity = 1);

		void ShowViewQuestsUI(GoogleQuestEventDelegate cbk = null);

		string GetAccessToken();

		Texture2D GetUserPhoto(string userID);
	}
}
