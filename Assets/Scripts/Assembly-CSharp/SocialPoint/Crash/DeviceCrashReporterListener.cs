using SocialPoint.IO;
using UnityEngine;

namespace SocialPoint.Crash
{
	internal class DeviceCrashReporterListener : MonoBehaviour
	{
		public void OnCrashDumped(string path)
		{
			if (FileUtils.ExistsFile(path))
			{
				FileUtils.DeleteFile(path);
			}
		}
	}
}
