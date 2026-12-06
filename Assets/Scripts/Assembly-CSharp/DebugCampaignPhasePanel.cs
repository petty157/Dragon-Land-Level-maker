using System.Collections.Generic;
using UnityEngine;

public class DebugCampaignPhasePanel : IDebugPanel
{
	private GAMEMODE _mode;

	private string _campaignId;

	private List<DebugButtonInfo> _buttons;

	public string CampaignId
	{
		get
		{
			return _campaignId;
		}
	}

	public DebugCampaignPhasePanel(GAMEMODE mode, string campaignId, AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
		_mode = mode;
		_campaignId = campaignId;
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
		ContainerLevelData containerLevel = GameData.Instance.GetContainerLevel(_mode);
		if (containerLevel == null)
		{
			return;
		}
		Dictionary<int, LevelData> levels = containerLevel.GetLevels(_campaignId);
		if (levels == null)
		{
			return;
		}
		foreach (KeyValuePair<int, LevelData> item in levels)
		{
			_buttons.Add(new DebugButtonInfo(item.Key.ToString(), Color.white, CompleteLevel, item.Key));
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

	private void CompleteLevel(DebugButtonInfo buttonInfo)
	{
		if ((bool)UIController.Instance)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		UserState.Instance.EndTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FIRST_SESSION).IdRootTutorial);
		TutorialManager.Instance.FinishTutorial();
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.ForceCompleteLevel(_mode, _campaignId, buttonInfo.IntParam, true);
		UIController.Instance.HideTopBlockScreen();
		UserState.Instance.SaveState(true);
		ServiceLocator.Instance.LoadInitScreen();
	}
}
