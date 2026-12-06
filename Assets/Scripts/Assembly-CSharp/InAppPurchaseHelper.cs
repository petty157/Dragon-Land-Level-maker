using System;
using SocialPoint.Base;
using SocialPoint.Purchase;
using SocialPoint.Utils;
using UnityEngine;

public static class InAppPurchaseHelper
{
	private const string PurchaseFunnelStart = "1000";

	private const string PurchaseFunnelBackendResponse = "1001";

	private const string PurchaseFunnelEnd = "1002";

	private static string _purchaseSessionUID;

	public static bool ExistsIAP(string iapId)
	{
		if (ServiceLocator.Instance == null || ServiceLocator.Instance.PurchaseStore == null || ServiceLocator.Instance.PurchaseStore.ProductList == null)
		{
			return false;
		}
		Product[] productList = ServiceLocator.Instance.PurchaseStore.ProductList;
		for (int i = 0; i < productList.Length; i++)
		{
			if (productList[i].Id == iapId)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IAPLoaded()
	{
		return ServiceLocator.Instance != null && ServiceLocator.Instance.PurchaseStore != null && ServiceLocator.Instance.PurchaseStore.HasProductsLoaded;
	}

	public static Product GetProductForId(string productId)
	{
		if (ServiceLocator.Instance == null || ServiceLocator.Instance.PurchaseStore == null || ServiceLocator.Instance.PurchaseStore.ProductList == null)
		{
			return default(Product);
		}
		return Array.Find(ServiceLocator.Instance.PurchaseStore.ProductList, (Product p) => p.Id != null && p.Id.Equals(productId));
	}

	public static string GetFormattedPriceForProduct(string productId)
	{
		if (ServiceLocator.Instance != null && ServiceLocator.Instance.PurchaseStore != null && ServiceLocator.Instance.PurchaseStore.ProductList != null)
		{
			Product[] list = ServiceLocator.Instance.PurchaseStore.ProductList;
			for (int i = 0; i < list.Length; i++)
			{
				if (list[i].Id != null && list[i].Id.Equals(productId))
				{
					if (!string.IsNullOrEmpty(list[i].FormattedPrice))
					{
						return list[i].FormattedPrice;
					}
				}
			}
		}
		if (string.IsNullOrEmpty(productId)) return "$0.99";
		string lower = productId.ToLower();
		if (lower.Contains("01") || lower.Contains("small")) return "$0.99";
		if (lower.Contains("02") || lower.Contains("medium")) return "$2.99";
		if (lower.Contains("03") || lower.Contains("large")) return "$4.99";
		if (lower.Contains("04") || lower.Contains("xlarge")) return "$9.99";
		if (lower.Contains("05") || lower.Contains("xxlarge")) return "$19.99";
		if (lower.Contains("06") || lower.Contains("huge")) return "$49.99";
		return "$1.99";
	}

	public static float GetRawPriceForProduct(string productId)
	{
		if (ServiceLocator.Instance != null && ServiceLocator.Instance.PurchaseStore != null && ServiceLocator.Instance.PurchaseStore.ProductList != null)
		{
			Product[] list = ServiceLocator.Instance.PurchaseStore.ProductList;
			for (int i = 0; i < list.Length; i++)
			{
				if (list[i].Id != null && list[i].Id.Equals(productId))
				{
					return list[i].Price;
				}
			}
		}
		return 1.99f;
	}

	public static void OnPurchaseStoreProductsUpdated(LoadProductsState state, Error error)
	{
		if (error == null && state != LoadProductsState.Success)
		{
		}
	}

	public static void OnPurchaseProductButtonClicked(string productId)
	{
		if (ServiceLocator.Instance != null && ServiceLocator.Instance.PurchaseStore != null && ServiceLocator.Instance.PurchaseStore.HasProductsLoaded)
		{
			ServiceLocator.Instance.PurchaseStore.Purchase(productId);
			return;
		}

		// Direct purchase completion via authentic UserState.IAPComplete
		IAPData data = (GameData.Instance != null) ? GameData.Instance.GetIAPDataById(productId) : null;
		if (data != null && UserState.IsValid)
		{
			UserState.Instance.IAPComplete(data);
			OnPurchaseUpdated(PurchaseState.PurchaseConsumed, productId);
		}
	}

	public static void OnPurchaseUpdated(PurchaseState state, string productId)
	{
		TrackPurchaseUpdated(state, productId);
		PopupInGameShopController popupInGameShopController = UnityEngine.Object.FindObjectOfType<PopupInGameShopController>();
		switch (state)
		{
		case PurchaseState.PurchaseStarted:
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(false);
			}
			if (popupInGameShopController != null)
			{
				popupInGameShopController.EnableButtons(false);
			}
			break;
		case PurchaseState.PurchaseConsumed:
			if (GameData.Instance.IsFlashOfferActive() && productId == GameData.Instance.OfferManager.Offer.OfferID)
			{
				GameData.Instance.OfferManager.OfferBoughtComplete();
				if (PopupFlashOffer.IsActive)
				{
					PopupFlashOffer.Instance.EnableButtons(true);
					EventTrackerHelper.FlashOfferPopupClose("buy", PopupFlashOffer.Instance.Trigger.ToString(), PopupFlashOffer.Instance.GemsMissing, GameData.Instance.OfferManager.FirstTimeCheck);
					UIController.Instance.Pop();
				}
			}
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(true);
				if (NodemapScenesController.Instance.InitScreenUI.isActiveAndEnabled)
				{
					NodemapScenesController.Instance.ShowLoading(false);
					NodemapScenesController.Instance.InitScreenUI.ReloadInitScreen();
				}
			}
			if (popupInGameShopController != null)
			{
				popupInGameShopController.OnClose();
			}
			break;
		case PurchaseState.PurchaseCanceled:
			if (PopupFlashOffer.IsActive)
			{
				PopupFlashOffer.Instance.EnableButtons(true);
			}
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(true);
				if (NodemapScenesController.Instance.InitScreenUI.isActiveAndEnabled)
				{
					NodemapScenesController.Instance.ShowLoading(false);
				}
			}
			if (popupInGameShopController != null)
			{
				popupInGameShopController.EnableButtons(true);
			}
			break;
		case PurchaseState.ValidateFailed:
		case PurchaseState.ValidateFailedMissingNetwork:
		case PurchaseState.PurchaseFailed:
		case PurchaseState.AlreadyBeingPurchased:
			if (PopupFlashOffer.IsActive)
			{
				PopupFlashOffer.Instance.EnableButtons(true);
			}
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(true);
				if (NodemapScenesController.Instance.InitScreenUI.isActiveAndEnabled)
				{
					NodemapScenesController.Instance.ShowLoading(false);
				}
			}
			if (popupInGameShopController != null)
			{
				popupInGameShopController.EnableButtons(true);
			}
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ShopFailed);
			break;
		case PurchaseState.ValidateSuccess:
		case PurchaseState.PurchaseFinished:
			break;
		}
	}

	private static void TrackPurchaseUpdated(PurchaseState state, string productId)
	{
		switch (state)
		{
		case PurchaseState.PurchaseStarted:
			GeneratePurchaseSession();
			TrackPurchase(GetPurchaseSession(), "1000", state.ToString(), productId);
			break;
		case PurchaseState.PurchaseConsumed:
			TrackPurchase(GetPurchaseSession(), "1002", state.ToString(), productId);
			ClearPurchaseSession();
			break;
		case PurchaseState.PurchaseCanceled:
			TrackPurchase(GetPurchaseSession(), "1001", state.ToString(), productId);
			TrackPurchase(GetPurchaseSession(), "1002", state.ToString(), productId);
			ClearPurchaseSession();
			break;
		case PurchaseState.ValidateFailed:
		case PurchaseState.ValidateFailedMissingNetwork:
		case PurchaseState.PurchaseFailed:
		case PurchaseState.AlreadyBeingPurchased:
			TrackPurchase(GetPurchaseSession(), "1002", state.ToString(), productId);
			ClearPurchaseSession();
			break;
		case PurchaseState.ValidateSuccess:
		case PurchaseState.PurchaseFinished:
			break;
		}
	}

	public static PurchaseGameInfo OnPurchaseCompleted(Receipt receipt, PurchaseResponseType response)
	{
		TrackPurchaseCompleted(receipt, response);
		switch (response)
		{
		case PurchaseResponseType.Complete:
		{
			IAPData iAPData = ((!(GameData.Instance.OfferManager.Offer.OfferID == receipt.ProductId)) ? GameData.Instance.GetIAPDataById(receipt.ProductId) : GameData.Instance.GetIAPDataByInternalId(GameData.Instance.OfferManager.Offer.IDPackOffered));
			if (UserState.IsValid)
			{
				UserState.Instance.IAPComplete(iAPData);
			}
			return new PurchaseGameInfo(iAPData.Name, (iAPData.Coins <= 0) ? "c" : "g", (iAPData.Coins <= 0) ? iAPData.Gems : iAPData.Coins, null);
		}
		case PurchaseResponseType.Error:
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(true);
				if (NodemapScenesController.Instance.InitScreenUI.isActiveAndEnabled)
				{
					NodemapScenesController.Instance.ShowLoading(false);
				}
			}
			if ((bool)SharedDataDragon.Instance.nodeMapPopUpController)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ShopFailed);
			}
			break;
		}
		return null;
	}

	private static void TrackPurchaseCompleted(Receipt receipt, PurchaseResponseType response)
	{
		switch (response)
		{
		case PurchaseResponseType.Error:
		case PurchaseResponseType.Complete:
		case PurchaseResponseType.Duplicated:
			TrackPurchase(GetPurchaseSession(), "1001", response.ToString(), receipt.ProductId);
			break;
		}
	}

	private static void TrackPurchase(string uid, string step, string result, string productId)
	{
		EventTrackerHelper.PaymentStep(uid, step, result, productId);
	}

	private static void GeneratePurchaseSession()
	{
		_purchaseSessionUID = RandomUtils.GetUuid("N");
	}

	private static void ClearPurchaseSession()
	{
		_purchaseSessionUID = string.Empty;
	}

	private static string GetPurchaseSession()
	{
		return _purchaseSessionUID;
	}
}
