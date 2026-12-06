using UnityEngine;

public class OfferBadgeContainer : MonoBehaviour
{
	public UILabel LabelDiscount;

	public UISprite DiscountOfferSprite;

	private void OnEnable()
	{
		string spriteName = string.Empty;
		int num = 0;
		if (GameData.Instance.IsShopOfferActive())
		{
			spriteName = GameData.Instance.ShopIAPManager.GetOfferTypeImage();
			num = GameData.Instance.ShopIAPManager.DiscountNumber;
		}
		else if (GameData.Instance.IsFlashOfferActive())
		{
			spriteName = GameData.Instance.OfferManager.GetOfferTypeImage();
			num = GameData.Instance.OfferManager.Offer.DiscountNumber;
		}
		if (DiscountOfferSprite != null)
		{
			DiscountOfferSprite.spriteName = spriteName;
		}
		LabelDiscount.SetKey("tid_offer_percent", false, num.ToString());
	}
}
