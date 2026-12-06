using System.IO;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Hardware
{
	public class AndroidDeviceInfo : IDeviceInfo
	{
		private AndroidMemoryInfo _memoryInfo;

		private AndroidStorageInfo _storageInfo;

		private AndroidAppInfo _appInfo;

		private AndroidNetworkInfo _networkInfo;

		private string _keychainAccessGroup;

		private string _string;

		private string _uid;

		private readonly string _platform = "android";

		private string _platformVersion;

		private bool? _isGooglePlayServicesAvailable;

		private string _advertisingId;

		private bool _advertisingIdEnabled;

		private bool _advertisingIdEnabledLoaded;

		private bool _rooted;

		private bool _rootedLoaded;

		public static AndroidJavaObject ActivityManager
		{
			get
			{
				return GetSystemService("ACTIVITY_SERVICE");
			}
		}

		public static AndroidJavaObject AdvertisingIdClient
		{
			get
			{
				return new AndroidJavaClass("com.google.android.gms.ads.identifier.AdvertisingIdClient");
			}
		}

		public string String
		{
			get
			{
				if (_string == null)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build");
					string text = androidJavaClass.GetStatic<string>("MANUFACTURER");
					string text2 = androidJavaClass.GetStatic<string>("MODEL");
					if (text2.StartsWith(text))
					{
						_string = text2;
					}
					else
					{
						_string = text + " " + text2;
					}
				}
				return _string;
			}
		}

		public string Uid
		{
			get
			{
				if (_uid == null)
				{
					AndroidJavaObject contentResolver = AndroidContext.ContentResolver;
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.provider.Settings$Secure");
					_uid = androidJavaClass.CallStatic<string>("getString", new object[2] { contentResolver, "android_id" });
				}
				return _uid;
			}
		}

		public string Platform
		{
			get
			{
				return _platform;
			}
		}

		public string PlatformVersion
		{
			get
			{
				if (_platformVersion == null)
				{
					_platformVersion = new AndroidJavaClass("android.os.Build$VERSION").GetStatic<string>("RELEASE");
				}
				return _platformVersion;
			}
		}

		public bool IsGooglePlayServicesAvailable
		{
			get
			{
				if (!_isGooglePlayServicesAvailable.HasValue)
				{
					try
					{
						try
						{
							AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.common.GoogleApiAvailability");
							int num = androidJavaClass.CallStatic<int>("isGooglePlayServicesAvailable", new object[1] { AndroidContext.CurrentActivity });
							_isGooglePlayServicesAvailable = num == 0;
						}
						catch (AndroidJavaException)
						{
							AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.google.android.gms.common.GooglePlayServicesUtil");
							int num2 = androidJavaClass2.CallStatic<int>("isGooglePlayServicesAvailable", new object[1] { AndroidContext.CurrentActivity });
							_isGooglePlayServicesAvailable = num2 == 0;
						}
					}
					catch
					{
						_isGooglePlayServicesAvailable = false;
						Debug.LogError("Error retrieving Google Play Services data");
					}
				}
				int result;
				if (_isGooglePlayServicesAvailable.HasValue)
				{
					bool? isGooglePlayServicesAvailable = _isGooglePlayServicesAvailable;
					result = (isGooglePlayServicesAvailable.Value ? 1 : 0);
				}
				else
				{
					result = 0;
				}
				return (byte)result != 0;
			}
		}

		public string AdvertisingId
		{
			get
			{
				if (_advertisingId == null)
				{
					if (IsGooglePlayServicesAvailable)
					{
						try
						{
							AndroidJavaObject androidJavaObject = AdvertisingIdClient.CallStatic<AndroidJavaObject>("getAdvertisingIdInfo", new object[1] { AndroidContext.CurrentActivity });
							_advertisingId = androidJavaObject.Call<string>("getId", new object[0]).ToString();
						}
						catch (AndroidJavaException)
						{
							_advertisingId = string.Empty;
						}
					}
					else
					{
						_advertisingId = string.Empty;
					}
				}
				return _advertisingId;
			}
		}

		public string Model
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		public string Language
		{
			get
			{
				return Application.systemLanguage.ToString();
			}
		}

		public string IDFA
		{
			get
			{
				return AdvertisingId;
			}
		}

		public bool AdvertisingIdEnabled
		{
			get
			{
				if (!_advertisingIdEnabledLoaded)
				{
					if (IsGooglePlayServicesAvailable)
					{
						try
						{
							AndroidJavaObject androidJavaObject = AdvertisingIdClient.CallStatic<AndroidJavaObject>("getAdvertisingIdInfo", new object[1] { AndroidContext.CurrentActivity });
							_advertisingIdEnabled = !androidJavaObject.Call<bool>("isLimitAdTrackingEnabled", new object[0]);
						}
						catch (AndroidJavaException)
						{
							_advertisingIdEnabled = false;
						}
					}
					else
					{
						_advertisingIdEnabled = false;
					}
					_advertisingIdEnabledLoaded = true;
				}
				return _advertisingIdEnabled;
			}
		}

		public bool Rooted
		{
			get
			{
				if (!_rootedLoaded)
				{
					string[] array = new string[8] { "/sbin/su", "/system/bin/su", "/system/xbin/su", "/data/local/xbin/su", "/data/local/bin/su", "/system/sd/xbin/su", "/system/bin/failsafe/su", "/data/local/su" };
					string[] array2 = array;
					foreach (string path in array2)
					{
						if (File.Exists(path))
						{
							_rooted = true;
							break;
						}
					}
					_rootedLoaded = true;
				}
				return _rooted;
			}
		}

		public IMemoryInfo MemoryInfo
		{
			get
			{
				return _memoryInfo;
			}
		}

		public IStorageInfo StorageInfo
		{
			get
			{
				return _storageInfo;
			}
		}

		public IAppInfo AppInfo
		{
			get
			{
				return _appInfo;
			}
		}

		public INetworkInfo NetworkInfo
		{
			get
			{
				return _networkInfo;
			}
		}

		public AndroidDeviceInfo()
		{
			_memoryInfo = new AndroidMemoryInfo();
			_storageInfo = new AndroidStorageInfo();
			_appInfo = new AndroidAppInfo();
			_networkInfo = new AndroidNetworkInfo();
		}

		public static AndroidJavaObject GetSystemService(string name)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.content.Context");
			string text = androidJavaClass.GetStatic<string>(name);
			return AndroidContext.CurrentActivity.Call<AndroidJavaObject>("getSystemService", new object[1] { text });
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
