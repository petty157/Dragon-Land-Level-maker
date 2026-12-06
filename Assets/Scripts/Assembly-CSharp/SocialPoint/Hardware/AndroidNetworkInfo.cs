using System;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Hardware
{
	public class AndroidNetworkInfo : INetworkInfo
	{
		private Uri _proxy;

		private bool _proxyLoaded;

		public AndroidJavaObject SocketAddress
		{
			get
			{
				return null;
			}
		}

		public Uri Proxy
		{
			get
			{
				if (!_proxyLoaded)
				{
					try
					{
						AndroidJavaObject contentResolver = AndroidContext.ContentResolver;
						AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.provider.Settings$Secure");
						string text = "http_proxy";
						string text2 = androidJavaClass.CallStatic<string>("getString", new object[2] { contentResolver, text });
						if (string.IsNullOrEmpty(text2))
						{
							try
							{
								androidJavaClass = new AndroidJavaClass("android.provider.Settings$Global");
								text2 = androidJavaClass.CallStatic<string>("getString", new object[2] { contentResolver, text });
							}
							catch (Exception)
							{
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("java.lang.System");
							string text3 = androidJavaClass2.CallStatic<string>("getProperty", new object[1] { "http.proxyHost" });
							if (!string.IsNullOrEmpty(text3))
							{
								text2 = text3;
								string text4 = androidJavaClass2.CallStatic<string>("getProperty", new object[1] { "http.proxyPort" });
								if (!string.IsNullOrEmpty(text4))
								{
									text2 = text2 + ":" + text4;
								}
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							AndroidJavaClass androidJavaClass3 = new AndroidJavaClass("android.net.Proxy");
							string text5 = androidJavaClass3.CallStatic<string>("getHost", new object[1] { AndroidContext.CurrentActivity });
							if (!string.IsNullOrEmpty(text5))
							{
								text2 = text5;
								string text6 = androidJavaClass3.CallStatic<string>("getPort", new object[1] { AndroidContext.CurrentActivity });
								if (!string.IsNullOrEmpty(text6))
								{
									text2 = text2 + ":" + text6;
								}
							}
						}
						if (!string.IsNullOrEmpty(text2))
						{
							_proxy = new Uri("http://" + text2);
						}
						_proxyLoaded = true;
					}
					catch (Exception ex2)
					{
						Debug.LogError("Device proxy could not be retrieved. " + ex2.Message);
					}
				}
				return _proxy;
			}
		}

		public INetworkInfoStatus Connectivity
		{
			get
			{
				return new UnityNetworkInfo().Connectivity;
			}
		}

		public string IpAddress
		{
			get
			{
				return new UnityNetworkInfo().IpAddress;
			}
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
