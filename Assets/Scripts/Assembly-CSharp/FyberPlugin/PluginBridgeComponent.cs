using UnityEngine;

namespace FyberPlugin
{
	internal class PluginBridgeComponent : IPluginBridge
	{
		static PluginBridgeComponent()
		{
            if (DL_LevelMakerReleaseSafety.AuthoringOnly) return;
			FyberGameObject.Init();
		}

		public void StartSDK(string json)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.fyber.mediation.MediationAdapterStarter"))
			{
				FyberSettings instance = FyberSettings.Instance;
				androidJavaClass.CallStatic("setup", instance.BundlesInfoJson(), instance.BundlesCount());
			}
			using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.fyber.mediation.MediationConfigProvider"))
			{
				FyberSettings instance2 = FyberSettings.Instance;
				androidJavaClass2.CallStatic("setup", instance2.BundlesConfigJson());
			}
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.FyberPlugin"))
			{
				androidJavaObject.CallStatic("setPluginParameters", "8.3.0", Application.unityVersion);
				androidJavaObject.CallStatic("start", json);
			}
#endif
		}

		public void Cache(string action)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.cache.CacheWrapper"))
			{
				androidJavaObject.CallStatic(action);
			}
#endif
		}

		public void Request(string json)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.requesters.RequesterWrapper"))
			{
				androidJavaObject.CallStatic("request", json);
			}
#endif
		}

		public void StartAd(string json)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.ads.AdWrapper"))
			{
				androidJavaObject.CallStatic("start", json);
			}
#endif
		}

		public bool Banner(string json)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.ads.AdWrapper"))
			{
				return androidJavaObject.CallStatic<bool>("performAdActions", new object[1] { json });
			}
#else
			return false;
#endif
		}

		public void Report(string json)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.reporters.ReporterWrapper"))
			{
				androidJavaObject.CallStatic("report", json);
			}
#endif
		}

		public void Settings(string json)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.settings.SettingsWrapper"))
			{
				androidJavaObject.CallStatic("perform", json);
			}
#endif
		}

		public void EnableLogging(bool shouldLog)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.utils.FyberLogger"))
			{
				androidJavaObject.CallStatic<bool>("enableLogging", new object[1] { shouldLog });
			}
#endif
		}
	}
}
