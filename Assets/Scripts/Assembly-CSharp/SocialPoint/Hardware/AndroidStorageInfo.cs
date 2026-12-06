using UnityEngine;

namespace SocialPoint.Hardware
{
	public class AndroidStorageInfo : IStorageInfo
	{
		private static string _rootPath;

		private static string _dataPath;

		public static string RootPath
		{
			get
			{
				if (_rootPath == null)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Environment");
					_rootPath = androidJavaClass.CallStatic<AndroidJavaObject>("getRootDirectory", new object[0]).Call<string>("getAbsolutePath", new object[0]);
				}
				return _rootPath;
			}
		}

		public static string DataPath
		{
			get
			{
				if (_dataPath == null)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Environment");
					_dataPath = androidJavaClass.CallStatic<AndroidJavaObject>("getDataDirectory", new object[0]).Call<string>("getAbsolutePath", new object[0]);
				}
				return _dataPath;
			}
		}

		public ulong TotalStorage
		{
			get
			{
				AndroidJavaObject androidJavaObject = StatFs(DataPath);
				return androidJavaObject.Call<ulong>("getBlockCount", new object[0]) * androidJavaObject.Call<ulong>("getBlockSize", new object[0]);
			}
		}

		public ulong FreeStorage
		{
			get
			{
				AndroidJavaObject androidJavaObject = StatFs(DataPath);
				return androidJavaObject.Call<ulong>("getAvailableBlocks", new object[0]) * androidJavaObject.Call<ulong>("getBlockSize", new object[0]);
			}
		}

		public ulong UsedStorage
		{
			get
			{
				return TotalStorage - FreeStorage;
			}
		}

		public static AndroidJavaObject StatFs(string path)
		{
			return new AndroidJavaObject("android.os.StatFs", path);
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
