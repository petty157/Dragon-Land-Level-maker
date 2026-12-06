using System.Collections.Generic;
using UnityEngine;

public class DebugResourcesPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugResourcesPanel()
	{
	}

	public DebugResourcesPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Fill Lives", Color.white, FillLives));
		_buttons.Add(new DebugButtonInfo("Remove Lives", Color.white, RemoveLives));
		_buttons.Add(new DebugButtonInfo("Fill Coins", Color.white, FillCoins));
		_buttons.Add(new DebugButtonInfo("Fill Gems", Color.white, FillGems));
		_buttons.Add(new DebugButtonInfo("Add some keys", Color.white, FillKeys));
		_buttons.Add(new DebugButtonInfo("Remove keys", Color.white, RemoveKeys));
		_buttons.Add(new DebugButtonInfo("Fast Forward", Color.white, FastForward));
		_buttons.Add(new DebugButtonInfo("Add boosters", Color.white, AddBoosters));
		_buttons.Add(new DebugButtonInfo("Use infinite boosters", Color.white, ToogleUseInfiniteBoosters));
		_buttons.Add(new DebugButtonInfo("Clear resources", Color.white, ClearResources));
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

	public void FillLivesMethod()
	{
		UserState.Instance.AdminGiveLives(UserState.Instance.MaxLivesToRegenerate);
	}

	private void FillLives(DebugButtonInfo buttonInfo)
	{
		FillLivesMethod();
	}

	private void RemoveLives(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminRemoveLives();
	}

	public void FillCoinsMethod()
	{
		UserState.Instance.AdminGiveCoins();
	}

	private void FillCoins(DebugButtonInfo buttonInfo)
	{
		FillCoinsMethod();
	}

	private void FillGems(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveGems();
	}

	private void FastForward(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.FastForwardTime();
	}

	private void AddBoosters(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminAddBoosters();
	}

	private void ClearResources(DebugButtonInfo buttonInfo)
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearResources();
			UserState.Instance.ChangeDragon(0);
		}
	}

	private void FillKeys(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveKeys();
	}

	private void RemoveKeys(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AminRemoveKeys();
	}

	private void ToogleUseInfiniteBoosters(DebugButtonInfo buttonInfo)
	{
	}
}
