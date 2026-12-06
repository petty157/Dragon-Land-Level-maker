using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PopupInGameShopController : ViewController
{
	public InGameShopCell[] IAPCells;

	public GameObject LoadingObj;

	public GameObject OfferBadge;

	public static PopupInGameShopController Create()
	{
		GameObject original = Resources.Load("Popups/PopupInGameShop") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupInGameShopController component = gameObject.GetComponent<PopupInGameShopController>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		OfferBadge.SetActive(GameData.Instance.IsGemsIAPOfferActive());
		IEnumerable<IAPData> iAPGems = GameData.Instance.GetIAPGems();
		int num = 0;
		for (int i = 0; i < iAPGems.Count(); i++)
		{
			IAPData iAPData = iAPGems.ElementAt(i);
			if (num < IAPCells.Length && iAPData.InGame)
			{
				IAPCells[num].SetIAPData(iAPData);
				num++;
			}
		}
	}

	public void EnableButtons(bool avalue)
	{
		if (avalue)
		{
			UIController.Instance.UnLockBackButton();
		}
		else
		{
			UIController.Instance.LockBackButton();
		}
		LoadingObj.SetActive(!avalue);
	}

	public override void OnClose()
	{
		base.OnClose();
	}
}
