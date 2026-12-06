using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	public class AndroidStoreProduct
	{
		private const string ItemTypeKey = "itemType";

		private const string SkuKey = "sku";

		private const string TypeKey = "type";

		private const string PriceKey = "price";

		private const string TitleKey = "title";

		private const string DescriptionKey = "description";

		private const string CurrencyCodeKey = "currencyCode";

		private const string PriceValueKey = "priceValue";

		public string ItemType { get; private set; }

		public string Sku { get; private set; }

		public string Type { get; private set; }

		public string Price { get; private set; }

		public string Title { get; private set; }

		public string Description { get; private set; }

		public string CurrencyCode { get; private set; }

		public string PriceValue { get; private set; }

		public static List<AndroidStoreProduct> ProductsFromJson(string json)
		{
			return AndroidStoreAttrUtils.AndroidStoreListFromJson<AndroidStoreProduct>(json, ProductFromDictionary);
		}

		public static AndroidStoreProduct TransactionFromJson(string json)
		{
			return AndroidStoreAttrUtils.AndroidStoreObjectFromJson<AndroidStoreProduct>(json, ProductFromDictionary);
		}

		public static AndroidStoreProduct ProductFromDictionary(AttrDic data)
		{
			AndroidStoreProduct androidStoreProduct = new AndroidStoreProduct();
			if (data.ContainsKey("itemType"))
			{
				androidStoreProduct.ItemType = data["itemType"].ToString();
			}
			if (data.ContainsKey("sku"))
			{
				androidStoreProduct.Sku = data["sku"].ToString();
			}
			if (data.ContainsKey("type"))
			{
				androidStoreProduct.Type = data["type"].ToString();
			}
			if (data.ContainsKey("price"))
			{
				androidStoreProduct.Price = data["price"].ToString();
			}
			if (data.ContainsKey("title"))
			{
				androidStoreProduct.Title = data["title"].ToString();
			}
			if (data.ContainsKey("description"))
			{
				androidStoreProduct.Description = data["description"].ToString();
			}
			if (data.ContainsKey("currencyCode"))
			{
				androidStoreProduct.CurrencyCode = data["currencyCode"].ToString();
			}
			if (data.ContainsKey("priceValue"))
			{
				try
				{
					float num = float.Parse(data["priceValue"].ToString());
					androidStoreProduct.PriceValue = (num / 1000000f).ToString();
				}
				catch
				{
					androidStoreProduct.PriceValue = string.Empty;
				}
			}
			return androidStoreProduct;
		}

		public override string ToString()
		{
			return string.Format("[AndroidStoreProduct: type = {0}, SKU = {1}, title = {2}, price = {3}, description = {4}, priceValue={5}, currency={6}]", ItemType, Sku, Title, Price, Description, PriceValue, CurrencyCode);
		}
	}
}
