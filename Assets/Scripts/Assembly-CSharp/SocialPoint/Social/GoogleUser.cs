using UnityEngine;

namespace SocialPoint.Social
{
	public class GoogleUser
	{
		public enum AgeGroup
		{
			Unknown = 0,
			Underage = 1,
			Adult = 2
		}

		public string UserId { get; private set; }

		public string Name { get; private set; }

		public string PhotoUrl { get; private set; }

		public AgeGroup Age { get; private set; }

		public Texture2D Image { get; private set; }

		public GoogleUser(string id = "", string displayName = "", string photoUrl = "", AgeGroup age = AgeGroup.Unknown)
		{
			UserId = id;
			Name = displayName;
			PhotoUrl = photoUrl;
			Age = age;
		}
	}
}
