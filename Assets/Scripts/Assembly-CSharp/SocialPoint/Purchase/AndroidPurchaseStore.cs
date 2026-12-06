using System;
using System.Collections.Generic;
using System.Diagnostics;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Purchase
{
	public class AndroidPurchaseStore : IDisposable, IPurchaseStore
	{
		private bool _isInitialized;

		private List<Product> _products;

		private string _productId = string.Empty;

		private ValidatePurchaseDelegate _validatePurchase;

		public ValidatePurchaseDelegate ValidatePurchase
		{
			set
			{
				if (_validatePurchase != null && value != null)
				{
					throw new Exception("only one callback allowed!");
				}
				_validatePurchase = value;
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
				return _products != null && _products.Count > 0;
			}
		}

		public Product[] ProductList
		{
			get
			{
				return _products.ToArray();
			}
		}

		public event ProductsUpdatedDelegate ProductsUpdated;

		public event PurchaseUpdatedDelegate PurchaseUpdated;

		public AndroidPurchaseStore()
		{
			if (Application.platform != RuntimePlatform.Android)
			{
				throw new NotImplementedException("AndroidPurchaseStore only works on Android");
			}
			AndroidStoreManager.BillingSupportedEvent += BillingSupported;
			AndroidStoreManager.BillingNotSupportedEvent += BillingNotSupported;
			AndroidStoreManager.QueryInventorySucceededEvent += ProductListReceived;
			AndroidStoreManager.QueryInventoryFailedEvent += QueryInventoryFailed;
			AndroidStoreManager.PurchaseSucceededEvent += PurchaseSucceeded;
			AndroidStoreManager.PurchaseFailedEvent += PurchaseFailed;
			AndroidStoreManager.PurchaseCancelledEvent += PurchaseCancelled;
			AndroidStoreManager.ConsumePurchaseSucceededEvent += ConsumePurchaseSucceeded;
			AndroidStoreManager.ConsumePurchaseFailedEvent += ConsumePurchaseFailed;
		}

		public void Setup(AttrDic settings)
		{
			PlatformPuchaseSettings.SetBoolSetting(settings, "AndroidUseDetailedLogKey", AndroidStoreBinding.EnableHighDetailLogs);
		}

		public void LoadProducts(string[] productIds)
		{
			if (_isInitialized)
			{
				AndroidStoreBinding.RequestProductData(productIds);
			}
		}

		public bool Purchase(string productId)
		{
			_productId = productId;
			if (_products == null)
			{
				this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
				return false;
			}
			if (_products.Exists((Product p) => p.Id == productId))
			{
				AndroidStoreBinding.PurchaseProduct(productId);
				this.PurchaseUpdated(PurchaseState.PurchaseStarted, productId);
				return true;
			}
			this.PurchaseUpdated(PurchaseState.PurchaseFailed, productId);
			return false;
		}

		public void ForceFinishPendingTransactions()
		{
			AndroidStoreBinding.ForceFinishPendingTransactions();
		}

		public virtual void Dispose()
		{
			UnregisterEvents();
		}

		[Conditional("DEBUG_SPPURCHASE")]
		private void DebugLog(string msg)
		{
		}

		private void QueryInventoryFailed(Error error)
		{
			this.ProductsUpdated(LoadProductsState.Error, error);
		}

		private void ProductListReceived(List<AndroidStoreProduct> products)
		{
			_products = new List<Product>();
			try
			{
				int i = 0;
				for (int count = products.Count; i < count; i++)
				{
					AndroidStoreProduct androidStoreProduct = products[i];
					Product item = new Product(androidStoreProduct.Sku, androidStoreProduct.Title, float.Parse(androidStoreProduct.PriceValue), androidStoreProduct.CurrencyCode, androidStoreProduct.Price);
					_products.Add(item);
				}
			}
			catch (Exception ex)
			{
				this.ProductsUpdated(LoadProductsState.Error, new Error(ex.Message));
			}
			this.ProductsUpdated(LoadProductsState.Success);
		}

		private void PurchaseSucceeded(AndroidStoreTransaction purchase)
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue(Receipt.OrderIdKey, purchase.OrderId);
			attrDic.SetValue(Receipt.ProductIdKey, purchase.Sku);
			attrDic.SetValue(Receipt.PurchaseStateKey, 1);
			attrDic.SetValue(Receipt.OriginalJsonKey, purchase.OriginalJson);
			attrDic.SetValue(Receipt.StoreKey, "google_play");
			attrDic.SetValue(Receipt.DataSignatureKey, purchase.Signature);
			if (_validatePurchase == null)
			{
				return;
			}
			Receipt receipt = new Receipt(attrDic);
			_validatePurchase(receipt, delegate(PurchaseResponseType response)
			{
				if (response == PurchaseResponseType.Complete || response == PurchaseResponseType.Duplicated)
				{
					AndroidStoreBinding.FinishPendingTransaction(purchase.Sku);
					this.PurchaseUpdated(PurchaseState.PurchaseFinished, receipt.ProductId);
				}
			});
		}

		private void PurchaseFailed(Error error)
		{
			this.PurchaseUpdated(PurchaseState.PurchaseFailed, _productId);
		}

		private void PurchaseCancelled(Error error)
		{
			this.PurchaseUpdated(PurchaseState.PurchaseCanceled, _productId);
		}

		private void BillingSupported()
		{
			_isInitialized = true;
		}

		private void BillingNotSupported(Error error)
		{
		}

		public void ConsumePurchaseSucceeded(AndroidStoreTransaction purchase)
		{
			this.PurchaseUpdated(PurchaseState.PurchaseConsumed, purchase.Sku);
		}

		private void ConsumePurchaseFailed(Error error)
		{
			this.PurchaseUpdated(PurchaseState.PurchaseFailed, _productId);
		}

		private void UnregisterEvents()
		{
			AndroidStoreManager.BillingSupportedEvent -= BillingSupported;
			AndroidStoreManager.BillingNotSupportedEvent -= BillingNotSupported;
			AndroidStoreManager.QueryInventorySucceededEvent -= ProductListReceived;
			AndroidStoreManager.QueryInventoryFailedEvent -= QueryInventoryFailed;
			AndroidStoreManager.PurchaseSucceededEvent -= PurchaseSucceeded;
			AndroidStoreManager.PurchaseFailedEvent -= PurchaseFailed;
			AndroidStoreManager.PurchaseCancelledEvent -= PurchaseCancelled;
			AndroidStoreManager.ConsumePurchaseSucceededEvent -= ConsumePurchaseSucceeded;
			AndroidStoreManager.ConsumePurchaseFailedEvent -= ConsumePurchaseFailed;
			AndroidStoreBinding.Unbind();
		}

		public void PurchaseStateChanged(PurchaseState state, string productID)
		{
			this.PurchaseUpdated(state, productID);
		}
	}
}
