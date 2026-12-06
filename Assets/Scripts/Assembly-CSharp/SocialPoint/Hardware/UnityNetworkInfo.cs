using System;
using System.Net;
using UnityEngine;

namespace SocialPoint.Hardware
{
	public class UnityNetworkInfo : INetworkInfo
	{
		public INetworkInfoStatus Connectivity
		{
			get
			{
				switch (Application.internetReachability)
				{
				case NetworkReachability.ReachableViaCarrierDataNetwork:
					return INetworkInfoStatus.ReachableViaWWAN;
				case NetworkReachability.ReachableViaLocalAreaNetwork:
					return INetworkInfoStatus.ReachableViaWiFi;
				case NetworkReachability.NotReachable:
					return INetworkInfoStatus.NotReachable;
				default:
					return INetworkInfoStatus.Unknown;
				}
			}
		}

		public Uri Proxy
		{
			get
			{
				return WebRequest.DefaultWebProxy.GetProxy(new Uri("http://socialpoint.es"));
			}
		}

		public string IpAddress
		{
			get
			{
				string hostName = Dns.GetHostName();
				IPHostEntry hostEntry = Dns.GetHostEntry(hostName);
				if (hostEntry.AddressList.Length > 0)
				{
					return hostEntry.AddressList[0].ToString();
				}
				return null;
			}
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
