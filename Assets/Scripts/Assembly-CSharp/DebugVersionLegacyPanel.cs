using System.Collections.Generic;
using UnityEngine;

public class DebugVersionLegacyPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugVersionLegacyPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		for (int i = 1; i <= 10; i++)
		{
			_buttons.Add(new DebugButtonInfo(("Force Max Level Legacy to :" + i).ToString(), Color.white, ForceMaxLevelLegacy, i));
		}
		_buttons.Add(new DebugButtonInfo("Force Version to 1.6", Color.white, ForceUserStateVersionLegacy));
		_buttons.Add(new DebugButtonInfo("Force Version to 2.0 ", Color.white, ForceUserStateNewVersion));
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

	private void ForceMaxLevelLegacy(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminForceMaxLevelLegacy(buttonInfo.IntParam);
	}

	private void ForceUserStateVersionLegacy(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminForceUserStateVersionLegacy();
	}

	private void ForceUserStateNewVersion(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminForceUserStateNewVersion();
	}
}
