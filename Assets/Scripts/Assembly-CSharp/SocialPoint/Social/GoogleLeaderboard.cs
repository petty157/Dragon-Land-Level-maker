using System.Collections.Generic;
using UnityEngine.SocialPlatforms;

namespace SocialPoint.Social
{
	public class GoogleLeaderboard
	{
		public string Id { get; private set; }

		public string Title { get; private set; }

		public bool FriendsOnly { get; private set; }

		public bool PlayerCentered { get; private set; }

		public long UserScore { get; private set; }

		public TimeScope Scope { get; private set; }

		public List<GoogleLeaderboardScoreEntry> Scores { get; private set; }

		public GoogleLeaderboard(string id, bool friendsOnly, bool playerCentered, TimeScope scope)
		{
			Id = id;
			FriendsOnly = friendsOnly;
			PlayerCentered = playerCentered;
			Scope = scope;
			Scores = new List<GoogleLeaderboardScoreEntry>();
		}

		public GoogleLeaderboard(string id, long score)
		{
			Id = id;
			UserScore = score;
			Scores = new List<GoogleLeaderboardScoreEntry>();
		}

		public GoogleLeaderboard(string id, string title, long score, bool friendsOnly, bool playerCentered, TimeScope scope)
		{
			Id = id;
			Title = title;
			UserScore = score;
			FriendsOnly = friendsOnly;
			PlayerCentered = playerCentered;
			Scope = scope;
			Scores = new List<GoogleLeaderboardScoreEntry>();
		}
	}
}
