using System.Collections.Generic;

namespace SocialPoint.Purchase
{
	public interface IGamePurchaseStore
	{
		Product[] ProductList { get; }

		bool HasProductsLoaded { get; }

		event ProductsUpdatedDelegate ProductsUpdated;

		event PurchaseUpdatedDelegate PurchaseUpdated;

		void LoadProducts(string[] productIds);

		void SetProductMockList(IEnumerable<Product> productMockList);

		bool Purchase(string productId);

		void ForceFinishPendingTransactions();
	}
}
