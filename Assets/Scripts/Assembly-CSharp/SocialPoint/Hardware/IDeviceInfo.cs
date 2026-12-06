using System;

namespace SocialPoint.Hardware
{
	public interface IDeviceInfo
	{
		string String { get; }

		string Uid { get; }

		IMemoryInfo MemoryInfo { get; }

		IStorageInfo StorageInfo { get; }

		IAppInfo AppInfo { get; }

		INetworkInfo NetworkInfo { get; }

		string Platform { get; }

		string PlatformVersion { get; }

		string Model { get; }

		string Language { get; }

		string AdvertisingId { get; }

		bool AdvertisingIdEnabled { get; }

		bool Rooted { get; }

		[Obsolete("Use AdvertisingId instead", true)]
		string IDFA { get; }
	}
}
