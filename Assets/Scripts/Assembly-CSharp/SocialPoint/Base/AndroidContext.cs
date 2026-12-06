using UnityEngine;

namespace SocialPoint.Base
{
	public static class AndroidContext
	{
		private static AndroidJavaObject _currentActivity;

		private static AndroidJavaObject _currentApplication;

		private static AndroidJavaObject _contentResolver;

		public static AndroidJavaObject CurrentActivity
		{
			get
			{
				if (_currentActivity == null)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
					_currentActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				}
				return _currentActivity;
			}
		}

		public static AndroidJavaObject CurrentApplication
		{
			get
			{
				if (_currentApplication == null)
				{
					_currentApplication = CurrentActivity.Call<AndroidJavaObject>("getApplication", new object[0]);
				}
				return _currentApplication;
			}
		}

		public static AndroidJavaObject ContentResolver
		{
			get
			{
				if (_contentResolver == null)
				{
					_contentResolver = CurrentActivity.Call<AndroidJavaObject>("getContentResolver", new object[0]);
				}
				return _contentResolver;
			}
		}

		public static void RunOnMainThread(AndroidJavaRunnable runnable)
		{
			CurrentActivity.Call("runOnUiThread", runnable);
		}
	}
}
