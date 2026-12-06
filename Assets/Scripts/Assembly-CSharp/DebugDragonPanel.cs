using System.Collections.Generic;
using UnityEngine;

public class DebugDragonPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugDragonPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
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
		_buttons.Add(new DebugButtonInfo("Upgrade dragons 2 levels", Color.white, UpdateDragon, 2));
		_buttons.Add(new DebugButtonInfo("Upgrade dragons 5 levels", Color.white, UpdateDragon, 5));
		_buttons.Add(new DebugButtonInfo("Upgrade dragons 10 levels", Color.white, UpdateDragon, 10));
		_buttons.Add(new DebugButtonInfo("Clear Dragons", Color.white, ClearDragons));
		_buttons.Add(new DebugButtonInfo("Clear Dragons Skins", Color.white, ClearDragonsSkins));
		_buttons.Add(new DebugButtonInfo("Buy All Dragons", Color.white, BuyDragons));
		_buttons.Add(new DebugButtonInfo("Unlock All Dragons", Color.white, UnlockDragons));
		_buttons.Add(new DebugButtonInfo("Level down (1) owned dragons", Color.white, LevelDownAllDragons));
		_buttons.Add(new DebugButtonInfo("Level up (MAX) owned dragons", Color.white, LevelUpAllDragons));
		_buttons.Add(new DebugButtonInfo("Clean cap", Color.white, CleanCap));
		_buttons.Add(new DebugButtonInfo("Change to Fire Dragon", Color.white, ChangeDragonFire));
		_buttons.Add(new DebugButtonInfo("Change to Earth Dragon", Color.white, ChangeDragonEarth));
		_buttons.Add(new DebugButtonInfo("Change to Fire Earth Dragon", Color.white, ChangeDragonFireEarth));
		_buttons.Add(new DebugButtonInfo("Change to Metal Dragon", Color.white, ChangeDragonMetal));
		_buttons.Add(new DebugButtonInfo("Change to Plant Dragon", Color.white, ChangeDragonPlant));
		_buttons.Add(new DebugButtonInfo("Change to Pharaoh Dragon", Color.white, ChangeDragonPharaoh));
		_buttons.Add(new DebugButtonInfo("Change to Blizzard Dragon", Color.white, ChangeDragonBlizzard));
		_buttons.Add(new DebugButtonInfo("Change to Pirate Dragon", Color.white, ChangeDragonPirate));
		_buttons.Add(new DebugButtonInfo("Change to Ice cube Dragon", Color.white, ChangeDragonIceCube));
		ShowAllSkins();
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

	private void ClearDragons(DebugButtonInfo buttonInfo)
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearDragons();
			UserState.Instance.ChangeDragon(0);
		}
	}

	private void ClearDragonsSkins(DebugButtonInfo buttonInfo)
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearDragonsSkins();
		}
	}

	private void UpdateDragon(DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.AllowSync(true);
		int intParam = buttonInfo.IntParam;
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(i);
			if (dragonOwnedById != null)
			{
				for (int j = 0; j < intParam * 2; j++)
				{
					UserState.Instance.AddExperienceToDragon(dragonOwnedById.Id, false, false, Mathf.CeilToInt((float)dragonOwnedById.GetNextLevelExperience() / 2f), "g", "-1");
				}
			}
		}
		UserState.Instance.SaveState(true);
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void ChangeSkinDragon(DebugButtonInfo buttonInfo)
	{
		int intParam = buttonInfo.IntParam;
		int num = intParam / 1000;
		int num2 = intParam % 1000;
		DragonData dragonById = GameData.Instance.GetDragonById(num);
		if (UserState.Instance.HasSkinOwned(dragonById, num2) && num == UserState.Instance.CurrentDragonID)
		{
			UserState.Instance.SelectSkin(dragonById, num2);
			if ((bool)IGameController.IGCInstance && IGameController.IGCInstance.PlayerControllerProxyRef != null)
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetComponent<SkinEffect>().ApplySkin(num, num2);
			}
		}
	}

	private void ShowAllSkins()
	{
		for (int i = 0; i < GameData.Instance.GetDragonSkinCount(); i++)
		{
			List<SkinsDragon> dragonSkinsByDragonId = GameData.Instance.GetDragonSkinsByDragonId(i);
			for (int j = 0; j < dragonSkinsByDragonId.Count; j++)
			{
				_buttons.Add(new DebugButtonInfo("Change skin to " + ServiceLocator.Instance.LocalizationManager.GetWord(dragonSkinsByDragonId[j].Name), Color.white, ChangeSkinDragon, i * 1000 + j));
			}
		}
	}

	private void BuyDragons(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
	}

	private void UnlockDragons(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminUnlockAllDragons();
	}

	private void ChangeDragonFire(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(0);
		ChangeDragon(0);
	}

	private void ChangeDragonEarth(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(1);
		ChangeDragon(1);
	}

	private void ChangeDragonFireEarth(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(2);
		ChangeDragon(2);
	}

	private void ChangeDragonMetal(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(4);
		ChangeDragon(4);
	}

	private void ChangeDragonPlant(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(3);
		ChangeDragon(3);
	}

	private void ChangeDragonPharaoh(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(5);
		ChangeDragon(5);
	}

	private void ChangeDragonBlizzard(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(6);
		ChangeDragon(6);
	}

	private void ChangeDragonPirate(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(7);
		ChangeDragon(7);
	}

	private void ChangeDragonIceCube(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(8);
		ChangeDragon(8);
	}

	public static void ChangeDragon(int id)
	{
		if ((bool)GameController.instance)
		{
			GameController.instance.ChangeDragon(id, Vector3.zero, Quaternion.identity);
		}
	}

	private void LevelDownAllDragons(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminLevelDownAllDragons();
	}

	private void LevelUpAllDragons(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminLevelUpAllDragons();
	}

	private void CleanCap(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.ClearDragons();
		UserState.Instance.AddCoins(1000000, true, false, string.Empty, string.Empty);
		UserState.Instance.AddGems(100000, false, false, string.Empty, string.Empty);
		UserState.Instance.SaveState(true);
	}
}
