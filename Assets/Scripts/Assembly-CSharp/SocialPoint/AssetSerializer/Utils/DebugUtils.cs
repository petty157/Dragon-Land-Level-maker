using UnityEngine;

namespace SocialPoint.AssetSerializer.Utils
{
	public class DebugUtils
	{
		public static bool Verbose;

		public static void Log(string data)
		{
			if (Verbose)
			{
				Debug.Log(data);
			}
		}
	}
}
