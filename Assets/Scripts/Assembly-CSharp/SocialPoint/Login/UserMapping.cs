namespace SocialPoint.Login
{
	public struct UserMapping
	{
		public string Id { get; set; }

		public string Provider { get; set; }

		public UserMapping(string id, string provider) : this()
		{
			Id = id;
			Provider = provider;
		}
	}
}
