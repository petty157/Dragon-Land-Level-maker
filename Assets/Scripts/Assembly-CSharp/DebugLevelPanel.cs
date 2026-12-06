using System.Collections.Generic;
using UnityEngine;

public class DebugLevelPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	private DebugCampaignPanel _episodePanel;

	public DebugLevelPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
		_episodePanel = new DebugCampaignPanel(GAMEMODE.EPISODE, rootPanel, this);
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
		_buttons.Add(new DebugButtonInfo("Complete Episodes", Color.white, CompleteEpisodes));
		_buttons.Add(new DebugButtonInfo("Unlock Game Modes", Color.white, UnlockGameModes));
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

	private void CompleteEpisodes(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_episodePanel);
	}

	private void UnlockGameModes(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminUnlockGameModes();
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void UnlockEpisodes(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AminUnlockEpisodes();
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void UnlockAll(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminUnlockGameModes();
		UserState.Instance.AminUnlockEpisodes();
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.SetMessagesTime();
		}
	}
}
