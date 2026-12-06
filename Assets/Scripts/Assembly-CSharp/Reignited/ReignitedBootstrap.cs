using System;
using UnityEngine;

/// <summary>
/// Reserved for future external-DLL boot. Features are injected into Assembly-CSharp from Reignited.Core.
/// Do NOT Assembly.Load a second copy of the same types — that breaks Mono/NGUI.
/// </summary>
public static class ReignitedBootstrap
{
	public static void EnsureLoaded()
	{
		// Types live in Assembly-CSharp after Apk03 inject. No-op by design.
	}

	public static void AttachSettingsHost(GameObject go)
	{
		if (go == null)
			return;
		try
		{
			Type t = Type.GetType("DL_SettingsGraphicsHost");
			if (t == null)
				return;
			if (go.GetComponent(t) != null)
				return;
			go.AddComponent(t);
		}
		catch (Exception)
		{
		}
	}
}
