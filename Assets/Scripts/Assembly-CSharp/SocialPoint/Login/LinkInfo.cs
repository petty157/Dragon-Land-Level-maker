using SocialPoint.Attributes;

namespace SocialPoint.Login
{
	public class LinkInfo
	{
		public ILink Link { get; private set; }

		public LinkMode Mode { get; private set; }

		public string Token { get; set; }

		public LinkConfirmType ConfirmType { get; set; }

		public AttrDic LinkData { get; set; }

		public bool Pending { get; set; }

		private LinkInfo(LinkInfo other)
		{
			Link = other.Link;
			Mode = other.Mode;
			Token = other.Token;
			LinkData = new AttrDic(other.LinkData);
		}

		public LinkInfo(ILink link, LinkMode mode)
		{
			Link = link;
			Mode = mode;
		}

		public bool MatchesFilter(LinkFilter filter)
		{
			bool result = false;
			switch (Mode)
			{
			case LinkMode.Auto:
				result = filter != LinkFilter.None && filter != LinkFilter.Normal;
				break;
			case LinkMode.Normal:
				result = filter != LinkFilter.None && filter != LinkFilter.Auto;
				break;
			case LinkMode.Manual:
				result = filter == LinkFilter.All;
				break;
			}
			return result;
		}
	}
}
