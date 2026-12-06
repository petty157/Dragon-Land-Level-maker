using System;
using System.Diagnostics;
using System.Text;
using UnityEngine;

namespace SocialPoint.Base
{
	public static class DebugUtils
	{
		public static IDebugLogger Logger;

		static DebugUtils()
		{
			Logger = new UnityDebugLogger();
		}

		[Conditional("TRACE")]
		public static void StackTrace(params object[] objs)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StackTrace stackTrace = new StackTrace();
			stringBuilder.AppendLine(stackTrace.ToString());
			if (objs.Length > 0)
			{
				stringBuilder.AppendLine("OBJECTS:");
				foreach (object obj in objs)
				{
					stringBuilder.AppendLine(obj.ToString());
				}
			}
			UnityEngine.Debug.Log(stringBuilder.ToString());
		}

		[Conditional("DEBUG")]
		public static void Assert(bool condition, string msg = "")
		{
		}

		[Conditional("DEBUG")]
		public static void Log(string message)
		{
			if (Logger != null)
			{
				Logger.Log(message);
			}
		}

		[Conditional("DEBUG")]
		public static void LogError(string message)
		{
			if (Logger != null)
			{
				Logger.LogError(message);
			}
		}

		public static void LogException(Exception exception)
		{
			if (Logger != null)
			{
				Logger.LogException(exception);
			}
		}

		[Conditional("DEBUG")]
		public static void LogWarning(string message)
		{
			if (Logger != null)
			{
				Logger.LogWarning(message);
			}
		}
	}
}
