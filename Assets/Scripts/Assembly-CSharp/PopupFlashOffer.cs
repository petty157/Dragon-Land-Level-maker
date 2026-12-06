using UnityEngine;

public class PopupFlashOffer : ViewController
{
	public UILabel AmountGemsLabel;

	public UILabel TimeLabel;

	public UILabel PercentageLabel;

	public UILabel CrossPriceLabel;

	public UILabel PriceLabel;

	public UITexture IAPImage;

	public GameObject buyLoading;

	[HideInInspector]
	public OfferData.TransactionType Trigger;

	[HideInInspector]
	public int GemsMissing;

	private int remOfferTime;

	private static PopupFlashOffer _instance;

	public static bool IsActive
	{
		get
		{
			return _instance != null;
		}
	}

	public static PopupFlashOffer Instance
	{
		get
		{
			return _instance;
		}
	}

	public static PopupFlashOffer Create()
	{
		GameObject original = Resources.Load("Popups/PopupFlashOffer") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupFlashOffer component = gameObject.GetComponent<PopupFlashOffer>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		_instance = this;
		OfferData offer = GameData.Instance.OfferManager.Offer;
		IAPData iAPDataByInternalId = GameData.Instance.GetIAPDataByInternalId(offer.IDPackOffered);
		remOfferTime = GameData.Instance.OfferManager.GetRemainingTime();
		PriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(GameData.Instance.OfferManager.Offer.OfferID));
		CrossPriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(iAPDataByInternalId.IapId));
		PercentageLabel.SetKey("tid_offer_percent", false, GameData.Instance.OfferManager.Offer.DiscountNumber.ToString());
		TimeLabel.SetText(PrototypeHelper.FormatTimeHourMinSec(remOfferTime));
		AmountGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(iAPDataByInternalId.Gems));
		IAPImage.mainTexture = (Texture)Resources.Load("IAP/" + offer.OfferImageName);
	}

	private void Update()
	{
		int remainingTime = GameData.Instance.OfferManager.GetRemainingTime();
		if (remainingTime < 0)
		{
			EventTrackerHelper.FlashOfferPopupClose("end_offer", Trigger.ToString(), GemsMissing, GameData.Instance.OfferManager.FirstTimeCheck);
			ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
			base.OnClose();
			_instance = null;
		}
		else if (remainingTime != remOfferTime)
		{
			remOfferTime = remainingTime;
			TimeLabel.SetText(PrototypeHelper.FormatTimeHourMinSec(remOfferTime));
		}
	}

	public void EnableButtons(bool enable)
	{
		buyLoading.SetActive(!enable);
		updateColliders(enable);
	}

	public void OnBuyPress()
	{
		EnableButtons(false);
		GameData.Instance.OfferManager.BuyOffer();
	}

	public override void OnClose()
	{
		EventTrackerHelper.FlashOfferPopupClose("close_popup", Trigger.ToString(), GemsMissing, GameData.Instance.OfferManager.FirstTimeCheck);
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
		_instance = null;
	}
}
