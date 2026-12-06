namespace SocialPoint.Hardware
{
	public class EmptyAppInfo : IAppInfo
	{
		private const string _country = "ES";

		public string SeedId { get; set; }

		public string Id { get; set; }

		public string Version { get; set; }

		public string ShortVersion { get; set; }

		public string Language { get; set; }

		public string Country
		{
			get
			{
				return "ES";
			}
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
