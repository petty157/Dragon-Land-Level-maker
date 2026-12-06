using SocialPoint.CrossPromotion;
using UnityEngine;

public class DLPopupCrossPromoController : ViewController
{
	private IPopupCrossPromoController _pcpc;

	public static DLPopupCrossPromoController Create()
	{
		GameObject original = Resources.Load("PopupCrossPromo") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		DLPopupCrossPromoController dLPopupCrossPromoController = gameObject.AddComponent<DLPopupCrossPromoController>();
		dLPopupCrossPromoController.Init();
		return dLPopupCrossPromoController;
	}

	public override void Init()
	{
		base.Init();
		_pcpc = base.gameObject.GetComponent<IPopupCrossPromoController>();
		_pcpc.Init(ServiceLocator.Instance.CrossPromotion, delegate
		{
			OnClose();
		});
	}
}
