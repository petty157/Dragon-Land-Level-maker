using System.Collections.Generic;
using UnityEngine;

public class DebugLocalizePanel : IDebugPanel
{
	private DebugChangeLanguagePanel _changeLanguagePanel;

	private DebugShowPopups _showPopupsPanel;

	private DebugMessageCenter _messageCenterPanel;

	private DebugNotifications _notificationsPanel;

	private DebugTids _tidsPanel;

	private List<DebugButtonInfo> _buttons;

	public DebugLocalizePanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
		_changeLanguagePanel = new DebugChangeLanguagePanel(rootPanel, this);
		_showPopupsPanel = new DebugShowPopups(rootPanel, this);
		_messageCenterPanel = new DebugMessageCenter(rootPanel, this);
		_notificationsPanel = new DebugNotifications(rootPanel, this);
		_tidsPanel = new DebugTids(rootPanel, this);
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Change language", Color.white, ChangeLanguage));
		_buttons.Add(new DebugButtonInfo("Show Popups", Color.white, ShowPopups));
		_buttons.Add(new DebugButtonInfo("Check message center", Color.white, CheckMessages));
		_buttons.Add(new DebugButtonInfo("Check notifications", Color.white, CheckNotifications));
		_buttons.Add(new DebugButtonInfo("Check tids", Color.white, CheckTIDs));
	}

	public override void OnDestroy()
	{
	}

	public override void Start()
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

	private void ChangeLanguage(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_changeLanguagePanel);
	}

	private void ShowPopups(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_showPopupsPanel);
	}

	private void CheckMessages(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_messageCenterPanel);
	}

	private void CheckTIDs(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_tidsPanel);
	}

	private void CheckNotifications(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_notificationsPanel);
	}
}
