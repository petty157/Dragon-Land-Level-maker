using System.Collections.Generic;
using UnityEngine;

public class DebugFastTrackLevels : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugFastTrackLevels(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
	}

	public override void OnDestroy()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("NONE", Color.white, SetFastTrackLevelNone));
		List<LevelData> allLevels = GameData.Instance.LevelsMicro.GetAllLevels();
		allLevels.Sort((LevelData x, LevelData y) => x.SceneName.CompareTo(y.SceneName));
		for (int num = 0; num < allLevels.Count; num++)
		{
			_buttons.Add(new DebugButtonInfo(allLevels[num].SceneName, Color.white, SetOnlyFastTrackLevel, allLevels[num].Id));
		}
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}

	private void SetFastTrackLevelNone(DebugButtonInfo button)
	{
		MicroSeriesUserState.AdminForceMicroLevel = -1;
	}

	private void SetOnlyFastTrackLevel(DebugButtonInfo button)
	{
		MicroSeriesUserState.AdminForceMicroLevel = button.IntParam;
	}
}
