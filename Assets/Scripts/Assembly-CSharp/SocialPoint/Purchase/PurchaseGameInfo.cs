using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	public class PurchaseGameInfo
	{
		public string OfferName;

		public string ResourceName;

		public int ResourceAmount;

		public AttrDic AdditionalData;

		public PurchaseGameInfo(string name, string resource, int amount, AttrDic data)
		{
			OfferName = name;
			ResourceName = resource;
			ResourceAmount = amount;
			AdditionalData = data;
		}
	}
}
