using System.Collections.Generic;
using SocialPoint.AssetSerializer.Exceptions;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Utils
{
	public static class SerializerLogger
	{
		private static bool Enabled;

		private static List<string> SerializationLogs;

		private static List<string> SerializationWarnings;

		private static List<string> SerializationErrors;

		private static string ScenePrefix;

		private static List<KeyValuePair<string, string>> NestedNodePrefix;

		static SerializerLogger()
		{
			SerializationLogs = new List<string>();
			SerializationWarnings = new List<string>();
			SerializationErrors = new List<string>();
			NestedNodePrefix = new List<KeyValuePair<string, string>>();
			Enabled = false;
			Clear();
		}

		public static void Clear()
		{
			SerializationLogs.Clear();
			SerializationWarnings.Clear();
			SerializationErrors.Clear();
			ScenePrefix = string.Empty;
			NestedNodePrefix.Clear();
		}

		public static void Enable(bool value)
		{
			Enabled = value;
		}

		public static bool HasErrorLogs()
		{
			return SerializationErrors.Count > 0;
		}

		public static void SetCurrentScene(string sceneName)
		{
			ScenePrefix = sceneName;
		}

		public static void AddCurrentGameObject(string goName)
		{
			NestedNodePrefix.Add(new KeyValuePair<string, string>("GameObject", goName));
		}

		public static void AddCurrentComponent(string compName)
		{
			NestedNodePrefix.Add(new KeyValuePair<string, string>("Component", compName));
		}

		public static void RemoveNode()
		{
			NestedNodePrefix.RemoveAt(NestedNodePrefix.Count - 1);
		}

		public static void LogMsg(string msg)
		{
			if (Enabled)
			{
				SerializationLogs.Add(WriteLog(msg));
			}
		}

		public static void LogWarning(string msg)
		{
			if (Enabled)
			{
				SerializationWarnings.Add(WriteLog(msg));
			}
		}

		public static void LogError(string msg)
		{
			if (Enabled)
			{
				SerializationErrors.Add(WriteLog(msg));
			}
		}

		public static void ShowLogAndExceptIfNeeded()
		{
			foreach (string serializationLog in SerializationLogs)
			{
				Debug.Log(serializationLog);
			}
			foreach (string serializationWarning in SerializationWarnings)
			{
				Debug.LogWarning(serializationWarning);
			}
			foreach (string serializationError in SerializationErrors)
			{
				Debug.LogError(serializationError);
			}
			if (SerializationErrors.Count > 0)
			{
				throw new SerializationProcessException(SerializationErrors);
			}
		}

		private static string WriteLog(string msg)
		{
			string text = string.Empty;
			if (!ScenePrefix.Equals(string.Empty))
			{
				text += string.Format("On Scene {0}", ScenePrefix);
			}
			foreach (KeyValuePair<string, string> item in NestedNodePrefix)
			{
				text += string.Format(" - ({0}, {1})", item.Key, item.Value);
			}
			return text + ": " + msg;
		}
	}
}
