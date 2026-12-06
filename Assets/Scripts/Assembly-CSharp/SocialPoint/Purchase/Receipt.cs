using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	public struct Receipt
	{
		public static readonly string OrderIdKey = "OrderId";

		public static readonly string ProductIdKey = "ProductId";

		public static readonly string PurchaseStateKey = "PurchaseState";

		public static readonly string OriginalJsonKey = "OriginalJson";

		public static readonly string StoreKey = "Store";

		public static readonly string DataSignatureKey = "DataSignature";

		public string OrderId { get; private set; }

		public string ProductId { get; private set; }

		public PurchaseState State { get; private set; }

		public string OriginalJson { get; private set; }

		public string Store { get; private set; }

		public string DataSignature { get; private set; }

		public Receipt(Attr data) : this()
		{
			AttrDic assertDic = data.AssertDic;
			OrderId = assertDic.GetValue(OrderIdKey).ToString();
			ProductId = assertDic.GetValue(ProductIdKey).ToString();
			State = (PurchaseState)assertDic.GetValue(PurchaseStateKey).ToInt();
			OriginalJson = assertDic.GetValue(OriginalJsonKey).ToString();
			Store = assertDic.GetValue(StoreKey).ToString();
			DataSignature = assertDic.GetValue(DataSignatureKey).ToString();
		}

		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue(OrderIdKey, OrderId);
			attrDic.SetValue(ProductIdKey, ProductId);
			attrDic.SetValue(PurchaseStateKey, (int)State);
			attrDic.SetValue(OriginalJsonKey, OriginalJson);
			attrDic.SetValue(StoreKey, Store);
			attrDic.SetValue(DataSignatureKey, DataSignature);
			return attrDic;
		}

		public override string ToString()
		{
			return string.Format("[Receipt details: Id = {0}, Product = {1}, State = {2}, original = {3}, store = {4}, dataSignature = {5}]", OrderId, ProductId, State.ToString(), OriginalJson, Store, DataSignature);
		}
	}
}
