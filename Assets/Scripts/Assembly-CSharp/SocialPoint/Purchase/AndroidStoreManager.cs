using System;
using System.Collections.Generic;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Purchase
{
	public class AndroidStoreManager : MonoBehaviour
	{
		private const string instanceName = "AndroidStoreManager";

		public static event Action BillingSupportedEvent;

		public static event Action<Error> BillingNotSupportedEvent;

		public static event Action<List<AndroidStoreProduct>> QueryInventorySucceededEvent;

		public static event Action<Error> QueryInventoryFailedEvent;

		public static event Action<AndroidStoreTransaction> PurchaseSucceededEvent;

		public static event Action<Error> PurchaseFailedEvent;

		public static event Action<Error> PurchaseCancelledEvent;

		public static event Action<AndroidStoreTransaction> ConsumePurchaseSucceededEvent;

		public static event Action<Error> ConsumePurchaseFailedEvent;

		static AndroidStoreManager()
		{
			GameObject gameObject = new GameObject("AndroidStoreManager");
			gameObject.AddComponent<AndroidStoreManager>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			AndroidStoreBinding.Init("AndroidStoreManager");
		}

		private void OnBillingSupported()
		{
			if (AndroidStoreManager.BillingSupportedEvent != null)
			{
				AndroidStoreManager.BillingSupportedEvent();
			}
		}

		private void OnBillingNotSupported(string error)
		{
			if (AndroidStoreManager.BillingNotSupportedEvent != null)
			{
				AndroidStoreManager.BillingNotSupportedEvent(new Error(error));
			}
		}

		private void OnQueryInventorySucceeded(string json)
		{
			if (AndroidStoreManager.QueryInventorySucceededEvent != null)
			{
				AndroidStoreManager.QueryInventorySucceededEvent(AndroidStoreProduct.ProductsFromJson(json));
			}
		}

		private void OnQueryInventoryFailed(string error)
		{
			if (AndroidStoreManager.QueryInventoryFailedEvent != null)
			{
				AndroidStoreManager.QueryInventoryFailedEvent(new Error(error));
			}
		}

		private void OnPurchaseSucceeded(string json)
		{
			if (AndroidStoreManager.PurchaseSucceededEvent != null)
			{
				AndroidStoreManager.PurchaseSucceededEvent(AndroidStoreTransaction.TransactionFromJson(json));
			}
		}

		private void OnPurchaseFailed(string message)
		{
			if (AndroidStoreManager.PurchaseFailedEvent != null)
			{
				AndroidStoreManager.PurchaseFailedEvent(new Error(message));
			}
		}

		private void OnPurchaseCancelled(string message)
		{
			if (AndroidStoreManager.PurchaseFailedEvent != null)
			{
				AndroidStoreManager.PurchaseCancelledEvent(new Error(message));
			}
		}

		private void OnConsumePurchaseSucceeded(string json)
		{
			if (AndroidStoreManager.ConsumePurchaseSucceededEvent != null)
			{
				AndroidStoreManager.ConsumePurchaseSucceededEvent(AndroidStoreTransaction.TransactionFromJson(json));
			}
		}

		private void OnConsumePurchaseFailed(string error)
		{
			if (AndroidStoreManager.ConsumePurchaseFailedEvent != null)
			{
				AndroidStoreManager.ConsumePurchaseFailedEvent(new Error(error));
			}
		}

		public void StoreDebugLog(string logMsg)
		{
			Debug.Log(logMsg);
		}
	}
}
