namespace SocialPoint.Social
{
	public class GameCenterAchievement
	{
		public string Id { get; private set; }

		public double Percent { get; private set; }

		public GameCenterAchievement(string id, double percent)
		{
			Id = id;
			Percent = percent;
		}
	}
}
