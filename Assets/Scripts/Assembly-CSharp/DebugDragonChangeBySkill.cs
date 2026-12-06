using System.Collections.Generic;
using UnityEngine;

public class DebugDragonChangeBySkill : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugDragonChangeBySkill(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("GLIDE", Color.white, ChangeDragon));
		_buttons.Add(new DebugButtonInfo("WALL CLIMB", Color.white, ChangeDragon, 1));
		_buttons.Add(new DebugButtonInfo("DASH", Color.white, ChangeDragon, 3));
		_buttons.Add(new DebugButtonInfo("STOMP", Color.white, ChangeDragon, 6));
		_buttons.Add(new DebugButtonInfo("FLAP", Color.white, ChangeDragon, 8));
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

	private void ChangeDragon(DebugButtonInfo dbi)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(dbi.IntParam);
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
		}
		if (GameController.instance != null)
		{
			TutorialManager.Instance.ThrowEvent();
			ChangeDragonEffect changeDragonEffect = GameController.instance.gameObject.AddComponent<ChangeDragonEffect>();
			changeDragonEffect.IdNewDragon = dbi.IntParam;
			GUIMain.Instance.UpdateDragon(dbi.IntParam);
			GameController.instance.UseDragon(dbi.IntParam);
		}
	}
}
