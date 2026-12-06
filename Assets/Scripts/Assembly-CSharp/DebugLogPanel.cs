using System;
using System.IO;
using System.Text.RegularExpressions;
using SocialPoint.Utils;
using UnityEngine;

public class DebugLogPanel : IDebugPanel
{
	private Vector2 _size;
	private Vector2 _scroll = Vector2.zero;
	private string _log = string.Empty;
	private string _statusNotice = string.Empty;
	private float _noticeExpiry = 0f;

	public DebugLogPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		LogCallbackHandler.RegisterLogCallback(HandleLog);
		_size = new Vector2(640f, 640f * ((float)Screen.height / (float)Screen.width));
	}

	public override void OnDestroy()
	{
		LogCallbackHandler.UnregisterLogCallback(HandleLog);
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
		if (_noticeExpiry > 0f && Time.realtimeSinceStartup > _noticeExpiry)
		{
			_statusNotice = string.Empty;
			_noticeExpiry = 0f;
		}
	}

	public override bool RequiresScrollView()
	{
		return false;
	}

	private string GetCleanLogText()
	{
		if (string.IsNullOrEmpty(_log))
		{
			return "(empty log)";
		}
		return Regex.Replace(_log, "<color=[^>]+>|</color>", string.Empty);
	}

	public override void OnGUI()
	{
		GUILayout.BeginHorizontal();
		
		if (GUILayout.Button("Clean", GUILayout.Height(30f)))
		{
			_log = string.Empty;
			_statusNotice = "Log cleared.";
			_noticeExpiry = Time.realtimeSinceStartup + 2f;
		}

		if (GUILayout.Button("Copy to Clipboard", GUILayout.Height(30f)))
		{
			string plain = GetCleanLogText();
			GUIUtility.systemCopyBuffer = plain;
			_statusNotice = "Copied to clipboard!";
			_noticeExpiry = Time.realtimeSinceStartup + 3f;
			Debug.Log("[AdminPanel] Logs copied to clipboard.");
		}

		if (GUILayout.Button("Save to File (.txt)", GUILayout.Height(30f)))
		{
			try
			{
				string plain = GetCleanLogText();
				string desktopDir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
				if (string.IsNullOrEmpty(desktopDir))
				{
					desktopDir = Application.persistentDataPath;
				}
				string filePath = Path.Combine(desktopDir, "dragonland_admin_log.txt");
				File.WriteAllText(filePath, plain);

				string projPath = Path.Combine(Application.dataPath, "../dragonland_admin_log.txt");
				File.WriteAllText(projPath, plain);

				_statusNotice = "Saved to Desktop/dragonland_admin_log.txt";
				_noticeExpiry = Time.realtimeSinceStartup + 5f;
				Debug.Log("[AdminPanel] Exported logs to: " + filePath);
			}
			catch (Exception ex)
			{
				_statusNotice = "Error saving: " + ex.Message;
				_noticeExpiry = Time.realtimeSinceStartup + 5f;
				Debug.LogWarning("[AdminPanel] Failed to save log file: " + ex.Message);
			}
		}

		GUILayout.EndHorizontal();

		if (!string.IsNullOrEmpty(_statusNotice))
		{
			GUILayout.Label("<color=#00ff00ff><b>" + _statusNotice + "</b></color>");
		}

		_scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Width(_size.x - 24f), GUILayout.Height(_size.y - 100f));
		string displayLog = _log;
		if (displayLog.Length > 3000)
		{
			displayLog = displayLog.Substring(displayLog.Length - 3000);
		}
		GUILayout.Label(displayLog);
		GUILayout.EndScrollView();
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		switch (type)
		{
		case LogType.Assert:
			_log += "<color=#ff0000ff>Assert: ";
			break;
		case LogType.Error:
			_log += "<color=#ff0000ff>Error: ";
			break;
		case LogType.Exception:
			_log += "<color=#ff0000ff>Exception: ";
			break;
		case LogType.Warning:
			_log += "<color=#ffff00ff>Warning: ";
			break;
		case LogType.Log:
			_log += "<color=#ffffffff>Log: ";
			break;
		}
		_log += logString;
		if (type != LogType.Warning && type != LogType.Log)
		{
			_log = _log + "\n StackTrace: " + stackTrace;
		}
		_log += "</color> \n";
		while (_log.Length > 32768)
		{
			int num = _log.IndexOf('\n') + 1;
			if (num != -1)
			{
				_log = _log.Remove(0, num);
			}
			else
			{
				_log = string.Empty;
			}
		}
	}
}