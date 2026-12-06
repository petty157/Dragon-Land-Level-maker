using System;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Utils
{
	public class AndroidNativeUtils : INativeUtils
	{
		private static AndroidJavaObject PackageManager
		{
			get
			{
				return AndroidContext.CurrentActivity.Call<AndroidJavaObject>("getPackageManager", new object[0]);
			}
		}

		private static AndroidJavaObject GetLaunchIntentForPackage(string packageName)
		{
			return PackageManager.Call<AndroidJavaObject>("getLaunchIntentForPackage", new object[1] { packageName });
		}

		public bool IsInstalled(string appId)
		{
			try
			{
				return GetLaunchIntentForPackage(appId) != null;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public void OpenApp(string appId)
		{
			try
			{
				AndroidJavaObject launchIntentForPackage = GetLaunchIntentForPackage(appId);
				if (launchIntentForPackage != null)
				{
					AndroidContext.CurrentActivity.Call("startActivity", launchIntentForPackage);
				}
			}
			catch (Exception)
			{
			}
		}

		public void OpenStore(string appId)
		{
			OpenUrl(string.Format("market://details?id={0}", appId));
		}

		public void OpenUrl(string url)
		{
			Application.OpenURL(url);
		}
	}
}
