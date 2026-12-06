using UnityEngine;

namespace SocialPoint.Hardware
{
	public class AndroidMemoryInfo : IMemoryInfo
	{
		public static AndroidJavaObject MemoryInfo
		{
			get
			{
				AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.app.ActivityManager$MemoryInfo");
				AndroidDeviceInfo.ActivityManager.Call("getMemoryInfo", androidJavaObject);
				return androidJavaObject;
			}
		}

		public ulong TotalMemory
		{
			get
			{
				return (ulong)MemoryInfo.Get<long>("totalMem");
			}
		}

		public ulong FreeMemory
		{
			get
			{
				return (ulong)MemoryInfo.Get<long>("availMem");
			}
		}

		public ulong UsedMemory
		{
			get
			{
				AndroidJavaObject memoryInfo = MemoryInfo;
				return (ulong)(memoryInfo.Get<long>("totalMem") - memoryInfo.Get<long>("availMem"));
			}
		}

		public ulong ActiveMemory
		{
			get
			{
				return UsedMemory;
			}
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
