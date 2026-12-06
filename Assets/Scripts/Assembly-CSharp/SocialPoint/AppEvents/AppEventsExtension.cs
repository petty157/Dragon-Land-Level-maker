using System;
using System.Diagnostics;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	public static class AppEventsExtension
	{
		public static void QuitGame(this IAppEvents events)
		{
			PlayerPrefs.Save();
			events.TriggerApplicationQuit();
			try
			{
				AndroidContext.CurrentActivity.Call("finishAndRemoveTask");
			}
			catch (Exception)
			{
			}
			Process.GetCurrentProcess().Kill();
		}
	}
}
