using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	public class MockPurchaseStore : IDisposable, IPurchaseStore
	{
		private static int nextOrderId = 1;

		private List<Product> _allProducts;

		private List<Product> _productList;

		private Product? _pendingPurchaseProduct;

		public int DelayUntilProductTransactionSecs { get; set; }

		public bool MakeTransationsFail { get; set; }

		public ValidatePurchaseDelegate ValidatePurchase
		{
			set
			{
				this.ValidatePurchased = (ValidatePurchaseDelegate)Delegate.Combine(this.ValidatePurchased, value);
			}
		}

		public GetUserIdDelegate GetUserId
		{
			set
			{
			}
		}

		public bool HasProductsLoaded
		{
			get
			{
				return _productList != null && _productList.Count > 0;
			}
		}

		public Product[] ProductList
		{
			get
			{
				return _productList.ToArray();
			}
		}

		public event ProductsUpdatedDelegate ProductsUpdated;

		public event PurchaseUpdatedDelegate PurchaseUpdated;

		public event ValidatePurchaseDelegate ValidatePurchased;

		public MockPurchaseStore()
		{
			_allProducts = new List<Product>();
		}

		public virtual void Dispose()
		{
		}

		public void Setup(AttrDic settings)
		{
		}

		public void LoadProducts(string[] productIds)
		{
			_productList = _allProducts.FindAll((Product p) => productIds.Contains(p.Id)) ?? new List<Product>();
			_productList.Sort((Product p1, Product p2) => p1.Price.CompareTo(p2.Price));
			this.ProductsUpdated(LoadProductsState.Success);
		}

		public bool Purchase(string productId)
		{
			if (_productList == null)
			{
				this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
				return false;
			}
			if (_pendingPurchaseProduct.HasValue)
			{
				return false;
			}
			if (_productList.Exists((Product p) => p.Id == productId))
			{
				_pendingPurchaseProduct = _productList.Find((Product p) => p.Id == productId);
				this.PurchaseUpdated(PurchaseState.PurchaseStarted, productId);
				ProcessPendingTransaction();
				return true;
			}
			this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
			return false;
		}

		public bool IsPendingTransaction(string productId)
		{
			return _pendingPurchaseProduct.HasValue && _pendingPurchaseProduct.Value.Id == productId;
		}

		public void ProductPurchaseConfirmed(string transactionIdentifier)
		{
			if (_pendingPurchaseProduct.HasValue)
			{
				this.PurchaseUpdated(PurchaseState.PurchaseFinished, transactionIdentifier);
				this.PurchaseUpdated(PurchaseState.PurchaseConsumed, transactionIdentifier);
				_pendingPurchaseProduct = null;
			}
		}

		public void ForceFinishPendingTransactions()
		{
			if (_pendingPurchaseProduct.HasValue)
			{
				this.PurchaseUpdated(PurchaseState.PurchaseCanceled, _pendingPurchaseProduct.Value.Id);
				_pendingPurchaseProduct = null;
			}
		}

		internal void SetProductMockList(IEnumerable<Product> productMockList)
		{
			_allProducts = productMockList.ToList() ?? new List<Product>();
		}

		private void ProcessPendingTransaction()
		{
			if (_pendingPurchaseProduct.HasValue)
			{
				if (DelayUntilProductTransactionSecs > 0)
				{
					Thread.Sleep(DelayUntilProductTransactionSecs);
				}
				if (MakeTransationsFail)
				{
					this.PurchaseUpdated(PurchaseState.PurchaseFailed, _pendingPurchaseProduct.Value.Id);
				}
				else
				{
					this.PurchaseUpdated(PurchaseState.PurchaseFinished, _pendingPurchaseProduct.Value.Id);
					this.PurchaseUpdated(PurchaseState.PurchaseConsumed, _pendingPurchaseProduct.Value.Id);
					AttrDic attrDic = new AttrDic();
					attrDic.SetValue(Receipt.OrderIdKey, nextOrderId++);
					attrDic.SetValue(Receipt.ProductIdKey, _pendingPurchaseProduct.Value.Id);
					attrDic.SetValue(Receipt.PurchaseStateKey, string.Empty);
					attrDic.SetValue(Receipt.StoreKey, "MockPurchase");
					attrDic.SetValue(Receipt.OriginalJsonKey, null);
					this.ValidatePurchased(new Receipt(attrDic), delegate
					{
					});
				}
				_pendingPurchaseProduct = null;
			}
		}

		public void PurchaseStateChanged(PurchaseState state, string productID)
		{
			PurchaseUpdatedDelegate purchaseUpdated = this.PurchaseUpdated;
			if (purchaseUpdated != null)
			{
				purchaseUpdated(state, productID);
			}
		}
	}
}
