using System;
using System.Collections.Generic;
using UnityEngine;

public class DebugAchievementsPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugAchievementsPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Show Achievements (Android)", Color.white, ShowAchievements));
		for (int i = 0; i < Enum.GetValues(typeof(Achievement)).Length; i++)
		{
			_buttons.Add(new DebugButtonInfo("Pass Achievement " + (Achievement)i, Color.white, PassAchievement, i));
		}
	}

	private void ShowAchievements(DebugButtonInfo buttonInfo)
	{
		HttpConnectionManager.Instance.ShowAchievements();
	}

	private void PassAchievement(DebugButtonInfo buttonInfo)
	{
		AchievementController.Instance.CompleteAchievementAdminPanel((Achievement)buttonInfo.IntParam);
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
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}
}
