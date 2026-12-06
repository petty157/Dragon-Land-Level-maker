using System.Text.RegularExpressions;
using UnityEngine;

public class BMUtility
{
	public static void Swap<T>(ref T a, ref T b)
	{
		T val = a;
		a = b;
		b = val;
	}

	public static string InterpretPath(string origPath, BuildPlatform platform, string texfmt = null)
	{
		MatchCollection matchCollection = Regex.Matches(origPath, "\\$\\((\\w+)\\)");
		foreach (Match item in matchCollection)
		{
			string value = item.Groups[1].Value;
			string text = "$(" + value + ")";
			if (value == "TextureFmt")
			{
				if (texfmt == null || platform != BuildPlatform.Android)
				{
					int num = origPath.IndexOf(text);
					int num2 = num + text.Length - 1;
					origPath = ((num == 0 && origPath.Length >= num2 + 2 && origPath[num2 + 1] == '/') ? origPath.Replace(text + "/", string.Empty) : ((num <= 0 || origPath[num - 1] != '/' || (origPath.Length >= num2 + 2 && origPath[num2 + 1] != '/')) ? origPath.Replace(text, string.Empty) : origPath.Replace("/" + text, string.Empty)));
				}
				else
				{
					origPath = origPath.Replace(text, texfmt);
				}
			}
			else
			{
				origPath = origPath.Replace(text, EnvVarToString(value, platform));
			}
		}
		return origPath;
	}

	public static int[] long2doubleInt(long a)
	{
		int num = (int)(a & 0xFFFFFFFFu);
		int num2 = (int)(a >> 32);
		return new int[2] { num, num2 };
	}

	public static long doubleInt2long(int a1, int a2)
	{
		long num = a2;
		num <<= 32;
		return num | (uint)a1;
	}

	private static string EnvVarToString(string varString, BuildPlatform platform)
	{
		switch (varString)
		{
		case "DataPath":
			return Application.dataPath;
		case "PersistentDataPath":
			return Application.persistentDataPath;
		case "StreamingAssetsPath":
			return Application.streamingAssetsPath;
		case "Platform":
			return platform.ToString();
		default:
			Debug.LogError("Cannot solve enviroment var " + varString);
			return string.Empty;
		}
	}
}
