using System.Collections.Generic;
using UnityEngine;

public class DebugFacebookPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugFacebookPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Login", Color.white, Login));
		_buttons.Add(new DebugButtonInfo("Logout", Color.white, Logout));
		_buttons.Add(new DebugButtonInfo("Clear friends", Color.white, ClearFriends));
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
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}

	private void Login(DebugButtonInfo buttonInfo)
	{
		HttpConnectionManager.Instance.FacebookLogin(null);
	}

	private void Logout(DebugButtonInfo buttonInfo)
	{
		HttpConnectionManager.Instance.FacebookLogout();
	}

	private void ClearFriends(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminClearFriends();
	}
}
