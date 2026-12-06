using UnityEngine;

public class DebugOnlinePanel : IDebugPanel
{
	private TouchScreenKeyboard _proxyKeyboard;

	private DebugEnvironmentPanel _environmentPanel;

	private DebugCommandPanel _commandPanel;

	public DebugOnlinePanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_environmentPanel = new DebugEnvironmentPanel(_rootPanel, this);
		_environmentPanel.Start();
		_commandPanel = new DebugCommandPanel(_rootPanel, this);
		_commandPanel.Start();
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
		ProcessProxyKeyboard();
	}

	private void ProcessProxyKeyboard()
	{
		string text = null;
		if (_proxyKeyboard != null && _proxyKeyboard.done)
		{
			text = string.Format("http://{0}:8888", _proxyKeyboard.text);
			HttpConnectionManager.Instance.EnableProxy(text);
			_proxyKeyboard = null;
		}
	}

	public override void OnGUI()
	{
		GUI.color = Color.white;
		string text = "UserId : " + HttpConnectionManager.Instance.UserId;
		string text2 = "Environment : " + HttpConnectionManager.Instance.GetEnvironment();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text2);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Reset User"))
		{
			UserState.ResetUserState();
			UserState.Instance.SaveState(true);
			_rootPanel.RestartApp(1f);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Reset User Id On Device ( Before Clean Install )"))
		{
			HttpConnectionManager.Instance.AdminClearUser();
			Back();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("New User"))
		{
			HttpConnectionManager.Instance.AdminNewUser();
			UserState.ResetUserState();
			UserState.Instance.SaveState(true);
			_rootPanel.RestartApp(1f);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Expire Session"))
		{
			ExpireSession();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Proxy : " + HttpConnectionManager.Instance.GetCurrentProxy());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Set Device Proxy"))
		{
			_proxyKeyboard = TouchScreenKeyboard.Open(string.Empty, TouchScreenKeyboardType.Default, false, false, false, false);
			ProcessProxyKeyboard();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Clear Proxy"))
		{
			HttpConnectionManager.Instance.ClearProxy();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Environment Selector"))
		{
			_rootPanel.SetCurrentPanel(_environmentPanel);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Command Selector"))
		{
			_rootPanel.SetCurrentPanel(_commandPanel);
		}
		GUILayout.EndHorizontal();
	}

	private void ExpireSession()
	{
		HttpConnectionManager.Instance.ExpireSession();
	}
}
