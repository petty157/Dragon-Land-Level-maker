using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Utils;

public class ShopIAPManager
{
	private const string shopOfferKey = "shop_offer";

	private const string typeKey = "type";

	private const string startsAtKey = "starts_at";

	private const string endsAtKey = "ends_at";

	private const string idsKey = "ids";

	private const string discountKey = "discount";

	public bool IsActive { get; private set; }

	public int DiscountNumber { get; private set; }

	public ShopOfferType OfferType { get; private set; }

	public int StartTS { get; private set; }

	public int FinishTS { get; private set; }

	public List<IAPData> normalGemIAPList { get; private set; }

	public List<IAPData> normalGoldIAPList { get; private set; }

	public List<IAPData> offerIAPList { get; private set; }

	public ShopIAPManager(Dictionary<int, IAPData> IAPs)
	{
		IsActive = false;
		normalGemIAPList = new List<IAPData>();
		normalGoldIAPList = new List<IAPData>();
		Dictionary<int, IAPData>.Enumerator enumerator = IAPs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			IAPData value = enumerator.Current.Value;
			if (value.IsGemIAP())
			{
				normalGemIAPList.Add(value);
			}
			if (value.IsGoldIAP())
			{
				normalGoldIAPList.Add(value);
			}
		}
		enumerator.Dispose();
	}

	public void Init(AttrDic node)
	{
		if (!node.ContainsKey("shop_offer"))
		{
			return;
		}
		GameData.Instance.OfferManager.IsActive = false;
		IsActive = true;
		offerIAPList = new List<IAPData>();
		string value = node["shop_offer"].AsDic["type"].AsValue.ToString();
		OfferType = (Enum.IsDefined(typeof(ShopOfferType), value) ? ((ShopOfferType)(int)Enum.Parse(typeof(ShopOfferType), value)) : ShopOfferType.none);
		StartTS = node["shop_offer"].AsDic["starts_at"].AsValue.ToInt();
		FinishTS = node["shop_offer"].AsDic["ends_at"].AsValue.ToInt();
		DiscountNumber = node["shop_offer"].AsDic["discount"].AsValue.ToInt();
		AttrList asList = node["shop_offer"].AsDic["ids"].AsList;
		for (int i = 0; i < asList.Count; i++)
		{
			IAPData iAPDataByInternalId = GameData.Instance.GetIAPDataByInternalId(asList[i].AsValue.ToInt());
			if (iAPDataByInternalId != null)
			{
				offerIAPList.Add(iAPDataByInternalId);
			}
		}
	}

	public string GetOfferTypeImage()
	{
		switch (OfferType)
		{
		case ShopOfferType.cash_offer:
			return GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GEMS);
		case ShopOfferType.gold_offer:
			return GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GOLD);
		default:
			return string.Empty;
		}
	}

	public int GetRemainingTime()
	{
		int num = FinishTS - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
		if (num <= 0)
		{
			IsActive = false;
		}
		return num;
	}

	public int GetTotalTime()
	{
		return FinishTS - StartTS;
	}
}
