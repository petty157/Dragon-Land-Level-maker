using System.Collections.Generic;
using UnityEngine;

public class DebugNotifications : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugNotifications(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Enable receive notifications", Color.white, EnableReceiveAllNotifications));
		_buttons.Add(new DebugButtonInfo("Disable receive notifications", Color.white, DisableReceiveAllNotifications));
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

	private void EnableReceiveAllNotifications(DebugButtonInfo buttonInfo)
	{
		if (ServiceLocator.IsValid && ServiceLocator.Instance.Notification != null)
		{
			ServiceLocator.Instance.Notification.TestNotifications = true;
			ServiceLocator.Instance.AppEvents.TriggerWillGoBackground();
		}
	}

	private void DisableReceiveAllNotifications(DebugButtonInfo buttonInfo)
	{
		if (ServiceLocator.IsValid && ServiceLocator.Instance.Notification != null)
		{
			ServiceLocator.Instance.Notification.TestNotifications = false;
		}
	}
}
