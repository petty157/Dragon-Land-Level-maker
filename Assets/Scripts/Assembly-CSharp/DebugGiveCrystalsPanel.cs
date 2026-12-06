using System.Collections.Generic;
using UnityEngine;

public class DebugGiveCrystalsPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugGiveCrystalsPanel()
	{
	}

	public DebugGiveCrystalsPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
		List<string> list = new List<string>(GameData.Instance.Episodes.Keys);
		foreach (string item in list)
		{
			_buttons.Add(new DebugButtonInfo(item, Color.white, GiveCrystals));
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

	private void GiveCrystals(DebugButtonInfo buttonInfo)
	{
		string text = buttonInfo.Text;
		UserState.Instance.AdminGiveCrystalsForEpisode(text);
	}

	public void GiveCrystalsForEpisode1()
	{
		UserState.Instance.AdminGiveCrystalsForEpisode("episode_1");
	}
}
