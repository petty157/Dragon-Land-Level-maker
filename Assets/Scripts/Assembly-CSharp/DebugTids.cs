using System.Collections.Generic;
using UnityEngine;

public class DebugTids : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugTids(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Start checking localized keys", Color.white, StartNotUsedLocalizeKeys));
		_buttons.Add(new DebugButtonInfo("Continue checking localized keys", Color.white, ContinueNotUsedLocalizeKeys));
		_buttons.Add(new DebugButtonInfo("Stop checking localized keys", Color.white, StopNotUsedLocalizeKeys));
		_buttons.Add(new DebugButtonInfo("Save Localized keys", Color.white, SaveNotUsedLocalizeKeys));
		_buttons.Add(new DebugButtonInfo("Share Localized keys", Color.white, GetNotUsedLocalizeKeys));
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

	private void StartNotUsedLocalizeKeys(DebugButtonInfo buttonInfo)
	{
	}

	private void StopNotUsedLocalizeKeys(DebugButtonInfo buttonInfo)
	{
	}

	private void SaveNotUsedLocalizeKeys(DebugButtonInfo buttonInfo)
	{
	}

	private void GetNotUsedLocalizeKeys(DebugButtonInfo buttonInfo)
	{
	}

	private void SaveFile()
	{
	}

	private void ContinueNotUsedLocalizeKeys(DebugButtonInfo buttonInfo)
	{
	}
}
