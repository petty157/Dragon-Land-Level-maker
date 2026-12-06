using System;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	public interface IPurchaseStore : IDisposable
	{
		Product[] ProductList { get; }

		bool HasProductsLoaded { get; }

		ValidatePurchaseDelegate ValidatePurchase { set; }

		GetUserIdDelegate GetUserId { set; }

		event ProductsUpdatedDelegate ProductsUpdated;

		event PurchaseUpdatedDelegate PurchaseUpdated;

		void Setup(AttrDic settings);

		void LoadProducts(string[] productIds);

		bool Purchase(string productId);

		void ForceFinishPendingTransactions();

		void PurchaseStateChanged(PurchaseState state, string productID);
	}
}
