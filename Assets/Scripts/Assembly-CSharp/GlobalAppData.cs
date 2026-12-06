using SocialPoint.Hardware;
using UnityEngine;

public static class GlobalAppData
{
	private static IDeviceInfo _deviceInfo;

	private static string _versionUrl;

	public static string IP
	{
		get
		{
			LoadNative();
			return _deviceInfo.NetworkInfo.IpAddress;
		}
	}

	public static IDeviceInfo DeviceInfo
	{
		get
		{
			LoadNative();
			return _deviceInfo;
		}
	}

	public static string DeviceUid
	{
		get
		{
			LoadNative();
			return _deviceInfo.Uid;
		}
	}

	public static string Platform
	{
		get
		{
			LoadNative();
			return _deviceInfo.Platform;
		}
	}

	public static string IDFA
	{
		get
		{
			LoadNative();
			return _deviceInfo.AdvertisingId;
		}
	}

	public static string Version
	{
		get
		{
			LoadNative();
			return _deviceInfo.AppInfo.Version;
		}
	}

	public static string ShortVersion
	{
		get
		{
			LoadNative();
			return _deviceInfo.AppInfo.ShortVersion;
		}
	}

	public static string VersionURL
	{
		get
		{
			return _versionUrl;
		}
	}

	public static string HTTPVersionURL
	{
		get
		{
			return _versionUrl;
		}
	}

	public static void LoadStoreURL(string url)
	{
		_versionUrl = url;
	}

	private static void LoadNative()
	{
#if UNITY_EDITOR || DL_PC_RESTORE
		if (_deviceInfo == null)
		{
			var info = new EmptyDeviceInfo();
			info.Uid = SystemInfo.deviceUniqueIdentifier;
			info.Platform = "android";
			info.PlatformVersion = SystemInfo.operatingSystem;
			info.String = SystemInfo.deviceModel;
			info.AdvertisingId = string.Empty;
			info.AdvertisingIdEnabled = false;
			info.Language = "en";
			var appInfo = new UnityAppInfo();
			appInfo.Id = "com.socialslop.dragonlandreignited";
			appInfo.ShortVersion = "0.4";
			appInfo.Version = "105";
			info.AppInfo = appInfo;
			_deviceInfo = info;
		}
		else
		{
			// Domain reload may keep a stale ShortVersion from an earlier Play — pin allowlisted build.
			var appInfo = _deviceInfo.AppInfo as UnityAppInfo;
			if (appInfo != null)
			{
				appInfo.ShortVersion = "0.4";
				appInfo.Version = "105";
			}
		}
#else
		if (_deviceInfo == null)
		{
			_deviceInfo = new SocialPointDeviceInfo();
		}
#endif
	}
}
