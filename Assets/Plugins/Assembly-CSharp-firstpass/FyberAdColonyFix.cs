using UnityEngine;

/// <summary>
/// Reignited AdColony pause/resume helper. Android-only; no-ops on PC Editor/Standalone.
/// </summary>
public class FyberAdColonyFix
{
	public static void AndroidInitializePlugin()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		// Real JNI init lives in the Android APK build — not needed for PC restore.
#endif
	}

	public static void AndroidResume()
	{
	}

	public static void AndroidPause()
	{
	}
}
