namespace SocialPoint.Purchase
{
	public enum PurchaseState
	{
		PurchaseStarted = 0,
		ValidateSuccess = 1,
		ValidateFailed = 2,
		ValidateFailedMissingNetwork = 3,
		PurchaseFailed = 4,
		PurchaseCanceled = 5,
		PurchaseFinished = 6,
		PurchaseConsumed = 7,
		AlreadyBeingPurchased = 8,
		RemovedTransaction = 9
	}
}
