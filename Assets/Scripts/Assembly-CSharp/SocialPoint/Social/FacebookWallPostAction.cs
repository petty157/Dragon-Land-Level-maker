namespace SocialPoint.Social
{
	public struct FacebookWallPostAction
	{
		private string name;

		private string link;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public string Link
		{
			get
			{
				return link;
			}
			set
			{
				link = value;
			}
		}

		public FacebookWallPostAction(string name, string link)
		{
			this.name = name;
			this.link = link;
		}
	}
}
