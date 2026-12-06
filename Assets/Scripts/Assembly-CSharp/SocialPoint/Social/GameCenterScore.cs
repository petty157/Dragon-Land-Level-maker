namespace SocialPoint.Social
{
	public class GameCenterScore
	{
		public string Category { get; private set; }

		public long Value { get; private set; }

		public GameCenterScore(string category, long value)
		{
			Category = category;
			Value = value;
		}
	}
}
