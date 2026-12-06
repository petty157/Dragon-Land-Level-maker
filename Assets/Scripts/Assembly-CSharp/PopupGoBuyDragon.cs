using UnityEngine;

public class PopupGoBuyDragon : ViewController
{
	public UI3DDragonLoader dragonContainer;

	private int _idDragonToBuy;

	public static PopupGoBuyDragon Create()
	{
		GameObject original = Resources.Load("Popups/PopupBuyDragon") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupGoBuyDragon component = gameObject.GetComponent<PopupGoBuyDragon>();
		component.Init();
		return component;
	}

	public void SetDragon(int dragonId)
	{
		_idDragonToBuy = dragonId;
		dragonContainer.ReloadDragon(_idDragonToBuy, 0, "GUILevel5", 110f, 147f, false);
	}

	public void ClickButtonPlay()
	{
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		SharedDataDragon.Instance.OpenPopupPlayOnBack = true;
		SharedDataDragon.Instance.ShouldCenterDragon = true;
		SharedDataDragon.Instance.CenterDragonId = _idDragonToBuy;
		SharedDataDragon.Instance.ShopType = SHOP_KIND.DRAGONS;
		NodemapScenesController.Instance.OpenShop();
		EventTrackerHelper.PopupAction("go_buy_dragon");
	}

	public override void OnClose()
	{
		EventTrackerHelper.PopupAction("close");
		base.OnClose();
	}
}
