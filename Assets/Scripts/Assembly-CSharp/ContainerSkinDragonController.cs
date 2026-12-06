using System;
using UnityEngine;

public class ContainerSkinDragonController : MonoBehaviour
{
	public ContainerDragonBookSkin dragonBookSkin;

	public UILabel labelLevel;

	public UILabel labelLife;

	public UISprite spriteSelected;

	public int dragonID;

	public event EventHandler<OnSelectDragon> OnSelectDragon;

	public void setInfo(DragonUserState dragon)
	{
		dragonID = dragon.Id;
		int idDragon = 0;
		int skinId = 0;
		if (!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon))
		{
			idDragon = dragon.Id;
			skinId = dragon.SelectedSkin;
		}
		dragonBookSkin.SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(idDragon, skinId));
		if (labelLevel != null)
		{
			labelLevel.SetText(dragon.Level.ToString());
		}
	}

	public void setInfo(int dragonId)
	{
		dragonID = dragonId;
		bool flag = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(dragonId));
		float num = 0f;
		int skinId = 0;
		if (flag)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonId);
			num = dragonOwnedById.MaxHealth();
			skinId = dragonOwnedById.SelectedSkin;
		}
		else
		{
			DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
			num = dragonById.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById.StartLevel);
		}
		dragonBookSkin.SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, skinId));
		if (labelLife != null)
		{
			labelLife.SetText(num.ToString());
		}
	}

	public void SelectDragon(bool select)
	{
		spriteSelected.gameObject.SetActive(select);
	}

	public void OnPressButton()
	{
		this.OnSelectDragon(this, new OnSelectDragon(dragonID));
	}
}
