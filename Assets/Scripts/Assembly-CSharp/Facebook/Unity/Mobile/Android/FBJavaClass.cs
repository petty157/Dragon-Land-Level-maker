using UnityEngine;

namespace Facebook.Unity.Mobile.Android
{
	internal class FBJavaClass : IAndroidJavaClass
	{
		private const string FacebookJavaClassName = "com.facebook.unity.FB";

#if UNITY_ANDROID && !UNITY_EDITOR
		private AndroidJavaClass facebookJavaClass = new AndroidJavaClass("com.facebook.unity.FB");
#endif

		public T CallStatic<T>(string methodName)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			return facebookJavaClass.CallStatic<T>(methodName, new object[0]);
#else
			return default(T);
#endif
		}

		public void CallStatic(string methodName, params object[] args)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			facebookJavaClass.CallStatic(methodName, args);
#endif
		}
	}
}
