using System;

namespace SocialPoint.Hardware
{
	public class EmptyNetworkInfo : INetworkInfo
	{
		public INetworkInfoStatus Connectivity { get; set; }

		public Uri Proxy { get; set; }

		public string IpAddress { get; set; }

		public EmptyNetworkInfo()
		{
			Connectivity = INetworkInfoStatus.Unknown;
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
