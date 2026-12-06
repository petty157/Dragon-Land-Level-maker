using System;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Hardware
{
	public class AndroidAppInfo : IAppInfo
	{
		private static string _packageName;

		private string _version;

		private string _shortVersion;

		private string _language;

		private string _country;

		public static AndroidJavaObject PackageManager
		{
			get
			{
				return AndroidContext.CurrentActivity.Call<AndroidJavaObject>("getPackageManager", new object[0]);
			}
		}

		public static AndroidJavaObject PackageInfo
		{
			get
			{
				return PackageManager.Call<AndroidJavaObject>("getPackageInfo", new object[2] { PackageName, 0 });
			}
		}

		public static AndroidJavaObject Locale
		{
			get
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.util.Locale");
				return androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", new object[0]);
			}
		}

		public static string PackageName
		{
			get
			{
				if (_packageName == null)
				{
					_packageName = AndroidContext.CurrentActivity.Call<string>("getPackageName", new object[0]);
				}
				return _packageName;
			}
		}

		public string SeedId
		{
			get
			{
				return PackageName;
			}
		}

		public string Id
		{
			get
			{
				return PackageName;
			}
		}

		public string Version
		{
			get
			{
				if (_version == null)
				{
					_version = string.Empty + PackageInfo.Get<int>("versionCode");
				}
				return _version;
			}
		}

		public string ShortVersion
		{
			get
			{
				if (_shortVersion == null)
				{
					_shortVersion = PackageInfo.Get<string>("versionName");
				}
				return _shortVersion;
			}
		}

		public string Language
		{
			get
			{
				if (_language == null)
				{
					_language = Locale.Call<string>("getLanguage", new object[0]);
				}
				return _language;
			}
		}

		public string Country
		{
			get
			{
				if (_country == null)
				{
					_country = Locale.Call<string>("getCountry", new object[0]);
				}
				return _country;
			}
		}

		public AndroidAppInfo()
		{
			if (Application.platform != RuntimePlatform.Android)
			{
				throw new Exception("Only android platform supported.");
			}
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
