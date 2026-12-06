using System.Collections.Generic;
using UnityEngine;

public class DebugMessageCenter : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugMessageCenter(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Receive all type of messages", Color.white, ReceiveAllMessages));
		_buttons.Add(new DebugButtonInfo("Clear all messages", Color.white, ClearMessageCenterMessages));
		_buttons.Add(new DebugButtonInfo("Force receive messages", Color.white, ForceReceiveMessages));
		_buttons.Add(new DebugButtonInfo("Disable message center testing", Color.white, DisableMessageCenterMessagesTesting));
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

	private void ReceiveAllMessages(DebugButtonInfo buttonInfo)
	{
	}

	private void ForceReceiveMessages(DebugButtonInfo buttonInfo)
	{
		if ((bool)InboxMessageCenter.Instance)
		{
			InboxMessageCenter.Instance.ForceGetMessagesFromServer();
			InboxMessageCenter.Instance.ForceShowNewEmergentNotifications();
		}
	}

	private void ClearMessageCenterMessages(DebugButtonInfo buttonInfo)
	{
		if (GameData.Instance != null)
		{
			GameData.Instance.GetMessageData().AdminPanelClearAllMessages(false);
		}
	}

	private void DisableMessageCenterMessagesTesting(DebugButtonInfo buttonInfo)
	{
	}
}
