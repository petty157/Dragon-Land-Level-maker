using System.Text;

namespace SocialPoint.Hardware
{
	public static class InfoToStringExtension
	{
		public static string ToString(this IDeviceInfo info)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("string: ");
			stringBuilder.Append(info.String);
			stringBuilder.Append("\nuid: ");
			stringBuilder.Append(info.Uid);
			stringBuilder.Append("\nidfa: ");
			stringBuilder.Append(info.AdvertisingId);
			stringBuilder.Append(" ");
			stringBuilder.Append(info.AdvertisingIdEnabled);
			stringBuilder.Append("\nplatform: ");
			stringBuilder.Append(info.Platform);
			stringBuilder.Append(" ");
			stringBuilder.Append(info.PlatformVersion);
			if (info.AppInfo != null)
			{
				stringBuilder.Append("\napp:\n");
				stringBuilder.Append(info.AppInfo.ToString());
			}
			if (info.MemoryInfo != null)
			{
				stringBuilder.Append("\nmemory:\n");
				stringBuilder.Append(info.MemoryInfo.ToString());
			}
			if (info.StorageInfo != null)
			{
				stringBuilder.Append("\nstorage:\n");
				stringBuilder.Append(info.StorageInfo.ToString());
			}
			if (info.NetworkInfo != null)
			{
				stringBuilder.Append("\nnet:\n");
				stringBuilder.Append(info.NetworkInfo.ToString());
			}
			return stringBuilder.ToString();
		}

		public static string ToString(this IAppInfo info)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("seed id: ");
			stringBuilder.Append(info.SeedId);
			stringBuilder.Append("\nid: ");
			stringBuilder.Append(info.Id);
			stringBuilder.Append("\nversion: ");
			stringBuilder.Append(info.Version);
			stringBuilder.Append("\nshort version: ");
			stringBuilder.Append(info.ShortVersion);
			stringBuilder.Append("\nlanguage: ");
			stringBuilder.Append(info.Language);
			stringBuilder.Append("\ncountry: ");
			stringBuilder.Append(info.Country);
			return stringBuilder.ToString();
		}

		public static string ToString(this IMemoryInfo info)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("total memory: ");
			stringBuilder.Append(info.TotalMemory);
			stringBuilder.Append("\nfree memory: ");
			stringBuilder.Append(info.FreeMemory);
			stringBuilder.Append("\nused memory: ");
			stringBuilder.Append(info.UsedMemory);
			stringBuilder.Append("\nactive memory: ");
			stringBuilder.Append(info.ActiveMemory);
			return stringBuilder.ToString();
		}

		public static string ToString(this IStorageInfo info)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("total storage: ");
			stringBuilder.Append(info.TotalStorage);
			stringBuilder.Append("\nfree storage: ");
			stringBuilder.Append(info.FreeStorage);
			stringBuilder.Append("\nused storage: ");
			stringBuilder.Append(info.UsedStorage);
			return stringBuilder.ToString();
		}

		public static string ToString(this INetworkInfo info)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("conectivity: ");
			stringBuilder.Append(info.Connectivity);
			stringBuilder.Append("\nproxy: ");
			stringBuilder.Append(info.Proxy);
			stringBuilder.Append("\nip address: ");
			stringBuilder.Append(info.IpAddress);
			return stringBuilder.ToString();
		}
	}
}
