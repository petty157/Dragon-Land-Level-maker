using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	public class AndroidStoreTransaction
	{
		private const string ItemTypeKey = "itemType";

		private const string OrderIdKey = "orderId";

		private const string PackageNameKey = "packageName";

		private const string SkuKey = "sku";

		private const string PurchaseTimeKey = "purchaseTime";

		private const string PurchaseStateKey = "purchaseState";

		private const string DeveloperPayloadKey = "developerPayload";

		private const string TokenKey = "token";

		private const string OriginalJsonKey = "originalJson";

		private const string SignatureKey = "signature";

		public string ItemType { get; private set; }

		public string OrderId { get; private set; }

		public string PackageName { get; private set; }

		public string Sku { get; private set; }

		public long PurchaseTime { get; private set; }

		public int PurchaseState { get; private set; }

		public string DeveloperPayload { get; private set; }

		public string Token { get; private set; }

		public string OriginalJson { get; private set; }

		public string Signature { get; private set; }

		public static List<AndroidStoreTransaction> TransactionsFromJson(string json)
		{
			return AndroidStoreAttrUtils.AndroidStoreListFromJson<AndroidStoreTransaction>(json, TransactionFromDictionary);
		}

		public static AndroidStoreTransaction TransactionFromJson(string json)
		{
			return AndroidStoreAttrUtils.AndroidStoreObjectFromJson<AndroidStoreTransaction>(json, TransactionFromDictionary);
		}

		public static AndroidStoreTransaction TransactionFromDictionary(AttrDic dict)
		{
			AndroidStoreTransaction androidStoreTransaction = new AndroidStoreTransaction();
			if (dict.ContainsKey("itemType"))
			{
				androidStoreTransaction.ItemType = dict["itemType"].ToString();
			}
			if (dict.ContainsKey("orderId"))
			{
				androidStoreTransaction.OrderId = dict["orderId"].ToString();
			}
			if (dict.ContainsKey("packageName"))
			{
				androidStoreTransaction.PackageName = dict["packageName"].ToString();
			}
			if (dict.ContainsKey("sku"))
			{
				androidStoreTransaction.Sku = dict["sku"].ToString();
			}
			if (dict.ContainsKey("purchaseTime") && dict["purchaseTime"].IsValue)
			{
				androidStoreTransaction.PurchaseTime = dict["purchaseTime"].AsValue.ToLong();
			}
			if (dict.ContainsKey("purchaseState") && dict["purchaseState"].IsValue)
			{
				androidStoreTransaction.PurchaseState = dict["purchaseState"].AsValue.ToInt();
			}
			if (dict.ContainsKey("developerPayload"))
			{
				androidStoreTransaction.DeveloperPayload = dict["developerPayload"].ToString();
			}
			if (dict.ContainsKey("token"))
			{
				androidStoreTransaction.Token = dict["token"].ToString();
			}
			if (dict.ContainsKey("originalJson"))
			{
				androidStoreTransaction.OriginalJson = dict["originalJson"].ToString();
			}
			if (dict.ContainsKey("signature"))
			{
				androidStoreTransaction.Signature = dict["signature"].ToString();
			}
			return androidStoreTransaction;
		}

		public static AndroidStoreTransaction CreateFromSku(string sku)
		{
			return CreateFromSku(sku, string.Empty);
		}

		public static AndroidStoreTransaction CreateFromSku(string sku, string developerPayload)
		{
			AndroidStoreTransaction androidStoreTransaction = new AndroidStoreTransaction();
			androidStoreTransaction.Sku = sku;
			androidStoreTransaction.DeveloperPayload = developerPayload;
			return androidStoreTransaction;
		}

		public override string ToString()
		{
			return string.Format("[AndroidStoreTransaction: SKU = {0}, OriginalJson = {1}", Sku, OriginalJson);
		}
	}
}
