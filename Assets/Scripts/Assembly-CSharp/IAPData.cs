using System;

public class IAPData
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public string IapId { get; private set; }

	public int Gems { get; private set; }

	public int Coins { get; private set; }

	public string ImageName { get; private set; }

	public string ExtraInfo { get; private set; }

	public ResourceData CostResource { get; private set; }

	public bool PayedPurchase { get; private set; }

	public bool Show { get; private set; }

	public bool InGame { get; private set; }

	public bool VideoAd { get; private set; }

	public ShopOfferType OfferType { get; private set; }

	public int BaseIAPId { get; private set; }

	public IAPData(int id, string name, string iap_id, int gems, int coins, string image_name, string extra_info, bool payed_purchase, ResourceData rd, bool show, bool inGame, bool videoAd, string shopOfferType, int baseIAPId)
	{
		Id = id;
		Name = name;
		IapId = iap_id;
		Gems = gems;
		Coins = coins;
		ImageName = image_name;
		ExtraInfo = extra_info;
		PayedPurchase = payed_purchase;
		CostResource = rd;
		Show = show;
		InGame = inGame;
		VideoAd = videoAd;
		OfferType = (Enum.IsDefined(typeof(ShopOfferType), shopOfferType) ? ((ShopOfferType)(int)Enum.Parse(typeof(ShopOfferType), shopOfferType)) : ShopOfferType.none);
		BaseIAPId = baseIAPId;
	}

	public bool IsGemIAP()
	{
		return (OfferType == ShopOfferType.cash || OfferType == ShopOfferType.videoads) && Gems > 0;
	}

	public bool IsGoldIAP()
	{
		return (OfferType == ShopOfferType.gold || OfferType == ShopOfferType.videoads) && Coins > 0;
	}

	public bool IsGemOfferIAP()
	{
		return OfferType == ShopOfferType.cash_offer && Gems > 0;
	}
}
