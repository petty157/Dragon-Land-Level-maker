using System.Collections.Generic;
using UnityEngine;

public class DebugMultiplayerCheatPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugMultiplayerCheatPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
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
		_buttons = new List<DebugButtonInfo>();
		for (int i = -1; i < 7; i++)
		{
			string text = string.Format("Use powerup : {0}", (NetworkBoosterType)i);
			_buttons.Add(new DebugButtonInfo(text, Color.white, UserMultiplayerBooster, i));
		}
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

	private void UserMultiplayerBooster(DebugButtonInfo buttonInfo)
	{
		if (NetworkGameInfo.Instance != null)
		{
			NetworkGameInfo.Instance.debugBoosterType = (NetworkBoosterType)buttonInfo.IntParam;
		}
	}
}
