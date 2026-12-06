using System;
using System.Collections.Generic;
using System.Diagnostics;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Network;
using SocialPoint.ServerSync;
using UnityEngine;

namespace SocialPoint.Purchase
{
	public class SocialPointPurchaseStore : IGamePurchaseStore
	{
		private enum BackendResponse
		{
			ORDER_INVALID = 480,
			ORDER_NOTSYNC = 264,
			ORDER_SYNCED = 265
		}

		public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		public delegate void RequestSetupDelegate(HttpRequest req, string Uri);

		private const string HttpParamOrderData = "order_data_base64";

		private const string HttpParamPurchaseData = "purchaseData";

		private const string HttpParamDataSignature = "dataSignature";

		private const string AttrKeyStatus = "status";

		private const string EventNameMonetizationTransactionStart = "monetization.transaction_start";

		private IPurchaseStore _purchaseStore;

		private IHttpClient _httpClient;

		private ICommandQueue _commandQueue;

		private List<string> _purchasesInProcess;

		private PurchaseCompletedDelegate _purchaseCompleted;

		public string Currency;

		public TrackEventDelegate TrackEvent;

		public RequestSetupDelegate RequestSetup;

		public bool ProductListReceived { get; private set; }

		public GetUserIdDelegate GetUserId
		{
			set
			{
				_purchaseStore.GetUserId = value;
			}
		}

		public string UriPayment
		{
			get
			{
				return "purchase/google_play";
			}
		}

		public Product[] ProductList
		{
			get
			{
				return _purchaseStore.ProductList;
			}
		}

		public bool HasProductsLoaded
		{
			get
			{
				return _purchaseStore.HasProductsLoaded;
			}
		}

		public PurchaseCompletedDelegate PurchaseCompleted
		{
			set
			{
				if (_purchaseCompleted != null && _purchaseCompleted != value)
				{
					throw new Exception("Only one delegate allowed!");
				}
				if (_purchaseCompleted == null)
				{
					_purchaseCompleted = value;
				}
			}
		}

		public event ProductsUpdatedDelegate ProductsUpdated
		{
			add
			{
				_purchaseStore.ProductsUpdated += value;
			}
			remove
			{
				_purchaseStore.ProductsUpdated -= value;
			}
		}

		public event PurchaseUpdatedDelegate PurchaseUpdated
		{
			add
			{
				_purchaseStore.PurchaseUpdated += value;
			}
			remove
			{
				_purchaseStore.PurchaseUpdated -= value;
			}
		}

		public SocialPointPurchaseStore(IHttpClient httpClient, ICommandQueue commandQueue)
		{
#if UNITY_EDITOR || UNITY_STANDALONE || !UNITY_ANDROID
			_purchaseStore = new MockPurchaseStore();
#else
			_purchaseStore = new AndroidPurchaseStore();
#endif
			_httpClient = httpClient;
			_commandQueue = commandQueue;
			_purchaseStore.ValidatePurchase = SocialPointValidatePurchase;
			_purchasesInProcess = new List<string>();
			ProductListReceived = false;
			RegisterEvents();
		}

		public void SetUseAppReceipt(bool shouldUseAppReceipt)
		{
		}

		public void Setup(AttrDic settings)
		{
			_purchaseStore.Setup(settings);
		}

		[Conditional("DEBUG_SPPURCHASE")]
		private void DebugLog(string msg)
		{
		}

		private void SocialPointValidatePurchase(Receipt receipt, ValidatePurchaseResponseDelegate response)
		{
			if (_purchaseStore is MockPurchaseStore)
			{
				PurchaseGameInfo info = _purchaseCompleted(receipt, PurchaseResponseType.Complete);
				TrackPurchaseStart(receipt, info);
				return;
			}
			HttpRequest httpRequest = new HttpRequest();
			if (RequestSetup != null)
			{
				RequestSetup(httpRequest, UriPayment);
			}
			AttrDic attrDic = new AttrDic();
			attrDic.Set("purchaseData", new AttrString(receipt.OriginalJson));
			attrDic.Set("dataSignature", new AttrString(receipt.DataSignature));
			httpRequest.AddParam("order_data_base64", new JsonAttrSerializer().SerializeString(attrDic));
			_httpClient.Send(httpRequest, delegate(HttpResponse _1)
			{
				OnBackendResponse(_1, response, receipt);
			});
		}

