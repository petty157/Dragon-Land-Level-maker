public class OfferManager
{
	private bool _firstTimeCheck;

	private bool firstTimeShop;

	public OfferData Offer { get; private set; }

	public bool IsActive { get; set; }

	public bool FirstTimeCheck
	{
		get
		{
			bool firstTimeCheck = _firstTimeCheck;
			_firstTimeCheck = false;
			return firstTimeCheck;
		}
		set
		{
			_firstTimeCheck = value;
		}
	}

	public bool CanBeBought
	{
		get
		{
			return IsActive && !UserState.Instance.OfferPayed && InAppPurchaseHelper.IAPLoaded();
		}
	}

	public bool EnterDirectlyShop
	{
		get
		{
			bool flag = !firstTimeShop;
			firstTimeShop = true;
			return CanBeBought && flag;
		}
	}

	public OfferManager(OfferData data)
	{
		Offer = data;
	}

	public void CheckIfActive()
	{
		IsActive = GetRemainingTime() > 0;
		if (!IsActive && UserState.Instance.OfferPayed)
		{
			UserState.Instance.OfferPayedTS = 0;
		}
	}

	public int GetRemainingTime()
	{
		int num = UserState.Instance.StartOfferTS + Offer.OfferDuration - TimeEx.GetTimeStamp();
		if (num <= 0)
		{
			IsActive = false;
		}
		return num;
	}

	public void BuyOffer()
	{
		if (CanBeBought)
		{
			InAppPurchaseHelper.OnPurchaseProductButtonClicked(Offer.OfferID);
		}
	}

	public void OfferBoughtComplete()
	{
		IsActive = false;
		UserState.Instance.OfferPayedTS = TimeEx.GetTimeStamp();
		UserState.Instance.SaveState(true);
	}

	public bool CheckNeedShowOffer(OfferData.TransactionType type)
	{
		if (GameData.Instance.IsShopOfferActive() || !Offer.JSONActivated || UserState.Instance.OfferPayed || !InAppPurchaseHelper.IAPLoaded())
		{
			IsActive = false;
			return false;
		}
		if (!string.IsNullOrEmpty(ServiceLocator.Instance.HttpManager.SPLogin.GenericData.UserImportance) && Offer.OnlyForNonPayers)
		{
			return false;
		}
		bool flag = type == OfferData.TransactionType.BOOST_STATS_CLOSE || type == OfferData.TransactionType.EPISODE_BUY_CLOSE;
		CheckIfActive();
		if (!IsActive)
		{
			bool flag2 = UserState.Instance.MaxLevelCompleted > Offer.UnlockNode;
			bool flag3 = ServiceLocator.Instance.HttpManager.SPLogin.Session >= Offer.UnlockSession;
			bool flag4 = TimeEx.GetTimeStamp() > UserState.Instance.StartOfferTS + Offer.OfferDuration + Offer.OfferCooldown;
			if (flag2 && flag3 && flag4)
			{
				IsActive = Offer.CheckIfCanActivate(type);
				if (IsActive)
				{
					FirstTimeCheck = true;
					flag = false;
					UserState.Instance.StartOfferTS = TimeEx.GetTimeStamp();
					UserState.Instance.SaveState(true);
				}
			}
		}
		return IsActive && !UserState.Instance.OfferPayed && !flag;
	}

	public string GetOfferTypeImage()
	{
		return GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GEMS);
	}
}
