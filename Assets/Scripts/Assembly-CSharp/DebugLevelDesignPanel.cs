using System.Collections.Generic;
using UnityEngine;

public class DebugLevelDesignPanel : IDebugPanel
{
	private DebugLevelPanel _levelPanel;

	private DebugTestLevelsPanel _testLevelsPanel;

	private DebugFastTrackLevels _fastTrackLevelsPanel;

	private DebugDragonChangeBySkill _dragonChangeBySkill;

	private DebugGiveCrystalsPanel _crystalsPanel;

	private List<DebugButtonInfo> _buttons;

	public DebugLevelDesignPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("TESTMODE", Color.white, TestModeOn));
		_buttons.Add(new DebugButtonInfo("Levels", Color.white, ShowLevels));
		_buttons.Add(new DebugButtonInfo("TEST Levels", Color.white, ShowTestLevels));
		_buttons.Add(new DebugButtonInfo("Force Fast Track", Color.white, ShowFastTrackLevels));
		_buttons.Add(new DebugButtonInfo("Reset Full Micro Series", Color.white, ResetFullMicroSeries));
		_buttons.Add(new DebugButtonInfo("Reset Micro Series", Color.white, ResetMicroSeries));
		_buttons.Add(new DebugButtonInfo("Automatic Debug Micro Series", Color.white, AutomaticDebugMicroSeries));
		_buttons.Add(new DebugButtonInfo("Select Dragon By SKill", Color.white, OpenDragonSkillDebug));
		_buttons.Add(new DebugButtonInfo("Give Level Crystals", Color.white, GiveLevelCrystals));
		_buttons.Add(new DebugButtonInfo("Automatic Debug Episode Nodes", Color.white, DebugEpisodeNodes));
		_levelPanel = new DebugLevelPanel(_rootPanel, this);
		_levelPanel.Start();
		_testLevelsPanel = new DebugTestLevelsPanel(_rootPanel, this);
		_testLevelsPanel.Start();
		_fastTrackLevelsPanel = new DebugFastTrackLevels(_rootPanel, this);
		_fastTrackLevelsPanel.Start();
		_dragonChangeBySkill = new DebugDragonChangeBySkill(_rootPanel, this);
		_dragonChangeBySkill.Start();
		_crystalsPanel = new DebugGiveCrystalsPanel(_rootPanel, this);
		_crystalsPanel.Start();
	}

	public override void OnDestroy()
	{
		if (_levelPanel != null)
		{
			_levelPanel.OnDestroy();
		}
		if (_testLevelsPanel != null)
		{
			_testLevelsPanel.OnDestroy();
		}
		if (_fastTrackLevelsPanel != null)
		{
			_fastTrackLevelsPanel.OnDestroy();
		}
		if (_dragonChangeBySkill != null)
		{
			_dragonChangeBySkill.OnDestroy();
		}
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

	private void GiveLevelCrystals(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_crystalsPanel);
	}

	private void TestModeOn(DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<BasicPackLogicGO>();
	}

	private void ShowLevels(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_levelPanel);
	}

	private void ShowTestLevels(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_testLevelsPanel);
	}

	private void ResetMicroSeries(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminRemoveAndResetMicroSeries(false);
	}

	private void ResetFullMicroSeries(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminRemoveAndResetMicroSeries();
	}

	private void ShowFastTrackLevels(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_fastTrackLevelsPanel);
	}

	private void AutomaticDebugMicroSeries(DebugButtonInfo buttonInfo)
	{
		MicroSeriesUserState.AdminAutomaticDebug = true;
	}

	private void OpenDragonSkillDebug(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_dragonChangeBySkill);
	}

	private void DebugEpisodeNodes(DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "Automatic Debug Episode Nodes";
		gameObject.AddComponent<TestEpisodeNodes>();
		_rootPanel.CloseAdminPanel();
	}
}
