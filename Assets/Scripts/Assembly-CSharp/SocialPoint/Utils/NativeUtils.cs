namespace SocialPoint.Utils
{
	public class NativeUtils
	{
		private static INativeUtils _nativeUtils;

		private static INativeUtils Utils
		{
			get
			{
				if (_nativeUtils == null)
				{
#if UNITY_ANDROID && !UNITY_EDITOR
					_nativeUtils = new AndroidNativeUtils();
#else
					_nativeUtils = new EmptyNativeUtils();
#endif
				}
				return _nativeUtils;
			}
		}

		public static bool IsInstalled(string appId)
		{
			return Utils.IsInstalled(appId);
		}

		public static void OpenApp(string appId)
		{
			Utils.OpenApp(appId);
		}

		public static void OpenStore(string appId)
		{
			Utils.OpenStore(appId);
		}

		public static void OpenUrl(string url)
		{
			Utils.OpenUrl(url);
		}
	}
}
