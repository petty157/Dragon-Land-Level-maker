using UnityEngine;

namespace SocialPoint.Purchase
{
	public static class AndroidStoreBinding
	{
		private const string FullClassName = "es.socialpoint.sparta.purchase.SPPurchaseStore";

		private const string FunctionInit = "Init";

		private const string FunctionEnableHighDetailLogs = "EnableHighDetailLogs";

		private const string FunctionRequestProductData = "RequestProductData";

		private const string FunctionPurchaseProduct = "PurchaseProduct";

		private const string FunctionFinishPendingTransaction = "FinishPendingTransaction";

		private const string FunctionForceFinishPendingTransactions = "ForceFinishPendingTransactions";

		private const string FunctionUnbind = "Unbind";

		private static AndroidJavaClass _notifClass;

		public static void Init(string listenerObjectName)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				_notifClass = new AndroidJavaClass("es.socialpoint.sparta.purchase.SPPurchaseStore");
				_notifClass.CallStatic("Init", listenerObjectName);
			}
		}

		public static void EnableHighDetailLogs(bool shouldEnable)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				_notifClass.CallStatic("EnableHighDetailLogs", shouldEnable);
			}
		}

		public static void RequestProductData(string[] productIdentifiers)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				_notifClass.CallStatic("RequestProductData", string.Join(",", productIdentifiers));
			}
		}

		public static void PurchaseProduct(string productIdentifier)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				_notifClass.CallStatic("PurchaseProduct", productIdentifier);
			}
		}

		public static void FinishPendingTransaction(string productIdentifier)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				_notifClass.CallStatic("FinishPendingTransaction", productIdentifier);
			}
		}

		public static void ForceFinishPendingTransactions()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				_notifClass.CallStatic("ForceFinishPendingTransactions");
			}
		}

		public static void Unbind()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				_notifClass.CallStatic("Unbind");
			}
		}
	}
}
