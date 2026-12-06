namespace SocialPoint.Social
{
	public class GoogleAchievement
	{
		public string Id { get; private set; }

		public int CurrentSteps { get; set; }

		public int TotalSteps { get; private set; }

		public string Name { get; private set; }

		public string Description { get; private set; }

		public string ImageUrl { get; private set; }

		public bool IsIncremental { get; private set; }

		public bool IsUnlocked { get; private set; }

		public GoogleAchievement(string id, int currentSteps)
		{
			Id = id;
			CurrentSteps = currentSteps;
		}

		public void SetInfo(string name, string description, bool unlocked, int steps, bool incremental, string imageUrl)
		{
			Name = name;
			Description = description;
			IsUnlocked = unlocked;
			TotalSteps = steps;
			IsIncremental = incremental;
			ImageUrl = imageUrl;
		}
	}
}
