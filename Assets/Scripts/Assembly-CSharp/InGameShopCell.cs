using UnityEngine;

public class InGameShopCell : MonoBehaviour
{
	public UITexture IAPTexture;

	public UILabel IAPAmount;

	public UILabel IAPPrice;

	public UILabel IAPriceOffer;

	public UILabel IAPriceOfferCross;

	public GameObject BadgeOffer;

	private IAPData _iapData;

	public void SetIAPData(IAPData data)
	{
		_iapData = data;
		IAPTexture.mainTexture = Resources.Load("IAP/" + _iapData.ImageName) as Texture;
		IAPAmount.SetText(PrototypeHelper.FormatValueWithPoints(_iapData.Gems));
		bool flag = GameData.Instance.IsGemsIAPOfferActive() && _iapData.IsGemOfferIAP();
		BadgeOffer.SetActive(flag);
		IAPPrice.gameObject.SetActive(!flag);
		IAPriceOffer.gameObject.SetActive(flag);
		IAPriceOfferCross.gameObject.SetActive(flag);
		if (flag)
		{
			IAPriceOffer.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(_iapData.IapId));
			IAPData iAPDataByInternalId = GameData.Instance.GetIAPDataByInternalId(_iapData.BaseIAPId);
			if (iAPDataByInternalId != null)
			{
				IAPriceOfferCross.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(iAPDataByInternalId.IapId));
			}
			else
			{
				IAPriceOfferCross.Clear();
			}
		}
		else
		{
			IAPPrice.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(_iapData.IapId));
		}
	}

	public void OnBuyButton()
	{
		InAppPurchaseHelper.OnPurchaseProductButtonClicked(_iapData.IapId);
	}
}
