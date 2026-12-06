using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PopUpEffectDragonCap : ViewController
{
	public UILabel currentLevelLabel;

	public UILabel nextCurrentLevelLabel;

	public UILabel infoDragonLabel;

	public UILabel titleLabel;

	public UILabel buttonLabel;

	public GridDragonStarsEvolution gridCurrent;

	public GridDragonStarsEvolution gridNext;

	public ContainerSkinDragonController dSDC;

	private Action _callbackEffectEvolution;

	private ZoomRotateObject _zRO;

	private int _idDragon;

	public static PopUpEffectDragonCap Create()
	{
		GameObject original = Resources.Load("Popups/PopUpDragonCap") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		PopUpEffectDragonCap component = gameObject.GetComponent<PopUpEffectDragonCap>();
		component.Init();
		return component;
	}

	public void SetDragonId(int id)
	{
		_zRO = UnityEngine.Object.FindObjectOfType<ZoomRotateObject>();
		if ((bool)_zRO)
		{
			_zRO.LockCamera = true;
		}
		_idDragon = id;
		DragonData dragonById = GameData.Instance.GetDragonById(id);
		int maxLevel = GameData.Instance.GetMaxLevel(id);
		int num = GameData.Instance.NextMaxLevelDragonEvolution(id);
		currentLevelLabel.SetText(maxLevel.ToString());
		nextCurrentLevelLabel.SetText(num.ToString());
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(dragonById.Name);
		infoDragonLabel.SetKey("tid_max_level_evolution_dragon_cap", false, word);
		titleLabel.SetKey("tid_title_popup_evolution", false, word);
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(_idDragon);
		dSDC.setInfo(dragonOwnedById);
		gridCurrent.SetDragon(dragonOwnedById);
		gridNext.SetDragon(dragonOwnedById);
		if (GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
		{
			buttonLabel.SetKey("tid_popup_button_evolve2");
		}
	}

	public void SetCallbackEvolution(Action callback)
	{
		_callbackEffectEvolution = callback;
	}

	public override void Close()
	{
		if ((bool)_zRO)
		{
			_zRO.LockCamera = false;
		}
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenUpgrade);
		base.Close();
	}

	public void EvolveDragon()
	{
		MasterAudio.PlaySoundAndForget("UIUnlockBoss");
		int upgradeTimeEvolutionDragon = GameData.Instance.GetUpgradeTimeEvolutionDragon(_idDragon);
		if (UserState.Instance.SetStartEvolutionDragon(upgradeTimeEvolutionDragon, _idDragon))
		{
			DragonData dragonById = GameData.Instance.GetDragonById(_idDragon);
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(_idDragon);
			if (GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
			{
				EventTrackerHelper.PopupUpgradeEvolveStart(upgradeTimeEvolutionDragon, GameData.Instance.GetGemsCostForSpeedUp(_idDragon), dragonById.Id, dragonById.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty);
			}
			else
			{
				EventTrackerHelper.PopupUpgradeEvolveStart(upgradeTimeEvolutionDragon, GameData.Instance.GetCostByDragon(_idDragon), dragonById.Id, dragonById.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty);
			}
			if (_callbackEffectEvolution != null)
			{
				_callbackEffectEvolution();
			}
			OnClose();
		}
	}
}
