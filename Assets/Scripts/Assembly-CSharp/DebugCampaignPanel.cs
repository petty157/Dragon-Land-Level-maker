using System.Collections.Generic;
using UnityEngine;

public class DebugCampaignPanel : IDebugPanel
{
	private GAMEMODE _mode;

	private List<DebugButtonInfo> _buttons;

	private List<DebugCampaignPhasePanel> _panels;

	public DebugCampaignPanel(GAMEMODE mode, AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
		_mode = mode;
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
		_panels = new List<DebugCampaignPhasePanel>();
		Dictionary<string, CampaignPhaseData> campaigns = GameData.Instance.GetCampaigns(_mode);
		if (campaigns == null)
		{
			return;
		}
		foreach (KeyValuePair<string, CampaignPhaseData> item in campaigns)
		{
			_panels.Add(new DebugCampaignPhasePanel(_mode, item.Key, _rootPanel, this));
			_buttons.Add(new DebugButtonInfo(item.Key, Color.white, CompleteCampaignPhase));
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

	private void CompleteCampaignPhase(DebugButtonInfo buttonInfo)
	{
		DebugCampaignPhasePanel debugCampaignPhasePanel = _panels.Find((DebugCampaignPhasePanel debugPanel) => debugPanel.CampaignId == buttonInfo.Text);
		if (debugCampaignPhasePanel != null)
		{
			_rootPanel.SetCurrentPanel(debugCampaignPhasePanel);
		}
	}
}
