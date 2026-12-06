using System;

namespace SocialPoint.Hardware
{
	public interface INetworkInfo
	{
		INetworkInfoStatus Connectivity { get; }

		Uri Proxy { get; }

		string IpAddress { get; }
	}
}