		private void OnBackendResponse(HttpResponse resp, ValidatePurchaseResponseDelegate response, Receipt receipt)
		{
			switch (resp.StatusCode)
			{
			case 480:
				_purchaseCompleted(receipt, PurchaseResponseType.Error);
				response(PurchaseResponseType.Error);
				break;
			case 200:
			case 264:
			{
				_purchaseStore.PurchaseStateChanged(PurchaseState.ValidateSuccess, receipt.ProductId);
				PurchaseSync(receipt, response);
				PurchaseGameInfo info = _purchaseCompleted(receipt, PurchaseResponseType.Complete);
				TrackPurchaseStart(receipt, info);
				_commandQueue.Send();
				break;
			}
			case 265:
				_purchaseCompleted(receipt, PurchaseResponseType.Duplicated);
				response(PurchaseResponseType.Duplicated);
				break;
			default:
				response(PurchaseResponseType.Error);
				_purchaseCompleted(receipt, PurchaseResponseType.Error);
				break;
			}
		}

		private void TrackPurchaseStart(Receipt receipt, PurchaseGameInfo info)
		{
			if (TrackEvent == null || info == null)
			{
				return;
			}
			AttrDic attrDic = info.AdditionalData ?? new AttrDic();
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("order", attrDic2);
			attrDic2.SetValue("transaction_id", receipt.OrderId);
			attrDic2.SetValue("product_id", receipt.ProductId);
			attrDic2.SetValue("payment_provider", receipt.Store);
			attrDic2.SetValue("offer", info.OfferName);
			attrDic2.SetValue("resource_type", info.ResourceName);
			attrDic2.SetValue("resource_amount", info.ResourceAmount);
			if (ProductList.Length > 0)
			{
				List<Product> list = new List<Product>(ProductList);
				Product product = list.Find((Product x) => x.Id == receipt.ProductId);
				if (product.Id != default(Product).Id)
				{
					attrDic2.SetValue("amount_gross", product.Price);
				}
			}
			TrackEvent("monetization.transaction_start", attrDic);
		}

		private void PurchaseSync(Receipt receipt, ValidatePurchaseResponseDelegate response)
		{
			PurchaseCommand cmd = new PurchaseCommand(receipt.OrderId, receipt.Store);
			_commandQueue.Add(cmd, delegate(Error err, AttrDic data)
			{
				if (Error.IsNullOrEmpty(err))
				{
					response(PurchaseResponseType.Complete);
				}
			});
		}

		public void LoadProducts(string[] productIds)
		{
			_purchaseStore.LoadProducts(productIds);
		}

		public bool Purchase(string productId)
		{
			UnityEngine.Debug.Log("Purchase: " + _purchasesInProcess.Contains(productId));
			if (_purchasesInProcess.Contains(productId))
			{
				_purchaseStore.PurchaseStateChanged(PurchaseState.AlreadyBeingPurchased, productId);
				return false;
			}
			_purchasesInProcess.Add(productId);
			return _purchaseStore.Purchase(productId);
		}

		public void ForceFinishPendingTransactions()
		{
			_purchaseStore.ForceFinishPendingTransactions();
		}

		public virtual void Dispose()
		{
			UnregisterEvents();
			_commandQueue = null;
			_purchaseStore.Dispose();
		}

		private void RegisterEvents()
		{
			ProductsUpdated += OnCheckProducts;
			PurchaseUpdated += OnPurchaseUpdated;
		}

		private void UnregisterEvents()
		{
			ProductsUpdated -= OnCheckProducts;
			PurchaseUpdated -= OnPurchaseUpdated;
		}

		private void OnCheckProducts(LoadProductsState state, Error error)
		{
			if (state == LoadProductsState.Success)
			{
				if (ProductList.Length > 0)
				{
					Currency = ProductList[0].Currency;
				}
				ProductListReceived = true;
			}
		}

		private void OnPurchaseUpdated(PurchaseState state, string productId)
		{
			switch (state)
			{
			case PurchaseState.PurchaseFailed:
			case PurchaseState.PurchaseCanceled:
			case PurchaseState.PurchaseConsumed:
				UnityEngine.Debug.Log(string.Concat("OnPurchaseUpdated: ", state, " ", productId));
				_purchasesInProcess.Remove(productId);
				break;
			case PurchaseState.PurchaseFinished:
				break;
			}
		}

		public void SetProductMockList(IEnumerable<Product> productMockList)
		{
			if (_purchaseStore is MockPurchaseStore)
			{
				(_purchaseStore as MockPurchaseStore).SetProductMockList(productMockList);
			}
		}
	}
}
