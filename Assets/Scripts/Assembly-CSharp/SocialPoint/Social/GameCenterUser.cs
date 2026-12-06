namespace SocialPoint.Social
{
	public class GameCenterUser
	{
		public enum AgeGroup
		{
			Unknown = 0,
			Underage = 1,
			Adult = 2
		}

		public string UserId { get; private set; }

		public string Alias { get; private set; }

		public string DisplayName { get; private set; }

		public AgeGroup Age { get; private set; }

		public GameCenterUserVerification Verification { get; set; }

		public GameCenterUser(string id = "", string alias = "", string displayName = "", AgeGroup age = AgeGroup.Unknown)
		{
			UserId = id;
			Alias = alias;
			DisplayName = displayName;
			Age = age;
			Verification = new GameCenterUserVerification();
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			GameCenterUser gameCenterUser = obj as GameCenterUser;
			if ((object)gameCenterUser == null)
			{
				return false;
			}
			return this == gameCenterUser;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(GameCenterUser lu, GameCenterUser ru)
		{
			if (object.ReferenceEquals(lu, null))
			{
				if (object.ReferenceEquals(ru, null))
				{
					return true;
				}
				return false;
			}
			if (object.ReferenceEquals(ru, null))
			{
				return false;
			}
			return lu.UserId == ru.UserId;
		}

		public static bool operator !=(GameCenterUser lu, GameCenterUser ru)
		{
			return !(lu == ru);
		}
	}
}
