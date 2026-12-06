using UnityEngine;

public class DLUtils
{
	public delegate void VoidDelegate();

	public static string GetPositionString(int pos)
	{
		switch (pos)
		{
		case 1:
			return "tid_mp_1st";
		case 2:
			return "tid_mp_2nd";
		case 3:
			return "tid_mp_3rd";
		default:
			return "tid_mp_4th";
		}
	}

	public static void LaunchAppStore(string versionUrl)
	{
		Application.OpenURL(versionUrl);
	}
}
