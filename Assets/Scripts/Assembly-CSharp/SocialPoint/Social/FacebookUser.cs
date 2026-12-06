namespace SocialPoint.Social
{
	public class FacebookUser
	{
		public string UserId { get; private set; }

		public string Name { get; private set; }

		public string AccessToken { get; set; }

		public string PhotoUrl { get; set; }

		public bool UsesApp { get; private set; }

		public FacebookUser(string id = "", string name = "", bool usesApp = false)
		{
			UserId = id;
			Name = name;
			UsesApp = usesApp;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			FacebookUser facebookUser = obj as FacebookUser;
			if ((object)facebookUser == null)
			{
				return false;
			}
			return this == facebookUser;
		}

		public override int GetHashCode()
		{
			int result = 0;
			int.TryParse(UserId, out result);
			return result;
		}

		public override string ToString()
		{
			return string.Format("[FacebookUser: UserId={0}, Name={1}, AccessToken={2}, UsesApp={3}]", UserId, Name, AccessToken, UsesApp);
		}

		public static bool operator ==(FacebookUser lu, FacebookUser ru)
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

		public static bool operator !=(FacebookUser lu, FacebookUser ru)
		{
			return !(lu == ru);
		}
	}
}
