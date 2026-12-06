using System;
using System.Collections;
using UnityEngine;

public class ScreenshotHandler : MonoBehaviour
{
	public static string savedImagePath = string.Empty;

	public static int ScreenShotNumber
	{
		get
		{
			return PlayerPrefs.GetInt("screenShotNumber");
		}
		set
		{
			PlayerPrefs.SetInt("screenShotNumber", value);
		}
	}

	public static event Action<string> ScreenshotFinishedSaving;

	public static event Action ImageFinishedSaving;

	public static IEnumerator Save(string fileName, string text, string albumName, bool callback = false)
	{
		yield return 0;
		if (callback)
		{
			ScreenshotHandler.ScreenshotFinishedSaving(text);
		}
	}

	public static IEnumerator SaveExisting(string filePath, bool callback = false)
	{
		yield return 0;
		bool photoSaved = false;
		Debug.Log("Save existing file to gallery " + filePath);
		if (callback)
		{
			ScreenshotHandler.ImageFinishedSaving();
		}
	}
}
