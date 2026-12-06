using System.Collections.Generic;
using UnityEngine;

public class DebugEnvironmentPanel : IDebugPanel
{
	public DebugEnvironmentPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		GUI.color = Color.white;
		string text = "UserId : " + HttpConnectionManager.Instance.UserId;
		string text2 = "Environment : " + HttpConnectionManager.Instance.GetEnvironment();
		List<string> environments = HttpConnectionManager.Instance.GetEnvironments();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text2);
		GUILayout.EndHorizontal();
		foreach (string item in environments)
		{
			GUILayout.BeginHorizontal();
			if (GUILayout.Button(item))
			{
				HttpConnectionManager.Instance.ResetUrl(item);
				_rootPanel.RestartApp(1f);
			}
			GUILayout.EndHorizontal();
		}
	}
}
